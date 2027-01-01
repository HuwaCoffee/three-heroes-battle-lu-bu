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
        // Tabletops and thrown loot use the same silhouette as the icon. The seal
        // is a solid relief with two forked ribbon tails, viewed from above.
        public void Signet(){
            V up=(Z*.82f+Y*.57f).normalized,face=V.Cross(up,X);
            V o=up*.105f;
            Color wax=Ink(0x8d2117),lip=Ink(0xc84024),deep=Ink(0x4e1212);
            foreach(int j in sides){
                V outwards=X*j,t=o+outwards*.22f-up*.33f-face*.025f;
                V end=t+outwards*.09f-up*.45f;
                V a=t-outwards*.119f,b=t+outwards*.119f,c=end+outwards*.15f;
                Tri(a,b,c,red);Tri(a,end+up*.114f,c,wax);
                Tri(a,end+up*.114f,end-outwards*.138f,deep);
                Rod(a,end-outwards*.117f,.013f,.018f,copper,5);
                Rod(b,c,.018f,.012f,brass,5);
            }
            Rod(o-face*.078f,o+face*.042f,.438f,.448f,deep,19);
            for(int j=0;j<25;j++){
                float a=j*2*PI/25;
                V v=o+(X*Cos(a)+up*Sin(a))*(.395f+.026f*Sin(13*a));
                Rod(v-face*.056f,v+face*.062f,.092f,.074f,j%3==0?wax:lip,6);
            }
            o+=face*.042f;
            Rod(o,o+face*.061f,.406f,.373f,wax,22);
            Band(o+face*.066f,X,up,.344f,.028f,brass,18);
            Rod(o+face*.063f,o+face*.078f,.304f,.311f,deep,20);
            o+=face*.092f;
            for(int j=0;j<4;j++){
                V d=j==0?up:j==1?X:j==2?-up:-X;
                V side=V.Cross(d,face)*.09f;
                Tri(o+side,o+d*(j%2==0?.283f:.207f),o+face*.07f,rim);
                Tri(o-side,o+d*(j%2==0?.283f:.207f),o+face*.07f,copper);
            }
        }
        public void CutStone(int cut){
            Color crystal=A(Color.white,.17f);
            if(cut==0){
                foreach(int s in sides){
                    var p=new V(.276f*s,-.091f,0);
                    Gemstone(p,.48f,5,crystal);
                    Rod(p+Y*.12f,p+Y*.43f+X*(.149f*s),.151f,.008f,crystal,5);
                }
                Gemstone(V.zero,.68f,6,crystal);
                Rod(Y*.16f,Y*.718f,.208f,.007f,crystal,6);
                return;
            }
            if(cut==2){
                Gemstone(-Y*.074f,.93f,8,crystal);
                Rod(Y*.13f,Y*.635f,.293f,.015f,crystal,8);
            }else if(cut==4){
                V d=(X*.71f+Y*.6f+Z*.37f).normalized;
                Rod(V.zero,d*.764f,.262f,0,crystal,6);
                Rod(V.zero,-d*.653f,.262f,0,crystal,6);
                Band(V.zero,V.Cross(Z,d).normalized,V.Cross(d,V.Cross(Z,d)).normalized,.267f,.025f,brass,6);
            }else Gemstone(V.zero,cut==1?1.14f:1.06f,cut==1?4:cut==3?10:8,crystal);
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
        public void SmithTool(bool hammer){
            V axis=(X+Z*.46f).normalized,side=new V(-axis.z,0,axis.x);
            Color iron=A(Ink(0x8d8781),.55f),patina=A(Ink(0x6d4933),.49f);
            Rod(-axis*.58f,axis*.35f,hammer?.075f:.132f,hammer?.079f:.068f,hammer?wood:iron,10);
            for(int j=0;j<6;j++){
                float t=-.51f+.081f*j;
                Rod(axis*t,axis*(t+.06f),hammer?.089f:.142f,hammer?.091f:.14f,j==0||j==5?brass:dark,8);
            }
            if(hammer){
                Rod(axis*.36f-side*.35f,axis*.36f+side*.31f,.178f,.17f,iron,6);
                Rod(axis*.36f-side*.17f,axis*.36f+side*.17f,.192f,.19f,patina,6);
                Rod(axis*.36f+Y*.16f,axis*.36f+Y*.21f,.074f,.038f,rim,6);
            }else{
                Rod(axis*.24f,axis*.65f,.095f,.006f,iron,8);
                Rod(-axis*.61f,-axis*.53f,.155f,.15f,patina,8);
                Band(-axis*.5f+side*.16f,axis,side,.11f,.023f,brass,8);
            }
        }
        // Tattered sail, lantern cages, hood and brass fittings share the scenery's
        // cutaway shader. The six small models on the velvet are separate stock slots.
        public void Cart(){
            V back=Z*.67f;
            Color iron=Ink(0x262931),coal=Ink(0x171821),linen=Ink(0x555052),edge=A(Ink(0xbc9566),.59f),
                ochre=A(Ink(0x88603e),.56f),sail=A(Ink(0x42424a),.52f),veil=A(Ink(0x2f2d34),.52f),scarf=A(Ink(0x602d28),.52f),
                board=Ink(0x49322a),velvet=Ink(0x3b2222);
            Slab(-Z*.49f,3.35f,.025f,2.35f,coal);
            Slab(Y*.026f-Z*.49f,3.22f,.013f,2.21f,ochre);
            Slab(Y*.04f-Z*.49f,3.12f,.011f,2.09f,iron);
            for(int j=-8;j<=8;j++)Slab(-Z*1.485f+X*(j*.184f)+Y*.052f,.058f,.011f,.058f,ochre,PI*.25f);
            Slab(back+Y*.51f,3.24f,.33f,1.54f,board);
            for(int j=0;j<7;j++)Slab(back+Y*.85f+X*(j-3)*.437f,.416f,.096f,1.49f,j%2==0?board:wood);
            for(int side=-1;side<=1;side+=2){
                V axle=back+X*(side*1.6f)+Y*.61f;
                Band(axle,Z,Y,.56f,.082f,dark,16);
                Band(axle+X*.051f*side,Z,Y,.536f,.028f,ochre,16);
                for(int i=0;i<6;i++)Rod(axle,axle+(Z*Cos(i*PI/3)+Y*Sin(i*PI/3))*.51f,.039f,.035f,wood,5);
                Rod(axle,axle+X*(side*.14f),.14f,.11f,brass,8);
                V pole=X*1.51f*side+Z*.08f;
                Rod(pole,pole+Y*2.92f,.073f,.058f,board);
                for(int j=0;j<3;j++)Rod(pole+Y*(2.34f+.12f*j),pole+Y*(2.38f+.12f*j),.077f,.077f,ochre);
                var lamp=pole-Z*.42f+Y*1.93f;
                Rod(pole+Y*2.6f,lamp+Y*.63f,.044f,.043f,ochre,6);
                Rod(lamp+Y*.21f,lamp+Y*.63f,.015f,.015f,iron,5);
                Rod(lamp-Y*.175f,lamp+Y*.16f,.176f,.146f,A(Ink(0xffb953),.07f),8);
                for(int j=0;j<6;j++){
                    V dir=Dir(j*PI/3);
                    Rod(lamp+dir*.186f-Y*.178f,lamp+dir*.155f+Y*.172f,.014f,.014f,iron,4);
                }
                Rod(lamp+Y*.15f,lamp+Y*.31f,.22f,.03f,ochre,8);
                Rod(lamp-Y*.24f,lamp-Y*.156f,.064f,.202f,brass,8);
                Rod(lamp-Y*.24f,lamp-Y*.33f,.042f,.018f,ochre,6);
                Rod(lamp+Y*.31f,lamp+Y*.383f,.041f,.014f,edge,6);
            }
            V Fold(int i,float z,float y){
                float x=(i-9)*.205f;
                return X*x+Z*(z+.012f*Sin(i*3.1f))+Y*(y+x*x*.046f+(i%2==0?.024f:-.027f));
            }
            for(int j=0;j<18;j++){
                V a=Fold(j,.22f,2.62f),b=Fold(j,1.07f,3.05f),c=Fold(j,1.85f,2.21f),
                  d=Fold(j+1,.22f,2.62f),e=Fold(j+1,1.07f,3.05f),f=Fold(j+1,1.85f,2.21f);
                Color cloth=A(Color.Lerp(sail,iron,.28f+.27f*Sin(j*1.63f)),.52f);
                Quad(a,b,e,d,cloth);Quad(b,c,f,e,cloth);
                V fray=a-Y*(.133f+.08f*Sin(j*4.21f))-.033f*Z,loose=d-Y*(.136f+.09f*Sin((j+1)*4.21f))-.033f*Z;
                Quad(a,fray,loose,d,veil);
                if(j%4!=2)Rod(fray,loose,.012f,.011f,ochre,4);
                if(j%3==0)Tri(fray,fray-Y*.13f+X*.053f,loose,veil);
                if(j==1||j==16||j==9)Rod(a,b,.014f,.014f,edge,4);
                if(j==0||j==17){
                    V end=j==0?a:d,top=j==0?b:e;
                    Rod(end,top,.033f,.035f,ochre);Rod(end,end-Y*.43f,.017f,.016f,edge,5);
                    Rod(end-Y*.4f,end-Y*.55f,.06f,.006f,brass,5);
                }
            }
            Rod(Fold(-1,1.073f,2.97f),Fold(19,1.073f,2.97f),.042f,.042f,ochre);
            V head=-Z*.435f+Y*1.873f;
            Rod(-Z*.21f+Y*.14f,head-Y*.34f,.55f,.376f,iron,12);
            Rod(head-Y*.62f,head-Y*.325f,.51f,.417f,veil,11);
            Rod(head-Y*.265f-Z*.035f,head+Y*.14f,.275f,.236f,coal,10);
            // A peaked hood, with a dark face in the recess and a silver beard.
            V peak=head+Z*.293f+Y*.445f,inner=head-Z*.25f-Y*.078f;
            V Hood(int j,bool outer){
                float a=j*PI/8;
                return head+X*Sin(a)*(outer?.449f:.251f)+Y*(Cos(a)*(outer?.41f:.264f)-.039f)
                    -Z*(outer?.135f:.32f);
            }
            for(int i=0;i<16;i++){
                V a=Hood(i,true),b=Hood(i+1,true),c=Hood(i+1,false),d=Hood(i,false);
                Tri(a,b,peak,i%3==2?iron:veil);
                Quad(a,b,c,d,i%2==0?veil:iron);Tri(d,c,inner,Ink(0x100e10));
                if(i%4!=0)Rod(c,d,.012f,.015f,linen,4);
            }
            Rod(inner-Z*.081f,inner-Z*.135f-Y*.07f,.053f,.022f,Ink(0x8d614a),6);
            for(int i=-3;i<=3;i++){
                V root=inner+X*(i*.037f)-Z*.118f-Y*.072f;
                Rod(root,root-X*(.021f*i)-Y*(.53f-.051f*Abs(i))-Z*(.196f-.032f*Abs(i)),.063f,.01f,A(i%2==0?Ink(0xbba995):Ink(0x8d8170),.52f),6);
            }
            for(int j=-1;j<=1;j+=2){
                V hand=head-Y*.744f+X*(.491f*j)-Z*.347f;
                Rod(head-Y*.39f+X*(.26f*j),hand,.226f,.111f,sail,9);
                Rod(hand+Y*.022f,hand-Z*.14f,.118f,.089f,board,8);
                Rod(hand+Y*.045f,hand,.126f,.128f,ochre,8);
                Rod(head+X*.345f*j-Y*.271f,head-Y*.641f-Z*.192f,.029f,.019f,edge,6);
            }
            V table=-Z*.98f;
            Slab(table+Y*.17f,2.54f,.71f,.58f,board);
            Slab(table+Y*.87f,2.65f,.083f,.68f,ochre);
            Slab(table+Y*.952f,2.58f,.035f,.62f,velvet);
            Slab(table+Y*.312f-Z*.31f,2.565f,.632f,.022f,scarf);
            Slab(table+Y*.349f-Z*.332f,2.566f,.025f,.022f,ochre);
            for(int j=0;j<6;j++){
                V spot=table+X*((j-2.5f)*.402f)+Y*.986f;
                Rod(spot,spot+Y*.017f,.173f,.182f,ochre,10);
                Rod(spot+Y*.017f,spot+Y*.026f,.166f,.146f,coal,10);
            }
            V stave=X*1.94f+Z*.83f;
            Rod(stave,stave+Y*3.39f,.044f,.033f,wood);
            V arm=stave+Y*3.34f;
            Rod(arm-X*.12f,arm+X*.99f,.033f,.034f,brass);
            V clothAt=arm+X*.12f-Y*.071f;
            Quad(clothAt,clothAt+X*.7f,clothAt+X*.7f-Y*.91f,clothAt-Y*.91f,scarf);
            Tri(clothAt-Y*.91f,clothAt+X*.7f-Y*.91f,clothAt+X*.35f-Y*1.19f,scarf);
            V seal=clothAt+X*.35f-Y*.49f-Z*.019f;
            Quad(seal+Y*.34f,seal+X*.204f,seal-Y*.34f,seal-X*.204f,edge);
            V small=seal-Z*.022f;
            Quad(small+Y*.243f,small+X*.131f,small-Y*.243f,small-X*.131f,iron);
            Rod(small-Z*.04f-Y*.13f,small-Z*.04f+Y*.13f,.084f,.046f,rim,5);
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
    readonly Mesh[] _dawnShapes=new Mesh[13];
    static int MarketShape(DawnItem item)=>item.Tool?(item.id=="awl"?5:6):
        item.Universal&&item.icon>=170&&item.icon<188?7+(item.icon-170)/3:item.kind;
    static Color MarketMaterial(DawnItem item,int shape)=>shape>=7?MineTints[shape-7]:DawnTint(item);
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
            else if(shape==2)g.Signet();
            else if(shape>=7)g.CutStone(shape-7);
            else if(shape==5||shape==6)g.SmithTool(shape==6);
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
    static int TableKey(int shop,int j,int code)=>300000+(shop*6+j)*256+code;
    void SetTable(int shop,Transform place){
        if(_dawnSchool)return;
        int site=InCourt?CourtStock:shop;
        var lot=Wares(site,role);
        for(int j=0;j<lot.Length;j++){
            var a=lot[j];
            if(Gear.sold.Contains(DawnSku(site,a.code)))continue;
            int shape=MarketShape(a);
            int pieces=a.id=="awl"?UnitsLeft(site,a):1;
            for(int k=0;k<pieces;k++){
                int key=TableKey(shop,j,a.code)+k*100000;
                var item=DawnObject(key,shape,MarketMaterial(a,shape));_dawnCull.Remove(key);
                float offset=(k-(pieces-1)*.5f)*.098f;
                item.position=place.TransformPoint(new V((j-2.5f)*.402f-offset*.3f,a.Core||a.Tool?1.082f:1.141f,-.98f+offset));
                item.localScale=V.one*(pieces>1?.241f:a.Core||a.Tool?.278f:.281f);
                item.localRotation=Q.Euler(0,pieces>1?8:j%2==0?21:-18,0);
            }
        }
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
            SetTable(shop,place);
            dark.Disc(at+Y*.04f,2.52f,A(Color.black,.71f),true);
            for(int j=-1;j<=1;j+=2){
                V light=at+X*(j*1.39f)+Y*1.83f-Z*.31f;
                glow.Disc(light,.63f+.055f*Sin(t*3.1f+j),A(DawnGold,.64f));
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
            int shape=MarketShape(item);
            var thing=DawnObject(key,shape,MarketMaterial(item,shape));_dawnCull.Remove(key);
            V ground=V.Lerp(stone.from,stone.at,q);
            float land=Max(0,age-DawnArc),rise=Sin(PI*q),wave=Sin(land*3.12f);
            float bob=(item.Core?.57f:.66f)+.055f*wave+.18f*Abs(Sin(land*17))*Exp(-land*5.3f);
            V pos=ground+Y*(Lerp(1.13f,bob,q)+rise*1.02f);
            var turn=shape==2?Q.Euler(5+rise*214,18*Sin(age*1.43f)+360*q,-7+wave*6):
                Q.Euler(12+rise*220,(item.Core?27*Sin(age*1.37f):58*age)+q*185,(item.Core?-9:0)+6*wave);
            thing.SetPositionAndRotation(Surface41(pos),turn);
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
