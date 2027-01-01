using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;
using System.IO;

public partial class Ash:MonoBehaviour{
 enum Mode {Title,Roster,Fight,Pick,Pause,Won,Lost,Help}
 Mode mode;
 class Unit{
  public Rig rig;
  public Ailments state=new();
  public bool pulling;
  public V releaseOffset;
  public float pushTime;
  public Ash finisher;
  public int foeIndex;
  public int wildSite=-1,wildCasts;
  public RoadBand road;
  public int roadSlot;
  public bool paymaster;
  public bool wildLead,wildBanner,wildRushed,vanguard;
  public float wildSkill=4,wildOpening;
  public bool reverse,jump,recoverWalk,unarmed,punch;
  public bool dodgeCueArmed;
  public float hammerCharge;
  public byte teamMarks;
  public float controlTime,freezeImmune,quakeUntil,launchDistance,launchPower;
  public V launchDir;
  public float dawnWound;
  public float release,blink;
  public V p,d=Z,v,target,origin,post41;
  public int kind,act,move,cycle;
  public float deathPush,freeze,hp,max,size,speed,cool,stun,dash,iframe,hurt,pace,run,phase,duration,wait;
  public bool enraged,fired;
  public Unit(int k,V start,int role=0){
   kind=k;p=start;size=k==0?1.21f:k==4?2.02f:k==3?1.44f:k==1?.87f:.96f;
   hp=max=k==0?250:enemies[k].hp;
   speed=k==0?2.52f:enemies[k].fast==enemies[k].slow?enemies[k].slow:R.Range(enemies[k].slow,enemies[k].fast);
   rig=new Rig(k,size,role);pace=R.value*PI*2;
  }
  public void Tick(float dt,float arenaScale=1){
   if(pushTime>0){
     float before=pushTime/PushDuration;
     pushTime=Max(0,pushTime-dt);
     float after=pushTime/PushDuration;
     V released=p+releaseOffset*(before*before-after*after);
     p=wildSite>=0?WildBound(released):BoundCourt(released,arenaScale);
   }
   p+=v*dt;v*=Exp(-9*dt);cool-=dt;stun-=dt;dash-=dt;iframe-=dt;hurt=Max(0f,hurt-dt);
   if(act>0)phase+=dt/duration;
  }
  public void Walk(float dt,V velocity){
   run=MoveTowards(run,Clamp01(velocity.magnitude*.39f),dt*8);
   pace+=dt*(7+run*6.8f);p+=velocity*dt;
  }
  public void Start(int a,float length){act=a;phase=0;duration=length;fired=false;recoverWalk=false;origin=p;}
 }
 Unit h,boss;
 List<Unit> mob=new();
 Camera cam;
 V focus,walk,mouseWorld;
 readonly List<int> got=new();

