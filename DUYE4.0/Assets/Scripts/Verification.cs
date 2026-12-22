using UnityEngine;
using System.Collections;
using System.IO;
using V=UnityEngine.Vector3;
public partial class Ash {
 // Follow the rendered pelvis, not just the gameplay transform. A moving clip
 // can otherwise travel beyond the hitbox and snap back at each loop.
 void CheckMovement(){
   if(!SwordActor.Ready)return;
   var pelvis=h.rig.root.Find("root");
   Require(pelvis!=null);
   if(!pelvis)return;
   var ankle=pelvis.Find("thigh_R/knee_R/ankle_R");
   float anchor=pelvis.localPosition.z;
   float worst=0,backstep=0,legMin=float.MaxValue,legMax=float.MinValue;
   const float dt=1f/60;
   foreach(var e in mob)e.wait=10;
   h.d=X;h.p=-X*6;h.rig.Pose(h,0);
   V last=pelvis.position;
   for(int i=0;i<270;i++){
     walk=i<110?X:i<175?-X:i<210?(Z-X).normalized:i<232?Z:V.zero;
     if(i==190)Queue(7);
     Player(dt*.5f);Player(dt*.5f);
     h.rig.Pose(h,(i+1)*dt);
     var delta=pelvis.position-h.p;
     worst=Mathf.Max(worst,new Vector2(delta.x,delta.z).magnitude);
     if(i>12&&i<110){
       backstep=Mathf.Max(backstep,last.x-pelvis.position.x);
       legMin=Mathf.Min(legMin,ankle.position.x-h.p.x);
       legMax=Mathf.Max(legMax,ankle.position.x-h.p.x);
     }
     last=pelvis.position;
   }
   Debug.Log($"RUN CHECK maxOffset={worst:F4} maxBackstep={backstep:F4} ankleRange={legMax-legMin:F4}");
   Require(worst<.4f&&backstep<.002f&&legMax-legMin>.65f);
   Require(Mathf.Abs(pelvis.localPosition.z-anchor)<.05f&&h.run<.01f);
 }
 void CheckTwinMovement(){
   const float dt=.01f;
   foreach(var enemy in mob)enemy.wait=10;
   var target=mob[0];
   target.wait=0;target.hp=10000;
   walk=X;Player(dt);
   var origin=h.p;
   target.p=origin+Z*2.5f;
   float drift=0;
   for(int i=0;i<3;i++){
     mouseAim=i==1;mouseWorld=target.p;
     walk=i==0?X:i==1?(X-Z).normalized:V.zero;
     // Hold through two combos, then release during the third.
     for(int tick=0;tick<83;tick++){
       TwinInput(i<2||tick<72,i==0&&tick==0);
       Player(dt);
       drift=Mathf.Max(drift,Dist(h.p,origin));
     }
   }
   Debug.Log($"TWIN CHECK displacement={drift:F5} combos={uses[0]} hits={hits[0]}");
   Require(drift<.0001f&&uses[0]==3&&hits[0]==6);
   walk=-X;
   TwinInput(false,false);
   for(int j=0;j<5;j++)Player(dt);
   Require(h.act==0&&h.p.x<origin.x);
   // A deliberate second tap during recovery still chains two attacks.
   TwinInput(true,true);Player(dt);
   for(int j=0;j<70;j++)Player(dt);
   TwinInput(true,true);TwinInput(false,false);
   for(int j=0;j<25;j++)Player(dt);
   Require(h.act==1&&uses[0]==5);
   for(int j=0;j<90;j++)Player(dt);
   Queue(1);Player(dt);Require(h.act==1);
   var from=h.p;
   Queue(7);Player(dt);
   Require(h.act==0&&h.dash>0&&h.p.x<from.x);
   for(int j=0;j<27;j++)Player(dt);
   Queue(1);Player(dt);Require(h.act==1);
   from=h.p;Queue(5);Player(dt);
   Require(h.act==5&&h.p.x<from.x);
 }
 // Render the standard combo with no targets, perks or HUD. Keep the same
 // simulation, motion sampling and effect path as a normal attack.
 IEnumerator TwinPreview(){
   StartRun();
   foreach(var enemy in mob)enemy.rig.Dispose();
   mob.Clear();ClearFX();clean=true;mode=Mode.Pause;
   const float dt=1f/60;
   var end=new WaitForEndOfFrame();
   for(int frame=0;frame<180;frame++){
     yield return end;
     int local=frame%90;
     if(local==0){
       h.d=Dir(frame==0?2.42f:1.25f);
       h.rig.Pose(h,timer);
       cam.transform.rotation=Quaternion.Euler(frame==0?29:17,0,0);
       cam.orthographicSize=2.12f;
       cam.transform.position=h.p+Y*1.14f-cam.transform.forward*30;
     }
     if(local==17)Queue(1);
     Player(dt*.5f);Player(dt*.5f);timer+=dt;
     h.rig.Pose(h,timer);DrawFX(dt);
     Require(trail.Count==0&&!fx.Exists(f=>f.kind==5));
     mode=Mode.Fight;
     Shot("frame"+frame.ToString("D4"));
     mode=Mode.Pause;
   }
   Require(uses[0]==2&&strikeIndex==2);
   Debug.Log("TWIN PREVIEW complete");
 }
 void Require(bool valid){
   if(valid)return;
   Debug.LogError("VERIFY FAILED "+System.Environment.StackTrace);
   Application.Quit(1);
 }
 void Bot(){
   var e=Nearest(h.p);walk=V.zero;mouseAim=false;
   if(e==null)return;
   V d=(e.p-h.p).normalized;
   if(Dist(e.p,h.p)>2.03f)walk=d;
   if(bufTime>0||h.act==6)return;
   if(boss!=null&&boss.act!=0&&boss.phase>.31f&&boss.phase<.5f&&cd[3]<=0&&Dist(h.p,boss.p)<4.2f){walk=-d;Queue(7);return;}
   if(spirit>=100&&(mob.Count>3||round==5||e.kind==3))Queue(6);
   else if(cd[1]<=0&&Dist(e.p,h.p)<3.6f&&h.act==0&&timer>2.3f)Queue(5);
   else if(Dist(e.p,h.p)<3.22f)Queue(1);
 }
 bool film;int filmCount;string logdir;RenderTexture rt;int paints;
 void Shot(string name){
    var old=RenderTexture.active;
    cam.Render();
    RenderTexture.active=rt;
    var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
    tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);tex.Apply();RenderTexture.active=old;Debug.Log("paints "+paints);
    
