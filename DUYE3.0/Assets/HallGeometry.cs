using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector2;
using P=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class Dusk {
    // Fixed set in world coordinates. The map marquetry, books, wax, steps and columns
    // are independent of which character is being inspected.
    sealed class HallGeometry {
        readonly List<P> pos=new List<P>(),normals=new List<P>();
        readonly List<V> kind=new List<V>(),uv=new List<V>();
        readonly List<Color32> colors=new List<Color32>();
        readonly List<P> flames=new List<P>();
        readonly List<int> idx=new List<int>();
        const int Wall=10,FloorStone=11,Wood=12,Metal=13,Flame=14,Stone=15,Cloth=16,Map=17,Wax=18;
        const int brass=0xb78a4c,dark=0x39241e,oak=0x593221,slate=0x444554,iron=0x232533;
        static readonly P U=P.up;
        static P D(float a)=>HallStage.Radial(a);
        static P Tangent(float a)=>new P(Cos(a),0,Sin(a));
        int Vertex(P p,P normal,int type,int rgb,V tex){
            pos.Add(p);normals.Add(normal);kind.Add(new V(type,0));uv.Add(tex);colors.Add(Hex(rgb));
            return pos.Count-1;
        }
        void Face(P a,P b,P c,P d,int type,int col){
            P n=P.Cross(b-a,c-a).normalized;
            int i=Vertex(a,n,type,col,V.zero);
            Vertex(b,n,type,col,V.right);Vertex(c,n,type,col,V.one);Vertex(d,n,type,col,V.up);
            Pair(i,i+1,i+2,i+3);
        }
        void Pair(int a,int b,int c,int d){
            idx.Add(a);idx.Add(b);idx.Add(c);idx.Add(a);idx.Add(c);idx.Add(d);
        }
        void Box3(P p,float yaw,float w,float h,float depth,int type,int rgb){
            P x=Tangent(yaw)*(w*.5f),z=D(yaw)*(depth*.5f),y=U*h;
            P a=p-x-z,b=p+x-z,c=p+x+z,d=p-x+z;
            Face(a,b,b+y,a+y,type,rgb);Face(b,c,c+y,b+y,type,rgb);
            Face(c,d,d+y,c+y,type,rgb);Face(d,a,a+y,d+y,type,rgb);
            Face(a+y,b+y,c+y,d+y,type,rgb);Face(d,c,b,a,type,rgb);
        }
        void Band(P p,float bottom,float top,float height,int type,int rgb,int count=32){
            for(int i=0;i<=count;i++){
                float a=2*PI*i/count;
                P radial=D(a),n=(radial*height+U*(bottom-top)).normalized;
                V UV(P offset)=>type==Map?new V(.498f+offset.x/160*.165f,.602f-offset.z/160*.118f):new V((float)i/count,0);
                int first=Vertex(p+radial*bottom,n,type,rgb,UV(radial*bottom));
                Vertex(p+U*height+radial*top,n,type,rgb,UV(radial*top));
                if(i>0)Pair(first-2,first,first+1,first-1);
            }
        }
        void Cylinder(P p,float radius,float h,int type,int color,int n=20){
            Band(p,radius,radius,h,type,color,n);
            Band(p+U*h,radius,0,0,type,color,n);
        }
        void Candle(P p,float h,float size){
            Cylinder(p,size,h,Wax,0xd7b57d,9);
            P q=p+h*U;
            Band(q,.38f*size,.69f*size,1.2f*size,Flame,0xffca73,8);
            Band(q+U*size*1.2f,.69f*size,.06f*size,2.45f*size,Flame,0xffb842,8);
            flames.Add(q+U*size*1.6f);
        }
        void Book(P p,float yaw,int rgb){
            Box3(p,yaw,34,1.3f,45,Cloth,rgb);
            Box3(p+U*1.3f,yaw,32,6,43,Wax,0xbc9166);
            Box3(p+U*7.3f,yaw,34,1.3f,45,Cloth,rgb);
            Box3(p+U*8.6f,yaw,21,.4f,31,Metal,brass);
            Box3(p+U*9.05f,yaw,20,.4f,30,Cloth,rgb);
            Box3(p+U*9.5f,yaw+PI/4,7,.5f,7,Metal,brass);
        }
        void Table(){
            Cylinder(P.zero,86,9,Wood,dark,80);
            Band(U*9,78,50,52,Wood,oak,80);
            for(int j=0;j<12;j++){
                float a=j*PI/6;P p=D(a)*118;
                Band(p,14,9,47,Wood,dark,8);
                Cylinder(p+U*6,15,3,Metal,brass,8);
                Band(p+U*47,9,23,17,Wood,oak,8);
                Box3(p+U*4,a,33,4,33,Wood,dark);
            }
            Band(U*55,141,164,12,Wood,dark,120);
            Cylinder(U*66,166,2,Metal,brass,120);
            Band(U*68,165,165,11,Wood,oak,120);
            Band(U*79,166,166,2,Metal,brass,120);
            Band(U*81,166,165,0,Metal,brass,120);
            Band(U*81,165,0,0,Map,0xffffff,160);
            Band(U*81.5f,146,145,0,Metal,brass,160);
            for(int j=0;j<48;j++){
                float a=j*PI/24;
                Box3(D(a)*165+U*70,a,3,6,2,Metal,brass);
            }
            // Asymmetric objects act as landmarks during the orbit.
            P surface=U*81.5f;
            Book(surface+new P(94,0,-32),.26f,0x51212b);
            Book(surface+new P(92,9.5f,-27),-.15f,0x1b3933);
            P stand=surface+new P(-91,0,68);
            Cylinder(stand,25,3,Metal,brass);
            for(int i=0;i<5;i++)Candle(stand+3*U+14*D(i*1.257f),9+(i*7)%16,3.2f);
            Cylinder(surface,18,3,Metal,brass,24);
            Band(surface+U*3,14,9,7,Metal,0xe6ac52,8);
            Band(surface+U*10,9,0,7,Flame,0xffb347,8);
            flames.Add(surface+U*15);
            for(int i=0;i<5;i++){
                P p=surface+D(i*1.256637f)*134;
                Cylinder(p,6,2,Metal,brass,8);Cylinder(p+U*2,3.6f,3,Metal,stones[i],8);
            }
        }
        static readonly int[] stones={0xa83834,0x3b9576,0x7547ad,0x37617b,0xbf6224};
        void Room(){
            Band(P.zero,710,0,0,FloorStone,0xffffff,180);
            // Five pairs of arched bays. The distant windows have their own radius,
            // so their parallax is different from the columns and the balustrade.
            for(int j=0;j<10;j++){
                float a=j*PI/5,wide=PI/5;
                float u0=j%3==0?.045f:j%3==1?.285f:.695f;
                float uw=j%3==1?.43f:.26f;
                for(int k=0;k<12;k++){
                    float u=k/12f,v=(k+1)/12f;
                    P p=620*D(a+wide*(u-.5f)),q=620*D(a+wide*(v-.5f));
                    int i=Vertex(p,-p.normalized,Wall,0xffffff,new V(u0+uw*u,.696f));
                    Vertex(q,-q.normalized,Wall,0xffffff,new V(u0+uw*v,.696f));
                    Vertex(q+U*308,-q.normalized,Wall,0xffffff,new V(u0+uw*v,1));
                    Vertex(p+U*308,-p.normalized,Wall,0xffffff,new V(u0+uw*u,1));
                    Pair(i,i+1,i+2,i+3);
                }
                float angle=a+PI*.1f;
                P pole=D(angle)*493;
                Cylinder(pole,52,15,Stone,slate,12);
                Band(pole+U*15,45,31,19,Stone,slate,12);
                Cylinder(pole+U*34,34,5,Metal,brass,16);
                Band(pole+U*39,29,22,328,Stone,0x4c4650,16);
                for(int k=0;k<9;k++)Band(pole+U*37+D(k*PI*2/9)*26,6,4,315,Stone,slate,7);
                for(int k=0;k<3;k++)Cylinder(pole+U*(46+68*k),32,3,Metal,0x957040,16);
                if(j%2==1){
                    P flag=pole-D(angle)*35+U*68;
                    int tint=stones[j/2];
                    Box3(flag,angle,58,208,2,Cloth,tint);
                    for(int sign=-1;sign<2;sign+=2){
                        Box3(flag+Tangent(angle)*25*sign,angle,2,208,4,Metal,brass);
                        P q=flag-D(angle)*2+U*58;
                        Face(q+U*32,q+Tangent(angle)*17*sign,q-U*32,q+Tangent(angle)*11*sign,Metal,brass);
                    }
                }
                P ledge=D(a)*505;
                Box3(ledge,a,321,20,43,Stone,iron);
                Box3(ledge+20*U,a,320,5,48,Stone,slate);
                for(int k=0;k<11;k++){
                    P place=ledge+Tangent(a)*(-128+Hash(j*147+k)*254)+D(a)*(12*Sin(k*7));
                    Candle(place+25*U,7+Hash(j*107+k)*22,2.5f);
                }
                P cluster=pole-D(angle)*63;
                for(int k=0;k<7;k++)Candle(cluster+D(k*2.4f)*(8+k*2),9+Hash(k+28*j)*26,3.4f);
            }
            // Individual stone inlays stay under each pair of boots throughout the shot.
            for(int j=0;j<5;j++){
                float a=j*PI*.4f;
                P p=HallStage.Anchor(j);
                Band(p+U*.13f,51,49,0,Metal,0xb18c51,60);
                for(int k=0;k<4;k++){
                    float f=a+k*PI*.5f;
                    Box3(p+D(f)*51,f+PI*.25f,5,.65f,5,Metal,brass);
                }
                P q=339*D(a);
                Box3(q,a,110,.25f,108,Cloth,stones[j]);
                for(int k=-1;k<=1;k+=2)Box3(q+Tangent(a)*k*49,a,1,.45f,108,Metal,brass);
                Box3(q,a+PI*.25f,31,.4f,31,Metal,brass);
                Box3(q,a+PI*.25f,27,.5f,27,Cloth,stones[j]);
            }
        }
        Mesh Lights(){
            var p=new List<P>();var coords=new List<V>();var faces=new List<int>();
            foreach(var lamp in flames){
                int j=p.Count;
                p.Add(lamp);p.Add(lamp);p.Add(lamp);p.Add(lamp);
                coords.Add(new V(-1,-1));coords.Add(new V(1,-1));coords.Add(V.one);coords.Add(new V(-1,1));
                faces.Add(j);faces.Add(j+1);faces.Add(j+2);faces.Add(j);faces.Add(j+2);faces.Add(j+3);
            }
            var l=new Mesh{name="Candle bloom"};
            l.SetVertices(p);l.SetUVs(0,coords);l.SetTriangles(faces,0);l.UploadMeshData(true);return l;
        }
        public static Mesh Build(out Mesh lights){
            var g=new HallGeometry();g.Room();g.Table();lights=g.Lights();
            var mesh=new Mesh{name="Belfry chamber",indexFormat=IndexFormat.UInt32};
            mesh.SetVertices(g.pos);mesh.SetNormals(g.normals);mesh.SetColors(g.colors);
            mesh.SetUVs(0,g.kind);mesh.SetUVs(1,g.uv);mesh.SetTriangles(g.idx,0);
            mesh.UploadMeshData(true);return mesh;
        }
    }
}
