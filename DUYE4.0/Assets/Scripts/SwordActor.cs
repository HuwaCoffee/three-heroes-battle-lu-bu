using UnityEngine;
using System.Linq;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class Ash {
 sealed partial class SwordActor {
   static readonly string[] Paths={"idle_aggressive","run_run","attack_anim","attack2_anim","attack_spin_cast","attack_spin_anim","attack_omni_cast","omni_anim","attack_crit_anim"};
   static readonly string[][] Clips={Paths,
     new[]{"idle_anim","run_anim","attack01_anim","attack_frost_arrow_anim","cast_multishot","cast2_silence_anim"},
     new[]{"dawnbreaker_idle_aggressive","dawnbreaker_run_aggressive","dawnbreaker_attack_overhead_right",
       "dawnbreaker_fire_wreath_cast","dawnbreaker_fire_wreath","dawnbreaker_fire_wreath_recover",
       "dawnbreaker_ultimate_cast","dawnbreaker_ultimate_landing","dawnbreaker_attack_slice_right"}};
   static readonly string[] Models={"Juggernaut","Cast/drow","Cast/dawnbreaker"};
   static readonly bool?[] _ready=new bool?[3];
   static string Folder(int id)=>id==0?"Motions/":Models[id]+"/";
   public static bool Available(int id)=>_ready[id]??=Resources.Load<GameObject>(Models[id])!=null&&Clips[id].All(s=>Resources.Load<AnimationClip>(Folder(id)+s)!=null);
   public static bool Ready=>Available(0);
   readonly int _role;
   float BaseScale=>_role==2?1.29f:1.48f;
   Transform top,bottom,nock,bow,spine;
   Mesh cord;
   Material line;
   readonly V[] pts=new V[14];
   SkinnedMeshRenderer weapon;
   readonly TwilightAppearance _variant;
   Transform hammerModel;
   Mesh hammerMesh;
   Q weaponRotation;
   Transform[] arms,elbows,hands;
   public void Recall(){
     if(_variant)_variant.SetFlight(false);
     else if(weapon)weapon.enabled=true;
     if(hammerModel)hammerModel.gameObject.SetActive(false);
   }
   public void FlyHammer(V p,bool planted,float t){
     if(_variant){
       var activeHammer=_variant.HeldHammer;
       if(weapon!=activeHammer){
         if(hammerModel)Destroy(hammerModel.gameObject);
         if(hammerMesh)Destroy(hammerMesh);
         hammerModel=null;
         weapon=activeHammer;
       }
       _variant.SetFlight(true);
     }
     if(!weapon)return;
     if(!hammerModel){
       hammerMesh=new Mesh();
       weapon.BakeMesh(hammerMesh);
       V[] vertices=hammerMesh.vertices;V center=hammerMesh.bounds.center;
       for(int i=0;i<vertices.Length;i++)vertices[i]-=center;
       hammerMesh.vertices=vertices;hammerMesh.RecalculateBounds();
       var go=new GameObject("Flying hammer",typeof(MeshFilter),typeof(MeshRenderer));
       go.GetComponent<MeshFilter>().sharedMesh=hammerMesh;
       go.GetComponent<MeshRenderer>().sharedMaterials=weapon.sharedMaterials;
       hammerModel=go.transform;hammerModel.localScale=weapon.transform.lossyScale;
       weaponRotation=weapon.transform.rotation;
     }
     weapon.enabled=false;hammerModel.gameObject.SetActive(true);
     hammerModel.SetPositionAndRotation(Surface41(p)+V.up*(planted?.75f:1.24f),Q.AngleAxis(planted?30:t*720,V.forward)*weaponRotation);
   }
   void PunchPose(Unit u){
     float f=u.act==1&&u.punch?u.phase:0;
     bool right=u.reverse;
     float reach=f<u.release?f/Max(.01f,u.release):1-(f-u.release)/.44f;
     for(int i=0;i<2;i++){
       float k=(i==1)==right?SmoothStep(0,1,Clamp01(reach)):0;
       V side=root.right*(i==1?1:-1);
       V a=root.forward*Lerp(.16f,1,k)+side*.16f-V.up*Lerp(.85f,.08f,k);
       V b=root.forward+V.up*Lerp(.79f,.06f,k)-side*.19f;
       arms[i].rotation=Q.FromToRotation(elbows[i].position-arms[i].position,a)*arms[i].rotation;
       elbows[i].rotation=Q.FromToRotation(hands[i].position-elbows[i].position,b)*elbows[i].rotation;
     }
   }
   public void Release(){
     // A practice restart may render the next party before Unity processes Destroy.
     root.gameObject.SetActive(false);
     if(hammerModel){hammerModel.gameObject.SetActive(false);Destroy(hammerModel.gameObject);}
     if(hammerMesh)Destroy(hammerMesh);if(cord)Destroy(cord);if(line)Destroy(line);Destroy(root.gameObject);
   }
   public Transform root;
   public V guard,tip;
   readonly Transform _blade;
   readonly Transform _pelvis;
   readonly float _runOriginZ;
   readonly V _jumpAnchor;
   // run_run advances 2.5 local units in one complete left/right stride.
   const float RunStride=2.5f;
   V _lastPosition;
   float _stridePhase;
   readonly V _point;
   readonly AnimationClip[] _motion;
   readonly Transform[] _bones;
   readonly Transform[] _legs;
   readonly Q[] _stride;
   float _strideWeight;
   readonly Q[] _rot;
   readonly V[] _pos;
   int _state=-1;
   float _fade;
   public SwordActor(int id=0){
     _role=id;
     var model=Resources.Load<GameObject>(id==0?"CrimsonOni":id==1?"Solstice":"Nightfall");
     root=Instantiate(model?model:Resources.Load<GameObject>(Models[id])).transform;
     var animator=root.gameObject.AddComponent<Animator>();
     animator.applyRootMotion=false;
     animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
     root.localScale=V.one*BaseScale;
     _bones=root.GetComponentsInChildren<Transform>();
     _rot=new Q[_bones.Length];_pos=new V[_bones.Length];
     if(id==1){
     Transform B(string s)=>_bones.First(t=>t.name==s);
     _legs=new[]{B("thigh_L"),B("thigh_R")}.SelectMany(t=>t.GetComponentsInChildren<Transform>()).ToArray();
     _stride=new Q[_legs.Length];
     top=B("Bow3_0_A_R");bottom=B("Bow2_0_A_L");nock=B("attach_bone");bow=B("Bow1_0");spine=B("spine2");

     var g=_stringObject=new GameObject("String",typeof(MeshFilter),typeof(MeshRenderer));g.transform.SetParent(root,false);
     cord=new Mesh();cord.MarkDynamic();cord.vertices=pts;
     cord.triangles=new[]{0,1,2,2,1,3,2,3,4,4,3,5,6,7,8,8,7,9,10,11,12,10,12,13,10,13,11};
     line=new Material(Resources.Load<Shader>("Bowstring"));g.GetComponent<MeshFilter>().sharedMesh=cord;g.GetComponent<MeshRenderer>().sharedMaterial=line;
       _blade=bow;
     }else if(id==2){
       _blade=_bones.First(b=>b.name=="weapon_end");
       _variant=root.GetComponent<TwilightAppearance>();
       weapon=_variant?_variant.HeldHammer:root.GetComponentsInChildren<SkinnedMeshRenderer>().First(b=>b.name=="dawnbreaker_weapon");
       Transform[] Pair(string bone)=>new[]{"_L","_R"}.Select(side=>_bones.First(b=>b.name==bone+side)).ToArray();
       arms=Pair("arm_upper");elbows=Pair("arm_lower");hands=Pair("hand");
     }else{
     _blade=_bones.First(b=>b.name=="sword_1");
     var mesh=root.GetComponentsInChildren<SkinnedMeshRenderer>().First(b=>b.name=="juggernaut_weapon");
     var bind=mesh.sharedMesh.bindposes[0];
     foreach(V vertex in mesh.sharedMesh.vertices){
       V p=bind.MultiplyPoint3x4(vertex);
       if(p.sqrMagnitude>_point.sqrMagnitude)_point=p;
     }
     }
     _motion=Clips[id]
       .Select(s=>Resources.Load<AnimationClip>(Folder(id)+s)).ToArray();
     if(_motion.Any(c=>!c)||id==0&&_point.magnitude<.3f)throw new System.Exception("Sword rig missing motion or blade tip");
     _pelvis=root.Find(id==2?"pelvis":"root");
     _crawl=new CrawlSkeleton(_bones,_pelvis,_role);
     if(id==0){
       _motion[8].SampleAnimation(root.gameObject,0);
       _jumpAnchor=_pelvis.localPosition;
     }
     _motion[1].SampleAnimation(root.gameObject,0);
     _runOriginZ=_pelvis.localPosition.z;
   }
 void StringPose(){
   V Local(Transform t)=>root.InverseTransformPoint(t.position);
   V a=Local(top),b=Local(bottom),n=Local(nock),h=Local(bow);
   V direction=(h-n).normalized,side=V.Cross((a-b).normalized,direction).normalized;
   V w=side*.0024f;
   pts[0]=a+w;pts[1]=a-w;pts[2]=n+w;pts[3]=n-w;pts[4]=b+w;pts[5]=b-w;
   float draw=SmoothStep(0,1,((h-n).magnitude-.245f)/.075f);
   V end=n+direction*.84f*draw;
   V thick=(a-b).normalized*.004f*draw;
   pts[6]=n+thick;pts[7]=n-thick;pts[8]=end+thick;pts[9]=end-thick;
   pts[10]=end+direction*.075f*draw;pts[11]=end+thick*4;pts[12]=end-thick*4+w*5*draw;pts[13]=end-thick*4-w*5*draw;
   cord.vertices=pts;cord.RecalculateBounds();
 }
   public void Idle(float t)=>Sample(0,t%_motion[0].length,.1f);
   // Roster rigs only. Blend a weapon pose over the live idle, without starting a combat action.
   public void Present(float t,float age,float focus,bool lobby){
     // Leave room for the raised hammer and the additional player labels in a party.
     float scale=_role==2?(lobby?.90f:.95f):_role==0?(lobby?1.01f:1.07f):1.16f;
     root.localScale=V.one*BaseScale*Lerp(.77f,scale,focus);
     Idle(t);
     float intensity=lobby?1:focus;
     var clip=_motion[_role==0?3:2];
     bool hammer=_role==2;
     float release=hammer?clip.length:.80f;
     float blendOut=hammer?.16f:.38f;
     if(age>=release+blendOut||intensity<=0)return;
     float weight=intensity*SmoothStep(0,1,age/(hammer?.09f:.29f))*SmoothStep(1,0,(age-release)/blendOut);
     for(int i=1;i<_bones.Length;i++){
       _pos[i]=_bones[i].localPosition;_rot[i]=_bones[i].localRotation;
     }
     // Play the entire overhead swing at its authored speed before easing back to idle.
     float seconds=Min(age,clip.length);
     if(_role==1)seconds=clip.length*.414f*SmoothStep(0,1,age/.52f)*SmoothStep(1,0,(age-.75f)/.41f);
     if(_role==0)seconds=clip.length*(Lerp(.27f,.316f,SmoothStep(0,1,age/.46f))+.44f*SmoothStep(0,1,(age-.61f)/.5f));
     clip.SampleAnimation(root.gameObject,seconds);
     for(int i=1;i<_bones.Length;i++){
       var b=_bones[i];
       b.SetLocalPositionAndRotation(V.Lerp(_pos[i],b.localPosition,weight),Q.Slerp(_rot[i],b.localRotation,weight));
     }
     if(cord)StringPose();
   }
   public void Pose(Unit u,float t,float dt,float iceAge){
     if(_state==Prone){
       _crawl.UnhideWeapon();
       if(cord)_stringObject.SetActive(true);
       _lastPosition=u.p;dt=1f/60;
     }
     V step=u.p-_lastPosition;
     float travel=dt>0&&_state>=0?step.magnitude:0;
     _lastPosition=u.p;
     float elapsed=u.phase*u.duration;
     int state=0;float s=t%_motion[0].length,rainYaw=0;
     if(_role==1&&u.act!=0){
       state=u.act==1?2:4;
       float sample=u.fired?Lerp(.477f,1,u.phase):Lerp(.07f,.428f,Sqrt(Clamp01(u.phase)));
       if(u.act==5){
         // The multishot clip reaches full extension at frame 4/20. Turn the torso only.
         if(!u.fired){
           sample=.2f*SmoothStep(0,1,u.phase);
           rainYaw=RainArc*.5f*SmoothStep(0,1,u.phase);
         }else{
           float sweep=Clamp01(u.phase/u.release),recover=InverseLerp(u.release,1,u.phase);
           sample=.2f+.44f*sweep+.36f*recover;
           rainYaw=RainArc*(.5f-sweep)*(1-SmoothStep(0,1,recover));
         }
       }
       s=sample*_motion[state].length;
       float direction=V.Dot(step,u.d)<0?-1:1;
       _stridePhase=Repeat(_stridePhase+direction*Min(travel,Max(0,dt)*8)/(2.86f*root.localScale.z),1);
       _strideWeight=MoveTowards(_strideWeight,travel>.0001f?u.run*.84f:0,Max(.001f,dt)*10);
     }else if(_role==2&&u.act!=0&&!u.recoverWalk){
       float phase=BracedPhase(u,t);
       if(u.act==1){
         state=u.punch?0:u.reverse?8:2;
         // On the 49-frame timeline, weapon_end crosses forward on slice frame 12 and overhead frame 13.
         float contact=u.reverse?12f/49:13f/49;
         phase=phase<u.release?Lerp(.2f*u.hammerCharge,contact,phase/u.release):Lerp(contact,1,(phase-u.release)/(1-u.release));
       }else if(u.act==2){state=u.reverse?8:2;phase=.2f*phase;}
       else if(u.act==3)state=1;
       else if(u.act==4)state=8;
       else if(u.act==5){
         // The first sweep is in the cast. The second sweep and slam share a 54-frame clip.
         const float spinStart=.303f, lift=.515f;
         state=phase<spinStart?3:phase<StarRecover?4:5;
         if(state==3){
           float wind=Clamp01(phase/StarFirst);
           phase=phase<StarFirst?.4f*wind*wind:Lerp(.4f,1,InverseLerp(StarFirst,spinStart,phase));
         }else if(state==4){
           phase=phase<StarSecond?Lerp(0,17f/54,InverseLerp(spinStart,StarSecond,phase)):
                 phase<lift?Lerp(17f/54,26f/54,InverseLerp(StarSecond,lift,phase)):
                 phase<StarSlam?Lerp(26f/54,46f/54,InverseLerp(lift,StarSlam,phase)):
                 Lerp(46f/54,1,InverseLerp(StarSlam,StarRecover,phase));
         }else phase=InverseLerp(StarRecover,1,phase);
       }else{
         // Reach the grounded pose on the damage beat, leaving the remaining frames to recover.
         const float descent=SunHit-.09f;
         state=phase<descent?6:7;
         phase=state==6?phase/descent*.52f:phase<SunHit?
           Lerp(0,.25f,InverseLerp(descent,SunHit,phase)):Lerp(.25f,1,InverseLerp(SunHit,1,phase));
       }
       s=Clamp01(phase)*_motion[state].length;
     }else if(u.act==1&&!u.recoverWalk){
       state=u.jump?8:u.reverse?3:2;
       float f=AttackPhase(BracedPhase(u,t),u.release,u.jump?11f/29:.36f);
       s=Min(1,f)*_motion[state].length;
     }else if(u.act==5){
       state=elapsed<SpinWind?4:5;
       s=state==4?elapsed/SpinWind*_motion[4].length:(elapsed-SpinWind)%_motion[5].length;
     }else if(u.act==6){
       state=elapsed<OmniWind?6:7;
       s=state==6?elapsed/OmniWind*_motion[6].length:Repeat((elapsed-OmniWind)/(Max(.01f,u.blink)*2),1)*_motion[7].length;
     }else if((u.run>0||u.dash>0)&&travel>.00001f){
       // Use actual displacement after the arena clamp. Keep short dashes
       // from fast-forwarding the feet through an entire stride.
       float stride=(_role==1?2.86f:_role==2?3.14f:RunStride)*root.localScale.z;
       float strideSpeed=_terrain!=null&&u.act==0&&u.dash<=0?10f:8f;
       _stridePhase=Repeat(_stridePhase+Min(travel,dt*strideSpeed)/stride,1);
       state=1;s=_stridePhase*_motion[1].length;
     }else if(_role==1&&iceAge>=0&&iceAge<_motion[5].length){
       // The cast is cosmetic. Moving or firing takes precedence immediately.
       state=5;s=iceAge;
     }
     Sample(state,s,dt,rainYaw);
     if(_role==2&&u.unarmed&&u.act!=4)PunchPose(u);
   }
   static float AttackPhase(float phase,float at,float hit){
     float release=Clamp(at,.01f,.99f);
     return phase<release?phase/release*hit:hit+(1-hit)*(phase-release)/(1-release);
   }
   float _fadeSpan=.057f;
   void Sample(int state,float seconds,float dt,float rainYaw=0){
     if(state!=_state){
       _fadeSpan=_state==Prone?.16f:.057f;
       _fade=_state==-1?0:state==5?.035f:_fadeSpan;
       for(int i=1;i<_bones.Length;i++){_pos[i]=_bones[i].localPosition;_rot[i]=_bones[i].localRotation;}
       _state=state;
     }
     bool striding=_role==1&&state>=2&&state!=5&&_strideWeight>0;
     if(striding){
       _motion[1].SampleAnimation(root.gameObject,_stridePhase*_motion[1].length);
       for(int i=0;i<_legs.Length;i++)_stride[i]=_legs[i].localRotation;
     }
     _motion[state].SampleAnimation(root.gameObject,seconds);
     if(striding)for(int i=0;i<_legs.Length;i++)_legs[i].localRotation=Q.Slerp(_legs[i].localRotation,_stride[i],_strideWeight);
     if(state==8&&_role==0){
       // Preserve the vertical arc without adding planar travel to the planted strike.
       _pelvis.localPosition=new V(_jumpAnchor.x,_pelvis.localPosition.y,_jumpAnchor.z);
     }
     if(state==1&&_role==0){
       // SampleAnimation writes the child bone even with applyRootMotion off.
       // Remove its forward travel before blending, retaining sway and lift.
       V hip=_pelvis.localPosition;
       hip.z=_runOriginZ;
       _pelvis.localPosition=hip;
     }
     if(_fade>0){
       _fade=Max(0,_fade-Max(.001f,dt));
       float f=SmoothStep(0,1,_fade/_fadeSpan);
       for(int i=1;i<_bones.Length;i++){
         var b=_bones[i];
         b.SetLocalPositionAndRotation(V.Lerp(b.localPosition,_pos[i],f),Q.Slerp(b.localRotation,_rot[i],f));
       }
     }
     if(rainYaw!=0)spine.rotation=Q.AngleAxis(rainYaw,V.up)*spine.rotation;
     if(cord)StringPose();
     guard=_role==1?nock.position:_blade.position;tip=_blade.TransformPoint(_point);
     // weapon_end is on the haft. The metal head is farther along weapon_0's local -X axis.
     if(_role==2)tip=_blade.parent.TransformPoint(-X*1.46f);
   }
 }
 SwordActor showcase;
 Unit standIn;
 void HideHero(){
   HideRoster();
   if(standIn!=null){standIn.rig.Dispose();standIn=null;}
   if(showcase!=null){showcase.Release();showcase=null;}
 }
 void ShowHero(){
   if(SwordActor.Available(role)){
     if(showcase==null)showcase=new SwordActor(role);
     var t=showcase.root;t.position=V.zero;t.rotation=Q.Euler(0,157+8*Sin(clock*.55f),0);
     showcase.Idle(clock);
   }else{
     if(standIn==null)standIn=new Unit(0,V.zero);
     standIn.d=Dir(2.8f);standIn.rig.Pose(standIn,clock);
   }
   bool group=mode==Mode.Title&&!_inRoom;
   for(int side=0;side<2;side++){
     int member=(role+1+side)%3;
     if(group&&lineup[member]==null&&SwordActor.Available(member)){
       lineup[member]=new SwordActor(member);
       lineup[member].root.localScale*=.80f;
     }
     var mate=lineup[member];if(mate==null)continue;
     mate.root.gameObject.SetActive(group);
     if(!group)continue;
     float sign=side==0?-1:1;
     mate.root.position=X*sign*1.39f+Z*1.04f;
     mate.root.rotation=Q.Euler(0,180-sign*31+Sin(clock*.62f+side)*5,0);
     mate.Idle(clock+side+.5f);
     dark.Disc(mate.root.position+Y*.018f,.88f,A(Color.black,.64f),true);
   }
   dark.Flush();
   cam.orthographicSize=2.22f*Max(1,1.65f/cam.aspect);cam.transform.rotation=Q.Euler(19,0,0);
   cam.transform.position=Y*1.04f-X*(cam.orthographicSize*cam.aspect*.35f)-cam.transform.forward*27;
   Shader.SetGlobalFloat("_Night",.79f);Shader.SetGlobalVector("_Flare",new Vector4(-.68f,1,1,1.4f));Shader.SetGlobalColor("_Torch",fire);
   glow.Halo(Y*.03f,1.66f,.015f,A(gold,.56f),0,2*PI,128);
   for(int j=0;j<12;j++)glow.Halo(Y*.032f,1.74f,.04f,A(gold,.61f),j*PI/6+.06f*clock,.36f,14);
   glow.Flush();
 }
}
