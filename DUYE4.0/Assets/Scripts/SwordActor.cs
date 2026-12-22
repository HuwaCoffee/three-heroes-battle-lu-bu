using UnityEngine;
using System.Linq;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class Ash {
 sealed class SwordActor {
   static readonly string[] Paths={"idle_aggressive","run_run","attack_anim","attack2_anim","attack_spin_cast","attack_spin_anim","attack_omni_cast","omni_anim"};
   static bool? _ready;
   public static bool Ready=>_ready??=Resources.Load<GameObject>("Juggernaut")!=null&&Paths.All(s=>Resources.Load<AnimationClip>("Motions/"+s)!=null);
   public Transform root;
   public V guard,tip;
   readonly Transform _blade;
   readonly Transform _pelvis;
   readonly float _runOriginZ;
   // run_run advances 2.5 local units in one complete left/right stride.
   const float RunStride=2.5f;
   V _lastPosition;
   float _stridePhase;
   readonly V _point;
   readonly AnimationClip[] _motion;
   readonly Transform[] _bones;
   readonly Q[] _rot;
   readonly V[] _pos;
   int _state=-1;
   float _fade;
   public SwordActor(){
     root=Instantiate(Resources.Load<GameObject>("Juggernaut")).transform;
     var animator=root.gameObject.AddComponent<Animator>();
     animator.applyRootMotion=false;
     animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
     root.localScale=V.one*1.48f;
     _bones=root.GetComponentsInChildren<Transform>();
     _rot=new Q[_bones.Length];_pos=new V[_bones.Length];
     _blade=_bones.First(b=>b.name=="sword_1");
     var mesh=root.GetComponentsInChildren<SkinnedMeshRenderer>().First(b=>b.name=="juggernaut_weapon");
     var bind=mesh.sharedMesh.bindposes[0];
     foreach(V vertex in mesh.sharedMesh.vertices){
       V p=bind.MultiplyPoint3x4(vertex);
       if(p.sqrMagnitude>_point.sqrMagnitude)_point=p;
     }
     _motion=Paths
       .Select(s=>Resources.Load<AnimationClip>("Motions/"+s)).ToArray();
     if(_motion.Any(c=>!c)||_point.magnitude<.3f)throw new System.Exception("Sword rig missing motion or blade tip");
     _pelvis=root.Find("root");
     _motion[1].SampleAnimation(root.gameObject,0);
     _runOriginZ=_pelvis.localPosition.z;
   }
   public void Idle(float t)=>Sample(0,t%_motion[0].length,.1f);
   public void Pose(Unit u,float t,float dt){
     float travel=dt>0&&_state>=0?V.Distance(u.p,_lastPosition):0;
     _lastPosition=u.p;
     float elapsed=u.phase*u.duration;
     int state=0;float s=t%_motion[0].length;
     if(u.act==1){
       state=u.phase<Split?2:3;
       float f=state==2?u.phase/Split:(u.phase-Split)/(1-Split);
       s=Min(1,f)*_motion[state].length;
     }else if(u.act==5){
       state=elapsed<SpinWind?4:5;
       s=state==4?elapsed/SpinWind*_motion[4].length:(elapsed-SpinWind)%_motion[5].length;
     }else if(u.act==6){
       state=elapsed<OmniWind?6:7;
       s=state==6?elapsed/OmniWind*_motion[6].length:Repeat((elapsed-OmniWind)/(Blink*2),1)*_motion[7].length;
     }else if((u.run>0||u.dash>0)&&travel>.00001f){
       // Use actual displacement after the arena clamp. Keep short dashes
       // from fast-forwarding the feet through an entire stride.
       float stride=RunStride*root.localScale.z;
       _stridePhase=Repeat(_stridePhase+Min(travel,dt*8f)/stride,1);
       state=1;s=_stridePhase*_motion[1].length;
     }
     Sample(state,s,dt);
   }
   void Sample(int state,float seconds,float dt){
     if(state!=_state){
       _fade=_state<0?0:state==5?.035f:.057f;
       for(int i=1;i<_bones.Length;i++){_pos[i]=_bones[i].localPosition;_rot[i]=_bones[i].localRotation;}
       _state=state;
     }
     _motion[state].SampleAnimation(root.gameObject,seconds);
     if(state==1){
       // SampleAnimation writes the child bone even with applyRootMotion off.
       // Remove its forward travel before blending, retaining sway and lift.
       V hip=_pelvis.localPosition;
       hip.z=_runOriginZ;
       _pelvis.localPosition=hip;
     }
     if(_fade>0){
       _fade=Max(0,_fade-Max(.001f,dt));
       float f=SmoothStep(0,1,_fade/.057f);
       for(int i=1;i<_bones.Length;i++){
         var b=_bones[i];
         b.SetLocalPositionAndRotation(V.Lerp(b.localPosition,_pos[i],f),Q.Slerp(b.localRotation,_rot[i],f));
       }
     }
     guard=_blade.position;tip=_blade.TransformPoint(_point);
   }
 }
 SwordActor showcase;
 Unit standIn;
 void HideHero(){
   if(standIn!=null){standIn.rig.Dispose();standIn=null;}
   if(showcase!=null){Destroy(showcase.root.gameObject);showcase=null;}
 }
 void ShowHero(){
   if(SwordActor.Ready){
     if(showcase==null)showcase=new SwordActor();
     var t=showcase.root;t.position=V.zero;t.rotation=Q.Euler(0,157+8*Sin(clock*.55f),0);
     showcase.Idle(clock);
   }else{
     if(standIn==null)standIn=new Unit(0,V.zero);
     standIn.d=Dir(2.8f);standIn.rig.Pose(standIn,clock);
   }
   cam.orthographicSize=2.22f*Max(1,1.65f/cam.aspect);cam.transform.rotation=Q.Euler(19,0,0);
   cam.transform.position=Y*1.04f-X*(cam.orthographicSize*cam.aspect*.35f)-cam.transform.forward*27;
   Shader.SetGlobalFloat("_Night",.79f);Shader.SetGlobalVector("_Flare",new Vector4(-.68f,1,1,1.4f));Shader.SetGlobalColor("_Torch",fire);
   glow.Halo(Y*.03f,1.66f,.015f,A(gold,.56f),0,2*PI,128);
   for(int j=0;j<12;j++)glow.Halo(Y*.032f,1.74f,.04f,A(gold,.61f),j*PI/6+.06f*clock,.36f,14);
   glow.Flush();
 }
}
