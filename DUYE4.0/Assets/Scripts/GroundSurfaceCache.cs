using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// Static ground colour and baked sun visibility, addressed in world XZ. A camera move
// only replaces the newly exposed strips. Water, light and combat still run every frame.
internal sealed class GroundSurfaceCache : System.IDisposable
{
    const int CellsPerMetre=4;
    const int PixelsPerCell=16;
    // 48 by 40 metres covers the standard camera, even over the bridge.
    // Keep the same 64 texels per metre if the camera later needs a larger area.
    const int StandardColumns=192,StandardRows=160,MaxCells=256;
    const string ReadKeyword="FIELD_READ";
    static readonly int Colours=Shader.PropertyToID("_FieldColours");
    static readonly int InverseSpan=Shader.PropertyToID("_InvFieldSpan");
    static readonly int FieldRect=Shader.PropertyToID("_FieldRect");

    readonly Camera _camera;
    readonly Mesh _mesh;
    readonly Rect _relief;
    readonly Material _land, _writer;
    readonly RenderTexture _surface;
    readonly CommandBuffer _commands;
    readonly MaterialPropertyBlock _properties=new MaterialPropertyBlock();
    RectInt _covered;
    int _columns,_rows;
    bool _reading;

    internal static GroundSurfaceCache Create(Camera camera,Mesh mesh,Rect relief,Material land){
        if(!camera||SystemInfo.graphicsDeviceType==GraphicsDeviceType.Null||
           SystemInfo.maxTextureSize<MaxCells*PixelsPerCell||!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGB32))
            return null;
        bool compact=SystemInfo.npotSupport==NPOTSupport.Full;
        int width=(compact?StandardColumns:MaxCells)*PixelsPerCell;
        int height=(compact?StandardRows:MaxCells)*PixelsPerCell;
        var surface=new RenderTexture(width,height,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear){
            wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear,anisoLevel=1,name="Mistbell ground"};
        if(surface.Create())return new GroundSurfaceCache(camera,mesh,relief,land,surface);
        Object.Destroy(surface);
        return null;
    }

    GroundSurfaceCache(Camera camera,Mesh mesh,Rect relief,Material land,RenderTexture surface){
        _camera=camera;
        _mesh=mesh;
        _relief=relief;
        _land=land;
        _surface=surface;
        _commands=new CommandBuffer{name="Mistbell ground strips"};
        _writer=new Material(land);
        _writer.DisableKeyword(ReadKeyword);
        _writer.EnableKeyword("FIELD_BAKE");
        _land.SetTexture(Colours,surface);
        UpdateSpan();
        Camera.onPreCull+=Prepare;
    }

    void UpdateSpan(){
        _columns=_surface.width/PixelsPerCell;_rows=_surface.height/PixelsPerCell;
        _land.SetVector(InverseSpan,new Vector4((float)CellsPerMetre/_columns,(float)CellsPerMetre/_rows,0,0));
        _covered=default;
    }
    static int Wrap(int coordinate,int span){
        int cell=coordinate%span;
        return cell<0?cell+span:cell;
    }

    public void Dispose(){
        Camera.onPreCull-=Prepare;
        if(_land){
            SetReading(false);
            _land.SetTexture(Colours,null);
        }
        _commands.Release();
        Object.Destroy(_writer);
        if(_surface){
            _surface.Release();
            Object.Destroy(_surface);
        }
    }

    void SetReading(bool value){
        if(_reading==value)return;
        if(value)_land.EnableKeyword(ReadKeyword);
        else _land.DisableKeyword(ReadKeyword);
        _reading=value;
    }

    // Bound the full ground slab, including the river below the bridge. Keep one cell
    // beyond the frustum so bilinear filtering can never sample an unpainted neighbour.
    RectInt VisibleCells(){
        Bounds bounds=_mesh.bounds;
        Vector3 low=Vector3.positiveInfinity, high=Vector3.negativeInfinity;
        Vector3 flatLow=low,flatHigh=high;
        for(int i=0;i<4;i++){
            Ray ray=_camera.ViewportPointToRay(new Vector3(i&1,i>>1,0));
            if(ray.direction.y>=-.001f)return default;
            Vector3 flat=ray.GetPoint(-ray.origin.y/ray.direction.y);
            flatLow=Vector3.Min(flatLow,flat);
            flatHigh=Vector3.Max(flatHigh,flat);
            Vector3 a=ray.GetPoint((bounds.min.y-ray.origin.y)/ray.direction.y);
            Vector3 b=ray.GetPoint((bounds.max.y-ray.origin.y)/ray.direction.y);
            low=Vector3.Min(low,Vector3.Min(a,b));
            high=Vector3.Max(high,Vector3.Max(a,b));
        }
        // The rest of the island is planar. Do not repaint unseen margins for the
        // height of the ridge or the depth of the river when neither can be visible.
        if(high.x<_relief.xMin||low.x>_relief.xMax||high.z<_relief.yMin||low.z>_relief.yMax){
            low=flatLow;high=flatHigh;
        }
        int x=FloorToInt(low.x*CellsPerMetre)-1, z=FloorToInt(low.z*CellsPerMetre)-1;
        int right=CeilToInt(high.x*CellsPerMetre)+1, top=CeilToInt(high.z*CellsPerMetre)+1;
        return new RectInt(x,z,right-x,top-z);
    }

    void Prepare(Camera view){
        // Scene view and cameras wider than the texture must always see the full map.
        if(view!=_camera){SetReading(false);return;}
        RectInt next=VisibleCells();
        if(next.width==0||next.width>MaxCells||next.height>MaxCells){
            SetReading(false);
            return;
        }
        if(next.width>_columns||next.height>_rows){
            // Expand at most once per axis. Zoom and shake must not thrash allocations.
            _commands.Clear();
            _surface.Release();
            if(next.width>_columns)_surface.width=MaxCells*PixelsPerCell;
            if(next.height>_rows)_surface.height=MaxCells*PixelsPerCell;
            UpdateSpan();
        }
        if(!_surface.IsCreated()){
            _covered=default;
            if(!_surface.Create()){SetReading(false);return;}
        }
        if(next.xMin<_covered.xMin||next.xMax>_covered.xMax||
           next.yMin<_covered.yMin||next.yMax>_covered.yMax)UpdateSurface(next);
        SetReading(true);
    }

    void UpdateSurface(RectInt next){
        _commands.Clear();
        _commands.SetRenderTarget(_surface);
        if(!_covered.Overlaps(next)||_covered.width==0){
            Paint(next.xMin,next.yMin,next.width,next.height);
        }else{
            int left=Max(next.xMin,_covered.xMin),right=Min(next.xMax,_covered.xMax);
            if(left>next.xMin)Paint(next.xMin,next.yMin,left-next.xMin,next.height);
            if(right<next.xMax)Paint(right,next.yMin,next.xMax-right,next.height);
            if(_covered.yMin>next.yMin)Paint(left,next.yMin,right-left,_covered.yMin-next.yMin);
            if(_covered.yMax<next.yMax)Paint(left,_covered.yMax,right-left,next.yMax-_covered.yMax);
        }
        Graphics.ExecuteCommandBuffer(_commands);
        _covered=next;
    }

    // Split at texture wraps, including negative world coordinates. Each draw records
    // its own projection without mutating the material used by in-flight draws.
    void Paint(int left,int back,int width,int height){
        for(int z=back;z<back+height;){
            int row=Wrap(z,_rows), h=Min(back+height-z,_rows-row);
            for(int x=left;x<left+width;){
                int column=Wrap(x,_columns), w=Min(left+width-x,_columns-column);
                _commands.SetViewport(new Rect(column*PixelsPerCell,row*PixelsPerCell,w*PixelsPerCell,h*PixelsPerCell));
                _properties.SetVector(FieldRect,new Vector4((float)x/CellsPerMetre,(float)z/CellsPerMetre,
                    (float)CellsPerMetre/w,(float)CellsPerMetre/h));
                _commands.DrawMesh(_mesh,Matrix4x4.identity,_writer,0,0,_properties);
                x+=w;
            }
            z+=h;
        }
    }
}
