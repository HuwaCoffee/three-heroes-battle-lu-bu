using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Dusk {
    [System.Serializable]
    sealed class BookLight {
        [Range(0,1)] public float ink=.82f;
        [Range(0,1)] public float paint=.94f;
        [Range(0,2)] public float lanterns=1.24f;
        [Range(0,.65f)] public float shadows=.52f;
    }
    [SerializeField,Header("灰钟 · 手绘光影")] private BookLight bookLight=new BookLight();
    readonly Vector4[] _places=new Vector4[6],_lamps=new Vector4[6];
    int _lampCount;
    Vector4 _castFoot;
    void LightAt(V world,Color c,float radius,float power){
        if(_lampCount==6)return;
        V p=ScreenPos(world);
        if(!OnScreenFire(p))return;
        _places[_lampCount]=new Vector4(p.x,p.y,1f/radius,power);
        _lamps[_lampCount++]=new Vector4(c.r,c.g,c.b,0);
    }
    void BeginPaint(){
        _lampCount=0;
        StormLights();
        bool after=night;
        if(Burning){
            foreach(var ring in _rings)if(ring.Main)LightAt(ring.centre,FlameOrange,204,.41f*Clamp01(ring.time*3));
        }else if(NativePath){
            if(_whirl>0||_visualKick>0)LightAt(hero,PathTint,238,.21f+.16f*Clamp01(_visualKick*4));
            if(job==Job.Mage&&fieldTime>0)LightAt(fieldAt,PathTint,196,.34f);
            if(job==Job.Hunter)foreach(var t in _pegs)LightAt(t.p,PathTint,125,t.delay>=0?.54f:.18f);
            for(int i=_traces.Count-1;i>=0&&_lampCount<4;i--){
                var t=_traces[i];if(t.type==SealFx.Spark)continue;
                LightAt(t.b,PathTint,173,.48f*Clamp01(t.life*5));
            }
        }
        LightAt(hero,after?Hex(0xa6c1de):Hex(0xffdda3),after?213:171,after?.18f:.105f);
        foreach(var l in structures){
            if(_lampCount>=6)break;
            if(l.final!=Final||l.art!=17&&l.art!=Smithy&&l.art!=1||Abs(l.p.x-cam.x)>1075||Abs(l.p.y-cam.y)>1280)continue;
            LightAt(l.p,Hex(0xffab59),l.art==17?160:286,(.22f+.43f*DuskLight)*(.94f+.06f*Sin(visual*5+l.p.x)));
        }
        for(int i=_lampCount;i<6;i++)_places[i]=Vector4.zero;
        var sky=new Vector4(DuskLight,after?1:0,bookLight.paint,visual*.14f);
        var view=new Vector4(mid.x-cam.x+shakeVec.x,mid.y-Y*cam.y+shakeVec.y+cameraHeight,0,0);
        var brush=new Vector4(bookLight.lanterns,bookLight.ink,bookLight.shadows,0);
        void SetLights(Material m){
            m.SetVector("_SkyGrade",sky);m.SetVector("_ViewGround",view);m.SetVector("_InkFinish",brush);
            m.SetVectorArray("_LightPlace",_places);m.SetVectorArray("_LightTint",_lamps);
        }
        SetLights(hillside);SetLights(paint);
        _castFoot=Vector4.zero;paint.SetVector("_CastFoot",_castFoot);
    }
    void ActorPigment(V foot,float h){
        _castFoot=new Vector4(foot.x,foot.y,h,1);
        Glow(foot+new V(h*.138f,3),h*.568f,h*.119f,A(Black,.56f),22);
    }
    void EndPigment(){_castFoot=Vector4.zero;paint.SetVector("_CastFoot",_castFoot);}
}