    bool jpg=name.StartsWith("frame");File.WriteAllBytes(Path.Combine(logdir,name+(jpg?".jpg":".png")),jpg?tex.EncodeToJPG(95):tex.EncodeToPNG());Destroy(tex);
    Debug.Log("Shot "+name+" wave="+round+" t="+timer+" hp="+(h?.hp??0)+" kills="+kills+" boss="+(boss?.hp??0));
 }
 IEnumerator Check(){
   var args=System.Environment.GetCommandLineArgs();film=System.Array.IndexOf(args,"-film")>=0;logdir=args[System.Array.IndexOf(args,"-ashVerify")+1];
   rt=new RenderTexture(Screen.width,Screen.height,24);rt.Create();cam.targetTexture=rt;
   var end=new WaitForEndOfFrame();
   for(int i=0;i<6;i++)yield return end;
   if(System.Array.IndexOf(args,"-twinPreview")>=0){
     yield return TwinPreview();Application.Quit();yield break;
   }
   if(film){for(int k=0;k<30;k++){Shot("frame"+(filmCount++).ToString("D4"));yield return end;}}
   Shot("title");mode=Mode.Help;yield return end;Shot("help");StartRun();
   var first=h.rig.root.InverseTransformPoint(h.rig.tip);
   h.Start(1,TwinTime);h.phase=.22f;h.rig.Pose(h,.1f);
   float delta=V.Distance(first,h.rig.root.InverseTransformPoint(h.rig.tip));
   Debug.Log("BLADE DELTA "+delta);
   Require(delta>.25f);h.act=0;h.phase=0;
   Debug.Log("Full character rig "+SwordActor.Ready);
   float[] stops={.51f,.8f,1.51f,2.36f,2.69f,3.12f,5.6f,8.42f};int n=0,passes=0;
   bool spin=false,omni=false,heavy=false,royal=false,night=false;
   for(int frame=0;frame<14000;frame++){
    yield return end;
    if(mode==Mode.Fight){
      if(film&&frame%2==0&&(finale>0||timer<6.5f||(round==3&&waveKills<=10)||(boss!=null&&boss.enraged&&boss.hp>950))&&(filmCount<510||finale>0))Shot("frame"+(filmCount++).ToString("D4"));
      if(n<stops.Length&&timer>stops[n])Shot("play"+n++);
      if(!spin&&h.act==5&&h.phase>.46f){Shot("spin");spin=true;}
      if(!omni&&h.act==6&&h.phase>.51f){Shot("omni");omni=true;}
      if(!heavy&&round==3&&waveKills>=2){Shot("heavy");heavy=true;}
      if(boss!=null&&!royal&&boss.act!=0){Shot("king");royal=true;}
      if(finale>.71f&&finale<.73f)Shot("finale");
      if(boss!=null&&!night&&boss.enraged&&boss.act!=0){Shot("eclipse");night=true;}
      if(timer>6&&passes==0){Pause();yield return end;Shot("pause");mode=Mode.Fight;passes++;}
    }
    if(mode==Mode.Pick){Shot("pick"+round);
      if(film&&round==1)for(int j=0;j<54;j++){Shot("frame"+(filmCount++).ToString("D4"));yield return end;}
      if(offer[0]/4!=0||offer[1]/4!=1||offer[2]/4!=2)throw new System.Exception("Invalid draft");
      Pick((round-1)%3);}
    if(mode==Mode.Lost||mode==Mode.Won){Shot("result");Debug.Log("RESULT "+mode+" damage="+string.Join(",",amount)+" casts="+string.Join(",",uses)+" slashes="+slashes);break;}
   }
   Require(mode==Mode.Won||mode==Mode.Lost);
   if(film)for(int j=0;j<42;j++){Shot("frame"+(filmCount++).ToString("D4"));yield return end;}
   StartRun();h.hp=1;h.iframe=0;Hurt(12,h.p+Z);Sim(.008f);yield return end;Shot("lost");
   StartRun();Require(spirit==30&&got.Count==0&&uses[2]==0);
   Queue(6);Require(bufTime<=0);
   foreach(var m in mob)m.wait=.9f;
   spirit=100;Queue(6);Sim(.01f);Require(spirit==100);
   foreach(var m in mob)m.wait=0;
   Queue(6);Sim(.01f);float hp=h.hp;Hurt(100,h.p+Z);
   Require(spirit==0&&h.hp==hp&&h.act==6);
   for(int tree=0;tree<3;tree++){
     StartRun();
     for(int j=0;j<4;j++){
       foreach(var e in mob)e.rig.Dispose();mob.Clear();quota=0;
       Draft();Require(!perk[offer[tree]]);
       Pick(tree);
     }
     for(int j=0;j<4;j++)Require(perk[tree*4+j]);
     boss.wait=0;boss.rig.root.gameObject.SetActive(true);
     h.p=boss.p-Z*1.9f;walk=V.zero;mouseAim=false;spirit=100;
     Queue(tree==0?1:tree==1?5:6);
     for(int j=0;j<240;j++)Sim(1f/100);
     Require(uses[tree]==1&&hits[tree]>0);
     if(tree==0)Require(uses[3]==4&&hits[0]>=4);
     if(tree==1)Require(uses[3]==15&&hits[1]==10);
     if(tree==2)Require(slashes==11&&spirit==35&&uses[3]==6&&hits[2]==12);
     Debug.Log("TREE "+tree+" hits="+string.Join(",",hits)+" build="+string.Join(",",got));
   }
   StartRun();CheckMovement();
   StartRun();CheckTwinMovement();
   Debug.Log("VERIFY END");Application.Quit();
 }
}

