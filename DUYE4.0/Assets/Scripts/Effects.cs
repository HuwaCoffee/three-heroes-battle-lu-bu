using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;
public partial class Ash {
 // Voyage feedback may change with a socket, frame rate or remote player.
 // Its random sequence must not advance the one used by enemies or critical hits.
 // The old foundry checks retain their original seeded sequence.
 readonly System.Random _fxRandom=new System.Random(80101);
 float FxUnit=>wild==null?R.value:(float)_fxRandom.NextDouble();
 float FxSample(float a,float b)=>wild==null?R.Range(a,b):a+(b-a)*FxUnit;
 int FxTake(int choices)=>wild==null?R.Range(0,choices):_fxRandom.Next(choices);
 class Batch {
  // Closed, unbroken rings reuse the exact same directions every frame.
  static readonly V[] smallRing=Circle(32),largeRing=Circle(48),standardRing=Circle(54),wideRing=Circle(96);
  static V[] Circle(int edges){
    var points=new V[edges+1];
    for(int i=0;i<=edges;i++)points[i]=Dir(i*(2*PI)/edges);
    return points;
  }
  const int InitialVertices=16384;
  struct EffectVertex {
   internal V point;
   internal Color32 tint;
   internal Vector2 uv;
  }
  static readonly VertexAttributeDescriptor[] Layout={
   new(VertexAttribute.Position,VertexAttributeFormat.Float32,3),
   new(VertexAttribute.Color,VertexAttributeFormat.UNorm8,4),
   new(VertexAttribute.TexCoord0,VertexAttributeFormat.Float32,2)
  };
  EffectVertex[] _vertices=new EffectVertex[InitialVertices];
  readonly Mesh _mesh;
  readonly Material _material;
  readonly GameObject _root;
  int _used,_capacity;
  public Batch(string shader){
   _root=new GameObject(shader,typeof(MeshFilter),typeof(MeshRenderer));
   _mesh=new Mesh();_mesh.MarkDynamic();
   _root.GetComponent<MeshFilter>().sharedMesh=_mesh;
   _material=new Material(Resources.Load<Shader>(shader));
   _root.GetComponent<MeshRenderer>().sharedMaterial=_material;
  }
  public void Dispose(){
   if(_root)Destroy(_root);
   if(_mesh)Destroy(_mesh);
   if(_material)Destroy(_material);
  }
  void Resize(){
   _capacity=_vertices.Length;
   _mesh.SetVertexBufferParams(_capacity,Layout);
   int[] indices=new int[_capacity/4*6];
   for(int n=0,i=0;n<_capacity;n+=4){
    indices[i++]=n;indices[i++]=n+1;indices[i++]=n+2;
    indices[i++]=n;indices[i++]=n+2;indices[i++]=n+3;
   }
   _mesh.SetIndexBufferParams(indices.Length,IndexFormat.UInt32);
   _mesh.SetIndexBufferData(indices,0,0,indices.Length);
   _mesh.subMeshCount=1;
  }
  public void Flush(){
   if(_capacity!=_vertices.Length)Resize();
   // The index buffer never changes within a capacity. Bounds must follow
   // the active triangles only, including on the frame after a large volley.
   if(_used>0)_mesh.SetVertexBufferData(_vertices,0,0,_used);
   _mesh.SetSubMesh(0,new SubMeshDescriptor(0,_used/4*6));
   if(_used>0)_mesh.bounds=_mesh.GetSubMesh(0).bounds;
   _used=0;
  }
  public void Quad(V a,V b,V d,V e,Color32 ca,Color32 cb,bool soft=false,float offset=0){
   if(_terrain!=null){
    float lift=Floor41((a+b+d+e)*.25f);
    if(lift>=.002f){a.y+=lift;b.y+=lift;d.y+=lift;e.y+=lift;}
   }
   if(_used==_vertices.Length)System.Array.Resize(ref _vertices,_vertices.Length*2);
   _vertices[_used++]=new EffectVertex{point=a,tint=ca,uv=soft?new Vector2(offset-1,-1):default};
   _vertices[_used++]=new EffectVertex{point=b,tint=cb,uv=soft?new Vector2(offset+1,-1):default};
   _vertices[_used++]=new EffectVertex{point=d,tint=cb,uv=soft?new Vector2(offset+1, 1):default};
   _vertices[_used++]=new EffectVertex{point=e,tint=ca,uv=soft?new Vector2(offset-1, 1):default};
  }
  public void Disc(V p,float r,Color32 co,bool ground=false){
    V a=X*r,b=(ground?Z:Vup)*r;Quad(p-a-b,p+a-b,p+a+b,p-a+b,co,co,true);
  }
  public void Beam(V a,V b,float w,Color32 col,float end=1){
    V d=V.Cross(b-a,Eye).normalized*w*.5f;Quad(a-d,b-d*end,b+d*end,a+d,col,col);
  }
  public void Fire(V a,V b,float width,Color32 col,float taper=.24f){
    V d=V.Cross(b-a,Eye).normalized*width;
    Quad(a-d,a+d,b+d*taper,b-d*taper,col,col,true,4);
  }
  public void Halo(V p,float r,float w,Color col,float start=0,float length=2*PI,int n=54,float jitter=0){
   if(start==0&&length==2*PI&&jitter==0){
    V[] circle=n==32?smallRing:n==48?largeRing:n==54?standardRing:n==96?wideRing:null;
    if(circle!=null){
     Color32 tint=col;
     V inner=p+circle[0]*r,outer=p+circle[0]*(r+w);
     for(int i=1;i<=n;i++){
      V nextInner=p+circle[i]*r,nextOuter=p+circle[i]*(r+w);
      Quad(inner,nextInner,nextOuter,outer,tint,tint);
      inner=nextInner;outer=nextOuter;
     }
     return;
    }
   }
   V a=Dir(start);float prev=0;
   for(int i=1;i<=n;i++){
    V b=Dir(start+i*length/n);float j=jitter==0?0:Sin(i*42.167f)*jitter;
    float fade=length<6?Sin(PI*i/n):1;
    Color32 shade=A(col,col.a*fade);
    Quad(p+a*(r+prev),p+b*(r+j),p+b*(r+j+w),p+a*(r+prev+w),shade,shade);
    a=b;prev=j;
   }
  }
 }
 static V Vup=new(0,.66913f,sy),Eye=new(0,sy,-.66913f);
 static Color A(Color c,float a){c.a=Clamp01(a);return c;}
 Batch glow,dark;
 struct Job{public Unit elCaster;public V p,d;public float delay,r;public int kind;}
 class Fx{public V p,v,b;public Color c;public int kind;public float life,full,r,spin;}
 struct Tail{public V a,b;public float birth;}
 enum TickKind { None,Burn,Poison,Bleed }
 const int DamageLimit=40;
 const float ExtraWindow=.24f;
 class TextFX {
   public V p;
   public string text;
   public Color c;
   public int seat,amount,source=-1,size,priority;
   public bool big,secondHit,critical,placed;
   public float life,full,started,pulse,drift;
   public Unit target;
   public Volley volley;
   public TickKind tick;
   public Vector2 offset;
 }
 // Reserve one full expedition snapshot. Solo attacks may still grow beyond this.
 const int InitialThreatCapacity=128;
 readonly List<Job> jobs=new(InitialThreatCapacity);
 List<Fx> fx=new();List<Tail> trail=new();List<TextFX> nums=new();
 Transform _court;
 // Inactive co-op seats borrow the camera's effects and must not release them.
 bool _ownsBatches;
 void ReleaseBatches(){
   if(!_ownsBatches)return;
   _ownsBatches=false;
   glow?.Dispose();dark?.Dispose();
 }
 void InitFX(){
   _ownsBatches=true;
   var floor=new GameObject("Chapel",typeof(MeshFilter),typeof(MeshRenderer));var m=new Mesh();
   _court=floor.transform;
   V a=X*14.4f,b=Z*(8.1f/sy);
   m.vertices=new[]{-a-b,a-b,a+b,-a+b};m.uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};m.triangles=new[]{0,1,2,0,2,3};
   floor.GetComponent<MeshFilter>().sharedMesh=m;
   var mat=new Material(Resources.Load<Shader>("Floor"));mat.mainTexture=Resources.Load<Texture2D>("Court");
   if(!mat.mainTexture)mat.mainTexture=StoneFloor();
   floor.GetComponent<MeshRenderer>().sharedMaterial=mat;glow=new Batch("Glow");dark=new Batch("Smoke");
 }
 static Texture2D StoneFloor(){
   const int size=768;
   var tex=new Texture2D(size,size,TextureFormat.RGB24,true);
   var pixels=new Color32[size*size];
   for(int y=0;y<size;y++)for(int x=0;x<size;x++){
     float u=(x-384)/26.67f,v=(y-384)/35.24f;
     float r=Sqrt(u*u+v*v),theta=Atan2(v,u);
     float shade=.67f+Mathf.PerlinNoise(x*.03f,y*.03f)*.55f;
     if(r>4.6f&&((x+y/32%2*24)%48<1||y%32<1))shade*=.48f;
     Color color=Ink(0x39404a)*shade;
     if(Abs(r-4.6f)<.042f||Abs(r-4.22f)<.03f||Abs(r-1)<.046f||Abs(r-7.5f)<.035f||
       r>4.22f&&r<4.6f&&Cos(theta*32)>.84f||Abs(r-2.5f-.7f*Cos(8*theta))<.04f)color=Ink(0xa47848);
     pixels[y*size+x]=color;
   }
   tex.SetPixels32(pixels);tex.Apply(true,true);return tex;
 }
 void ClearFX(){nums.Clear();jobs.Clear();fx.Clear();trail.Clear();glow.Flush();dark.Flush();}
 // Direct beats stay independent. Only arrows from one volley or matching secondary ticks stack.
 void DamageText(Unit e,int damage,int source,bool secondHit,bool critical,bool heavy,Volley volley,TickKind tick){
   if(_recording){
     int flags=source|(secondHit?4:0)|(critical?8:0)|(heavy?16:0)|((int)tick<<5);
     if(volley!=null&&volley.cueId==0)volley.cueId=_volleyId=(byte)(_volleyId%255+1);
     RecordCue(new Cue{kind=11,p=e.p,value=damage,target=e,foe=e.foeIndex,seat=_seat,flags=flags,volley=volley?.cueId??0});
   }
   // Reuse the old crit popup's random draw for drift, keeping the combat RNG sequence intact.
   float drift=critical?FxSample(-9f,9f):0;
   if(damage<=0)return;
   int count=0,lowest=-1,side=0;
   for(int i=0;i<nums.Count;i++){
     var t=nums[i];
     if(t.source<0)continue;
     count++;
     if(lowest<0||t.priority<nums[lowest].priority)lowest=i;
     if(t.target!=e)continue;
     if(t.source!=3)side++;
     if(t.seat!=_seat||t.source!=source||t.critical!=critical||t.secondHit!=secondHit||t.tick!=tick)continue;
     bool sameVolley=volley!=null&&t.volley==volley;
     bool sameTick=source==3&&timer-t.started<ExtraWindow;
     if(!sameVolley&&!sameTick)continue;
     t.amount+=damage;t.text=t.amount.ToString()+(critical?"!":"");
     t.life=Max(t.life,.32f);t.pulse=.10f;
     return;
   }
   bool extra=source==3;
   int priority=(extra?0:critical?4:heavy||secondHit?3:2)+(e.kind>=3?1:0);
   if(count>=DamageLimit){
     if(nums[lowest].priority>priority)return;
     nums.RemoveAt(lowest);
   }
   float life=critical ? .68f : heavy ? .59f : extra ? .39f : .46f;
   Color tint=critical?Ink(0xffd249):tick==TickKind.Poison?Ink(0xbcf68c):
     tick==TickKind.Burn?Ink(0xff9462):tick==TickKind.Bleed?Ink(0xff99a4):
     extra?Ink(0xd4c1ff):source==2?jade:source==1?Ink(0xffb47e):secondHit?ivory:Color.white;
   bool twin=role==2&&source==0&&Has("H01");
   float dx=twin?(secondHit?27:-27):extra?26:side==0?0:side%2==1?-23:23;
   float top=e.kind==3||e==movingTarget&&e.quakeUntil>timer?38:0;
   nums.Add(new TextFX{
     p=e.p+Y*e.size*2.08f,target=e,seat=_seat,source=source,secondHit=secondHit,volley=volley,tick=tick,
     amount=damage,text=damage.ToString()+(critical?"!":""),critical=critical,c=tint,priority=priority,
     size=critical?37:heavy?31:extra?19:25,life=life,full=life,started=timer,
     offset=new Vector2(dx,-top-(extra?20:secondHit?42:30)),drift=drift+Clamp(dx,-10,10)
   });
 }
 void Popup(V p,string s,Color c,bool big){nums.Add(new TextFX{p=p+X*FxSample(-.26f,.26f),text=s,c=c,big=big,life=.74f});}
 Fx Add(int kind,V p,float life,float r,Color c){
   var f=new Fx{kind=kind,p=p,life=life,full=life,c=c,r=r,spin=FxUnit*6.28f};fx.Add(f);return f;
 }
 void Spray(V p,Color c,int n,float force){
   for(int i=0;i<n;i++){
    var f=Add(0,p,FxSample(.16f,.61f),FxSample(.015f,.047f),Color.Lerp(c,Color.white,FxUnit*.55f));
    f.v=(Dir(FxUnit*PI*2)*FxSample(.36f,1.89f)+Y*FxSample(.26f,1.77f))*force;
   }
 }
 void Rocks(V p,float scale,int n){
   for(int i=0;i<n;i++){
    var f=Add(1,p+Y*.12f,FxSample(.57f,1.23f),FxSample(.04f,.192f)*scale,Ink(0x453a34));
    f.v=(Dir(FxUnit*PI*2)*FxSample(.56f,4.61f)+Y*FxSample(2.4f,7.47f))*scale;
   }
 }
 void Stain(V p,float r)=>Add(3,p+Y*.032f,4.8f,r,Ink(0x270c09));
 void LineFx(V a,V b,float width,Color c,float life){
   Add(2,a,life,width,c).b=b;
   RecordCue(new Cue{kind=2,p=a,b=b,radius=width,color=c,life=life});
 }
 // Ring cues already carry a second vector. Store a sector's facing in XZ and its span in radians in Y.
 void Ring(V p,float r,Color c,float dur,V facing=default){
   V sector=facing!=V.zero&&swing.angle<360?facing+Y*(swing.angle*Deg2Rad):V.zero;
   Add(4,p+Y*.095f,dur,r,c).b=sector;
   RecordCue(new Cue{kind=4,p=p+Y*.095f,b=sector,radius=r,color=c,life=dur});
 }
 void SwordSector(V p,V d,float radius,float span,float width,Color tint){
   float start=Atan2(d.x,d.z)-span*.5f;
   glow.Halo(p,radius,width,tint,start,span);
   if(span>=2*PI-.001f)return;
   glow.Beam(p,p+Dir(start)*radius,width,tint);
   glow.Beam(p,p+Dir(start+span)*radius,width,tint);
 }
 void Arc(V p,V d,float r,Color c,float dur)=>Add(5,p,dur,r,c).b=d;
 void Bright(V p,Color c,float power){flare=power;floc=p;fcolor=c;}
 void Impact(V p,Color c,float kick){
   shake=Max(shake,kick);shakeZoom=kick*.9f;flash=Max(flash,kick*.39f);
   Bright(p,c,2.25f);Spray(p+Y*.36f,c,27,6.32f);Add(6,p+Y*.32f,.39f,2.94f,c);
 }
 void Spells(float dt){
   Blades(dt);EnemyProjectiles(dt);
 }
 void EnemyProjectiles(float dt){
   for(int i=jobs.Count-1;i>=0;i--){
    var j=jobs[i];j.delay-=dt;
    if(j.kind==3){
     if(wild!=null&&WildBlocked(j.p,j.p+j.d*dt*5.23f)){jobs.RemoveAt(i);continue;}
     if(DawnStops(j.p,j.p+j.d*dt*5.23f)){jobs.RemoveAt(i);continue;}
     j.p+=j.d*dt*5.23f;
     if(_forgeActive&&Live(_forgeCompanion)&&Dist(_forgeCompanion.p+Y*.86f,j.p)<enemies[2].radius){
       ForgeBuddyHit(j.p-Y*.86f,enemies[2].radius,enemies[2].damage);jobs.RemoveAt(i);continue;
     }
     for(int seat=0;seat<TargetCount;seat++){
       var c=Living(seat);if(c==null||Dist(c.h.p+Y*.86f,j.p)>=enemies[2].radius)continue;
       EnemyHit(seat,enemies[2].damage,j.p-j.d,j.elCaster,true);j.delay=0;break;
     }
    }
    if(j.delay>0){jobs[i]=j;continue;}
    jobs.RemoveAt(i);V p=j.p;
    if(j.kind==4)Slam(j.p,j.r,19,true);
   }
 }
 // A steady edge shows the true hit radius. Moving marks only convey time
 // and direction, so a charging enemy never implies damage along its route.
 void ThreatChevron(V point,V forward,float size,Color32 color){
   V back=point-forward*size,side=V.Cross(Y,forward)*size*.61f;
   glow.Beam(point,back+side,size*.31f,color,.16f);
   glow.Beam(point,back-side,size*.31f,color,.16f);
 }
 void Warn(V p,float r,float t,bool rune=false){
   p+=Y*.078f;
   t=Clamp01(t);
   float near=Seg(t,.78f,1);
   Color hot=rune?Ink(0xe24260):Ink(0xee532c);
   Color rim=Color.Lerp(hot,Ink(0xffcf94),near*.68f);
   // A late boss volley may overlap many small runes. Use fewer segments
   // on those circles and keep the centre clear until the last beat.
   int edges=r<=2.5f?32:48;
   dark.Disc(p,r*1.18f,A(Ink(0x5b1013),.26f+.24f*t),true);
   glow.Halo(p,r-.058f,.058f,A(rim,.88f),0,PI*2,edges);
   if(t>.04f)glow.Halo(p,(r-.11f)*t,.07f+near*.04f,A(hot,.48f+.4f*t),0,PI*2,edges);
   if(rune){
     for(int k=0;k<4;k++){
       V axis=Dir((k+.5f)*PI*.5f);
       glow.Beam(p+axis*(r-.072f),p+axis*(r-.3f),.105f,A(rim,.87f),0);
     }
   }
 }
 void EnemyWindup(Unit e){
   float impact=ImpactTime(e),q=Clamp01(e.phase/impact);
   float soon=1-Seg((impact-e.phase)*e.duration,0,.18f);
   if(e.kind>=3){
     V at=e.move==1||e.move==2?e.target:e.p;
     float r=ImpactRadius(e);
     Warn(at,r,q);
     if(e.move==1){
       V path=at-e.p;
       float gap=path.magnitude-r;
       if(gap>.64f){
         V dir=path.normalized;
         int count=Clamp(FloorToInt(gap/1.45f),1,8);
         for(int i=0;i<count;i++){
           V mark=e.p+Y*.105f+dir*(gap*(i+.72f)/count);
           ThreatChevron(mark,dir,Min(.44f,gap*.52f),A(fire,.42f+.5f*q));
         }
       }
     }else if(e.move==2){
       // A remote hammer strike stays locked to the chosen point.
       glow.Beam(at+Y*.11f,at+Y*(1.3f-.96f*q),.12f,A(fire,.58f+.39f*q),.08f);
     }
     return;
   }
   // Rig.tip already includes world elevation. Batch.Flush lifts the quad once.
   V tip=e.rig.tip;
   if(_terrain!=null)tip.y-=Floor41(tip);
   V origin=e.p+Y*.077f;
   if(e.kind==2){
     // Same flight distance as the single cast in Enemy / EnemyProjectiles.
     float distance=5.23f*2.2f;
     if(wild!=null&&WildBlocked(e.p,e.p+e.d*distance)){
       float low=0,high=distance;
       for(int i=0;i<6;i++){
         float mid=(low+high)*.5f;
         if(WildBlocked(e.p,e.p+e.d*mid))high=mid;else low=mid;
       }
       distance=low;
     }
     Color tint=Color.Lerp(violet,Ink(0xf3d1fc),soon*.75f);
     for(float start=.52f;start<distance;start+=1.06f){
       float end=Min(start+.83f,distance);
       glow.Beam(origin+e.d*start,origin+e.d*end,.054f,A(tint,.36f+.35f*q),.58f);
     }
     if(distance>.7f)ThreatChevron(origin+e.d*Lerp(.6f,distance,q),e.d,.32f,tint);
     glow.Disc(tip,.31f+.36f*q,A(tint,.35f+.58f*q));
   }else{
     // SwingAtParty accepts dot(facing, direction) > .04.
     float half=Acos(.04f),start=Atan2(e.d.x,e.d.z)-half;
     float r=enemies[1].radius;
     Color tint=Color.Lerp(Ink(0xda5632),Ink(0xffbf8b),soon);
     glow.Halo(origin,r-.057f,.057f,A(tint,.85f),start,half*2,22);
     foreach(int s in sides){
       V edge=Dir(start+half*(s+1));
       glow.Beam(origin+edge*.29f,origin+edge*r,.032f,A(tint,.64f));
     }
     if(q>.14f)glow.Halo(origin,(r-.1f)*q,.085f,A(tint,.34f+.47f*q),start,half*2,18);
     glow.Disc(tip,.27f+.31f*q,A(tint,.31f+.61f*q));
   }
 }
 void TickNumbers(float dt){
   for(int i=nums.Count-1;i>=0;i--){
     var n=nums[i];n.life-=dt;n.pulse=Max(0,n.pulse-dt);
     if(n.source<0)n.p+=Y*1.74f*dt;
     if(n.life<=0)nums.RemoveAt(i);
   }
 }
 static class BoltPalette {
  internal static readonly Color32 Shadow=A(Ink(0x230f33),.54f),Rim=violet,
   Core=Color.white,Direction=A(violet,.82f);
 }
 void DrawFX(float dt){
   RenderShelves();
        if(InCourt)DawnScene();
   if(_elementsActive&&mode==Mode.Fight)ElemWorld();
   if(_forgeActive&&mode==Mode.Fight)ForgeWorld();
   float scenery=_drawScene?TeamScale:1;
   if(wild==null){
   for(int i=0;i<126;i++){
    float x=Repeat(Sin(i*37.1f)*19+timer*.31f,28)-14,z=Repeat(i*1.273f+timer*.245f,21)-10.5f;
    V a=new V(x*scenery,1.2f+.81f*Sin(i+timer),z*scenery);
    glow.Beam(a,a+Y*.049f+X*.019f,.025f,A(gold,.48f+.41f*Cos(2*timer+i)));
   }
   foreach(int side in sides)for(int i=0;i<18;i++){
    float q=Repeat(timer*(.48f+i*.012f)+i*.317f,1);
    V p=X*(side*13.37f*scenery+.26f*Sin(i*4+q*7))+Z*(.71f*scenery)+Y*q*1.94f;
    glow.Disc(p,.32f*(1-q),A(fire,.38f));glow.Beam(p,p+Y*.09f,.025f,A(gold,1-q));
   }
   }
   if(!_inRoom||h.hp>0){
     glow.Halo(h.p+Y*(_lift+.043f),.678f,.026f,A(gold,.69f));
     float ha=Atan2(h.d.x,h.d.z);
     glow.Halo(h.p+Y*(_lift+.05f),.701f,.08f,gold,ha-.32f,.64f,12);
   }
   foreach(var e in mob){
    if(e.wait>0)continue;
    dark.Disc(e.p+Y*.024f,.69f*e.size,A(Color.black,.95f),true);
    if(e.enraged){
     V at=e.rig.head.position+Y*.47f-Eye*.48f;
     for(int l=0;l<38;l++){
      float a=l*(2*PI/38),b=a+2*PI/38;
      V d=X*Cos(a)+Vup*Sin(a),n=X*Cos(b)+Vup*Sin(b);
      glow.Beam(at+d*.97f,at+n*.97f,.053f,fire);
      glow.Beam(at+d*.88f,at+n*.88f,.026f,gold);
      glow.Beam(at+d,at+d*(1.1f+.23f*Abs(Cos(a*5+timer))),.046f,gold,0);
     }
    }
    DawnDrawBlood(e);
    if(e.hp>0&&e.act>0&&!e.fired)EnemyWindup(e);
   }
   DrawEnemyStatus();
   if(!_inRoom)DrawBlades();
   else foreach(var c in _fighters)if(c!=null&&c.h.hp>0)c.DrawBlades();
   foreach(var j in jobs){
    if(j.kind==3){
     V ground=j.p-Y*.78f;
     dark.Disc(ground,enemies[2].radius,BoltPalette.Shadow,true);
     glow.Beam(j.p,j.p-j.d*1.28f,.24f,BoltPalette.Rim,0);
     glow.Disc(j.p,.68f,BoltPalette.Rim);glow.Disc(j.p,.29f,BoltPalette.Core);
     ThreatChevron(ground+j.d*enemies[2].radius,j.d,.22f,BoltPalette.Direction);
    }else if(j.kind==4){
     // Only the remaining delay is replicated. Keep the outline for the
     // full warning, then count down the same final 840 ms on every peer.
     Warn(j.p,j.r,1-j.delay/.84f,true);
    }
   }
   if(finale>0){
    glow.Fire(fallen-Y,fallen+Y*14,2.36f*finale,A(fire,finale*.81f),.28f);
    glow.Fire(fallen-Y,fallen+Y*12,.79f*finale,A(gold,finale),.1f);
   }
   if((!_inRoom||trail.Count==0||trail[trail.Count-1].birth<timer)&&role==0&&(h.act==5||h.act==6))trail.Add(new Tail{a=h.rig.guard,b=h.rig.tip,birth=timer});
   while(trail.Count>0&&timer-trail[0].birth>.142f)trail.RemoveAt(0);
   for(int i=1;i<trail.Count;i++){
    var a=trail[i-1];var b=trail[i];Color col=h.act==6?jade:h.act==5?fire:gold;
    float op=Clamp01(1-(timer-a.birth)/.142f);
    glow.Quad(a.a,b.a,b.b,a.b,A(col,op*.34f),A(col,op*.42f));
    glow.Beam(a.b,b.b,.083f,A(col,op));glow.Beam(a.b,b.b,.028f,A(Color.white,op));
    glow.Beam(V.Lerp(a.b,a.a,.21f),V.Lerp(b.b,b.a,.21f),.031f,A(col,op*.7f));
   }
   for(int i=fx.Count-1;i>=0;i--){
    Fx f=fx[i];f.life-=dt;if(f.life<=0){fx.RemoveAt(i);continue;}
    float q=f.life/f.full,t=1-q,r=f.r;V p=f.p;
    if(f.kind<=1){
     f.v.y-=dt*19;f.p+=f.v*dt;if(f.p.y<.052f){f.p.y=.052f;f.v.y=Abs(f.v.y)*.32f;f.v*=.51f;}
     if(f.kind==0){
      glow.Beam(p,p-f.v*.041f,r,A(f.c,Min(1,q*2)),.06f);glow.Disc(p,.127f,A(f.c,q*.45f));
     }else{
      Stone(p,r*Min(1,q*3),f.spin+t*9);dark.Disc(new V(p.x,.045f,p.z),r*2,A(Color.black,q*.72f),true);
     }
    }else if(f.kind==RescueCue){
      DrawRescueContact(f,q);
    }else if(f.kind==ArrowFadeFx){
      ArrowRibbon(p,f.b,f.c,r*(.5f+.5f*q),.85f*q*q);
    }else if(f.kind==2)glow.Beam(p,f.b,r*q,A(f.c,q*.47f));
    else if(f.kind==3)dark.Disc(p,r*1.56f,A(f.c,.64f*q),true);
    else if(f.kind==4){
      float rad=r*(1-q*q*q);
      if(f.b.y>0){
        SwordSector(p,f.b,rad,f.b.y,.078f*q,A(f.c,q*.76f));
        continue;
      }
      glow.Halo(p,rad,.078f*q,A(f.c,q*.57f),0,PI*2,86,.019f);
      glow.Halo(p,rad*.93f,.027f,A(Color.white,q*.47f));
    }else if(f.kind==5){
      float start=Atan2(f.b.x,f.b.z)-1.35f;
      glow.Halo(p,r,.098f,A(f.c,q),start,2.72f,42);
      if(f.c==gold){
        glow.Halo(p,r-.13f,.038f,A(Color.white,q),start+.13f,2.42f,36);
        for(int k=0;k<36;k++){
          V u=Dir(start+k*2.72f/36),v=Dir(start+(k+1)*2.72f/36);
          float w=Sin(PI*k/36)*.72f;
          glow.Quad(p+u*r,p+v*r,p+v*(r-w),p+u*(r-w),A(gold,q*.45f),A(fire,0));
        }
      }
    }
    else if(f.kind==6){glow.Disc(p,r*1.62f,A(f.c,q*.65f),true);glow.Disc(p,r*.57f,A(gold,q*.8f),true);glow.Fire(p-Y*.2f,p+Y*r*.6f,.48f,A(f.c,q));}
    else if(f.kind==7){
      V d=f.b,across=V.Cross(d,Y);
      float rise=Min(1,t*15)*Min(1,q*2);
      for(int s=-1;s<=1;s+=2){
       V rock=p+across*s*(.36f+Sin(f.spin)*.13f)+Y*.104f;
       Stone(rock+Y*(rise*.32f),rise*.449f,f.spin+s);
       glow.Fire(rock-Y*.21f,rock+Y*rise*(1.52f+Sin(f.spin)*.61f)-d*.28f,.58f,A(fire,q*.87f));
      }
      V a=p+Y*.16f+across*Sin(f.spin)*.26f;
      V prev=a-d*.63f;
      for(int k=1;k<=7;k++){
       V next=a+d*(k*.178f-.63f)+across*Sin(k*4.29f+f.spin)*.098f;
       glow.Beam(prev,next,.129f,A(sun,q*.8f),.7f);glow.Beam(prev,next,.059f,A(gold,q));
       if(k==4)glow.Beam(next,next+across*.51f+d*.41f,.046f,A(fire,q),0);
       prev=next;
      }
      glow.Disc(p+Y*.14f,1.15f,A(fire,q*.41f),true);
    }else if(f.kind==8){
     for(int k=0;k<24;k++){
      V d=Dir(k*.2618f+f.spin);
      V a=p+d*(r*(1-q*q)*.78f)+Y*.116f;
      float ht=(1.92f+Sin(k*13.8f)*.98f)*q;
      glow.Fire(a-Y*.25f-d*.46f,a+d*ht*1.02f+Y*ht*1.28f,1.11f*q,A(fire,q*.94f));
      glow.Fire(a-Y*.31f,a+d*ht*.61f+Y*ht*.71f,.57f,A(gold,q*.89f));
      dark.Disc(a+Y*.2f,1.08f,A(Ink(0x39211c),q*.7f));
     }
    }
   }
   if(ShowDrop)DrawDrop();
   dark.Flush();glow.Flush();
 }
 static int[] sides={-1,1};
 void Stone(V p,float r,float a){
   V x=Dir(a)*r,z=Dir(a+1.57f)*r,u=Y*r*1.6f;
   V t=p+u*.73f+x*.45f;
   dark.Quad(p-x-z*.74f,p+x-z,p+x+z*.4f,p-x+z,Ink(0x251d1c),Ink(0x442e24));
   dark.Quad(p-x-z*.74f,t,t+z*.64f,p-x+z,Ink(0x473d39),Ink(0x897165));
   dark.Quad(t,t+z*.64f,p+x+z*.4f,p+x-z,Ink(0x493129),Ink(0x291b17));
   dark.Quad(p-x-z*.74f,p+x-z,t,t,Ink(0x18141a),Ink(0x2d2422));
 }
}
