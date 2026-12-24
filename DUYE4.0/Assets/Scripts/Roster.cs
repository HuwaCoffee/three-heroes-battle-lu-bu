using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class Ash {
 int role;
 readonly SwordActor[] lineup=new SwordActor[3];
 static readonly string[] Titles={"剑圣","卓尔游侠","破晓辰星"};
 static readonly string[] Marks={"剑","弓","锤"};
 static readonly string[] Styles={"旋斩清场  ·  闪斩突袭","蓄力远射  ·  高地控场","击退压阵  ·  范围治疗"};
 static readonly string[] Energy={"能量","能量","辉光"};
 static readonly Color frost=Ink(0x8adfff);
 static readonly Color[] Accents={Ink(0xffb36b),Ink(0x8adfff),Ink(0xffdf83)};
 static readonly string[][] Kits={null,
   new[]{"蓄力箭","箭雨","冰川高地","衍生攻击"},
   new[]{"重锤","星旋","日陨","衍生攻击"}};
 static readonly string[][] Hints={null,
   new[]{"按住瞄准，松开发射。蓄力越久，射程越远。",$"按住瞄准，松开后沿 {RainArc}° 扇面从右往左射出 {RainCount} 支箭。","展开高地阻挡近战，可移动射击，离开即结束。"},
   new[]{"下砸与横抡交替，每次挥锤击退普通敌人。",$"向前抡锤 {StarTravel} 米后砸地，WASD 可微调方向。","落点治疗友方 3 次，落地时重击范围内敌人。"}};
 string[] skills=>role==0?swordSkills:Kits[role];
 string[] desc=>role==0?swordDesc:Hints[role];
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
 void OpenRoster(){
   Clear();mode=Mode.Roster;Music("Title");
   for(int i=0;i<3;i++)if(SwordActor.Available(i))lineup[i]=new SwordActor(i);
   _focus[role]=1;_presentedAt[role]=clock;
   StageRoster();
 }
 void ChooseRole(int id){
   role=(id+3)%3;
   if(mode==Mode.Roster)_presentedAt[role]=clock;
   Play("Choose",.3f);
 }
 void Deploy(){
   if(role!=0&&lineup[role]==null)return;
   StartRun();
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
 // Cache the copy per hero. Lobby selection is independent of the last solo role.
 static readonly string[] SkillKinds={"普攻","特殊","大招"};
 static readonly string[] SkillKeys={"左键 / Q / J","右键 / E","R"};
 readonly string[] _rosterEffects=new string[3],_rosterTips=new string[3],_rosterRules=new string[3];
 int _detailsHero=-1;
 void DescribeHero(int who){
   if(who==_detailsHero)return;
   _detailsHero=who;
   var cast=kit[who*4+2];var ult=kit[who*4+3];
   _rosterRules[0]=who==0?"点按":who==1?"按住蓄力":"近身扇扫";
   _rosterRules[1]=$"冷却 {cast.cd:0.#} 秒";
   _rosterRules[2]=Energy[who]+"蓄满";
   switch(who){
     case 0:
       _rosterEffects[0]="每次点按挥出一刀，左右交替。";
       _rosterTips[0]="左键手动瞄准，Q 或 J 自动瞄准。";
       _rosterEffects[1]=$"旋斩 {cast.life} 秒，每 {cast.period} 秒造成范围伤害。";
       _rosterTips[1]="旋转时可移动，无法冲刺。";
       _rosterEffects[2]="在附近敌人间闪斩，最多连斩 8 次。";
       _rosterTips[2]="全程无敌，附近无目标时保留能量。";
       break;
     case 1:
       _rosterEffects[0]="按住瞄准，松开射出一箭。";
       _rosterTips[0]="蓄力越久，射程越远，伤害越高。";
       _rosterEffects[1]="按住瞄准，松开后从右向左扫射。";
       _rosterTips[1]=$"沿 {RainArc}° 扇面射出 {RainCount} 支箭。";
       _rosterEffects[2]=$"展开高地阻挡近战，持续 {ult.life} 秒。";
       _rosterTips[2]="圈内可移动射击，离开即结束。";
       break;
     default:
       _rosterEffects[0]="交替下砸与横抡，击退普通敌人。";
       var hammer=System.Array.Find(forms,f=>f.id==kit[who*4+1].id);
       _rosterTips[0]=$"挥锤覆盖前方 {hammer.angle}°，适合打散敌群。";
       _rosterEffects[1]=$"向前推进 {StarTravel} 米，横扫两次后砸地。";
       _rosterTips[1]="用 WASD 微调前进方向。";
       _rosterEffects[2]=$"治疗落点附近的友方 {SunBeats} 次。";
       _rosterTips[2]=$"每次回复 {SunHeal*100}% 生命，落地时重击敌人。";
       break;
   }
 }
 void RosterDetails(int who,float x,float y){
   DescribeHero(who);
   Color tint=Accents[who];
   float w=DetailsWidth;
   Sheet(x,y,w,620,tint,.94f);
   T(Titles[who],x+33,y+17,w-151,78,53,ivory,1,true);
   Box(x+w-115,y+39,80,36,A(tint,.14f));
   T(who==0?"近战":who==1?"远程":"重锤",x+w-115,y+38,80,36,19,tint);
   T(Styles[who],x+36,y+94,w-70,37,21,tint,1);
   Ornament(x+w*.5f,y+150,w-48,brass);
   for(int j=0;j<3;j++){
     float v=y+171+j*145;
     Color c=hue[j];
     Icon(j*4,x+34,v+10,71,who);
     Frame(x+34,v+10,71,71,A(c,.82f),1.6f);
     T(SkillKinds[j],x+24,v+85,91,31,18,c);
     T(kit[4*who+j+1].name,x+130,v+1,171,45,29,ivory,1,true);
     T(_rosterRules[j],x+289,v+4,119,39,17,c,2);
     Cap(SkillKeys[j],x+w-125,v+11,93,true);
     T(_rosterEffects[j],x+130,v+48,w-149,32,20,Ink(0xfff3e6),1);
     T(_rosterTips[j],x+130,v+81,w-149,32,18,Ink(0xd1c7bc),1);
     if(j<2)Fade(x+30,v+130,w-60,1.3f,A(brass,.42f),A(brass,.09f));
   }
 }
 void RoleTab(int i,float x,float y,float width,bool on,bool hot,bool solo){
   Color c=on?Accents[i]:hot?paper:brass;
   float ht=solo?84:54;
   Box(x,y,width,ht,A(coal,.9f));
   Fade(x,y,width,ht,A(c,on?.26f:hot?.16f:.055f),A(c,0),true);
   Frame(x,y,width,ht,A(c,on||hot?1:.52f),on?2:1);
   if(on){Pin(x+width*.5f,y,14,c);Box(x+14,y+ht-4,width-28,2,c);}
   Cap((i+1).ToString(),x+14,y+(ht-26)/2,30,on);
   T(Titles[i],x+38,y+(solo?9:4),width-49,solo?40:43,solo?28:22,on?c:ivory,0,true);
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
   T(lobby?"出征队伍":"选择英雄",left+62,head,242,77,40,ivory,1,true);
   T(lobby?$"三人联机    {_party.Count} / 3":"单人出征",left+274,head+8,272,65,20,ochre,1);
   T(lobby?"按 1 / 2 / 3 切换自己的英雄":"点击英雄或按 1 / 2 / 3 切换",right-445,head+8,445,65,19,fog,2);
   Fade(left,head+83,right-left,1.5f,brass,A(brass,.23f));
   Diamond(left,head+83,8,ochre);Diamond(right,head+83,8,ochre);
   RosterDetails(who,right-DetailsWidth,cy-314);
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
       T("等待加入",mid-step/2,cy+114,step,59,23,fog,0,true);
       continue;
     }
     string seat=(i==0?"房主":"队员 "+(i+1))+(mine?"  ·  我":"");
     T(seat,mid-step/2,cy+108,step,30,18,mine?gold:fog);
     T(Titles[kind],mid-step/2,cy+138,step,42,27,c,0,true);
     if(mine)Ornament(mid,cy+189,step-32,c);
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
     if(Time.unscaledTime<_tipUntil)T(_tip,left,cy+282,stage,46,18,gold);
   }
   float bottom=cy+350;
   Box(left,bottom-22,right-left,1,A(brass,.36f));
   if(lobby){
     if(Btn(_link.Host?"解散房间":"离开房间",left,bottom,191,false,56)){CoopLeave();return;}
     if(Btn("复制邀请   C",right-DetailsWidth,bottom,212,false,56))CoopCopy();
     if(_link.Host){
       if(Btn("开始出征   Enter",right-312,bottom-5,312,true,66))CoopBegin();
     }else T("等待房主开始",right-312,bottom,312,56,23,paper);
   }else{
     if(Btn("返回   Esc",left,bottom,191,false,56)){Menu();return;}
     if(Btn("试玩",right-DetailsWidth,bottom,182,false,56)){EnterPractice(role);return;}
     if(Btn("出征    Enter",right-342,bottom-5,342,true,66))Deploy();
   }
 }
}