 int round,kills,chain,best,quota,buffer,slashes,waveKills;float timer,delay,burstTime,spawnT,hold,shake,shakeGain=1,zoom=1,bufTime,hitred,shakeZoom,flash,flare,noticeT;
 float[] cd=new float[4],cap={1,6.5f,1,1.05f};
 int[] uses=new int[4],hits=new int[4],amount=new int[4];
 bool mouseAim,muted,auto,clean;float finale;V fallen;
 string notice="";float noticeColor;
 V floc;Color fcolor;
 float clock;
 const float sy=.7431448f;
 static readonly Color ice=Ink(0x53caff),fire=Ink(0xff6818),sun=Ink(0xff3411),gold=Ink(0xffd686),danger=Ink(0xff2140),violet=Ink(0xcf77ff);
 V ClampArena(V p)=>wild!=null?WildBound(p):BoundCourt(p,_inRoom?TeamScale:1);
 static V BoundCourt(V p,float scale){
  p.z=Clamp(p.z,-8.25f*scale,8.04f*scale);
  float x=12.62f*scale-1.06f*Max(0,Abs(p.z)-5*scale);
  p.x=Clamp(p.x,-x,x);p.y=0;return p;
 }
 static float Dist(V a,V b)=>(a-b).magnitude;
 void Awake(){
   LoadBalance();
   cam=GetComponent<Camera>();cam.orthographic=true;cam.nearClipPlane=.1f;cam.farClipPlane=90;
   cam.transform.rotation=Quaternion.Euler(48,0,0);
   QualitySettings.vSyncCount=0;Application.targetFrameRate=120;
   steel=new Material(Resources.Load<Shader>("Steel")); InitFX();InitUI();AudioInit();
   auto=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-ashVerify")>=0;
   PortLoad();
   if(auto){R.InitState(317);Application.runInBackground=true;Application.targetFrameRate=240;StartCoroutine(Check());}
   if(!auto&&!Application.isBatchMode)LoadPreferences();
   ApplyGraphics();
   Menu();
   if(_portPreview)OpenPort(1);
   CoopProofSetup();WildAuditSetup();SetupSoundProof();
   if(!auto&&!Application.isBatchMode&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-forgeTrial")>=0){
     OpenRoster(true);ChooseRole(0);Deploy();
   }
 }
 void Clear(){
   CourtLeave();ForgeLeave();
   ElemLeave();
   ResetTransientSound();
   if(wild!=null)WildStop();
   movingTarget=null;ClearAllies();StopBlade();ClearThrown();HideHero();if(h!=null)h.rig.Dispose();h=boss=null;foreach(var e in mob)e.rig.Dispose();mob.Clear();
   ClearFX();Shader.SetGlobalFloat("_Night",0);Shader.SetGlobalVector("_Flare",Vector4.zero);
 }
 void Menu(){_portOpen=false;_overlay=Overlay.None;practice=false;Clear();mode=Mode.Title;Music("Title");ShowHero();}
 static readonly int[] soloCounts={22,33,46,58};
 void StartRun(bool training=false,bool expedition=false,bool study=false,bool court=false){
  practice=training;
  Clear();_dawnSchool=study;ResetBlade();h=new Unit(0,-Z*1.1f,role);h.d=Dir(.58f);focus=new V();walk=V.zero;mouseAim=false;
  kills=best=chain=round=slashes=0;timer=delay=burstTime=shake=flash=hitred=hold=bufTime=flare=shakeZoom=0;
  got.Clear();uses=new int[4];hits=new int[4];amount=new int[4];
  cd=new float[4];cap=new[]{1,6.5f,1,1.05f};zoom=1;clean=false;
  InitGrowth();Music("Watch");
   if(expedition){mode=Mode.Fight;round=1;finale=0;WildStart();WildView(1);}
   else {if(court)CourtStart();else Next();View(1);}
   h.rig.Pose(h,0);DrawFX(0);
 }
 void Tell(string s,int c=0,float len=1.6f){notice=s;noticeColor=c;noticeT=len;}
 void Next(){
   mode=Mode.Fight;finale=0;round++;delay=0;spawnT=0;waveKills=0;bufTime=0;chain=0;
   h.hp=Min(h.max,h.hp+70);h.iframe=.75f;
   for(int i=0;i<4;i++)cd[i]=0;
   ResetRoom();
   if(_elementTrial)ElemNextWave();
   if(round==5){
    quota=0;boss=Spawn(4,ClampArena(h.p.z>0?-Z*4.5f:Z*4.5f));boss.cool=1.05f;
    Play("Near");Music("Watch");noticeT=0;
   }else{
    quota=practice?9:soloCounts[round-1];
    noticeT=0;
    Reinforce();
   }
 }
 Unit Spawn(int k,V pos){
  var e=new Unit(k,pos);e.d=(h.p-pos).normalized;e.cool=.83f+R.value;e.wait=.43f;mob.Add(e);
  if(_forgeActive)e.hp=e.max*=ForgeHealthScale;
  e.rig.Pose(e,timer);e.rig.root.gameObject.SetActive(false);Add(6,pos+Y*.081f,.51f,1.4f,k==2?violet:fire);Spray(pos,k==2?violet:gold,9,1.9f);return e;
 }
 void Reinforce(){
   int n=Min(quota,round*2+7);
   for(int j=0;j<n;j++){
    V p=V.zero;
    for(int a=0;a<18;a++){
     p=ClampArena(h.p+Dir(j*2*PI/n+R.Range(-.31f,.31f)+timer*.55f)*R.Range(round==1?4.7f:5.6f,round==1?7.8f:9.8f));
     if(Dist(h.p,p)>4.3f&&!mob.Exists(e=>Dist(e.p,p)<1.08f))break;
    }
    Spawn(round>=3&&j==0?3:round>1&&j%5==1?2:1,p);
   }
   quota-=n;spawnT=5.15f;
 }
 void Draft(){
   if(InCourt){CourtRest(round+1);return;}
   mode=Mode.Pick;ClearFX();PrepareDrop();Play("Choose");
 }
 void Pick(int n){
   if(mode!=Mode.Pick||!ClaimDrop(n))return;
   Play("Choose",.82f,1.22f);
   ResetReward();Next();
 }
 void OnApplicationFocus(bool yes){
   _frameRate=default;
   if(!yes){_pouchDrag=-1;pendingClick=null;}
   if(!yes&&!auto&&mode==Mode.Fight&&!_elementPanel&&!_forgePanel)Pause();
 }
 void Pause(){if(role==2&&h.act==2)h.act=0;if(role==1&&h.act!=0&&!h.fired)h.act=0;mode=Mode.Pause;bufTime=0;}
 bool Key(KeyCode k)=>_auditWorld&&_auditTap.HasValue?_auditTap.Value==k:Input.GetKeyDown(k);
 bool Down(KeyCode k)=>Input.GetKey(k);
 float FrameStep=>Time.captureDeltaTime>0?Time.captureDeltaTime:Time.unscaledDeltaTime;
 void Update(){
   if(_graphicsPending)ApplyGraphics();
   if(!auto&&!Application.isBatchMode)MonitorDisplayMode();
   if(_auditWorld)return;
   if(_showFps)_frameRate.Sample(Time.unscaledDeltaTime);
   float dt=Min(FrameStep,.05f);clock+=dt;
   SoundStep(dt);
   if(_inRoom){CoopUpdate(dt);return;}
   if(!auto&&DawnStudyKeys())return;
   if(!auto&&!_portOpen&&mode==Mode.Title&&_overlay==Overlay.None){
     if(Key(KeyCode.F1)){DawnTrain();return;}
     if(Key(KeyCode.F5)){OpenRescuePractice();return;}
     if(Key(KeyCode.F9)){CoopOpen();return;}
   }
   if(!auto&&(_forgeReview&&ForgeInput()||ElemInput()))return;
   var beforeMenu=mode;
   MenuInput();
   // Enter deploys the hero or resumes a pause. Skipping the stall
   // always takes a separate press.
   if(InCourt&&mode==Mode.Fight&&beforeMenu!=Mode.Fight)return;
   if(mode==Mode.Title||mode==Mode.Help)ShowHero();
   if(mode==Mode.Roster){StageRoster();return;}
  if(mode==Mode.Pick){
    if(!auto&&Application.isFocused){
      ApproachDrop(dt,WalkKeys());
      if(Key(KeyCode.F))InteractDrop();
    }
    View(dt);h.rig.Pose(h,clock);DrawFX(dt);return;
  }
  if(mode==Mode.Fight){
    if(auto){if(finale<=0)Bot();dt=1/60f;}
    else if(wild!=null){
      bool hadPanel=WildModal;
      int cmd=WildInput();if(cmd!=0)WildCommand(0,cmd,wildPoint);
      if(hadPanel&&!WildModal){_menuLeftHeld=Input.GetMouseButton(0);_attackPressed=mouseAim=false;}
      if(WildModal)ApplyCombat(default);else Controls();
      if(WildModal){WildView(dt);h.rig.Pose(h,timer,high?highAge:-1);DrawFX(0);return;}
    }else if(InCourt&&CourtFrame(dt))return;
      else Controls();
    if(mode==Mode.Fight){
     if(hold>0){hold-=dt;dt*=.12f;}
     float left=dt;
     while(left>0&&mode==Mode.Fight){float s=Min(left,1/80f);Sim(s);left-=s;}
     if(h!=null){
      if(wild!=null)WildView(dt);else View(dt);h.rig.Pose(h,timer,high?highAge:-1);foreach(var e in mob)if(e.wait<=0)e.rig.Pose(e,timer);
      DrawFX(dt);
     }
    }
   }
 }
 void View(float dt){
   float ar=cam.aspect,limit=Min(8.1f,14.4f/ar);
   float half=Min(limit,Max(5.02f,(boss!=null?7.55f:6.48f)*zoom+Max(0,1.66f-ar)*2.2f));
   if(mode==Mode.Pick)half=Max(half,Min(limit,7.5f));
   bool shopping=InCourt&&_courtMarket.rest;
   if(shopping)half=Min(limit,7.95f);
   cam.orthographicSize=half-shakeZoom*shakeGain;
   V desire=(h.act==6?omniCenter:h.p)*.91f+(boss==null?V.zero:(boss.p-h.p)*.26f);
   float dx=Max(0,14.4f-half*ar),dz=Max(0,(8.1f-half)/sy);
   desire.x=Clamp(desire.x,-dx,dx);desire.z=Clamp(desire.z+.48f,-dz,dz);
   if(shopping){
     // Keep the stall centered while browsing. At extreme aspect ratios
     // allow just enough camera travel to follow a departing shopper.
     desire.x=Clamp(h.p.x-Clamp(h.p.x,-half*ar*.68f,half*ar*.68f),-dx,dx);
     desire.z=Clamp(h.p.z-Clamp(h.p.z,-half*.75f,half*.75f),-dz,dz);
   }
   focus=V.Lerp(focus,desire,1-Exp(-10*dt));
   focus.x=Clamp(focus.x,-dx,dx);focus.z=Clamp(focus.z,-dz,dz);
   V j=Dir(87*clock)*shake*shakeGain;
   cam.transform.position=focus+j-cam.transform.forward*37;
   Shader.SetGlobalVector("_Flare",new Vector4(floc.x,1.71f,floc.z,flare));Shader.SetGlobalColor("_Torch",fcolor);
 }
 V Pointer(){
   return GroundPointer42(Input.mousePosition);
 }
 V GroundPointer42(V pixel){
   Ray r;
   if(wild!=null&&!cam.orthographic){
      // Construct the long-lens ray in view space. Subtracting two near-plane
      // points in world space loses precision at distant parts of the island.
      V viewport=cam.ScreenToViewportPoint(pixel);
      float half=Tan(cam.fieldOfView*.5f*Deg2Rad);
      V d=new V((viewport.x*2-1)*half*cam.aspect,(viewport.y*2-1)*half,1);
      r=new Ray(cam.transform.position,cam.transform.TransformDirection(d));
   }else r=cam.ScreenPointToRay(pixel);
   V p=r.origin-r.direction*(r.origin.y/r.direction.y);p.y=0;
   if(wild==null||p.x> -8||p.x< -137||p.z< -160||p.z>42)return p;
   // Pick the first visible crossing. Refine along the same ray for either lens.
   V step=r.direction/r.direction.y;step.y=0;
   const float stride=.125f;
   for(float y=3.125f;y>=0;y-=stride){
      if(Floor41(p+step*y)<y)continue;
      float lo=y,hi=y+stride;
      for(int j=0;j<9;j++){
          float m=(lo+hi)*.5f;
          if(Floor41(p+step*m)<m)hi=m;else lo=m;
      }
      return p+step*lo;
   }
   return p;
 }
 bool _menuLeftHeld,_attackPressed;
 void ReadLeftButton(bool held,bool pressed){
   // Sample before MenuInput can switch to Fight. A new press is valid even
   // when its preceding release fell between two Update calls.
   if(mode!=Mode.Fight)_menuLeftHeld=held||pressed;
   else if(!held||pressed)_menuLeftHeld=false;
   bool combat=mode==Mode.Fight&&!_menuLeftHeld;
   _attackPressed=combat&&pressed;
   mouseAim=combat&&(held||(role!=1&&pressed));
 }
 void Controls(){
   zoom=Clamp(zoom-Input.mouseScrollDelta.y*.06f,.78f,1.36f);
   var input=SampleCombat(mouseAim,_attackPressed);
   ApplyCombat(input);
 }
 // Both local play and the host consume the same held buttons, press edges and world-space cursor.
 struct CombatInput {
   internal const int Fire=16,Skill=32,Roll=64,Ultra=128,LeftMouse=256,Right=512,Interact=1024;
   public int keys,pressed;
   public V point;
 }
 int WalkKeys(){
   int keys=0;
   if(Down(KeyCode.A))keys|=1;if(Down(KeyCode.D))keys|=2;
   if(Down(KeyCode.W))keys|=4;if(Down(KeyCode.S))keys|=8;
   return keys;
 }
 static V WalkDirection(int keys)=>new V(((keys&2)>0?1:0)-((keys&1)>0?1:0),0,((keys&4)>0?1:0)-((keys&8)>0?1:0)).normalized;
 CombatInput SampleCombat(bool left,bool down){
   int keys=WalkKeys(),pressed=0;
   void Button(int bit,bool held,bool edge){if(held)keys|=bit;if(edge)pressed|=bit;}
   Button(CombatInput.Fire,Down(KeyCode.Q)||Down(KeyCode.J),Key(KeyCode.Q)||Key(KeyCode.J));
   Button(CombatInput.Skill,Down(KeyCode.E),Key(KeyCode.E));
   Button(CombatInput.Roll,Down(KeyCode.Space),Key(KeyCode.Space));
   Button(CombatInput.Ultra,Down(KeyCode.R),Key(KeyCode.R));
   Button(CombatInput.LeftMouse,left,down);
   Button(CombatInput.Right,Input.GetMouseButton(1),Input.GetMouseButtonDown(1));
   return new CombatInput{keys=keys,pressed=pressed,point=Pointer()};
 }
 void ApplyCombat(CombatInput input){
   int keys=input.keys,edge=input.pressed;
   walk=WalkDirection(keys);
   mouseWorld=input.point;
   _attackPressed=(edge&CombatInput.LeftMouse)!=0;
   mouseAim=(keys&CombatInput.LeftMouse)!=0||(_attackPressed&&role!=1);
   bool held=(keys&CombatInput.Fire)!=0||mouseAim;
   bool pressed=(edge&(CombatInput.LeftMouse|CombatInput.Fire))!=0;
   bool dash=(edge&CombatInput.Roll)!=0,ult=(edge&CombatInput.Ultra)!=0,skill=(edge&(CombatInput.Skill|CombatInput.Right))!=0;
   if(_forgeActive)ForgeActions(input,held,pressed,ref skill,ref dash);
   if(role==1){
     BowButton(mouseAim,(keys&CombatInput.Fire)!=0,_attackPressed,(edge&CombatInput.Fire)!=0);
     RainButton((keys&CombatInput.Right)!=0,(keys&CombatInput.Skill)!=0,(edge&CombatInput.Right)!=0,(edge&CombatInput.Skill)!=0,!dash&&!ult);
     if(dash)Queue(7);else if(ult)Queue(6);
     return;
   }
   if(role==2)hammerHeld=held;
   if(dash)Queue(7);
   else if(ult)Queue(6);
   else if(skill)Queue(5);
   else if(role==2&&Has("H03")&&hammerState==0){
     // A new hold can begin in the backswing. Let the held input start winding
     // once free, but never turn a released, early click into a second swing.
     if(pressed||Art("hq2")&&held&&h.act==0&&h.dash<=0&&bufTime<=0)Queue(1);
   }
   else TwinInput(held||pressed,pressed);
 }
 bool _repeatTwin;
 void TwinInput(bool held,bool pressed){
   // Releasing a held attack drops only its automatic repeat. Keep a
   // deliberate tap buffered during recovery, even after key-up.
   if(buffer==1&&_repeatTwin&&(!held||pressed))bufTime=0;
   if(role==0)held=pressed||held&&(DawnAutoBlade||_forgeActive&&!Has("J03"));
   if(!held||bufTime>0)return;
   Queue(1);
   _repeatTwin=!pressed;
 }
 void Queue(int action){
   if(DawnRecast(action))return;
   if(h.act==6||role==2&&h.act==3)return;
   if(role==2&&action==5&&hammerState!=0){
     if(hammerState==1||hammerState==2)catchRequested=true;
     return;
   }
   if(action==6&&role==1&&high)return;
   if(action==6&&role==0&&zone!=null)return;
   if(action==6&&spirit<100)return;
   if(role==0&&zone!=null&&(action==1||action==7))return;
   if(role==0&&h.act==1&&h.jump&&strikeIndex==0&&action!=1&&action!=6&&!(_forgeActive&&action==7))return;
   if(role==1&&action==1){
     if(h.act==0||h.act==5||h.fired)Nock(false,true);
     return;
   }
   if(role==2&&action==1&&h.act==2)return;
   if(action==1&&h.act!=0){
     if(h.act!=1)return;
     if(role!=0&&h.phase<.64f)return;
     if(role==0&&strikeIndex==0&&(!LightCut||h.phase<h.release*.6f))return;
   }
   if(role==1&&action==5&&buffer==7&&bufTime>0)return;
   if(action==5&&(cd[1]>.22f||h.act==5)||action==7&&cd[3]>.18f)return;
   // A tap may be released before the current swing or dodge finishes.
   if(action==1){
     _queuedTwinManual=mouseAim;
     _queuedTwinPoint=mouseWorld;
   }
   if(role==2&&action==5&&!Has("H06")&&!auto){
     V aim=mouseWorld-h.p;aim.y=0;
     _queuedSpinDir=aim.sqrMagnitude>.02f?aim.normalized:h.d;
   }
   buffer=action;bufTime=action==1?.23f:.52f;
   if(role==2&&action==1)bufTime=Max(.26f,h.act==1?(1-h.phase)*h.duration+.04f:0);
   if(role==0&&action==1&&h.act==1)bufTime=Max(bufTime,(chainAt-h.phase)*h.duration+.05f);
 }
 Unit Nearest(V p){
  Unit a=null;float d=1000;foreach(var e in mob)if(e.hp>0&&e.wait<=0){float m=Dist(p,e.p);if(m<d&&(wild==null||!WildBlocked(p,e.p))){d=m;a=e;}}return a;
 }
 void Hit(Unit e,int n,int source,V from,float push,bool secondHit=false,bool critical=false,bool heavy=false,Volley volley=null,TickKind tick=TickKind.None){
   if(e.hp<=0||e.wait>0)return;
   if(e.hurt<=0||secondHit){
    Spray(e.p+Y*e.size,source==2?jade:source==1?fire:gold,7,3.18f);
    // Hammer contact audio is played once per landed damage beat, not per enemy.
    if(lastHit<=0&&!(role==2&&source==0)){
      // Audio variations do not affect expedition outcomes.
      int take=source==0?FxTake(2):0;
      float tilt=FxSample(.92f,1.19f);
      if(source<3&&tick==TickKind.None&&role!=2){
        string contact=role==1?"ArrowHit":take==0?"Cut0":"Cut1";
        PlayFrom(contact,e.p,critical||heavy?.66f:.50f,Clamp(tilt,.92f,1.08f));
      }
      lastHit=.07f;
    }
   }
   if(wild!=null&&wild.ward>0&&e.wildSite>=WildFirst&&e.wildLead&&n>0)
     n=Max(1,RoundToInt(n*(1-wild.tuning.wardReductionPercent*.01f)));
   if(wild!=null&&e.wildOpening>0&&n>0)
     n+=RoundToInt(n*OpeningBonus(e)*.01f);
   int dealt=Min(n,CeilToInt(e.hp));
   if(_forgeActive&&!_forgeBurst&&_forgeMarks.TryGetValue(e,out int sum))_forgeMarks[e]=sum+dealt;
   hits[source]++;amount[source]+=dealt;e.hp-=n;e.hurt=.112f;
   if(e.kind<=2&&source!=3&&!(_forgeActive&&_forgeSealed.Contains(e))){e.stun=Max(e.stun,.234f);e.act=0;e.v+=(e.p-from).normalized*push;}
   if(source==0&&role!=1&&!secondHit){hold=Max(hold,role==2?.051f:second?.035f:.018f);shake=Max(shake,role==2?.098f:second?.067f:.032f);}
   if(e.hp<=0){
    if(_forgeActive&&!_forgeBurst){_forgeSealed.Remove(e);_forgeMarks.Remove(e);}
    if(_inRoom)e.finisher=this;
    if(role==2&&source==0&&e.kind<=2)e.deathPush=push;
    kills++;waveKills++;chain++;burstTime=2.55f;best=Max(best,chain);h.hp=Min(h.max,h.hp+(e.vanguard?.25f:1.1f));
    if(wild!=null&&CanSweep(e))e.deathPush=Max(e.deathPush,role==2?12f:6.2f);
    Spray(e.p+Y*.58f,fire,13,4.2f);Rocks(e.p,.64f,7);Stain(e.p,.62f);
   }
   DamageText(e,dealt,source,secondHit,critical,heavy,volley,tick);
   if(wild!=null&&e.hp<=0&&source<3&&tick==TickKind.None&&CanSweep(e))WildCarryThrough(e,n);
 }
 float lastHit;
 void PlayDash(){
   h.dodgeCueArmed=true;
   Play("Dash",.54f);
 }
 void Hurt(float n,V from){
   // Multiple attacks can overlap in one roll. Only its own invulnerability
   // window (including the 90 ms tail) earns a single audible near miss.
   if(h.dodgeCueArmed&&h.hp>0&&n>0&&h.iframe>0&&h.dash>-.09f&&Abs(h.iframe-h.dash-.09f)<.001f){
     h.dodgeCueArmed=false;
     PortDodge();
     Play("Perfect",.74f);
   }
   if(h.iframe>0||h.hp<=0)return;
   if(Mitigate(ref n))return;
   if(Ft(1,"JE2B")&&zone!=null&&n>0&&timer>=_forgeCounterAt){
     _forgeCounterAt=timer+1;_forgeCounter=true;Ring(h.p,.85f,jade,.24f);
   }
   if(_elementsActive)ElemWound(n);
   h.hp-=n;h.iframe=.54f;h.hurt=.16f;hitred=.39f;shake=.13f;
   if(!(timer<steadyUntil||zone!=null&&Has("J22")))h.p=ClampArena(h.p+(h.p-from).normalized*.21f);Play("Break",.74f);
   Popup(h.p+Y*2.39f,"–"+CeilToInt(n),danger,true);Spray(h.p+Y,fire,14,4.7f);
 }
 void Enemy(Unit e,float dt){
   if(e.wait>0){e.wait-=dt;if(e.wait<=0)e.rig.root.gameObject.SetActive(true);return;}
   if(!_inRoom&&TickStatus(e,dt))return;
   if(_forgeActive&&_forgeSealed.Contains(e)){e.hurt=Max(0,e.hurt-dt);e.run=0;return;}
   e.Tick(dt,_inRoom?TeamScale:1);
   if(e.freeze>0){if(e.freeze<=dt)Thaw(e);else e.freeze-=dt;e.Walk(dt,V.zero);return;}
   var cfg=enemies[e.kind];
   V d=V.zero;float dist=float.MaxValue,slow=1;
   for(int i=0;i<TargetCount;i++){
     var c=Living(i);if(c==null)continue;
     if(_inRoom)e.state=_ailments[i,e.foeIndex];
     slow=Min(slow,c.SlowFactor(e)*c.QuakeSpeed(e));
     if(c._elementsActive)slow=Min(slow,c.ElemSlow(e));
     V offset=c.h.p-e.p;if(offset.magnitude<dist){dist=offset.magnitude;d=offset;}
   }
   if(dist==float.MaxValue)return;
   V dir=dist>.01f?d/dist:e.d;
   bool king=e.kind==4,big=e.kind>=3,mage=e.kind==2;
   if(king&&!e.enraged&&e.hp<=e.max*.5f){
    e.enraged=true;e.act=0;e.cool=1;e.stun=.64f;Shader.SetGlobalFloat("_Night",1);
    if(wild==null)Tell("日蚀  ·  连续落锤",2,2.1f);Play("Far");Music("Pulse");Impact(e.p,sun,.2f);
    if(!_inRoom&&wild==null)for(int i=0;i<6;i++)Spawn(i%3==0?2:1,ClampArena(e.p+Dir(i*PI/3)*4.5f));
   }
   V speed=V.zero;
   if(e.stun<=0){
    if(e.act==0){
     e.d=PlanarTurn(e.d,dir,dt*8);
     float range=cfg.range;
     bool blocked=wild!=null&&(WildBlocked(e.p,e.p+d)||!mage&&PathBlocked41(e.p,e.p+d));
     bool rush=wild!=null&&WildCanRush(e,dist);
     if(e.cool<=0&&!blocked&&(dist<range||king||rush)){
      e.d=dir;e.target=e.p+d;if(wild!=null)e.target=WildImpactPoint(e,e.target);e.move=king?(dist>5.7f?1:e.cycle++%(e.enraged?4:3)):0;
      if(rush){e.move=1;e.wildRushed=true;}
      float len=e.enraged?cfg.wind*(1.29f/1.69f):cfg.wind;
      e.Start(big&&e.move!=1?5:1,len);
      if(big)PlayFrom("Charge",e.p,.57f,king?.76f:.93f);
     }else if(blocked||dist>range*.81f)speed=(blocked?WildApproach(e.p,e.p+d):dir)*e.speed*(e.enraged?1.46f:1);
     else if(mage&&dist<4)speed=-dir*1.82f;
     if(mage&&e.wildSite==13&&Floor41(e.p)>2.35f&&!blocked&&dist>4)speed=V.zero;
    }else{
     if(e.move==1&&e.phase>.42f&&!e.fired){
       V next=V.Lerp(e.origin,e.target,Seg(e.phase,.42f,.62f));
       if(!OnIce(next))e.p=next;else if(wild!=null)e.target=e.p;
     }
     if(!e.fired&&e.phase>=ImpactTime(e)){
      e.fired=true;
      for(int i=0;i<TargetCount;i++){
       var c=Living(i);if(c==null)continue;
       if(_inRoom)_party.Activate(i);
       c.Discharge(e);
      }
      if(e.hp<=0)return;
      if(mage){
       jobs.Add(new Job{kind=3,elCaster=_elementsActive||Gear!=null?e:null,p=e.p+Y*.86f,d=e.d,delay=2.2f});PlayFrom("FoeBolt",e.p,.53f,.94f);
      }else if(big){
       float radius=ImpactRadius(e);
       V site=e.move==2?e.target:e.p;
       bool connected=Slam(site,radius,cfg.damage,false,e);
       if(!connected&&wild!=null&&WildPunishable(e))WildExpose(e);
       if(king&&(e.enraged||e.move==2)){
        for(int i=0;i<(e.move==3?8:4);i++)jobs.Add(new Job{kind=4,delay=.84f+i*.11f,p=ClampArena(site+Dir(i*PI/(e.move==3?4:2))*(e.move==3?5.6f:3.6f)),r=1.82f});
       }
      }else{
       PlayFrom("FoeSwipe",e.p,.41f,.96f+.035f*Sin(e.p.x));
       SwingAtParty(e,cfg.radius,e.vanguard?Max(1,RoundToInt(cfg.damage*.65f)):cfg.damage);
      }
     }
     if(e.phase>=1){e.cool=e.enraged?cfg.rest*(.53f/.86f):cfg.rest;e.act=0;}
    }
   }
   speed*=slow;
   e.Walk(dt,e.pulling||e.pushTime>0?V.zero:speed);e.p=ClampArena(e.p);
 }
 bool Slam(V p,float radius,int n,bool eruption=false,Unit attacker=null){
   if(_forgeActive)ForgeBuddyHit(p,radius,n);
   Impact(p,danger,.156f);Ring(p,radius,danger,.39f);Rocks(p,1.3f,13);
   if(eruption)PlayFrom("Rift",p,.51f,1.02f+.07f*Sin(p.x+p.z));
   else PlayFrom("FoeSlam",p,.74f,attacker?.kind==4?.86f:1.03f);
   bool connected=false;
   for(int i=0;i<TargetCount;i++){
     var c=Living(i);if(c==null||Dist(c.h.p,p)>=radius||wild!=null&&WildBlocked(p,c.h.p))continue;
     // Dodge protection outlasts the 0.235 s dash by 0.09 s. Unrelated
     // immunity (e.g. after taking damage) does not count as dodging.
     if(c.h.iframe<=0||c.h.dash<=-.09f)connected=true;
     else if(c.h.dodgeCueArmed&&Abs(c.h.iframe-c.h.dash-.09f)<.001f)WildNightCounter(attacker);
     EnemyHit(i,n,p,attacker!=null&&attacker.move!=2?attacker:null);
   }
   return connected;
 }
 void Sim(float dt){
   if(InCourt){if(_courtMarket.rest)return;DawnLandings(Market,dt);}
   if(wild!=null){WildStep(dt);if(mode!=Mode.Fight)return;}
   TickNumbers(dt);
   UpdateThrown(dt);
   if(finale>0){
     finale-=dt;timer+=dt*.28f;shake*=Exp(-dt*7);flash*=Exp(-dt*6);shakeZoom*=Exp(-dt*4);
     flare*=Exp(-dt*2);noticeT-=dt;h.iframe=0;h.hurt=0;
     Shader.SetGlobalFloat("_Night",Clamp01(finale));
     if(finale<=0)Finish(true);
     return;
   }
   timer+=dt;lastHit-=dt;noticeT-=dt;hitred-=dt;shake*=Exp(-11*dt);shakeZoom*=Exp(-9*dt);flash*=Exp(-11*dt);flare*=Exp(-5*dt);
   if((burstTime-=dt)<=0)chain=0;
   foreach(var target in mob)target.pulling=false;
   if(_forgeActive)ForgeBefore(dt);
   Player(dt);Spells(dt);
   if(_forgeActive)ForgeAfter(dt);
   if(_elementsActive)ElemStep(dt);
   for(int i=mob.Count-1;i>=0;i--){
    Unit e=mob[i];
    if(_dawnSchool){DawnDummy(e,dt);continue;}
    if(e.hp<=0){
      if(wild!=null)WildKill(e);
      OnFallen(e);
      mob.RemoveAt(i);
      if(e.launchDistance>0||e.deathPush>0)ThrowDefeated(e,h.p,e.deathPush);else e.rig.Dispose();
      continue;
    }
    if(practice){
      e.Tick(dt);e.p=ClampArena(e.p);e.hp=e.max;
      // Keep a landing from obscuring the target inside the player model.
      if(!e.pulling&&h.act!=6&&!(h.act==1&&h.jump&&strikeIndex==0)&&zone==null&&Dist(h.p,e.p)<.9f){
        V away=e.p-h.p;
        e.p=ClampArena(e.p+(away.sqrMagnitude<.0001f?h.d:away.normalized)*dt*4);
      }
      if(e==movingTarget){
        if(e.p.z>=3.4f)patrolDir=-1;
        if(e.p.z<=-3.4f)patrolDir=1;
        e.d=Z*patrolDir;
        e.Walk(dt,e.pulling||e.pushTime>0||e.stun>0?V.zero:e.d*(2.4f*QuakeSpeed(e)));
        continue;
      }
      e.d=(h.p-e.p).normalized;
      if(e.d.sqrMagnitude<.001f)e.d=Z;
      continue;
    }
    if(wild!=null&&WildLeash(e,dt))continue;
    V before=e.p;Enemy(e,dt);
    if(_forgeActive&&_forgeSealed.Contains(e))continue;
    // A grounded boss can approach the rim, but cannot dash across it.
    if(e.kind==4&&role==1&&high&&InsideHigh(e.p)&&!InsideHigh(before))e.p=before;
    if(e.wait>0)continue;
    for(int j=0;j<i;j++){
     Unit other=mob[j];if(_forgeActive&&_forgeSealed.Contains(other))continue;
     V v=e.p-other.p;float gap=.32f*(other.size+e.size),d=v.magnitude;
     if(d<gap&&!(e.pulling&&other.pulling)){V move=v.normalized*Min((gap-d)*.45f,dt*2.6f);if(e.kind!=4)e.p+=move;if(other.kind!=4)other.p-=move;}
    }
    V off=e.p-h.p;
    if(!e.pulling&&h.act!=6&&h.dash<=0&&off.magnitude<.49f*(1+e.size)){
     if(e.kind<4)e.p+=off.normalized*dt*3.9f;else if(!(zone!=null&&Has("J22")))h.p=ClampArena(h.p-off.normalized*dt*4.1f);
    }
   }
   if(role==1&&high){if(!InsideHigh(h.p))EndHigh();else GuardHigh();}
   if(wild!=null){if(_dawnSchool)h.hp=Max(1,h.hp);else if(h.hp<=0)Finish(false);return;}
   if(boss!=null&&boss.hp<=0){
     fallen=boss.p;finale=1.52f;hold=0;h.iframe=2;h.act=0;h.run=0;h.dash=0;
     foreach(var enemy in mob)enemy.rig.Dispose();mob.Clear();jobs.Clear();StopBlade();
     Impact(fallen,gold,.29f);Rocks(fallen,1.8f,36);Ring(fallen,8.9f,gold,1.32f);Ring(fallen,5.35f,fire,1.1f);
     Add(8,fallen,.92f,5.6f,gold);Spray(fallen+Y*1.7f,gold,86,7.38f);Play("Far",1,.8f);Play("Shatter0");
     Tell("铸钟之王已陨落",2,1.5f);return;
   }
   if(h.hp<=0){Finish(false);return;}
   if(quota>0&&((spawnT-=dt)<=0||mob.Count<=3))Reinforce();
   if(!practice&&quota==0&&mob.Count==0&&round<5&&(delay+=dt)>.8f)Draft();
 }
 void Finish(bool win){
    if(wild!=null)PortObserve(true,win);
    mode=win?Mode.Won:Mode.Lost;Play(win?"Choose":"Fall");Music("Title");pickTime=Time.realtimeSinceStartup;
 }
}
