using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash
{
    sealed partial class Wildland
    {
        // Fixed sun, orthographic shadow depth baked once from static geometry.
        // 6 texels per metre. Cover coast through final arena in a single map.
        const int SunW=3840,SunH=3840;
        byte[] _depth41=new byte[SunW*SunH];
        Texture2D sunMap41;
        static V Light41(V p)=>new V((p.x+.73f*p.y+320)*6,(p.z-.51f*p.y+256)*6,Clamp((p.y+5)*11,0,255));
        void Shade41(BakeBuffer buffer){
            var verts=buffer.points;var ix=buffer.triangles;
            if(verts.Count==0)return;
            for(int i=0;i<ix.Count;i+=3){
                V a=Light41(verts[ix[i]]),b=Light41(verts[ix[i+1]]),c=Light41(verts[ix[i+2]]);
                if(Max(a.z,Max(b.z,c.z))<56)continue;
                int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(SunW-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
                int y0=Max(0,CeilToInt(Min(a.y,Min(b.y,c.y)))),y1=Min(SunH-1,FloorToInt(Max(a.y,Max(b.y,c.y))));
                if(x0>x1||y0>y1)continue;
                b-=a;c-=a;
                float det=b.x*c.y-b.y*c.x;if(Abs(det)<.001f)continue;
                float du=c.y/det,dv=-b.y/det;
                for(int y=y0;y<=y1;y++){
                    float u=(x0-a.x)*du-(y-a.y)*c.x/det,v=(x0-a.x)*dv+(y-a.y)*b.x/det;
                    int idx=y*SunW+x0;
                    for(int x=x0;x<=x1;x++,idx++,u+=du,v+=dv){
                        if(u<0||v<0||u+v>1)continue;
                        float height=a.z+u*b.z+v*c.z;
                        if(height>_depth41[idx])_depth41[idx]=(byte)height;
                    }
                }
            }
        }
        void FinishShade41(){
            sunMap41=new Texture2D(SunW,SunH,TextureFormat.R8,false,true){
                name="Island occluders",filterMode=FilterMode.Point,wrapMode=TextureWrapMode.Clamp};
            sunMap41.LoadRawTextureData(_depth41);sunMap41.Apply(false,true);_depth41=null;
            stone.SetTexture("_Sun41",sunMap41);land.SetTexture("_Sun41",sunMap41);
        }
    }
}
