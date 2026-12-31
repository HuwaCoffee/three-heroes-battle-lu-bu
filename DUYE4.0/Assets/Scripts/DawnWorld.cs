using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Ash
{
    sealed partial class Wildland {
        internal Material MerchantMaterial=>stone;
    }
    // Hand-built facets. Geometry is shared between merchants, and between repeated drops.
    // The only billboards are text. World silhouettes, scroll caps, metal bands and gems are meshes.
    sealed class DawnSculpt {
        readonly List<V> vertices=new();
        readonly List<Color32> colors=new();
        readonly List<int> indices=new();
        public static readonly Color brass=A(Ink(0xd49b4c),.56f),rim=A(Ink(0xffd887),.54f),
            wood=Ink(0x633724),dark=Ink(0x271f25),cream=Ink(0xfde3ae),red=Ink(0xb64531),
            pine=Ink(0x117478),blue=Ink(0x17384c),copper=A(Ink(0xa45d34),.55f);
        void Tri(V a,V b,V c,Color tint){
            int i=vertices.Count;vertices.Add(a);vertices.Add(b);vertices.Add(c);
            colors.Add(tint);colors.Add(tint);colors.Add(tint);
            indices.Add(i);indices.Add(i+1);indices.Add(i+2);
        }
        void Quad(V a,V b,V c,V d,Color tint){Tri(a,b,c,tint);Tri(a,c,d,tint);}
        public void Slab(V p,float w,float height,float depth,Color color,float angle=0){
            V s=Dir(angle+PI/2)*w*.5f,f=Dir(angle)*depth*.5f,v=Y*height;
            V a=p-s-f,b=p+s-f,c=p+s+f,d=p-s+f;
            Quad(a,b,c,d,color);Quad(a+v,b+v,c+v,d+v,color);
            Quad(a,b,b+v,a+v,color);Quad(b,c,c+v,b+v,color);Quad(c,d,d+v,c+v,color);Quad(d,a,a+v,d+v,color);
        }
        public void Rod(V p,V to,float a,float b,Color color,int faces=9){
            V dir=(to-p).normalized;
            V s=V.Cross(Abs(dir.y)>.91f?Z:Y,dir).normalized,f=V.Cross(dir,s);
            V prev=s;
            for(int k=1;k<=faces;k++){
                float t=2*PI*k/faces;V d=s*Cos(t)+f*Sin(t);
                Quad(p+prev*a,p+d*a,to+d*b,to+prev*b,color);
                Tri(p,p+prev*a,p+d*a,color);if(b>.001f)Tri(to,to+d*b,to+prev*b,color);
                prev=d;
            }
        }
        void Band(V p,V right,V up,float r,float thick,Color col,int count=12){
            V last=right*r;
            for(int k=1;k<=count;k++){
                float a=2*PI*k/count;V next=r*(Cos(a)*right+Sin(a)*up);
                Rod(p+last,p+next,thick,thick,col,5);last=next;
            }
        }
        public void Gemstone(V p,float size,int n,Color color){
            V P(int i,float r,float h,float shift=0)=>p+size*(Dir((i+shift)*2*PI/n)*r+Y*h);
            V tip=p+Y*.49f*size;
            for(int k=0;k<n;k++){
                var c=Color.Lerp(color,Color.white,k%3==0?.41f:.05f);
                var d=Color.Lerp(color,Ink(0x092239),k%3==1?.52f:.16f);
                c.a=d.a=color.a;
                V a=P(k,.41f,0),b=P(k+1,.41f,0);
                V top=P(k,.24f,.29f,.5f),next=P(k+1,.24f,.29f,.5f);
                Tri(a,b,top,c);Tri(top,next,b,d);Tri(top,next,tip,k%2==0?c:d);
                Tri(a,b,p-Y*.44f*size,d);
                Rod(P(k,.423f,-.036f),P(k+1,.423f,-.036f),.035f*size,.035f*size,brass,6);
                if(k%2==0)Rod(a-Y*.075f*size,a+Y*.083f*size,.049f*size,.023f*size,rim,6);
            }
            Rod(p-Y*.41f*size,p-Y*.24f*size,.057f*size,.19f*size,brass,8);
        }
        public void Scroll(){
            V d=(X+.28f*Z+Y*.15f).normalized;
            Rod(-d*.54f,d*.54f,.198f,.198f,cream,16);
            for(int j=-1;j<=1;j+=2){
                Rod(d*(j*.42f),d*(j*.49f),.209f,.209f,copper,16);
                Rod(d*(j*.485f),d*(j*.555f),.225f,.225f,brass,14);
                Rod(d*(j*.55f),d*(j*.612f),.11f,.051f,rim,9);
            }
            Rod(-d*.126f,d*.126f,.218f,.218f,red,12);
            Rod(-Z*.11f+Y*.13f,-Z*.165f+Y*.185f,.134f,.119f,brass,9);
            Rod(-Z*.165f+Y*.185f,-Z*.19f+Y*.21f,.084f,.072f,A(Color.white,.18f),6);
            Quad(Y*.01f,-Z*.38f-X*.2f-Y*.185f,-Z*.37f-X*.085f-Y*.195f,X*.112f,red);
        }
        // The travelling jeweller's barrow, patterned sail, warm lanterns and wide hat
        // share one vertex-colour mesh and one draw call per stall.
        public void Cart(){
            V back=Z*.67f;
            Slab(-Z*.56f,.06f,.025f,.04f,dark);
            Slab(-Z*.49f,3.35f,.025f,2.35f,blue);
            Slab(Y*.026f-Z*.49f,3.22f,.013f,2.21f,brass);
            Slab(Y*.04f-Z*.49f,3.12f,.011f,2.09f,pine);
            for(int j=-3;j<=3;j++)Slab(-Z*1.4f+X*(j*.41f)+Y*.053f,.152f,.01f,.152f,cream,PI*.25f);
            Slab(back+Y*.51f,3.24f,.33f,1.54f,wood);
            for(int j=0;j<7;j++)Slab(back+Y*.85f+X*(j-3)*.437f,.416f,.096f,1.49f,j%2==0?Ink(0x995833):wood);
            for(int side=-1;side<=1;side+=2){
                V axle=back+X*(side*1.6f)+Y*.61f;
                Band(axle,Z,Y,.56f,.082f,dark,16);
                Band(axle+X*.051f*side,Z,Y,.536f,.028f,brass,16);
                for(int i=0;i<6;i++)Rod(axle,axle+(Z*Cos(i*PI/3)+Y*Sin(i*PI/3))*.51f,.039f,.035f,wood,5);
                Rod(axle,axle+X*(side*.14f),.14f,.11f,brass,8);
                V pole=X*1.51f*side+Z*.08f;
                Rod(pole,pole+Y*2.99f,.073f,.058f,wood);
                for(int j=0;j<3;j++)Rod(pole+Y*(2.34f+.12f*j),pole+Y*(2.38f+.12f*j),.077f,.077f,brass);
                var lamp=pole-Z*.42f+Y*1.93f;
                Rod(pole+Y*2.6f,lamp+Y*.63f,.044f,.043f,brass,6);
                Rod(lamp+Y*.21f,lamp+Y*.63f,.015f,.015f,dark,5);
                Rod(lamp-Y*.16f,lamp+Y*.16f,.164f,.132f,Ink(0xffaa33),8);
                Rod(lamp+Y*.15f,lamp+Y*.3f,.211f,0,brass,8);
                Rod(lamp-Y*.22f,lamp-Y*.16f,.068f,.17f,copper,8);
                Rod(lamp-Y*.22f,lamp-Y*.47f,.027f,.057f,red,6);
            }
            for(int j=0;j<9;j++){
                float x=-1.8f+.4f*j;
                V a=X*x+Z*.24f+Y*2.67f,b=X*x+Z*1.04f+Y*3.03f,c=X*x+Z*1.85f+Y*2.21f;
                V right=X*.403f;
                Color stripe=j%2==0?pine:Ink(0xe7c88f);
                Quad(a,b,b+right,a+right,stripe);Quad(b,c,c+right,b+right,stripe);
                V pt=a-Y*.29f+right*.5f;
                Tri(a,pt,a+right,stripe);Rod(a,pt,.015f,.015f,brass,5);Rod(pt,a+right,.014f,.014f,brass,5);
            }
            Rod(-X*1.95f+Z*1.04f+Y*3.03f,X*1.95f+Z*1.04f+Y*3.03f,.045f,.045f,brass);
            V head=-Z*.335f+Y*1.91f;
            Rod(-Z*.29f+Y*.14f,head-Y*.34f,.49f,.288f,blue,12);
            Rod(head-Y*.66f,head-Y*.53f,.4f,.368f,red);
            Rod(head-Y*.27f,head+Y*.15f,.25f,.24f,Ink(0xb97547),12);
            Rod(head-Z*.14f-Y*.075f,head-Z*.26f-Y*.51f,.18f,.036f,Ink(0xd0c2a8),8);
            Rod(head+Y*.078f,head+Y*.45f,.67f,.142f,wood,16);
            Rod(head+Y*.115f,head+Y*.46f,.653f,.14f,Ink(0xc88c42),16);
            Rod(head+Y*.397f,head+Y*.48f,.255f,.133f,red,12);
            Rod(head+Y*.48f,head+Y*.58f,.072f,.023f,rim);
            for(int j=-1;j<=1;j+=2){
                V hand=head-Y*.746f+X*(.47f*j)-Z*.36f;
                Rod(head-Y*.42f+X*(.22f*j),hand,.221f,.122f,pine,9);
                Rod(hand,hand-Z*.14f,.135f,.103f,brass,8);
            }
            V table=-Z*.98f;
            Slab(table+Y*.17f,2.54f,.71f,.58f,wood);
            Slab(table+Y*.87f,2.65f,.083f,.68f,brass);
            Slab(table+Y*.952f,2.58f,.035f,.62f,red);
            for(int j=0;j<6;j++)Gemstone(table+X*((j-2.5f)*.402f)+Y*1.114f,.333f,6,j%3==0?ice:j%3==1?rim:jade);
            V pole2=X*1.94f+Z*.83f;
            Rod(pole2,pole2+Y*3.39f,.044f,.033f,wood);
            V arm=pole2+Y*3.34f;
            Rod(arm-X*.12f,arm+X*.99f,.033f,.034f,brass);
            V cloth=arm+X*.12f-Y*.071f;
            Quad(cloth,cloth+X*.7f,cloth+X*.7f-Y*1.19f,cloth-Y*1.19f,red);
            V seal=cloth+X*.35f-Y*.49f-Z*.019f;
            Quad(seal+Y*.34f,seal+X*.233f,seal-Y*.34f,seal-X*.233f,rim);
            var small=seal-Z*.022f;
            Quad(small+Y*.21f,small+X*.138f,small-Y*.21f,small-X*.138f,blue);
        }
        public Mesh Bake(string name){
            var m=new Mesh{name=name};
            if(vertices.Count>65534)m.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            m.SetVertices(vertices);m.SetColors(colors);m.SetTriangles(indices,0);m.RecalculateBounds();m.UploadMeshData(true);
            return m;
        }
    }

    Transform _dawnRoot;
    Material _dawnMaterial;
    readonly Mesh[] _dawnShapes=new Mesh[5];
    readonly Dictionary<int,Transform> _dawnObjects=new();
    readonly List<int> _dawnCull=new();
    MaterialPropertyBlock _dawnProperties;
    const int StallKey=100000;
    Transform DawnObject(int key,int shape,Color tint){
        if(_dawnObjects.TryGetValue(key,out var previous))return previous;
        if(!_dawnRoot){
            _dawnRoot=new GameObject("雾钟 · 随行商队").transform;
            _dawnMaterial=new Material(Resources.Load<Shader>("DawnFacet"));
            _dawnProperties=new MaterialPropertyBlock();
        }
        if(!_dawnShapes[shape]){
            var g=new DawnSculpt();
            if(shape==3)g.Cart();
            else if(shape==1)g.Scroll();
            else if(shape==4){
                g.Rod(V.zero,Y*.083f,.44f,.398f,DawnSculpt.dark,12);
                g.Rod(Y*.08f,Y*.11f,.39f,.41f,DawnSculpt.brass,12);
                g.Rod(Y*.11f,Y*.143f,.36f,.31f,DawnSculpt.blue,12);
            }else g.Gemstone(V.zero,shape==0?1.05f:1.15f,shape==0?6:8,A(Color.white,.15f));
            _dawnShapes[shape]=g.Bake("渡口 · "+shape);
        }
        var obj=new GameObject("渡口物件 "+key,typeof(MeshFilter),typeof(MeshRenderer));
        obj.transform.SetParent(_dawnRoot,false);obj.GetComponent<MeshFilter>().sharedMesh=_dawnShapes[shape];
        var renderer=obj.GetComponent<MeshRenderer>();renderer.sharedMaterial=shape==3&&_island!=null?_island.MerchantMaterial:_dawnMaterial;
        renderer.receiveShadows=false;renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        _dawnProperties.SetColor("_Prism",tint);_dawnProperties.SetFloat("_Kiosk",shape==3&&InCourt?1:0);renderer.SetPropertyBlock(_dawnProperties);
        _dawnObjects[key]=obj.transform;return obj.transform;
    }
    void DawnClearWorld(){
        if(_dawnRoot){_dawnRoot.gameObject.SetActive(false);Destroy(_dawnRoot.gameObject);_dawnRoot=null;}
        if(_dawnMaterial)Destroy(_dawnMaterial);
        for(int j=0;j<_dawnShapes.Length;j++){if(_dawnShapes[j])Destroy(_dawnShapes[j]);_dawnShapes[j]=null;}
        _dawnRoot=null;_dawnMaterial=null;
        for(int i=0;i<_dawnShapes.Length;i++)_dawnShapes[i]=null;
        _dawnObjects.Clear();_dawnCull.Clear();
    }
    void DawnScene(){
        if(Gear==null)return;
        _dawnCull.Clear();foreach(int key in _dawnObjects.Keys)_dawnCull.Add(key);
        float t=Market.elapsed;
        foreach(int shop in DawnLocations){
            if(!DawnOpen(shop))continue;
            V at=DawnSite(shop);if(Dist(h.p,at)>44)continue;
            int key=StallKey+shop;
            var place=DawnObject(key,3,Color.white);_dawnCull.Remove(key);
            place.position=Surface41(at);place.localScale=new V(.92f,.95f,.92f);
            dark.Disc(at+Y*.04f,2.52f,A(Color.black,.71f),true);
            for(int j=-1;j<=1;j+=2){
                V light=at+X*(j*1.39f)+Y*1.83f-Z*.31f;
                glow.Disc(light,.67f+.06f*Sin(t*3.1f+j),A(DawnGold,.85f));
                glow.Disc(light,.24f,A(creamDawn,.83f));
                glow.Disc(light-Y*1.83f,.84f,A(gold,.24f),true);
            }
            if(Dist(h.p,at)<9){
                for(int j=-1;j<=1;j+=2)glow.Halo(at-Z*.39f+Y*.085f,2.25f,.035f,A(gold,.63f),PI*j*.5f-.6f,1.2f);
            }
        }
        foreach(var stone in Market.stones){
            if(Dist(h.p,stone.at)>41)continue;
            var item=Token(stone.item);var tint=DawnTint(item);
            int key=stone.serial;float age=Max(0,t-stone.born),q=Clamp01(age/DawnArc),spin=age*1.52f;
            var thing=DawnObject(key,item.kind,tint);_dawnCull.Remove(key);
            V ground=V.Lerp(stone.from,stone.at,q);
            float land=Max(0,age-DawnArc),rise=Sin(PI*q),wave=Sin(land*3.12f);
            float bob=(item.Core?.57f:.66f)+.055f*wave+.18f*Abs(Sin(land*17))*Exp(-land*5.3f);
            V pos=ground+Y*(Lerp(1.13f,bob,q)+rise*1.02f);
            thing.SetPositionAndRotation(Surface41(pos),Q.Euler(12+rise*220,(item.Core?27*Sin(age*1.37f):58*age)+q*185,(item.Core?-9:0)+6*wave));
            dark.Disc(ground+Y*.078f,.72f,A(Color.black,.88f),true);
            if(q>=1){
                var tray=DawnObject(key+200000,4,Color.white);_dawnCull.Remove(key+200000);
                tray.position=Surface41(stone.at);
                var foot=stone.at+Y*.163f;
                glow.Halo(foot,.46f,.039f,A(tint,.96f));glow.Halo(foot,.56f,.023f,A(gold,.72f),spin,3.49f);
                if(land<.41f)glow.Halo(foot,.42f+land*2,.074f,A(tint,1-land/.41f));
                for(int k=0;k<4;k++){
                    float f=Repeat(land*.84f+k*.25f,1);
                    V spark=foot+Dir(spin+k*1.57f)*.43f+Y*(.12f+f*.98f);
                    glow.Beam(spark,spark+Y*.086f,.041f,A(tint,Sin(f*PI)));
                }
            }
            glow.Disc(pos,.78f,A(tint,.22f));glow.Disc(pos+Y*.22f-X*.13f,.16f,A(creamDawn,.7f+.29f*wave));
        }
        foreach(int id in _dawnCull){var obj=_dawnObjects[id].gameObject;obj.SetActive(false);Destroy(obj);_dawnObjects.Remove(id);}
    }
    static readonly Color creamDawn=Ink(0xfff4c8);
}
