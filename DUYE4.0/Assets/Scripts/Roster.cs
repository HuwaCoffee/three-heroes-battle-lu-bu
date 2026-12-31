using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class Ash {
 int role;
 readonly SwordActor[] lineup=new SwordActor[3];
 static readonly string[] Titles={"主宰","卓尔游侠","破晓辰星"};
 static readonly string[] Marks={"剑","弓","锤"};
 static readonly string[] Styles={"旋斩清场  ·  闪斩突袭","蓄力远射  ·  冰川控场","击退压阵  ·  范围治疗"};
 static readonly Color frost=Ink(0x8adfff);
 static readonly Color[] Accents={Ink(0xffb36b),Ink(0x8adfff),Ink(0xffdf83)};
 // The roster, lobby and manual share one description per ability.
 static readonly string[][] SkillBriefs={
   new[]{"挥刀斩击前方敌人。","旋转挥刀，持续伤害周围敌人。","在敌人间连续闪斩，期间无敌。"},
   new[]{"蓄力射箭，提升射程和伤害。","向前方扇形区域连续射箭。","升起冰川，阻挡近战攻击。"},
   new[]{"范围大，具有冲击力。","向前推进，横扫两次后砸地。","治疗友军，并打击落点敌人。"}};
 static string SkillName(int hero,int slot)=>kit[hero*4+slot+1].name;
 // Stage and controls share the same 1440 x 900 minimum canvas as Display.OnPostRender.
 const float DetailsWidth=544,StageGap=36;
 static float RosterWidth(float width)=>Min(1660,width-112);
 static float StageWidth(float width)=>RosterWidth(width)-DetailsWidth-StageGap;
 float RosterLeft=>cx-RosterWidth(W)*.5f;
 float SlotX(int i)=>RosterLeft+StageWidth(W)*(i+.5f)/3;
 readonly int[] _onStage={-1,-1,-1};
 readonly float[] _presentedAt=new float[3],_focus=new float[3];
 Vector4 _rosterSun;
 void HideRoster(){
   for(int i=0;i<3;i++){
     lineup[i]?.Release();lineup[i]=null;
     _onStage[i]=-1;_presentedAt[i]=-10;_focus[i]=0;
   }
 }
 bool oldTrial;
 void OpenRoster(bool trial=false){
   oldTrial=trial;
   Clear();mode=Mode.Roster;Music("Title");
   for(int i=0;i<3;i++)if(SwordActor.Available(i))lineup[i]=new SwordActor(i);
   _focus[role]=1;_presentedAt[role]=clock;
   StageRoster();
 }
 void ChooseRole(int id){
   role=(id+3)%3;
   if(mode==Mode.Roster){_presentedAt[role]=clock;Play("Click",.42f,.95f);}
 }
 void Deploy(){
   if(role!=0&&lineup[role]==null)return;
   bool soloCourt=oldTrial&&!_inRoom&&!auto;
   StartRun(false,!oldTrial&&!auto,court:soloCourt&&!_forgeClassic&&!_forgeReview);
   if(soloCourt){if(_forgeClassic)ElemBeginTrial();else if(_forgeReview)ForgeBegin();}
 }
 void LobbyModels(){
   if(showcase!=null||standIn!=null)HideHero();
   for(int i=0;i<3;i++){
     var p=_party.Players[i];
     int wanted=p.Active?p.Kind:-1;
     if(wanted==_onStage[i])continue;
     lineup[i]?.Release();
     lineup[i]=wanted>=0&&SwordActor.Available(wanted)?new SwordActor(wanted):null;
     _onStage[i]=wanted;_presentedAt[i]=clock;
     _focus[i]=i==MySeat?1:0;
   }
   StageRoster(true);
 }
 void StageRoster(bool lobby=false){
   float width=Max(1440,900*cam.aspect),height=width/cam.aspect;
   float stage=StageWidth(width),center=-(DetailsWidth+StageGap)*.5f;
   float pixels=Min(132,stage/6.25f);
   int seat=lobby?MySeat:role;
   float foot=lobby?62:106;
   cam.orthographicSize=height/(2*pixels);cam.transform.rotation=Q.Euler(21,0,0);
   cam.transform.position=(Y*(foot/Cos(21*Deg2Rad))-X*center)/pixels-cam.transform.forward*29;
   Shader.SetGlobalFloat("_Night",.72f);
   _rosterSun=new Vector4(.5f+(center+(seat-1)*stage/3)/width,.5f+(174-foot)/height,Min(214,stage*.25f)/height,1);
   for(int i=0;i<3;i++){
     var model=lineup[i];if(model==null)continue;
     bool on=i==seat;
     float focus=_focus[i]=MoveTowards(_focus[i],on?1:0,FrameStep*5);
     float age=clock-_presentedAt[i];
     int hero=lobby?_onStage[i]:i;
     Color tint=Accents[hero];
     // Allow for the hammer head swinging out past the right shoulder on recovery.
     float inset=i==2&&hero==2?24*focus:0;
     V place=X*(((i-1)*stage/3-inset)/pixels)+Z*((1-focus)*.95f);
     model.root.SetPositionAndRotation(place,Q.Euler(0,158+i*6+Sin(clock*.6f+i)*4,0));
     model.Present(clock+i*.65f,age,focus,lobby);
     float radius=Lerp(.85f,1.12f,focus);
     dark.Disc(place+Y*.018f,radius,A(Color.black,.82f),true);
     glow.Halo(place+Y*.03f,radius,on?.026f:.012f,A(tint,on?.97f:.40f),0,PI*2,96);
     if(!on)continue;
     for(int j=0;j<6;j++)glow.Halo(place+Y*.03f,radius+.065f,.03f,A(tint,.74f),j*PI/3+clock*.45f,.33f,16);
     Shader.SetGlobalColor("_Torch",tint);
     Shader.SetGlobalVector("_Flare",new Vector4(place.x,1,-.65f,1.6f));
   }
   dark.Flush();glow.Flush();
 }
 // In a lobby the local seat can differ from the most recent solo choice.
 static readonly string[] SkillKinds={"普攻","特殊","大招"};
 static readonly string[] SkillKeys={"左键 / Q / J","右键 / E","R"};
 int _detailsHero=-1;
 void RosterDetails(int who,float x,float y,bool expedition){
   _detailsHero=who;
   ForgeBoard board=_forgeReview&&ElementRoster&&!_forgeClassic?SavedForge(who):null;
   Color tint=Accents[who];
   float w=DetailsWidth;
   // Solo hero tabs already show each play style. Keep the extra line for lobby or loadout details.
   float trim=board==null&&!_inRoom?46:0;
   y+=trim*.5f;
   Sheet(x,y,w,620-trim,tint,.94f);
   ForgeText(Titles[who],x+33,y+14,w-151,78,48,ivory,1,4);
   Box(x+w-115,y+39,80,36,A(tint,.14f));
   T(who==1?"远程":"近战",x+w-115,y+38,80,36,19,tint);
   if(board!=null){
     string dodge=ForgeOriginal(who,3).name+(board.Special(3)!=""?" · "+FName(board.Special(3)):"");
     WOneLine("空格   "+dodge,x+35,y+91,276,37,19,tint,1);
     WOneLine("黄孔已装 "+board.Count+" 件",x+w-203,y+91,168,37,18,fog,2);
   }else if(_inRoom)T(Styles[who],x+36,y+94,w-70,37,21,tint,1);
   y-=trim;
   Ornament(x+w*.5f,y+150,w-48,brass);
   if(!_forgeClassic&&!_forgeReview){
     for(int j=0;j<4;j++){
       var move=Token(DB.basic[who,j]);float top=y+164+j*100;
       RelicItem(move,x+30,top+5,72);
       WOneLine(DawnLines[j]+"    "+move.name,x+123,top,265,41,24,DawnHues[j],1,true);
       Cap(j<3?SkillKeys[j]:"空格",x+w-137,top+4,108,true);
       WOneLine(move.play,x+123,top+40,w-165,36,19,ivory,1);
       if(j<3)Fade(x+40,top+89,w-76,1,A(brass,.52f),A(brass,.12f));
     }
     WOneLine("初始 "+DB.start+" C     ·     F  商店     P  装配    K  锻体",x+30,y+562,w-60,39,18,wWarm);
     return;
   }
   for(int j=0;j<3;j++){
     float v=y+171+j*145;
     Color c=hue[j];
     Icon(j*4,x+34,v+10,71,who);
     Frame(x+34,v+10,71,71,A(c,.82f),1.6f);
     T(SkillKinds[j],x+24,v+85,91,31,18,c);
     ForgeText(SkillName(who,j),x+130,v+9,255,46,29,ivory,1,2);
     Cap(SkillKeys[j],x+w-136,v+19,103);
     if(board==null)WOneLine(SkillBriefs[who][j],x+130,v+61,w-155,39,20,Ink(0xe0d8cc),1);
     else ForgeText(ForgeBrief(board,j),x+130,v+56,w-155,67,19,Ink(0xe0d8cc),1,.4f,true);
     if(j<2)Fade(x+30,v+130,w-60,1.3f,A(brass,.42f),A(brass,.09f));
   }
 }
 void RoleTab(int i,float x,float y,float width,bool on,bool hot,bool solo){
   Color c=on?Accents[i]:hot?paper:brass;
   float ht=solo?84:54;
   Box(x,y,width,ht,A(coal,.9f));
   Fade(x,y,width,ht,A(c,on?.26f:hot?.16f:.055f),A(c,0),true);
   if(on||hot)Frame(x,y,width,ht,A(c,on?.9f:.5f));
   if(on){Pin(x+width*.5f,y,12,c);Box(x+14,y+ht-3,width-28,2,c);}
   Cap((i+1).ToString(),x+14,y+(ht-26)/2,30,on);
   ForgeText(Titles[i],x+38,y+(solo?9:4),width-49,solo?40:43,solo?28:22,on?c:ivory,0,2);
   if(solo)T(Styles[i],x+30,y+47,width-45,27,16,on?paper:fog);
 }
 void RosterScreen(bool lobby=false){
   float left=RosterLeft,stage=StageWidth(W),right=W-left;
   int who=lobby?_party.Players[MySeat].Kind:role;
   Fade(0,0,W,cy-180,Ink(0x07080c,.93f),A(shadow,0),true);
   Fade(0,cy+22,W,H-cy-22,A(shadow,0),Ink(0x07080b,1),true);
   Fade(right-DetailsWidth-95,0,DetailsWidth+95+left,H,A(shadow,0),A(shadow,.82f));
   float head=cy-427;
   Insignia(lobby?1:0,left+23,head+40,ochre);
   ForgeText(lobby?"出征队伍":"选择英雄",left+62,head,205,77,40,ivory,1,4);
   T(lobby?$"三人联机    {_party.Count} / 3":oldTrial?"铸庭试炼":"雾钟远征 · 单人",left+274,head+8,272,65,20,ochre,1);
   Fade(left,head+83,right-left,1.5f,brass,A(brass,.23f));
   Diamond(left,head+83,8,ochre);
   if(lobby)T($"队号  {_party.RoomNumber:D5}     /     我是 P{MySeat+1}",right-494,head+8,492,65,21,paper,2);Diamond(right,head+83,8,ochre);
   RosterDetails(who,right-DetailsWidth,cy-314,lobby?_party.Expedition:!oldTrial);
   float step=stage/3;
   for(int i=0;i<3;i++){
     float mid=SlotX(i);
     if(!lobby){
       float x=mid-step*.5f+7;
       bool hot=Hot(x,cy-304,step-14,580);
       RoleTab(i,x,cy+186,step-14,i==role,hot,true);
       if(hot&&click){click=false;ChooseRole(i);return;}
       continue;
     }
     bool mine=i==MySeat;
     int kind=_onStage[i];
     Color c=mine?Accents[who]:ivory;
     if(kind<0){
       Pin(mid,cy-86,39,A(brass,.8f));
       T($"P{i+1}   等待加入",mid-step/2,cy+114,step,59,23,fog,0,true);
       continue;
     }
     bool ready=_party.Players[i].Ready;
     string seat=$"P{i+1}   "+(i==0?"房主":ready?"已准备":"未准备")+(mine?"  ·  我":"");
     T(seat,mid-step/2,cy+108,step,30,18,ready?jade:mine?gold:fog);
     T(Titles[kind],mid-step/2,cy+138,step,42,27,c,0,true);
     if(_party.Expedition){
       var carried=mine&&!ready?_port.Equipped(kind):_party.Players[i].keepsake;
       if(carried!=Relic.None){
         PortIcon(carried,mid-57,cy+195,32);
         WOneLine(PortName(carried),mid-35,cy+178,125,34,18,wWarm,1,true);
       }else WOneLine("未携带信物",mid-step/2,cy+178,step,34,17,fog);
     }else if(mine)Ornament(mid,cy+189,step-32,c);
   }
   if(lobby){
     T("我的英雄",left,cy+220,122,54,20,ochre,1);
     float gap=(stage-112)/3;
     for(int i=0;i<3;i++){
       float x=left+112+gap*i;
       bool hot=Hot(x,cy+220,gap-12,54);
       RoleTab(i,x,cy+220,gap-12,i==who,hot,false);
       if(Tap(hot)){
         if(i==who)_presentedAt[MySeat]=clock;
         else _pick=i+1;
       }
     }
     string hint=_link.Host?(_party.CanStart?"全员已准备":_party.Count<3?"等待三人到齐":"等待队员准备"):_party.Players[MySeat].Ready?"已准备，切换英雄将取消准备":"选定英雄后，请点击准备";
     T(Time.unscaledTime<_tipUntil?_tip:hint,left,cy+282,stage,46,18,gold);
   }
   float bottom=cy+350;
   Box(left,bottom-22,right-left,1,A(brass,.36f));
   if((lobby?_party.Expedition:!oldTrial)&&PortRosterEntry(lobby,who,left,bottom,stage))return;
   if(lobby){
     if(Btn(_link.Host?"解散房间":"离开房间",left,bottom,191,false,56)){if(_link.Host&&_party.Count>1)_overlay=Overlay.LeaveRoom;else CoopLeave();return;}
     if(Btn("复制邀请   C",right-DetailsWidth,bottom,212,false,56))CoopCopy();
     if(_link.Host){
       if(_party.CanStart){
         if(Btn("开始出征   Enter",right-312,bottom-5,312,true,66))CoopBegin();
       }else{
         Box(right-312,bottom-5,312,66,A(shadow,.87f));Frame(right-312,bottom-5,312,66,line);
         T(_party.Count<3?"等待加入":"等待准备",right-312,bottom-5,312,66,23,fog);
       }
     }else{
       bool ready=_party.Players[MySeat].Ready;
       if(Btn(ready?"取消准备   Enter":"准备   Enter",right-312,bottom-5,312,!ready,66))ToggleReady();
     }
   }else{
     if(Soft("Esc    返回",left,bottom,151,56)){Menu();return;}
     if(oldTrial&&(_forgeClassic||_forgeReview)){
       if(_forgeClassic){
         if(ElemRoster(left+217,bottom,stage-217))return;
       }else if(Btn("技能强化   B",right-DetailsWidth,bottom,182,false,56)){ForgeOpen();return;}
     }
     if(!_forgeClassic&&!_forgeReview){
       if(Btn("配装试招   F3",right-DetailsWidth,bottom,182,false,56)){DawnStudy(role);return;}
       if(!oldTrial&&Soft("渡口合练   F1",right-DetailsWidth-202,bottom,186,56)){DawnTrain(role);return;}
     }
     if(Btn(oldTrial?"进入试炼    Enter":"出征    Enter",right-342,bottom-5,342,true,66))Deploy();
   }
 }
}
