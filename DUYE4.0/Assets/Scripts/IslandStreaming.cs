using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector3;

public partial class Ash
{
    sealed partial class Wildland
    {
        // Distances are perpendicular to the camera frustum, in world metres.
        // Any movement large enough to exhaust the apron refreshes before culling.
        const float RefreshDistance=3,PrefetchDistance=7,RetireDistance=16;
        const int SpareViews=8;
        readonly Plane[] _planes=new Plane[6];
        readonly Stack<StoneView> _free=new();
        StoneView[] _visible;
        V _lastEye;
        Quaternion _lastRotation;
        Matrix4x4 _lastProjection;

        sealed class StoneView
        {
            readonly Mesh _mesh=new Mesh{name="Island stonework"};
            readonly MeshRenderer _renderer;

            internal StoneView(Wildland owner){
                _renderer=owner.Put(_mesh,owner.stone,"Mistbell");
            }
            static readonly VertexAttributeDescriptor[] Layout={
                new(VertexAttribute.Position,VertexAttributeFormat.Float32,3),
                new(VertexAttribute.Color,VertexAttributeFormat.UNorm8,4)
            };
            internal static void Upload(Mesh mesh,StoneTile tile,byte[] data){
                mesh.SetVertexBufferParams(tile.points,Layout);
                mesh.SetVertexBufferData(data,0,0,tile.points*VertexBytes);
                mesh.SetIndexBufferParams(tile.indices,tile.points>=65535?IndexFormat.UInt32:IndexFormat.UInt16);
                mesh.SetIndexBufferData(data,tile.points*VertexBytes,0,tile.IndexBytes);
                mesh.subMeshCount=1;
                mesh.SetSubMesh(0,new SubMeshDescriptor(0,tile.indices){bounds=tile.bounds,vertexCount=tile.points},
                    MeshUpdateFlags.DontRecalculateBounds);
                mesh.bounds=tile.bounds;
            }
            internal void Bind(StoneTile tile,byte[] data){
                Upload(_mesh,tile,data);_renderer.enabled=true;
            }
            internal void Bind(StoneTile tile,BakeBuffer buffer){
                tile.source.Fill(buffer);
                _mesh.indexFormat=buffer.points.Count>=65535?IndexFormat.UInt32:IndexFormat.UInt16;
                _mesh.SetVertices(buffer.points);
                _mesh.SetColors(buffer.tints);
                _mesh.SetTriangles(buffer.triangles,0,false);
                _mesh.bounds=tile.bounds;
                _renderer.enabled=true;
            }
            internal void Recycle(){
                _renderer.enabled=false;
                _mesh.Clear();
            }
            internal void Dispose(bool retire=false){
                if(retire&&_renderer)Destroy(_renderer.gameObject);
                if(_mesh)Destroy(_mesh);
            }
        }

        readonly Queue<int> _preload=new(32);
        void PrepareScenery(Camera view){
            if(view!=_camera||_tiles==null)return;
            var origin=view.transform.position;
            var rotation=view.transform.rotation;
            var projection=view.projectionMatrix;
            if(_visible!=null&&(_lastEye-origin).sqrMagnitude<RefreshDistance*RefreshDistance&&
               _lastRotation==rotation&&_lastProjection==projection)return;
            _lastEye=origin;_lastRotation=rotation;_lastProjection=projection;
            _visible??=new StoneView[_tiles.Length];
            // Use actual bounds, not sector centres. Long bridges, high towers and
            // overhanging branches can be visible from an adjacent sector.
            GeometryUtility.CalculateFrustumPlanes(view,_planes);
            for(int j=0;j<_planes.Length;j++)_planes[j].distance+=RetireDistance;
            for(int i=0;i<_visible.Length;i++){
                var active=_visible[i];
                if(active==null||GeometryUtility.TestPlanesAABB(_planes,_tiles[i].bounds))continue;
                active.Recycle();_free.Push(active);_visible[i]=null;
            }
            _preload.Clear();
            for(int j=0;j<_planes.Length;j++)_planes[j].distance-=RetireDistance-PrefetchDistance;
            for(int i=0;i<_tiles.Length;i++){
                if(_visible[i]==null&&GeometryUtility.TestPlanesAABB(_planes,_tiles[i].bounds))_preload.Enqueue(i);
            }
            for(int j=0;j<_planes.Length;j++)_planes[j].distance-=PrefetchDistance-RefreshDistance;
            for(int i=_preload.Count;i>0;i--){
                int id=_preload.Dequeue();
                var tile=_tiles[id];
                if(!GeometryUtility.TestPlanesAABB(_planes,tile.bounds)){_preload.Enqueue(id);continue;}
                ShowTile(id);
            }
            while(_free.Count>SpareViews)_free.Pop().Dispose(true);
        }
        void PreloadScenery(){
            if(_preload.Count>0)ShowTile(_preload.Dequeue());
        }
        void ShowTile(int i){
            var tile=_tiles[i];
            var slot=_free.Count>0?_free.Pop():new StoneView(this);
            if(tile.source!=null)slot.Bind(tile,_bakeBuffer);
            else{
                _archive.Position=tile.offset;
                ReadBlock(_archive,_tileBytes,tile.Size);
                slot.Bind(tile,_tileBytes);
            }
            _visible[i]=slot;
        }

        void DisposeScenery(){
            if(_visible!=null)foreach(var slot in _visible)slot?.Dispose();
            while(_free.Count>0)_free.Pop().Dispose();
            _visible=null;_tiles=null;
            _archive?.Dispose();_archive=null;_tileBytes=null;
        }
    }
}
