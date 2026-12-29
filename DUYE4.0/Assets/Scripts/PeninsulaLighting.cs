using UnityEngine;
using System.Threading.Tasks;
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
        static float SunRow(V p)=>(p.z-.51f*p.y+256)*6;
        static V Light41(V p)=>new V((p.x+.73f*p.y+320)*6,SunRow(p),Clamp((p.y+5)*11,0,255));
        // Project each sector once to find the rows it can touch. Each worker then
        // owns a disjoint range of scanlines. Even overlapping rocks need no locks.
        const int ShadowBands=16;
        static Task BakeSunAsync(Geometry[] tiles,byte[] depth){
#if UNITY_WEBGL && !UNITY_EDITOR
            foreach(var tile in tiles){
                tile.FindSunRows();
                tile.DrawSunRows(depth,0,SunH);
            }
            return Task.CompletedTask;
#else
            return Task.Run(()=>{
                foreach(var tile in tiles)tile.FindSunRows();
                Parallel.For(0,ShadowBands,band=>{
                    int first=SunH*band/ShadowBands,end=SunH*(band+1)/ShadowBands;
                    foreach(var tile in tiles)tile.DrawSunRows(depth,first,end);
                });
            });
#endif
        }

        sealed partial class Geometry
        {
            float _lowestRow=SunH,_highestRow=-1;
            void Extend(V p){
                float row=SunRow(p);
                if(row<_lowestRow)_lowestRow=row;
                if(row>_highestRow)_highestRow=row;
            }
            internal void FindSunRows(){
                int left=count;
                foreach(var page in pages){
                    int used=Min(left,PageSize);left-=used;
                    for(int i=0;i<used;i++){
                        ref readonly Face f=ref page[i];
                        Extend(f.a);Extend(f.b);Extend(f.c);
                        if(f.quad)Extend(f.d);
                    }
                }
            }
            internal void DrawSunRows(byte[] depth,int firstRow,int endRow){
                if(_highestRow<firstRow||_lowestRow>=endRow)return;
                int left=count;
                foreach(var page in pages){
                    int used=Min(left,PageSize);left-=used;
                    for(int i=0;i<used;i++){
                        ref readonly Face f=ref page[i];
                        V a=Light41(f.a),b=Light41(f.b),c=Light41(f.c);
                        DrawTriangle(depth,firstRow,endRow,a,b,c);
                        if(f.quad)DrawTriangle(depth,firstRow,endRow,a,c,Light41(f.d));
                    }
                }
            }
            static void DrawTriangle(byte[] depth,int firstRow,int endRow,V a,V b,V c){
                if(Max(a.z,Max(b.z,c.z))<56)return;
                int x0=Max(0,CeilToInt(Min(a.x,Min(b.x,c.x)))),x1=Min(SunW-1,FloorToInt(Max(a.x,Max(b.x,c.x))));
                int y0=Max(firstRow,CeilToInt(Min(a.y,Min(b.y,c.y)))),y1=Min(endRow-1,FloorToInt(Max(a.y,Max(b.y,c.y))));
                if(x0>x1||y0>y1)return;
                b-=a;c-=a;
                float det=b.x*c.y-b.y*c.x;if(Abs(det)<.001f)return;
                float du=c.y/det,dv=-b.y/det;
                for(int y=y0;y<=y1;y++){
                    float u=(x0-a.x)*du-(y-a.y)*c.x/det,v=(x0-a.x)*dv+(y-a.y)*b.x/det;
                    int idx=y*SunW+x0;
                    for(int x=x0;x<=x1;x++,idx++,u+=du,v+=dv){
                        if(u<0||v<0||u+v>1)continue;
                        float height=a.z+u*b.z+v*c.z;
                        if(height>depth[idx])depth[idx]=(byte)height;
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
