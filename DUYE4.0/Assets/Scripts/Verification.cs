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
 void CheckMenuClick(){
   var previousMode=mode;
   foreach(var menu in new[]{Mode.Pick,Mode.Roster,Mode.Pause,Mode.Lost,Mode.Won}){
     mode=menu;ReadLeftButton(true,true);
     mode=Mode.Fight;
     for(int i=0;i<8;i++){
       ReadLeftButton(true,false);
       Require(!mouseAim&&!_attackPressed);
     }
     ReadLeftButton(false,false);
     ReadLeftButton(true,true);Require(mouseAim&&_attackPressed);
     ReadLeftButton(true,false);Require(mouseAim&&!_attackPressed);
     mode=menu;ReadLeftButton(true,true);
     mode=Mode.Fight;ReadLeftButton(true,true);
     Require(mouseAim&&_attackPressed);
   }
   ReadLeftButton(false,false);mode=previousMode;
   Debug.Log("MENU CHECK held click blocked, fresh press and hold accepted");
 }
 void CheckBasicAim(){
   foreach(var enemy in mob)enemy.wait=10;
   var target=mob[0];target.wait=0;target.hp=10000;target.p=h.p+Z*2;
   walk=V.zero;mouseWorld=h.p-Z*4;mouseAim=true;TwinInput(true,true);
   Player(.01f);mouseWorld=target.p;mouseAim=false;TwinInput(false,false);
   for(int i=0;i<40;i++)Player(.01f);
   Require(V.Dot(h.d,-Z)>.999f&&strikeIndex==1&&hits[0]==0);
   mouseWorld=h.p-Z*4;mouseAim=true;TwinInput(true,true);mouseAim=false;TwinInput(false,false);
   for(int i=0;i<75;i++)Player(.01f);
   Require(uses[0]==2&&hits[0]==0);
   for(int i=0;i<20;i++)Player(.01f);
   Queue(1);for(int i=0;i<22;i++)Player(.01f);
   Require(hits[0]==1&&V.Dot(h.d,Z)>.999f);
   walk=-X;Queue(7);Player(.01f);Require(h.dash>0&&h.act==0);
   Debug.Log("BASIC AIM verified tap, buffer, auto aim, cancel");
 }
 // Render the standard attack with no targets, perks or HUD. Keep the same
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
     TickNumbers(dt);Player(dt*.5f);Player(dt*.5f);timer+=dt;
     h.rig.Pose(h,timer);DrawFX(dt);
     Require(trail.Count==0&&!fx.Exists(f=>f.kind==5));
     mode=Mode.Fight;
     Shot("frame"+frame.ToString("D4"));
     mode=Mode.Pause;
   }
   Require(uses[0]==2&&strikeIndex==1);
   Debug.Log("TWIN PREVIEW complete");
 }
 bool verificationFailed;
 void Require(bool valid,[System.Runtime.CompilerServices.CallerLineNumber] int lineNumber=0){
   if(valid)return;
   verificationFailed=true;
   Debug.LogError("VERIFY FAILED line "+lineNumber+" "+System.Environment.StackTrace);
   if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-swordCheck")<0)Application.Quit(1);
 }
 void CheckNewHero(){
   StartRun();
   var pelvis=h.rig.root.Find(role==1?"root":"pelvis");
   float offset=0;walk=X;
   for(int f=0;f<140;f++){
     if(f==68)walk=-X;
     Player(.01f);h.rig.Pose(h,(f+1)*.01f);
     var d=pelvis.position-h.p;offset=Mathf.Max(offset,new Vector2(d.x,d.z).magnitude);
   }
   Require(offset<.42f);
   foreach(var e in mob)e.wait=9;
   Unit first=mob[0],next=mob[1];
   first.wait=next.wait=0;first.hp=next.hp=1000;
   var origin=h.p;first.p=origin+Z*2.5f;next.p=origin+Z*5;
   var start=first.p;walk=V.zero;Queue(1);
   for(int j=0;j<(role==1?68:51);j++){
     TickNumbers(.01f);Player(.01f);Spells(.01f);first.Tick(.01f);h.rig.Pose(h,1.41f+j*.01f);DrawFX(.01f);
     Require(trail.Count==0&&Dist(origin,h.p)<.001f);
   }
   float push=Dist(start,first.p);
   Debug.Log($"HERO CHECK role={role} offset={offset:F3} push={push:F3} hits={hits[0]}");
   if(role==1)Require(next.hp==1000&&hits[0]==1);
   else Require(push>1.2f&&push<1.6f&&next.hp==1000);
   walk=X;Queue(7);Player(.01f);Require(h.dash>0&&h.p.x>origin.x);
   if(role==2){
     StartRun();foreach(var e in mob)e.wait=9;
     var grunt=mob[0];grunt.wait=0;grunt.hp=1;grunt.p=h.p+Z*2.1f;
     grunt.rig.root.gameObject.SetActive(true);
     Queue(1);for(int i=0;i<36;i++)Sim(.01f);
     Require(kills==1&&!mob.Contains(grunt)&&thrown.Count==1&&grunt.rig.root.position.z>grunt.p.z+.15f);
     for(int i=0;i<30;i++)Sim(.01f);
     Require(thrown.Count==0&&kills==1);
     Debug.Log("HAMMER defeated knockback cleared");
   }
 }
 void Bot(){
   var e=Nearest(h.p);walk=V.zero;mouseAim=false;
   if(e==null)return;
   V d=(e.p-h.p).normalized;
   if(Dist(e.p,h.p)>(role==1?6f:2.03f))walk=d;
   if(bufTime>0||h.act==6)return;
   if(e.act!=0&&e.phase>.30f&&e.phase<.48f&&cd[3]<=0&&Dist(h.p,e.p)<(e.kind==3?3.2f:2.2f)&&!high){
     walk=Turn(d,100);Queue(7);return;
   }
   if(boss!=null&&boss.act!=0&&boss.phase>.31f&&boss.phase<.5f&&cd[3]<=0&&Dist(h.p,boss.p)<4.2f){walk=-d;Queue(7);return;}
   if(spirit>=100&&(mob.Count>3||round==5||e.kind==3))Queue(6);
   else if(cd[1]<=0&&Dist(e.p,h.p)<(role==1?FanRange:3.6f)&&(role==1||h.act==0)&&timer>2.3f)Queue(5);
   else if(Dist(e.p,h.p)<(role==1?9f:3.22f))Queue(1);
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
 void CheckSwordCadence(){
   // Compare grounded slashes against the same movement request at different input rates.
   foreach(int fps in new[]{30,60,120}){
     StartPractice();PracticePick(1);
     V origin=h.p;walk=X;mouseAim=true;mouseWorld=h.p-Z*4;
     float elapsed=0,previousStart=0;
     int starts=0;
     while(elapsed<1.21f){
       if(elapsed>.24f)mouseWorld=h.p-X*4;
       TwinInput(true,elapsed==0);
       float remaining=1f/fps;
       while(remaining>0){
         float dt=Mathf.Min(remaining,1/80f);
         Player(dt);timer+=dt;remaining-=dt;
         if(uses[0]>starts){
           float expected=starts%2==1?.27f:.36f;
           if(starts>0)Require(Mathf.Abs(elapsed-previousStart-expected)<.014f);
           Require(h.reverse==(starts%2==1));
           if(starts==1)Require(V.Dot(h.d,-X)>.999f);
           previousStart=elapsed;starts++;
         }
         Require(h.p==origin&&h.act==1&&!h.recoverWalk);
         elapsed+=dt;
       }
     }
     Require(starts==4);
     TwinInput(false,false);Player(.01f);
     Require(h.p.x>origin.x&&h.recoverWalk);
     for(int i=0;i<70;i++)Player(.01f);
     Require(uses[0]==4&&h.act==0);
     Debug.Log($"SWORD FLOW fps={fps} starts={starts} fourth={previousStart:F3} planted chain; release walks; no extra swing");
   }
   StartPractice();walk=X;var start=h.p;
   TwinInput(true,true);
   for(int i=0;i<16;i++){Player(.01f);TwinInput(false,false);}
   Require(h.p==start&&strikeIndex==1&&!h.recoverWalk);
   for(int i=0;i<4;i++)Player(.01f);
   Require(h.p.x>start.x&&h.recoverWalk&&strikeIndex==1);
   for(int i=0;i<4;i++)Player(.01f);
   Require(h.p.x>start.x&&h.recoverWalk);
   TwinInput(true,true);TwinInput(false,false);
   for(int i=0;i<19;i++)Player(.01f);
   Require(uses[0]==1);
   for(int i=0;i<6;i++)Player(.01f);
   Require(uses[0]==2&&!h.recoverWalk&&h.reverse);
   start=h.p;for(int i=0;i<11;i++)Player(.01f);
   Require(h.p==start);
   for(int i=0;i<10;i++)Player(.01f);
   Require(h.p.x>start.x&&h.recoverWalk);
   Debug.Log("SWORD FLOW single movement unlock, cadence and queued tap passed");
 }
 void CheckLeapTiming(){
   foreach(int fps in new[]{30,60,120})foreach(int bonus in new[]{0,50,150}){
     StartPractice();PracticePick(2);panel["AS"]=bonus;panel["CR"]=0;
     var origin=h.p;swordStep=2;walk=X;Queue(1);
     float elapsed=0,hit=-1,move=-1,follow=-1,scale=1+bonus*.01f;
     // Stop on the new windup. At low frame rates the rest of the frame can include its hit.
     for(int frame=0;frame<fps&&follow<0;frame++){
       float left=1f/fps;
       while(left>0&&follow<0){
         float dt=Mathf.Min(.0125f,left);left-=dt;
         bool started=uses[0]>0;
         Player(dt);timer+=dt;if(started)elapsed+=dt;
         if(hit<0&&strikeIndex>0){
           hit=elapsed;
           Require(h.jump&&h.p==origin&&swordStep==0&&hits[0]==3&&amount[0]==480);
           TwinInput(true,true);TwinInput(false,false);
         }
         if(move<0&&h.p!=origin){move=elapsed;Require(hit>=0&&h.recoverWalk);}
         if(follow<0&&uses[0]==2){follow=elapsed;Require(!h.jump&&!h.recoverWalk);}
       }
     }
     Require(Mathf.Abs(hit-.12f/scale)<.013f&&Mathf.Abs(move-.22f/scale)<.013f);
     Require(Mathf.Abs(follow-.50f/scale)<.013f&&uses[0]==2&&hits[0]==3);
     Debug.Log($"LEAP TIMING fps={fps} AS={bonus} hit={hit:F3} walk={move:F3} next={follow:F3}");
   }
 }
 IEnumerator CheckHammerTrial(){
   void Ticks(int n){for(int j=0;j<n;j++)Sim(.01f);}
   IEnumerator Snap(string name){
     View(1);h.rig.Pose(h,timer);h.rig.Pose(h,timer+.06f);
     foreach(var enemy in mob)enemy.rig.Pose(enemy,timer);
     DrawFX(.01f);mode=Mode.Pause;
     yield return new WaitForEndOfFrame();
     mode=Mode.Fight;Shot(name);
   }
   StartPractice(2);
   Require(SwordActor.Available(2)&&mob.Count==7&&trialKeys==hammerKeys);
   foreach(int fps in new[]{30,60,120}){
     StartPractice(2);V origin=h.p;
     if(fps==120)PracticePick(7);
     mouseWorld=h.p+X*7;auto=false;Queue(5);
     // Change aim before the buffered action starts, then try walking against the cast.
     mouseWorld=h.p-Z*4;walk=fps==30?V.zero:fps==60?-X:X;
     int contacts=0;
     for(int frame=0;frame<fps*3/2;frame++){
       float left=1f/fps;
       while(left>0){
         float dt=Mathf.Min(.0125f,left);Sim(dt);left-=dt;
         Require(Mathf.Abs(h.p.z-origin.z)<.001f);
         if(strikeIndex==contacts)continue;
         contacts++;
         float offset=StarTravel*(contacts==1?.32f:contacts==2?.64f:1f);
         Require(Dist(h.p,origin+X*offset)<.01f);
         h.rig.Pose(h,timer);
         V head=h.rig.tip-h.p;
         Require(contacts<3?V.Dot(head,h.d)>1f:head.y<.9f);
         Debug.Log($"STAR CONTACT fps={fps} beat={contacts} head={head}");
       }
     }
     Require(contacts==3&&Dist(h.p,origin+X*StarTravel)<.001f);
     Debug.Log($"STAR SPIN fps={fps} distance={Dist(h.p,origin):F3} contacts={contacts}");
     walk=Z;Ticks(14);auto=true;Require(h.act==0&&h.p.z>origin.z);
   }
   foreach(int side in new[]{-1,1}){
     StartPractice(2);V origin=h.p;auto=false;mouseWorld=origin+X*8;
     walk=Z*side;Queue(5);Ticks(20);
     Require(V.Angle(X,h.d)>10&&V.Angle(X,h.d)<16);
     Ticks(25);V heading=h.d;walk=V.zero;Ticks(97);auto=true;
     Require(Mathf.Abs(V.Angle(X,heading)-StarTurnLimit)<.01f&&Dist(h.d,heading)<.001f);
     Require((h.p.z-origin.z)*side>.9f&&h.p.x>origin.x+2.6f&&Dist(h.p,origin)<=StarTravel+.001f);
     Debug.Log($"STAR STEER angle={V.Angle(X,h.d):F1} lateral={h.p.z-origin.z:F3}");
   }
   StartPractice(2);foreach(var dummy in mob)dummy.wait=10;
   mob[0].wait=0;mob[0].p=h.p+X*1.1f;Queue(5);Ticks(145);
   Require(hits[1]==3&&amount[1]==310);Debug.Log($"STAR CLOSE hits={hits[1]}");
   StartPractice(2);h.p=X*12;mouseWorld=X*16;auto=false;Queue(5);Ticks(150);auto=true;
   Require(Dist(h.p,ClampArena(X*(12+StarTravel)))<.001f&&strikeIndex==3);
   StartPractice(2);Queue(5);Ticks(52);walk=-X;Queue(7);Ticks(1);
   Require(h.dash>0&&h.act==0);walk=V.zero;Ticks(120);Require(strikeIndex==1);
   StartPractice(2);PracticePick(5);Queue(5);Ticks(138);
   Require(embers.Count==3&&Dist(embers[0].at,h.origin+X*(StarTravel*.32f))<.01f&&
     Dist(embers[1].at,h.origin+X*(StarTravel*.64f))<.01f&&Dist(embers[2].at,h.origin+X*StarTravel)<.01f);
   noticeT=0;yield return Snap("starLanding");
   StartPractice(2);
   PracticePick(4);Queue(1);Ticks(30);
   Require(hits[3]>0&&Mathf.Abs(QuakeSpeed(mob[0])-.65f)<.001f&&QuakeSpeed(mob[3])==1);
   noticeT=0;yield return Snap("quake");
   float before=movingTarget.p.z;Ticks(30);
   Require(Mathf.Abs(movingTarget.p.z-before-.468f)<.001f);
   Ticks(130);Require(QuakeSpeed(mob[0])==1);
   StartPractice(2);
   var friend=allies[0];
   var outside=new Unit(1,h.p-X*8){max=200,hp=40,d=X};allies.Add(outside);
   Queue(6);Ticks(30);
   Require(sunPulses==1&&h.hp==77&&friend.hp==100&&hits[2]==0);
   Ticks(50);
   Debug.Log($"HAMMER pulses={sunPulses} self={h.hp} friend={friend.hp} outside={outside.hp} dmg={amount[2]}");
   Require(sunPulses==3&&h.hp==91&&friend.hp==120&&outside.hp==40&&hits[2]==0);
   allies.Remove(outside);outside.rig.Dispose();
   noticeT=0;yield return Snap("sunheal");
   for(int i=0;i<10&&strikeIndex==0;i++)Ticks(1);
   h.rig.Pose(h,timer);
   float height=h.rig.root.Find("pelvis").localPosition.y;
   Debug.Log($"SUN CONTACT t={h.phase*h.duration:F3} hip={height:F2}");
   int count=hits[2];Require(count>0&&amount[2]==count*300&&Dist(h.p,landing)<.01f&&height<1f);
   yield return Snap("sunland");Ticks(65);Require(count==hits[2]&&h.act==0);
   StartPractice(2);
   mouseWorld=h.p+X*16;auto=false;Queue(6);Ticks(2);mouseWorld=h.p-X*5;Ticks(77);auto=true;
   Require(Dist(landing,X*9)<.01f&&h.hp==77&&allies[0].hp==90&&hits[2]==0);
   Ticks(10);Require(hits[2]>0);
   StartPractice(2);PracticePick(6);PracticePick(4);
   Queue(5);Ticks(67);
   Require(hammerState==2&&h.unarmed&&hits[3]>0);
   Queue(1);Ticks(12);noticeT=0;yield return Snap("fists");
   Queue(5);Ticks(65);Require(!h.unarmed&&hammerState==0&&Dist(h.p,hammerGoal)<.01f);
   StartPractice(2);PracticePick(6);PracticePick(5);Queue(5);Ticks(640);
   Require(hammerState==0&&!h.unarmed&&hits[3]>0);
   for(int paired=0;paired<=1;paired++){
     StartPractice(2);if(paired==1)PracticePick(1);
     for(int i=1;i<mob.Count;i++)mob[i].wait=10;
     panel["CR"]=0;spirit=0;
     for(int swingNo=0;swingNo<3;swingNo++){
       ClearFX();mob[0].p=h.p+X*2.3f;mob[0].v=V.zero;
       int audioStart=voice;
       Queue(1);Ticks(26);
       if(strikeIndex==0)Ticks(1);
       Require(h.reverse==(swingNo==1)&&strikeIndex==1&&uses[0]==swingNo+1);
       int firstCount=(1+paired)*swingNo+1;
       Require(Mathf.Abs(h.duration-.86f)<.001f&&hits[0]==firstCount);
       Require(voice==audioStart+2&&voices[(voice-1)%voices.Length].clip.name=="Weight0");
       Require(nums.FindAll(n=>n.source==0).Count==1);
       float firstTime=timer;
       Ticks(19);Require(hits[0]==firstCount&&voice==audioStart+2);
       Ticks(1);Require(hits[0]==firstCount+paired&&voice==audioStart+2+paired);
       if(paired==1){
         Require(voices[(voice-1)%voices.Length].clip.name=="Weight1");
         Debug.Log($"HAMMER SECOND delay={timer-firstTime:F3} swings={uses[0]} hits={hits[0]}");
       }
       Require(amount[0]==(paired==1?130:120)*(swingNo+1)&&spirit==3*(swingNo+1));
       Require((paired==1)==(mob[0].v==V.zero));
       Require(nums.FindAll(n=>n.source==0).Count==1+paired);
       if(paired==1&&swingNo<2){noticeT=0;yield return Snap("hammerPose"+swingNo);}
       Ticks(55);Require(h.act==0&&hits[0]==(1+paired)*(swingNo+1));
     }
     Debug.Log($"HAMMER BASIC paired={paired} swings={uses[0]} hits={hits[0]} damage={amount[0]} energy={spirit}");
   }
   StartPractice(2);Queue(1);Ticks(8);Queue(7);Ticks(34);
   Require(!reverseNext&&hits[0]==0);
   foreach(int pick in new[]{0,1,3,4}){
     StartPractice(2);if(pick!=0)PracticePick(pick);
     foreach(var dummy in mob)dummy.wait=10;
     int audioStart=voice;
     auto=false;mouseWorld=h.p+X*5;mouseAim=true;hammerHeld=pick==3;Queue(1);
     if(hammerHeld){Ticks(90);hammerHeld=false;}
     Ticks(90);auto=true;
     Require(voice==audioStart+1&&_lastCue=="HammerSwing");
     Require(hits[0]==0&&hits[3]==0&&_hammerRepeats.Count==0);
     Debug.Log($"HAMMER MISS pick={pick} sounds={voice-audioStart} clip={_lastCue}");
   }
   StartPractice(2);PracticePick(1);PracticePick(2);panel["CR"]=0;
   for(int i=1;i<mob.Count;i++)mob[i].wait=10;
   // Use normal combat for this kill. Practice dummies restore their health every step.
   practice=false;
   mob[0].max=mob[0].hp=130;Queue(1);Ticks(28);
   Require(hits[0]==1&&mob[0].hp==65&&thrown.Count==0);
   mob[1].wait=0;mob[1].p=h.p+X*2;mob[0].p=h.p+X*6;
   Ticks(22);Require(hits[0]==2&&thrown.Count==1&&mob.Count==6);
   StartPractice(2);PracticePick(1);panel["CR"]=0;
   for(int i=1;i<mob.Count;i++)mob[i].wait=10;
   mob[0].max=mob[0].hp=50;
   int killVoice=voice;Queue(1);Ticks(50);
   Require(hits[0]==1&&voice==killVoice+2&&_hammerRepeats.Count==0);
   Debug.Log($"HAMMER FIRST KILL hits={hits[0]} sounds={voice-killVoice}");
   StartPractice(2);PracticePick(1);Queue(1);Ticks(28);
   Require(_hammerRepeats.Count==1);PracticePick(0);int afterReset=hits[0];Ticks(15);
   Require(_hammerRepeats.Count==0&&hits[0]==afterReset);
   StartPractice(2);PracticePick(1);PracticePick(4);
   for(int i=1;i<mob.Count;i++)mob[i].wait=10;
   Queue(1);Ticks(85);Require(hits[0]==2&&hits[3]==1);
   StartPractice(2);PracticePick(1);PracticePick(2);Queue(1);Ticks(55);
   Require(mob.Count==6&&thrown.Count==1&&hits[3]>0);
   Ticks(40);Require(strikeIndex==1&&thrown.Count==0);
   StartPractice(2);PracticePick(5);PracticePick(8);Queue(5);
   var pullTarget=mob[1];float firstX=pullTarget.p.x;Ticks(18);
   Require(hits[1]==0&&pullTarget.p.x<firstX-1f);
   for(int j=18;j<130;j++){
     V prior=pullTarget.p;Ticks(1);Require(Dist(prior,pullTarget.p)<.075f);
   }
   Ticks(70);
   Require(hits[1]>0&&hits[3]>0&&strikeIndex==3);
   StartPractice(2);PracticePick(3);PracticePick(4);
   V planted=h.p;
   mouseWorld=h.p+Z*6;hammerHeld=true;mouseAim=true;walk=-X;Queue(1);
   auto=false;Ticks(40);Require(Dist(h.p,planted)<.001f&&V.Dot(h.d,Z)>.999f);
   walk=Z;mouseWorld=h.p+X*6;Ticks(65);auto=true;
   Require(h.act==2&&h.phase==1&&V.Dot(h.d,X)>.999f&&Dist(h.p,planted)<.001f);
   Debug.Log($"HAMMER CHARGE drift={Dist(h.p,planted):F4} range={basicForm.range*HammerRangeScale(1):F3}");
   noticeT=0;yield return Snap("plantedCharge");
   mob[0].p=planted+X*5.42f;mob[1].p=planted+X*5.53f;
   mob[2].p=planted+X*8.17f;mob[3].p=planted+X*8.28f;
   mob[4].p=planted+Turn(X,59)*3;mob[5].p=planted+Turn(X,61)*3;
   hammerHeld=false;Ticks(30);
   Require(h.hammerCharge==1&&mob[0].v.x>0&&mob[1].v.x==0);
   Require(mob[4].v.sqrMagnitude>0&&mob[5].v==V.zero);
   Require(hits[3]>0&&mob[2].quakeUntil>timer&&mob[3].quakeUntil<=timer);
   StartPractice(2);PracticePick(3);PracticePick(1);
   V center=h.p;float[] angles={-61,-59,0,59,61,90,180};
   movingTarget=null;
   for(int i=0;i<mob.Count;i++)mob[i].p=center+Turn(X,angles[i])*3;
   panel["CR"]=0;mouseWorld=h.p+X*6;hammerHeld=true;mouseAim=true;auto=false;
   Queue(1);Ticks(95);hammerHeld=false;Ticks(32);Require(hits[0]==3);Ticks(20);auto=true;
   Require(hits[0]==6&&uses[0]==1&&strikeIndex==1&&HammerArc==120);
   Debug.Log($"HAMMER ARC degrees={HammerArc} targets=3 hits={hits[0]}");
   StartPractice(2);PracticePick(3);auto=false;hammerHeld=true;walk=X;Queue(1);Ticks(35);
   Queue(7);Ticks(1);auto=true;Require(h.act==0&&h.dash>0&&hits[0]==0);
   StartRun();DraftGrowth();Require(_dropKind==WeaponPool&&_options.Count==3&&allies.Count==0);
   Grant(IndexOfReward("H04"));Grant(IndexOfReward("H06"));DraftGrowth();
   Require(hammerCount==2&&_dropKind==AttributePool&&_options.Count==3);
   Debug.Log("HAMMER CHECK quake, slow expiry, sun, throw, return, punch, charge and draft complete");
 }
 void CheckBowTiming(){
   float savedInterval=tapInterval,savedRecovery=bowRecovery;
   void Test(float interval,float recovery,float bonus,bool full=false){
     tapInterval=interval;bowRecovery=recovery;
     StartPractice(1);panel["AS"]=bonus;mouseWorld=h.p+X*10;
     float speed=1+bonus*.01f,draw=(full?basicForm.wind:TapTime)/speed;
     float gap=Mathf.Max(interval/speed,draw+recovery/speed);
     float first=-1,last=-1;
     const float dt=.005f;
     for(int i=0;i<2*(draw+gap+1)/dt&&uses[0]<2;i++){
       bool press=i==0||first>=0&&timer>=first+Mathf.Max(dt,recovery/speed-.05f)&&h.fired&&bufTime<=0;
       bool held=press||full&&(Drawing&&h.phase<1||buffer==1&&bufTime>0);
       BowButton(held,false,press,false);
       int count=uses[0];Player(dt);
       if(uses[0]!=count){
         if(first<0)first=timer;
         last=timer;
         Require(Mathf.Abs(h.duration-recovery/speed)<.0001f);
         Require(full?shots[shots.Count-1].factor>=basicForm.power-.01f:shots[shots.Count-1].factor<63);
       }
       timer+=dt;
     }
     Debug.Log($"BOW TIMING interval={interval:F3} recovery={recovery:F3} AS={bonus} full={full} first={first:F3} gap={last-first:F3} expected={gap:F3}");
     Require(uses[0]==2&&Mathf.Abs(first-draw)<.015f&&Mathf.Abs(last-first-gap)<.021f);
   }
   try{
     Test(savedInterval,savedRecovery,0);
     Test(.36f,.15f,0);Test(.36f,.15f,50);Test(.23f,.28f,0);
     Test(.36f,.15f,0,true);Test(.36f,.25f,0,true);
     Test(.36f,.15f,150);Test(.36f,.45f,0);
     tapInterval=.5f;bowRecovery=.15f;
     StartPractice(1);mouseWorld=h.p+X*10;
     for(int i=0;i<150;i++){
       bool press=i==0||i==11;
       BowButton(press,false,press,false);
       if(i==35){Require(waitingArrowPhase>=0);Queue(7);}
       Player(.01f);timer+=.01f;
     }
     Require(uses[0]==1);
     Debug.Log("BOW TIMING pending shot dash cancellation checked");
   }finally{tapInterval=savedInterval;bowRecovery=savedRecovery;}
 }
 IEnumerator CheckBowTrial(){
   StartPractice(1);
   Require(SwordActor.Available(1)&&mob.Count==9&&trialKeys==bowKeys);
   void Step(float dt){
     TickNumbers(dt);Player(dt);timer+=dt;TickCombat(dt);noticeT-=dt;
   }
   void Ticks(int count){for(int i=0;i<count;i++)Step(.01f);}
   IEnumerator Snap(string name){
     View(1);h.rig.Pose(h,timer);h.rig.Pose(h,timer+.06f);
     foreach(var enemy in mob)enemy.rig.Pose(enemy,timer);
     DrawFX(.01f);mode=Mode.Pause;
     yield return new WaitForEndOfFrame();
     mode=Mode.Fight;Shot(name);
   }
   foreach(int fps in new[]{30,60,120}){
     StartPractice(1);mouseWorld=h.p+X*10;
     float elapsed=0;
     void Frame(bool held,bool press){
       BowButton(held,false,press,false);
       float left=1f/fps;
       while(left>.000001f){float dt=Mathf.Min(.0125f,left);Step(dt);left-=dt;elapsed+=dt;}
     }
     Frame(true,true);
     while(uses[0]==0&&elapsed<1)Frame(false,false);
     Require(uses[0]==1&&elapsed<.13f&&shots.Count==1&&shots[0].factor>=60&&shots[0].factor<66);
     float tap=elapsed;
     // A second click during recovery is remembered even after its key-up.
     Frame(true,true);while(elapsed<.7f)Frame(false,false);
     Require(uses[0]==2&&hits[0]==2);
     walk=Z;var start=h.p;Frame(true,true);
     for(int i=1;i<=fps;i++)Frame(true,false);
     Require(Drawing&&h.phase==1&&uses[0]==2&&Mathf.Abs(Dist(start,h.p)-MoveSpeed()*DrawMove*(1+1f/fps))<.02f);
     start=h.p;mouseWorld=h.p-X*8;Frame(false,false);
     Require(uses[0]==3&&V.Dot(h.d,-X)>.999f&&Dist(h.p,start)<.01f);
     for(int i=0;i<fps/8;i++)Frame(false,false);
     Require(Dist(h.p,start)>.1f);
     Debug.Log($"BOW INPUT fps={fps} tap={tap:F3} buffered tap, hold, retarget, release and movement passed");
   }
   StartPractice(1);noticeT=0;mouseWorld=mob[2].p;
   BowButton(true,false,true,false);Ticks(22);
   Require(BowRange(DrawAmount)>10&&BowRange(DrawAmount)<12);
   yield return Snap("draw");
   Ticks(46);Require(uses[0]==0&&BowRange(DrawAmount)==14);
   yield return Snap("full");
   BowButton(false,false,false,false);Ticks(8);yield return Snap("loose");
   Ticks(60);Require(hits[0]==1);
   BowButton(true,false,true,false);Ticks(12);Queue(7);Ticks(40);
   BowButton(false,false,false,false);Ticks(40);
   Require(uses[0]==1&&h.act==0);
   void EmptyLane(){
     StartPractice(1);noticeT=0;h.p=-Z*3.9f;h.d=Z;
     foreach(var unit in mob){unit.wait=90;unit.rig.root.gameObject.SetActive(false);}
   }
   EmptyLane();
   foreach(int fps in new[]{30,60,120}){
     float worst=0;
     foreach(V d in new[]{Z,-Z,X,Turn(Z,27.5f)})
     foreach(float range in new[]{5f,14f,12f}){
       bool rain=range==12;
       V origin=-d*(range*.5f);
       var b=new Bolt{origin=origin,p=origin,d=d,left=range,speed=rain?RainSpeed:basicForm.speed,
         volley=new Volley{rain=rain}};
       V start=cam.WorldToScreenPoint(ArrowPoint(b,0,0)),previous=start,delta=V.zero;
       for(int n=0;n<fps;n++){
         if(StepArrow(b,1f/fps))break;
         V point=cam.WorldToScreenPoint(ArrowPoint(b,Dist(b.origin,b.p),0));
         if(n==0)delta=point-start;
         else worst=Mathf.Max(worst,((Vector2)(point-previous-delta)).magnitude);
         previous=point;
       }
       Require(b.left<.001f&&fx.Count==1&&fx[0].kind==ArrowFadeFx);
       V endpoint=fx[0].b;endpoint.y=0;Require(Dist(endpoint,origin+d*range)<.001f);
       DrawFX(.04f);Require(fx.Count==1);
       DrawFX(.08f);Require(fx.Count==0);
     }
     Require(worst<.01f);
     Debug.Log($"ARROW FLIGHT fps={fps} worst screen step variation={worst:F5}px; fade and endpoint passed");
   }
   if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-arrowPreview")>=0){
     EmptyLane();clean=true;mode=Mode.Pause;h.p=-X*6-Z*4.5f;h.d=X;
     var endFrame=new WaitForEndOfFrame();
     for(int frame=0;frame<180;frame++){
       yield return endFrame;
       if(frame==6)Queue(1);
       if(frame==88){h.d=Z;Queue(5);}
       Step(1f/120);Step(1f/120);
       View(1);h.rig.Pose(h,timer);DrawFX(1f/60);
       mode=Mode.Fight;Shot("frame"+frame.ToString("D4"));mode=Mode.Pause;
     }
     Require(uses[0]==1&&uses[1]==1&&shots.Count==0);
     clean=false;mode=Mode.Fight;
   }
   void CheckFan(V aim){
     Require(_rainIndex==RainCount&&uses[1]==1&&_rainVolley==null&&shots.Count>0);
     // Fast arrows can leave the arena before the sweep finishes.
     int expired=RainCount-shots.Count;
     for(int i=0;i<shots.Count;i++){
       var arrow=shots[i];
       Require(V.Angle(arrow.d,Turn(aim,27.5f-5*(expired+i)))<.05f&&arrow.volley==shots[0].volley);
       Require(Mathf.Abs(arrow.left+Dist(arrow.origin,arrow.p)-12)<.001f);
       if(i>0)Require(arrow.left>shots[i-1].left);
     }
   }
   void FinishFan(){
     var volley=shots[0].volley;
     float first=timer,interval=Has("R17")?.04f/Mathf.Sqrt(1.5f):.04f;
     for(int i=0;i<RainCount;i++){
       for(int t=0;t<6&&_rainIndex<=i;t++)Ticks(1);
       Require(_rainIndex==i+1&&Mathf.Abs(timer-first-i*interval)<.0101f);
       var arrow=shots[shots.Count-1];
       Require(arrow.volley==volley&&V.Angle(arrow.d,Turn(Z,27.5f-5*i))<.05f);
     }
     CheckFan(Z);
   }
   EmptyLane();h.p=-X*6;h.d=X;FireArrows(1);Ticks(24);
   Require(shots.Count==1&&Mathf.Abs(shots[0].left-7.76f)<.001f);
   yield return Snap("arrowFlight");
   EmptyLane();PracticePick(4);noticeT=0;FireArrows(1);Ticks(23);
   Require(shots.Count==3);yield return Snap("tripleFlight");
   foreach(int fps in new[]{30,60,120}){
     EmptyLane();auto=false;mouseWorld=h.p+X*7;RainButton(false,true,false,true);
     float elapsed=0,first=-1,last=-1;
     for(int frame=0;frame<fps*1.3f;frame++){
       float left=1f/fps;
       while(left>.000001f){
         float dt=Mathf.Min(.0125f,left);left-=dt;
         mouseWorld=h.p+(elapsed<.09f?X:!_rainReleased?Z:-X)*8;
         RainButton(false,elapsed<.12f,false,false);
         Step(dt);elapsed+=dt;
         if(first<0&&shots.Count>0){first=elapsed;Require(shots.Count==1&&cd[1]==7);}
         if(last<0&&shots.Count==RainCount){last=elapsed;CheckFan(Z);}
       }
     }
     auto=true;Require(first>=.28f&&first<.31f&&Mathf.Abs(last-first-.44f)<.014f);
     Require(h.act==0&&shots.Count==0&&uses[1]==1);
     Debug.Log($"RAIN SWEEP fps={fps} first={first:F3} last={last:F3} right to left");
   }
   foreach(bool right in new[]{false,true}){
     EmptyLane();if(right)PracticePick(6);
     auto=false;mouseWorld=h.p+X*7;RainButton(right,!right,right,!right);Ticks(120);
     Require(Drawing&&h.phase==1&&shots.Count==0&&cd[1]<=0&&uses[1]==0);
     RainButton(true,true,!right,right);Ticks(2);RainButton(right,!right,false,false);Ticks(2);
     Require(uses[1]==0);mouseWorld=h.p+Z*8;Ticks(4);Require(V.Dot(h.d,Z)>.999f);
     if(!right){noticeT=0;yield return Snap("fanHold");}
     RainButton(false,false,false,false);mouseWorld=h.p-X*8;Ticks(1);
     Require(shots.Count==1&&uses[1]==1&&cd[1]==7);
     FinishFan();
     RainButton(false,false,false,false);Ticks(80);auto=true;
     Require(uses[1]==1&&shots.Count==0);
     Debug.Log($"RAIN RELEASE rightMouse={right} hold, retarget, release once passed");
   }
   foreach(bool pause in new[]{false,true}){
     EmptyLane();auto=false;mouseWorld=h.p+Z*7;RainButton(true,false,true,false);Ticks(60);
     if(pause){Pause();mode=Mode.Fight;}else{Queue(7);Ticks(1);}
     RainButton(false,false,false,false);Ticks(70);auto=true;
     Require(shots.Count==0&&uses[1]==0&&cd[1]<=0);
   }
   EmptyLane();auto=false;mouseWorld=h.p+Z*6;RainButton(false,false,true,false);
   mouseWorld=h.p+X*10;Ticks(74);CheckFan(Z);auto=true;
   Debug.Log("RAIN RELEASE dash, pause and same-frame tap passed");
   EmptyLane();Queue(5);Ticks(18);Require(Drawing&&shots.Count==0&&uses[1]==0);
   yield return Snap("fanWind");
   Ticks(32);Require(shots.Count>=5&&shots.Count<=7);yield return Snap("fanMid");
   Ticks(24);CheckFan(Z);yield return Snap("fan");
   EmptyLane();mouseWorld=h.p+Z*9;Queue(5);Ticks(12);
   BowButton(true,false,true,false);Ticks(3);BowButton(false,false,false,false);
   Ticks(50);Require(uses[0]==0&&uses[1]==1);
   Ticks(50);Require(uses[0]==1&&uses[1]==1);
   EmptyLane();Queue(5);Ticks(15);Queue(7);Ticks(70);
   Require(shots.Count==0&&uses[1]==0&&cd[1]<=0);
   EmptyLane();Queue(5);Ticks(38);int emitted=shots.Count;Queue(1);Queue(7);Ticks(9);
   Require(emitted>0&&emitted<RainCount&&shots.Count==emitted&&_rainVolley==null&&uses[1]==1);
   Ticks(85);Require(uses[0]==0&&shots.Count==0);
   EmptyLane();Queue(5);Ticks(38);PracticePick(0);Ticks(35);
   Require(shots.Count==0&&_rainVolley==null);
   StartPractice(1);Queue(5);Ticks(100);Require(hits[1]>=3&&uses[1]==1);
   EmptyLane();PracticePick(6);PracticePick(8);Queue(5);Ticks(36);noticeT=0;
   Require(shots.Count==0&&Drawing);
   yield return Snap("fanDraw");
   for(int t=0;t<28&&shots.Count==0;t++)Ticks(1);
   Require(shots.Count==1&&Mathf.Abs(shots[0].factor-220)<.001f&&shots[0].speed==37.5f);
   FinishFan();
   Debug.Log($"RAIN FAST last={timer:F3} emitted={_rainIndex}");
   EmptyLane();h.p=-X*6;h.d=X;PracticePick(8);
   for(int i=0;i<2;i++){
     mob[i].wait=0;mob[i].p=h.p+RainDirection(0)*(11.9f+1.1f*i);
   }
   auto=false;mouseWorld=h.p+X*12;RainButton(false,false,false,true);Ticks(130);auto=true;
   Require(mob[0].hp<mob[0].max&&mob[1].hp==mob[1].max&&shots.Count==0);
   Debug.Log("RAIN RANGE 11.9m hit, 13m clear");
   StartPractice(1);
   PracticePick(0);PracticePick(1);PracticePick(2);
   Require(Has("R05")&&Has("R04")&&hammerCount==2);
   h.d=X;FireArrows(1);Require(shots.Count==2&&Mathf.Abs(shots[0].left-9.1f)<.001f);
   int before=hits[0];Ticks(48);Require(hits[0]-before==4);
   PracticePick(4);PracticePick(5);
   Require(Has("R01")&&Has("R02")&&hammerCount==2);
   mouseWorld=h.p+X*12;BowButton(true,false,true,false);Ticks(70);noticeT=0;
   yield return Snap("triple");
   BowButton(false,false,false,false);Ticks(1);Require(shots.Count==3&&shots[0].factor==88);Ticks(100);
   PracticePick(3);Require(hammerCount==1&&Has("R03")&&!Allowed(catalog[IndexOfReward("R04")]));
   BowButton(true,false,true,false);Ticks(70);Require(Drawing&&h.phase<.61f);Ticks(60);
   noticeT=0;yield return Snap("blastAim");
   int beforeBlast=hits[0];
   BowButton(false,false,false,false);Ticks(1);Require(shots.Count==1&&shots[0].factor==180);Ticks(14);
   Require(hits[0]-beforeBlast==1&&P("R03",1)==2.4f);
   Debug.Log($"BLAST CHECK radius={P("R03",1)} hits={hits[0]-beforeBlast}");
   yield return Snap("blastImpact");Ticks(56);
   StartPractice(1);PracticePick(5);panel["CR"]=0;
   for(int i=0;i<mob.Count;i++){mob[i].wait=i<4?0:99;mob[i].p=h.p+X*(2+3*i);}
   FireArrows(1);Ticks(95);
   Require(hits[0]==4&&amount[0]==88+75+64+54);
   int[] bounceDamage={88,75,64,54};
   for(int i=0;i<4;i++)Require(mob[i].max-mob[i].hp==bounceDamage[i]);
   Debug.Log($"BOUNCE CHECK total={amount[0]} 88/75/64/54");
   StartPractice(1);PracticePick(7);panel["CR"]=0;
   for(int i=1;i<mob.Count;i++)mob[i].wait=90;
   mob[0].p=h.p+X*1.55f;Queue(5);Ticks(83);
   Require(nums.Count==1&&nums[0].amount==amount[1]&&nums[0].target==mob[0]);
   noticeT=0;yield return Snap("denseArrows");Ticks(37);
   Require(hits[1]>1&&amount[1]==80+(hits[1]-1)*20);
   Debug.Log($"BOW CHECK {RainCount} arrows, {RainArc} degrees,  all 8 hammers, dense hits={hits[1]} damage={amount[1]}");
 }
 IEnumerator CheckDamageNumbers(){
   StartPractice();noticeT=0;panel["CR"]=0;
   // The first three targets are closer together than the old spatial merge radius.
   for(int i=0;i<3;i++)Direct(mob[i],0,basicForm.power,0,guaranteed:i==2);
   Require(nums.Count==3&&nums[0].amount==100&&nums[2].amount==150&&nums[1].target==mob[1]);
   Require(nums[2].critical&&nums[2].text==nums[2].amount+"!"&&nums[2].size>nums[0].size);
   TickNumbers(.09f);DrawFX(.09f);mode=Mode.Pause;yield return new WaitForEndOfFrame();
   mode=Mode.Fight;Shot("damageCleave");
   var target=mob[0];
   ClearFX();
   Echo(target,8,TickKind.Poison);Echo(target,8,TickKind.Poison);
   Echo(target,9,TickKind.Burn);Echo(target,7,TickKind.Bleed);
   Require(nums.Count==3&&nums[0].amount==16&&nums[1].amount==9&&nums[2].amount==7);
   timer+=ExtraWindow+.01f;Echo(target,8,TickKind.Poison);Require(nums.Count==4);
   ClearFX();
   var volley=new Volley();
   Direct(target,1,120,0,volley:volley);Direct(target,1,30,0,volley:volley);
   Direct(target,1,30,0,guaranteed:true,volley:volley);
   Direct(target,1,120,0,volley:new Volley());
   Require(nums.Count==3&&nums[0].amount==150&&nums[1].critical&&nums[2].amount==120);
   ClearFX();
   target.hp=7;h.jump=true;Direct(target,0,160,0);h.jump=false;
   Require(nums.Count==1&&nums[0].amount==7&&nums[0].size>25);
   ClearFX();
   Popup(h.p,"护盾",jade,false);
   for(int i=0;i<DamageLimit+3;i++)DamageText(mob[1],10,0,false,false,false,null,TickKind.None);
   DamageText(mob[1],20,0,false,true,false,null,TickKind.None);
   Echo(mob[1],3);
   Require(nums.Count==DamageLimit+1&&nums[0].text=="护盾"&&nums.Exists(t=>t.critical)&&!nums.Exists(t=>t.source==3));
   TickNumbers(1);Require(nums.Count==0);
   Debug.Log("DAMAGE TEXT CHECK complete");
 }
 IEnumerator CheckSwordTrial(){
   Require(SwordActor.Ready);
   StartPractice();CheckMenuClick();
   void Frames(int n,bool held=false){
     for(int i=0;i<n;i++){TickNumbers(.01f);TwinInput(held,false);Player(.01f);timer+=.01f;TickCombat(.01f);}
   }
   IEnumerator Capture(string label){
     View(.1f);h.rig.Pose(h,timer);h.rig.Pose(h,timer+.06f);
     foreach(var e in mob)e.rig.Pose(e,timer);
     DrawFX(.01f);
     mode=Mode.Pause;
     yield return new WaitForEndOfFrame();
     mode=Mode.Fight;Shot(label);
   }
   mouseAim=true;mouseWorld=h.p+Z*3;
   TwinInput(true,true);Frames(1,true);Require(!h.reverse&&!h.jump);Frames(140,true);
   Require(uses[0]==1&&h.act==0&&hits[0]>=2&&BonusSpeed()==0);
   TwinInput(true,true);Frames(1);Require(h.reverse);Frames(100);
   PracticePick(1);TwinInput(true,true);Frames(121,true);
   Require(uses[0]==6&&h.reverse);Frames(130);
   Require(uses[0]==6&&h.act==0);
   CheckSwordCadence();
   Debug.Log("SWORD INPUT single, alternating, sustained and release passed");
   StartPractice();PracticePick(2);PracticePick(4);
   Require(Has("J02")&&Has("J04")&&hammerCount==2);
   DraftGrowth();Require(_dropKind==AttributePool&&_options.Count==3);
   mouseAim=true;mouseWorld=h.p-Z*4;
   var beforeDodge=h.p;
   TwinInput(true,true);Frames(4);Queue(7);Frames(35);
   Require(swordStep==0&&Dist(h.p,beforeDodge)>3);h.p=beforeDodge;
   for(int step=0;step<2;step++){
     TwinInput(true,true);Frames(15);Require(h.reverse==(step==1)&&!h.jump);
     yield return Capture("swing"+step);Frames(75);
   }
   Require(hits[0]==0&&swordStep==2);
   // Aim at the distant dummy. Only the three close dummies are in the landing circle.
   V planted=h.p;float drift=0;
   void PlantedFrames(int count){
     for(int i=0;i<count;i++){Frames(1);drift=Mathf.Max(drift,Dist(h.p,planted));}
   }
   mouseWorld=mob[3].p;walk=X;TwinInput(true,true);PlantedFrames(9);
   Require(h.jump&&strikeIndex==0);
   yield return Capture("jump");
   var apex=h.rig.root.Find("root").localPosition;
   float peak=apex.y;
   PlantedFrames(9);
   Debug.Log($"LEAP step={swordStep} hits={hits[0]} waves={shots.Count} distance={Dist(h.p,beforeDodge)}");
   Require(swordStep==0&&hits[0]==3&&shots.Count==1&&mob[3].hp==mob[3].max);
   Require(shots[0].origin==planted&&drift<.00001f);
   yield return Capture("land");
   var contact=h.rig.root.Find("root").localPosition;
   float landed=contact.y;
   Require(Mathf.Abs(apex.x-contact.x)+Mathf.Abs(apex.z-contact.z)<.0001f);
   Debug.Log($"LEAP hip peak={peak} landing={landed}");
   Require(peak>landed+.5f);
   walk=V.zero;PlantedFrames(110);Require(hits[3]>=1&&drift<.00001f);
   TwinInput(true,true);Frames(25);Require(!h.jump&&!h.reverse&&swordStep==1);
   PlantedFrames(60);mouseAim=false;
   TwinInput(true,true);PlantedFrames(85);
   Require(swordStep==2);
   TwinInput(true,true);PlantedFrames(25);Require(h.jump);
   PlantedFrames(110);Require(swordStep==0&&drift<.00001f);
   Debug.Log($"SWORD THIRD manual and auto planted, wave and reset passed; max drift={drift:F6}");
   StartPractice();PracticePick(2);swordStep=2;walk=X;var launch=h.p;
   Queue(1);Frames(5);Queue(6);Frames(6);
   Require(h.jump&&h.p==launch&&strikeIndex==0&&uses[2]==0&&spirit==100);
   Frames(10);Require(hits[0]==3&&uses[2]==1&&h.act==6&&spirit==0);
   Debug.Log("LEAP BUFFER R after landing passed");
   CheckLeapTiming();
   StartPractice();PracticePick(2);swordStep=2;panel["CR"]=0;
   Vector3 anchor=h.p;
   float[] angles={0,60,-60,61,-61,180};
   for(int i=0;i<angles.Length;i++)mob[i].p=anchor+Turn(X,angles[i])*2.5f;
   BeginBasic();h.d=X;FireBasic();
   Require(h.p==anchor&&swing.angle==120&&hits[0]==3);
   for(int i=0;i<angles.Length;i++)Require(mob[i].max-mob[i].hp==(i<3?160:0));
   Debug.Log($"LEAP SECTOR angle={swing.angle} hits={hits[0]} damage={amount[0]}");
   StartPractice();PracticePick(4);
   for(int form=1;form<=3;form++){
     PracticePick(form);Require(Has(swordKeys[form])&&Has("J02"));
     PracticePick(form);Require(basicForm==forms[0]&&Has("J02")&&got.Count==1);
   }
   Debug.Log("PRACTICE CHECK sword form toggle keeps sword wave");
   StartPractice();PracticePick(5);Require(h.max==80&&h.hp==80);
   StartPractice();h.hp=72;PracticePick(5);Require(h.max==80&&h.hp==72);
   int hpUp=System.Array.FindIndex(stats,a=>a.id=="HP");
   Require(Grant(catalog.Length+hpUp)&&h.max==92&&h.hp==84);
   float initial=h.hp;TwinInput(true,true);Frames(90);Require(h.hp>initial);
   StartPractice();PracticePick(6);PracticePick(7);Queue(5);
   float beforePull=Dist(h.p,mob[4].p);
   for(int i=0;i<10;i++)Sim(.01f);
   Require(hits[1]==0&&Mathf.Abs(beforePull-Dist(h.p,mob[4].p)-.7f)<.002f);
   for(int i=0;i<170;i++)Sim(.01f);
   Require(zone!=null&&zone.radius>4&&Mathf.Abs(Dist(h.p,mob[4].p)-PullStop)<.02f);
   for(int i=0;i<255;i++){
     V previous=mob[4].p;Sim(.01f);Require(Dist(previous,mob[4].p)<.201f);
   }
   Require(zone==null&&Dist(h.p,mob[4].p)>2.9f);
   StartPractice();Queue(5);walk=X;var start=h.p;
   for(int i=0;i<405;i++){
     if(i==1||i==140||i==398)Queue(7);
     Sim(.01f);Require(h.dash<=0&&cd[3]<=0&&buffer!=7);
   }
   Require(zone==null&&Dist(h.p,start)>3);
   Queue(7);Sim(.01f);Require(h.dash>0);
   StartPractice();PracticePick(8);Queue(5);walk=X;start=h.p;Frames(50);
   Queue(7);Frames(50);Require(h.p==start&&h.dash<=0);
   Debug.Log("STORM CHECK mobile, rooted, no queued dash, dodge after end passed");
   Debug.Log("SWORD HAMMERS life, pull, launch, expansion and root passed");
   StartRun();CheckBasicAim();CheckGrowth();
   role=1;CheckGrowth();
   Debug.Log("SWORD CHECK END");
 }
 IEnumerator MeasurePull(){
   foreach(int who in new[]{0,2}){
     StartPractice(who);PracticePick(who==0?6:8);walk=V.zero;
     V origin=h.p;
     var edge=mob[who==0?4:1];
     if(who==0){edge.p=origin+X*3.99f;mob[5].p=origin-X*4.01f;}
     var inner=mob[0];
     Queue(5);
     for(int t=1;t<=130;t++){
       Sim(.01f);
       if(who==0&&t==1){
         Require(Dist(origin,edge.p)<3.95f&&Mathf.Abs(Dist(origin,mob[5].p)-4.01f)<.001f);
         Debug.Log($"SWORD PULL inside={Dist(origin,edge.p):F3} outside={Dist(origin,mob[5].p):F3}");
       }
       if(t!=1&&t!=20&&t!=40&&t!=70&&t!=100&&t!=130)continue;
       Debug.Log($"PULL SAMPLE role={who} t={t*.01f:F2} playerX={h.p.x-origin.x:F2} near={Dist(origin,inner.p):F2} outer={Dist(origin,edge.p):F2} outerHP={edge.hp:F0} nearHP={inner.hp:F0}");
       if(t==20||t==70){
         View(.1f);h.rig.Pose(h,timer);foreach(var e in mob)e.rig.Pose(e,timer);DrawFX(.01f);
         mode=Mode.Pause;
         yield return new WaitForEndOfFrame();
         mode=Mode.Fight;Shot($"pull{who}at{t}");
       }
     }
     if(who==0){Queue(7);Sim(.01f);Debug.Log($"STORM DASH={h.dash:F3} cooldown={cd[3]:F3}");}
   }
 }
 IEnumerator Check(){
   var args=System.Environment.GetCommandLineArgs();film=System.Array.IndexOf(args,"-film")>=0;logdir=args[System.Array.IndexOf(args,"-ashVerify")+1];
   rt=new RenderTexture(Screen.width,Screen.height,24);rt.Create();cam.targetTexture=rt;
   var end=new WaitForEndOfFrame();
   for(int i=0;i<6;i++)yield return end;
   if(System.Array.IndexOf(args,"-rescueFeedbackCheck")>=0){
     yield return CheckRescueFeedback();Application.Quit(verificationFailed?1:0);yield break;
   }
   if(System.Array.IndexOf(args,"-crawlCheck")>=0){
     yield return CheckCrawlPractice();Application.Quit(verificationFailed?1:0);yield break;
   }
   if(System.Array.IndexOf(args,"-bowTimingCheck")>=0){
     CheckBowTiming();Application.Quit(verificationFailed?1:0);yield break;
   }
   if(System.Array.IndexOf(args,"-uiCheck")>=0){
     yield return InterfaceCheck();Application.Quit(verificationFailed?1:0);yield break;
   }
   if(System.Array.IndexOf(args,"-swordCheck")>=0){
     Shot("title");
     yield return CheckSwordTrial();
     yield return CheckBowTrial();
     yield return CheckHammerTrial();
     yield return CheckDamageNumbers();
     yield return MeasurePull();
     CheckBalance();
     CheckPartyCombat();
     Application.Quit(verificationFailed?1:0);yield break;
   }
   if(System.Array.IndexOf(args,"-twinPreview")>=0){
     yield return TwinPreview();Application.Quit();yield break;
   }
   if(film){for(int k=0;k<30;k++){Shot("frame"+(filmCount++).ToString("D4"));yield return end;}}
   int arg=System.Array.IndexOf(args,"-ashRole");
   int chosen=arg<0?0:int.Parse(args[arg+1]);
   Shot("title");mode=Mode.Help;yield return end;Shot("help");
   OpenRoster();ChooseRole(chosen);yield return end;Shot("roster");
   bool reel=System.Array.IndexOf(args,"-rosterFilm")>=0;
   if(reel)for(int j=0;j<36;j++){Shot("frame"+(filmCount++).ToString("D4"));yield return end;}
   if(chosen!=0&&!SwordActor.Available(chosen)){Require(false);yield break;}
   Deploy();
   Require(mode==Mode.Fight&&role==chosen);
   if(chosen==0){
   var first=h.rig.root.InverseTransformPoint(h.rig.tip);
   h.Start(1,1/basicForm.rate);h.release=basicForm.wind*basicForm.rate;h.phase=.22f;h.rig.Pose(h,.1f);
   float delta=V.Distance(first,h.rig.root.InverseTransformPoint(h.rig.tip));
   Debug.Log("BLADE DELTA "+delta);
   Require(delta>.25f);h.act=0;h.phase=0;
   }
   Debug.Log("Full character rig "+SwordActor.Available(role)+" hero="+role);
   bool basic=false;
   float[] stops={.51f,.8f,1.51f,2.36f,2.69f,3.12f,5.6f,8.42f};int n=0,passes=0;
   bool spin=false,omni=false,heavy=false,royal=false,night=false;
   for(int frame=0;frame<14000;frame++){
    yield return end;
    if(mode==Mode.Fight){
      if(reel&&frame%2==0&&frame<468)Shot("frame"+(filmCount++).ToString("D4"));
      if(film&&frame%2==0&&(finale>0||timer<6.5f||(round==3&&waveKills<=10)||(boss!=null&&boss.enraged&&boss.hp>950))&&(filmCount<510||finale>0))Shot("frame"+(filmCount++).ToString("D4"));
      if(n<stops.Length&&timer>stops[n])Shot("play"+n++);
      if(!basic&&h.act==1&&h.phase>(role==1?.44f:.28f)){Shot("basic");basic=true;}
      if(!spin&&(role==1?shots.Exists(b=>b.volley.rain):role==0?zone!=null&&zone.age>.7f:h.act==5&&h.phase>.46f)){Shot("spin");spin=true;}
      if(!omni&&(high||h.act==6&&h.phase>.51f)){Shot("omni");omni=true;}
      if(!heavy&&round==3&&waveKills>=2){Shot("heavy");heavy=true;}
      if(boss!=null&&!royal&&boss.act!=0){Shot("king");royal=true;}
      if(finale>.71f&&finale<.73f)Shot("finale");
      if(boss!=null&&!night&&boss.enraged&&boss.act!=0){Shot("eclipse");night=true;}
      if(timer>6&&passes==0){Pause();yield return end;Shot("pause");mode=Mode.Fight;passes++;}
    }
    if(mode==Mode.Pick){
      if(!WithinReach){
        ApproachDrop(1f/60,(h.p.x>.4f?1:h.p.x<-.4f?2:0)|(h.p.z>.4f?8:h.p.z<-.4f?4:0));continue;
      }
      InteractDrop();Require(_rewardOpen);Shot("pick"+round);
      if(film&&round==1)for(int j=0;j<54;j++){Shot("frame"+(filmCount++).ToString("D4"));yield return end;}
      if(_dropKind==AttributePool)Shot("attributes");
      int count=got.Count;Pick(0);Require(got.Count==count+1);continue;
    }
    if(mode==Mode.Lost||mode==Mode.Won){Shot("result");Debug.Log("RESULT "+mode+" damage="+string.Join(",",amount)+" casts="+string.Join(",",uses)+" slashes="+slashes);break;}
   }
   Require(mode==Mode.Won||mode==Mode.Lost);
   if(film)for(int j=0;j<42;j++){Shot("frame"+(filmCount++).ToString("D4"));yield return end;}
   StartRun();h.hp=1;h.iframe=0;Hurt(12,h.p+Z);Sim(.008f);yield return end;Shot("lost");
   if(role==2){yield return CheckHammerTrial();}else CheckGrowth();
   CheckMenuClick();
   if(role==0){StartRun();CheckMovement();StartRun();CheckBasicAim();}
   else CheckNewHero();
   OpenRoster();ChooseRole(0);Deploy();Require(role==0&&got.Count==0&&shots.Count==0&&spirit==0);
   Debug.Log("VERIFY END");Application.Quit(verificationFailed?1:0);
 }
}
