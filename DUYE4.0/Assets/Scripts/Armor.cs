using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;

public partial class Ash {
 static readonly V Y=V.up,X=V.right,Z=V.forward;
 static V Turn(V d,float a)=>Q.AngleAxis(a,Y)*d;
 static V Dir(float a)=>new V(Sin(a),0,Cos(a));
 static Color Ink(int n,float metal=1)=>new Color((n>>16&255)/255f,(n>>8&255)/255f,(n&255)/255f,metal);
 static float S(float t)=>SmoothStep(0,1,t);
 static float Seg(float t,float a,float b)=>S((t-a)/(b-a));
 static Material steel;
 // Heading is a yaw on the arena floor, including exact 180-degree reversals.
 static V PlanarTurn(V from,V to,float radians){
  from.y=to.y=0;
  if(from.sqrMagnitude<.00001f)from=Z;
  if(to.sqrMagnitude<.00001f)return from.normalized;
  float a=Atan2(from.x,from.z)*Rad2Deg,b=Atan2(to.x,to.z)*Rad2Deg;
  return Dir(MoveTowardsAngle(a,b,radians*Rad2Deg)*Deg2Rad);
 }
 // Lathed plate sections with elliptical cross-sections. Vertex alpha drives reflectivity.
 class Lathe{
  public bool skip;
  List<V> v=new();List<int> idx=new();List<Color> c=new();
  readonly List<int> simplified=new(),crowd=new();
  const float LargeRim=.22f;
  public void Cast(Color col,V center,Q rotation,int count,float ridge,params float[] profile){
   if(skip)return;int start=v.Count;
   // Keep the same number of sides down an entire section so neighbouring
   // strips meet. Large caps shape heads and hammer strikes.
   int normalSides=count>=16?12:Min(count,6);
   int crowdSides=count>=16?6:Min(count,4);
   for(int j=0;j<profile.Length;j+=3){
    if(Max(profile[j+1],profile[j+2])<LargeRim)continue;
    crowdSides=normalSides;break;
   }
   for(int j=0;j<profile.Length;j+=3){
    for(int k=0;k<count;k++){
     float a=k*PI*2/count, r=1+ridge*(k%2);
     v.Add(center+rotation*new V(profile[j+1]*Sin(a)*r,profile[j],profile[j+2]*Cos(a)*r));c.Add(col);
     int u=start+j/3*count+k,w=u+(k+1)%count-k;
     if(j>0){idx.Add(u-count);idx.Add(w-count);idx.Add(u);idx.Add(w-count);idx.Add(w);idx.Add(u);}
    }
    if(j==0)continue;
    // Reuse the same rings, silhouette endpoints and full-detail normals. Skip
    // triangles of zero area on caps where all vertices share the same centre.
    int row=start+j/3*count;
    bool upper=profile[j+1]!=0||profile[j+2]!=0;
    bool lower=profile[j-2]!=0||profile[j-1]!=0;
    JoinRings(simplified,row,count,normalSides,lower,upper);
    JoinRings(crowd,row,count,crowdSides,lower,upper);
   }
  }
  static void JoinRings(List<int> output,int row,int count,int sides,bool lower,bool upper){
   for(int k=0;k<sides;k++){
    int u=row+k*count/sides,w=row+((k+1)%sides)*count/sides;
    if(lower){output.Add(u-count);output.Add(w-count);output.Add(u);}
    if(upper){output.Add(w-count);output.Add(w);output.Add(u);}
   }
  }
  public void Plate(Color col,V p,params float[] profile)=>Cast(col,p,Q.identity,20,.025f,profile);
  public void Rod(Color col,V a,V b,float r,float end=-1,int n=10){
   if(end<0)end=r;float h=(b-a).magnitude;
   Cast(col,a,Q.FromToRotation(Y,b-a),n,0,0,0,0,0,r,r,h,end,end,h,0,0);
  }
  public void Egg(Color col,V p,float x,float y,float z)=>Plate(col,p,-y,0,0,-y*.72f,x*.75f,z*.75f,-y*.25f,x,z,y*.3f,x,z,y*.8f,x*.7f,z*.72f,y,0,0);
  public Mesh Bake(){
   Mesh m=new Mesh();m.SetVertices(v);m.SetTriangles(idx,0);m.SetColors(c);m.RecalculateNormals();m.RecalculateBounds();
   if(simplified.Count>0&&simplified.Count<idx.Count){
    uint full=(uint)idx.Count;idx.AddRange(simplified);idx.AddRange(crowd);
    m.SetTriangles(idx,0,false);
    m.lodCount=3;
    m.SetLods(new[]{
     new MeshLodRange{indexStart=0,indexCount=full},
     new MeshLodRange{indexStart=full,indexCount=(uint)simplified.Count},
     new MeshLodRange{indexStart=full+(uint)simplified.Count,indexCount=(uint)crowd.Count}
    },0);
   }
   v.Clear();idx.Clear();simplified.Clear();crowd.Clear();c.Clear();return m;
  }
 }
 static Dictionary<int,Mesh> shapes=new();
 partial class Rig {
  const int MantleColumns=17,MantleRows=15;
  const float MantleHalfWidth=(MantleColumns-1)*.5f;
  public Transform root,body,head,sword,hips;Transform[] leg=new Transform[2],shin=new Transform[2],foot=new Transform[2],arm=new Transform[2],sleeve=new Transform[2],hand=new Transform[2],pauldron=new Transform[2];
  public V tip,guard;
  float lastPose=-1,visibleYaw,torsoYaw;
  int kind; float reach; Material mat;Mesh cloth;V[] clothV;
  SwordActor player;
  readonly OniAppearance _oni;
  readonly List<MeshRenderer> _armorParts;
  short _meshLevel;
  void UseArmorMesh(MeshRenderer part,Mesh mesh){
   part.sharedMaterial=mat;
   if(mesh.lodCount<2)return;
   part.forceMeshLod=_meshLevel;
   _armorParts.Add(part);
  }
  void SetCrowdLighting(){
   if(_meshLevel==2)mat.EnableKeyword("DUYE_BALANCED");
   else mat.DisableKeyword("DUYE_BALANCED");
  }
  void SelectDetail(Unit unit=null){
   short level=0;
   if(_terrain!=null&&_terrain.ReducedMeshes){
    level=_oni?_terrain.HeroMeshLevel:(short)1;
    if(_terrain.Crowded&&unit!=null&&unit.kind>0&&unit.kind<4&&!unit.wildLead)level=2;
   }
   if(level==_meshLevel)return;
   _meshLevel=level;
   if(dressed)SetCrowdLighting();
   if(_oni)_oni.SetMeshLevel(level);
   if(_armorParts!=null)foreach(var part in _armorParts)part.forceMeshLod=level;
  }
  public Rig(int k,float size,int role){
   if(k==0&&SwordActor.Available(role)){
    kind=0;player=new SwordActor(role);root=player.root;
    _oni=root.GetComponent<OniAppearance>();SelectDetail();return;
   }
   _armorParts=new List<MeshRenderer>(24);
   SelectDetail();
   kind=k;bool hero=k==0,heavy=k>=3,king=k==4,mage=k==2;
   root=new GameObject(new[]{"Vesper","Thrall","Cantor","Warden","The Hollow Sun"}[k]).transform;
   root.localScale=V.one*size;
   mat=new Material(steel);
   int id=k*100;var l=new Lathe{skip=shapes.ContainsKey(id+1)};
   Transform Part(string label,Mesh mesh=null){
    var g=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));g.transform.SetParent(root,false);
    id++;
    if(mesh==null&&!shapes.TryGetValue(id,out mesh))shapes.Add(id,mesh=l.Bake());
    g.GetComponent<MeshFilter>().sharedMesh=mesh;UseArmorMesh(g.GetComponent<MeshRenderer>(),mesh);return g.transform;
   }
   Color iron=Ink(hero?0x394353:king?0x433124:heavy?0x564d41:mage?0x32283a:0x4d443b,.78f),
    trim=Ink(hero?0xba8a4a:heavy?0xb28244:0x78684f,.87f),edge=Ink(hero?0x9aabbb:0x857860,.85f),
    coal=Ink(0x16171d,.29f),hide=Ink(0x382421,.18f),red=Ink(hero?0x8a101b:mage?0x513268:king?0x302333:0x342627,.13f),
    blaze=Ink(hero?0xff9a3a:mage?0xb148ff:0xff330a,0),bone=Ink(0xb2a18b,.19f);
   V O=V.zero;
   l.Egg(hide,O,.226f,.156f,.168f);
   for(int j=0;j<4;j++){
    float r=.29f-j*.015f;V a=Y*(j*.066f-.17f);
    l.Plate(iron,a,0,r,.201f,.09f,r-.016f,.178f);
    l.Plate(j==0?trim:edge,a,-.004f,r+.004f,.202f,.009f,r+.005f,.205f);
   }
   l.Plate(hide,O,.08f,.26f,.194f,.156f,.243f,.184f);
   l.Egg(trim,Y*.12f+Z*.19f,.061f,.054f,.025f);hips=Part("Tassets");
   l.Egg(coal,Y*.355f,.246f,.323f,.168f);
   for(int j=0;j<3;j++)l.Plate(iron,Y*(.125f+j*.062f),0,.235f,.165f,.085f,.24f,.155f);
   float width=heavy?.384f:hero?.319f:.251f;
   l.Cast(mage?red:iron,O,Q.identity,24,.09f,.223f,.227f,.16f,.365f,width,.211f,.49f,width,.187f,.56f,.145f,.119f);
   for(int i=-1;i<=1;i+=2){
    l.Rod(trim,new V(0,.26f,.17f),new V(.24f*i,.49f,.14f),.014f,.024f);
    l.Rod(trim,new V(0,.26f,-.17f),new V(.24f*i,.49f,-.14f),.014f);
    l.Egg(trim,new V(i*.207f,.488f,.15f),.052f,.049f,.03f);
   }
   l.Plate(iron,O,.49f,.194f,.171f,.63f,.155f,.153f);
   l.Plate(trim,O,.60f,.166f,.163f,.626f,.171f,.165f);
   if(hero||king)for(int j=0;j<21;j++){V a=Dir(j*.3f);l.Egg(Ink(j%2==0?0x382725:0x49342c,.17f),a*.191f+Y*(.55f+.022f*Cos(j*7)),.078f,.067f,.072f);}
   body=Part("Cuirass");
   if(mage){
    l.Plate(red,O,-.21f,.206f,.19f,.09f,.165f,.161f,.236f,0,0);
    l.Egg(coal,Z*.095f,.135f,.164f,.108f);
   }else if(k==1){
    l.Egg(bone,O,.135f,.152f,.137f);l.Egg(bone,Z*.072f-Y*.096f,.081f,.084f,.079f);
    for(int j=-1;j<=1;j+=2)l.Egg(coal,X*j*.055f+Z*.125f,.05f,.043f,.03f);
    l.Plate(iron,O,.025f,.151f,.155f,.096f,.137f,.137f,.16f,.022f,.066f);
   }else{
    l.Plate(iron,O,-.18f,.099f,.093f,-.125f,.141f,.16f,-.021f,.149f,.19f,.035f,.16f,.17f,.116f,.135f,.144f,.179f,.04f,.055f,.18f,0,0);
    l.Plate(coal,O,-.023f,.158f,.194f,.024f,.158f,.196f);
    l.Plate(edge,O,.022f,.173f,.214f,.045f,.163f,.194f);
    l.Rod(trim,Z*.199f-Y*.045f,Z*.089f+Y*.168f,.016f,.009f);
    for(int j=-3;j<=3;j++)l.Rod(coal,new V(j*.026f,-.112f,.173f-Abs(j)*.009f),new V(j*.03f,-.052f,.187f-Abs(j)*.009f),.007f);
   }
   for(int i=-1;i<=1;i+=2){
    l.Egg(blaze,new V(i*.061f,0,mage?.2f:k==1?.154f:.186f),.05f,.013f,.012f);
    if(heavy){
     V a=X*i*.144f,b=X*i*.308f+Y*.091f-Z*.098f;
     l.Rod(trim,a,b,.072f,.055f);l.Rod(trim,b,X*i*.38f+Y*.384f-Z*.168f,.056f,0);
    }
   }
   if(king)for(int j=0;j<11;j++){V a=Dir(2*PI*j/11);l.Rod(trim,a*.14f+Y*.066f,a*.214f+Y*(.33f+.116f*Cos(j*2.85f)),.047f,.002f);}
   head=Part("Helm");
   for(int i=0;i<2;i++){
    l.Plate(hide,O,-.034f,.09f,.091f,.095f,.135f,.137f,.35f,.103f,.108f,.462f,.082f,.074f);
    l.Plate(iron,O,.094f,.143f,.15f,.331f,.115f,.125f);
    l.Plate(trim,O,.31f,.119f,.132f,.332f,.117f,.132f);
    l.Egg(iron,Y*.441f+Z*.042f,.112f,.113f,.108f);
    leg[i]=Part("Thigh");
    l.Plate(iron,O,-.062f,.094f,.093f,.125f,.112f,.12f,.35f,.073f,.078f,.455f,.08f,.093f);
    for(int j=0;j<3;j++)l.Plate(j==0?trim:coal,Y*(.052f+j*.139f),0,.117f-.016f*j,.124f-.016f*j,.028f,.116f-.016f*j,.125f-.016f*j);
    shin[i]=Part("Greave");
    l.Egg(coal,Y*(-.034f)+Z*.058f,.105f,.069f,.185f);
    for(int j=0;j<3;j++)l.Egg(iron,Z*(.065f*j+.062f)-Y*.011f,.101f,.061f-j*.008f,.076f);
    foot[i]=Part("Sabatons");
    l.Rod(hide,O,Y*.346f,.102f,.074f);l.Egg(iron,Y*.327f,.094f,.092f,.091f);arm[i]=Part("Arm");
    float r=heavy?.237f:hero?.179f:.128f;
    for(int j=0;j<(heavy?4:3);j++){
     V a=Y*(-.172f+j*.078f);float w=r+j*.012f;
     l.Plate(iron,a,0,w,w,.073f,w-.022f,w-.016f,.118f,w*.44f,w*.45f,.134f,0,0);
     l.Plate(j==2?trim:edge,a,0,w+.006f,w+.005f,.015f,w+.006f,w+.005f);
    }
    if(hero||heavy)for(int j=-2;j<=2;j++){
     V nail=new V((i*2-1)*r*.954f,.015f,j*r*.34f);
     l.Egg(trim,nail,.019f,.018f,.018f);
    }
    if(heavy)for(int j=-1;j<=1;j++)l.Rod(trim,Y*.12f+Z*j*.13f,Y*(.37f-.055f*Abs(j))+X*(i*2-1)*.15f+Z*j*.196f,.059f,.001f);
    pauldron[i]=Part("Pauldrons");
    l.Plate(iron,O,0,.086f,.085f,.061f,.114f,.118f,.268f,.075f,.072f,.32f,.069f,.068f);
    l.Plate(trim,O,.046f,.119f,.12f,.071f,.12f,.122f);
    sleeve[i]=Part("Vambrace");
    l.Egg(coal,O,.076f,.091f,.077f);
    for(int j=0;j<4;j++)l.Egg(iron,Y*(j*.035f-.053f)+X*(i*2-1)*.043f,.042f,.026f,.069f);
    hand[i]=Part("Gauntlet");
   }
   l.Rod(hide,Y*(-.404f),Y*.268f,.037f);
   for(int j=-5;j<3;j++)l.Rod(trim,Y*j*.069f,Y*(j*.069f+.012f),.041f);
   l.Egg(trim,-Y*.418f,.066f,.084f,.067f);
   reach=hero?2.14f:heavy?1.59f:1.23f;
   if(heavy){
    l.Rod(iron,Y*.22f,Y*1.38f,.06f);l.Cast(iron,O,Q.identity,10,.16f,1.04f,.12f,.12f,1.12f,.325f,.325f,1.48f,.325f,.325f,1.59f,.12f,.12f,1.63f,0,0);
    for(int j=0;j<3;j++)l.Rod(j==1?blaze:trim,Y*(1.12f+j*.158f),Y*(1.156f+j*.158f),.373f);
    for(int j=0;j<8;j++){V a=Dir(j*PI/4);l.Rod(trim,a*.31f+Y*1.3f,a*.534f+Y*1.3f,.096f,0);}
   }else if(mage){
    l.Rod(iron,Y*.2f,Y*1.1f,.036f);l.Egg(blaze,Y*1.04f,.11f,.19f,.11f);
    for(int i=-1;i<=1;i+=2)l.Rod(trim,Y*.84f,Y*1.25f+X*.165f*i,.056f,0);
   }else{
    float b=hero?.125f:.07f;
    for(int i=-1;i<=1;i+=2){
     V a=Y*.181f+Z*i*.365f;l.Rod(trim,Y*.246f,a,.057f,.028f);l.Rod(trim,a,a+Y*.122f+Z*i*.042f,.038f,0);
    }
    l.Cast(edge,O,Q.identity,4,0,.25f,.045f,b,.48f,.055f,b*1.08f,reach-.29f,.032f,b*.75f,reach,0,0);
    l.Cast(iron,O,Q.identity,4,0,.25f,.062f,b*.72f,.48f,.063f,b*.81f,reach-.29f,.036f,b*.49f,reach-.06f,0,0);
    l.Rod(trim,Y*.23f,Y*.43f,.073f,.055f);
    for(int j=-1;j<=1;j+=2)l.Rod(blaze,X*j*.061f+Y*.39f,X*j*.025f+Y*(reach-.4f),.011f,.004f);
    l.Egg(blaze,Y*.244f,.084f,.068f,.058f);
   }
   sword=Part("Weapon");
   if(hero||king||mage){
    cloth=new Mesh();cloth.MarkDynamic();clothV=new V[mantleShape.Length];var colors=new Color[clothV.Length];
    var tris=new List<int>((MantleRows-1)*(MantleColumns-1)*6);
    for(int j=0;j<MantleRows;j++)for(int i=0;i<MantleColumns;i++){
     int n=i+j*MantleColumns;colors[n]=i==1||i==MantleColumns-2||j==MantleRows-3?Ink(0x966436,.52f):red;
     if(j==0||i==0)continue;
     int above=n-MantleColumns;
     tris.Add(above-1);tris.Add(n-1);tris.Add(n);
     tris.Add(above-1);tris.Add(n);tris.Add(above);
    }
    cloth.vertices=clothV;cloth.colors=colors;cloth.triangles=tris.ToArray();Part("Mantle",cloth);
   }
  }
  public void Recall()=>player?.Recall();
  public void FlyHammer(V p,bool planted,float t)=>player?.FlyHammer(p,planted,t);
  public void Dispose(){
   if(player!=null)player.Release();
   else{
     // Destroy is deferred. An offscreen capture can render several encounters
     // before the frame ends, so retire the old guard immediately.
     if(Application.isBatchMode)root.gameObject.SetActive(false);
     Destroy(root.gameObject);
   }
   if(mat)Destroy(mat);if(cloth)Destroy(cloth);
  }
  static void Link(Transform t,V a,V b,float len){
   V direction=b-a;
   t.SetLocalPositionAndRotation(a,Q.FromToRotation(Y,direction.normalized));
   t.localScale=new V(1,direction.magnitude/len,1);
  }
  static V Joint(V a,V b,V pole,float len){
   V d=b-a;return (a+b)*.5f+V.ProjectOnPlane(pole,d.normalized).normalized*Sqrt(Max(.0001f,len*len-d.sqrMagnitude*.25f));
  }
  public void Pose(Unit u,float t,float iceAge=-1){
   SelectDetail(u);
   bool hero=kind==0,big=kind>=3;
   float dt=t-lastPose;
   bool fresh=lastPose<0||dt<=0||dt>.25f;
   lastPose=t;
   float goal=(u.d.x*u.d.x+u.d.z*u.d.z)>.00001f?Atan2(u.d.x,u.d.z)*Rad2Deg:visibleYaw;
   // Smooth changes of target on the whole rig, without turning the chest independently.
   visibleYaw=fresh||!hero?goal:MoveTowardsAngle(visibleYaw,goal,dt*1200);
   root.SetPositionAndRotation(Surface41(u.p),Q.AngleAxis(visibleYaw,Y));
   if(player!=null){
     player.Pose(u,t,dt,iceAge);guard=player.guard;tip=player.tip;return;
   }
   if(u.wildSite>=0&&WildArmor(u,t))return;
   float pace=u.pace,run=u.run,beat=Sin(pace),breath=Sin(t*3+kind),f=u.phase;
   int type=u.act;
   if(hero&&type==1){type=f<Split?1:2;f=type==1?f/Split:(f-Split)/(1-Split);}
   if(hero&&type==6){type=1;f=Repeat(f*u.duration/Max(.01f,u.blink),1);}
   float slash=0,lift=0,thrust=0,spin=0,duck=0,twist=0,side=1;
   if(type>0){
    float wind=Seg(f,0,.27f),cut=Seg(f,.275f,.56f),reset=1-Seg(f,.64f,1);
    float swing=wind*reset;
    if(type<=3){
     side=type==2?-1:1;slash=side*Lerp(1,-1,cut)*swing;twist=slash*51;
     thrust=Sin(cut*PI)*.26f;lift=(.61f-cut*.89f)*swing;
     if(type==3){spin=360*Seg(f,.24f,.73f);slash=0;twist=0;lift=.1f*swing;}
    }else if(type==4){twist=42*swing;lift=.76f*swing;thrust=.21f*cut*reset;slash=.53f*swing;}
    else if(type==6){
     lift=(.43f+1.16f*cut)*swing;duck=.16f*wind*(1-cut);twist=-22f*swing;thrust=-.107f*swing;
    }
    else {lift=(1.75f-2.57f*cut)*swing;duck=(.09f+.21f*cut)*swing;twist=26*(1-cut)*swing;thrust=.22f*swing;}
   }
   float dodge=hero?Sin(PI*Clamp01(u.dash/.235f)):0;
   if(hero&&type==5){spin=1440*f;twist=0;lift=.12f;duck=.08f;}
   duck+=.34f*dodge;
   // Share the turn with the pelvis and attenuate run counter-swing during attacks.
   torsoYaw=fresh?twist:MoveTowards(torsoYaw,twist,dt*1060);
   twist=torsoYaw;
   float counter=beat*run*(type==0?1:.29f);
   float step=run*.064f*Abs(beat);
   V hip=Y*(.94f+step+.015f*breath-duck)-Z*(.055f+duck*.3f)+X*(.035f*beat*run);
   
   // The spin belongs to the entire stance. Never add it to chest pitch.
   Q pivot=Q.AngleAxis(spin,Y);
   hip=pivot*hip;
   float hipYaw=twist*.46f-6*counter;
   Q pelvis=pivot*Q.AngleAxis(hipYaw,Y);
   hips.SetLocalPositionAndRotation(hip,pelvis);
   // Recoil may tip the torso back by at most 19.2 degrees for 0.16 s.
   float recoil=Clamp(u.hurt,0f,.16f)*120f;
   float lean=5+run*13+duck*51+(!hero&&!big?9:0)-recoil;
   Q torso=pivot*Q.Euler(lean,twist+7*counter,3*counter);
   body.SetLocalPositionAndRotation(hip,torso);
   V chest=hip+torso*Y*.482f;
   head.SetLocalPositionAndRotation(hip+torso*Y*.76f+pivot*Z*.018f,pivot*Q.Euler(6+duck*55,twist*.45f,0));
   V grip=hip+pivot*new V(.142f+slash*.47f,.305f+lift*.412f-.105f*run,.449f+thrust-.093f*Abs(slash)+.106f*run);
   float az=31+slash*93+((type==2)?-62*Seg(f,0,.2f)*(1-Seg(f,.7f,1)):0);
   float elev=17+lift*68-run*17;
   if(type==3)az=31+58*Sin(f*PI);
   if(kind==2)elev+=34;
   if(type==0&&!hero)elev=big?54:22;
   if(type>=5){az=31*(1-Seg(f,0,.23f)+Seg(f,.7f,1));elev=17+lift*62;}
   if(type==6){elev=17+lift*44.2f;az=31-22*Sin(f*PI);}
   V dir=pivot*Q.Euler(-elev,az,0)*Z;
   // Analytic blade frame avoids the roll flip as the blade crosses the lateral axis.
   V bladeSide=pivot*Q.AngleAxis(az,Y)*X;
   Q weapon=Q.LookRotation(V.Cross(dir,bladeSide),dir)*Q.Euler(0,35+twist*.52f,0);
   sword.SetLocalPositionAndRotation(grip,weapon);
   tip=sword.TransformPoint(Y*reach);guard=sword.TransformPoint(Y*.28f);
   for(int i=0;i<2;i++){
    float s=i*2-1;
    V top=hip+pelvis*X*s*.128f;
    V boot=new V(s*(.224f-.081f*run),.108f+run*Max(0,-s*Cos(pace))*.32f,s*Lerp(-.228f,.453f*beat,run)-.061f*run);
    boot=pivot*boot;
    V knee=Joint(top,boot,pelvis*(Z+X*s*.39f),.471f);
    Link(leg[i],top,knee,.45f);Link(shin[i],knee,boot,.45f);
    foot[i].SetLocalPositionAndRotation(boot,pivot*Q.Euler(43*run*Max(0,-s*Cos(pace)),s*12+hipYaw*.24f,0));
    V shoulder=chest+torso*X*s*(big?.379f:.294f);
    V fist=grip+dir*(i==1?.047f:-.19f);
    if(i==0&&_bridgeShield){
        fist=hip+pivot*new V(-.33f,.14f+beat*run*.042f,.43f);
        _bridgeShield.localPosition=fist+pivot*Z*.12f;
        _bridgeShield.localRotation=pivot*Q.Euler(-16+4*run*beat,-13,4);
    }
    V elbow=Joint(shoulder,fist,pivot*(X*s*.69f-Y*.77f-Z*.25f),.376f);
    pauldron[i].SetLocalPositionAndRotation(shoulder,torso*Q.Euler(0,0,s*14));
    Link(arm[i],shoulder,elbow,.341f);Link(sleeve[i],elbow,fist,.309f);
    hand[i].SetLocalPositionAndRotation(fist,weapon);
   }
   if(cloth){
    for(int i=0;i<MantleColumns;i++){
     float w=(i-MantleHalfWidth)/MantleHalfWidth;
     V attach=hip+torso*new V(w*.29f,.54f,-.134f-.082f*(1-w*w));
     float hemY=-.63f+.68f*run+.08f*Sin(t*6+3*w),hemZ=-.81f-1.07f*run+.15f*w;
     for(int j=0;j<MantleRows;j++){
      int index=j*MantleColumns+i;
      var point=mantleShape[index];
      float fold=.055f*Sin(point.phase+t*2)+point.crease;
      V hem=hip+pivot*new V(w*(.54f+.11f*run)-.34f+.13f*Sin(t*4-3*point.length),hemY,hemZ);
      clothV[index]=V.Lerp(attach,hem,point.length)+pivot*new V(-.15f*point.arc,fold*point.length+.12f*point.arc,fold-.21f*point.arc);
     }
    }
    cloth.vertices=clothV;cloth.RecalculateNormals();cloth.RecalculateBounds();
   }
   mat.SetColor("_Heat",u.hurt>0?new Color(1,.67f,.43f)*Min(1,u.hurt*11):u.iframe>0?new Color(.086f,.144f,.21f):u.enraged?new Color(.49f,.085f,0):Color.black);
  }
  // Rest coordinates are identical for every mantle. Only the wind and pose vary.
  static readonly (float length,float phase,float crease,float arc)[] mantleShape=BuildMantleShape();
  static (float,float,float,float)[] BuildMantleShape(){
   var shape=new (float,float,float,float)[MantleColumns*MantleRows];
   for(int j=0;j<MantleRows;j++)for(int i=0;i<MantleColumns;i++){
    float w=(i-MantleHalfWidth)/MantleHalfWidth,q=j/(float)(MantleRows-1);
    float l=q*(1-.13f*Pow(q,5)*Abs(Sin(i*3.74f)));
    shape[j*MantleColumns+i]=(l,w*14+2*l,.04f*Cos(7*w-6*l),Sin(PI*l));
   }
   return shape;
  }
 }
}
