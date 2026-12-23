using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using Q=UnityEngine.Quaternion;
public partial class Ash {
 int role;
 readonly SwordActor[] lineup=new SwordActor[3];
 static readonly string[] Titles={"剑圣","卓尔游侠","破晓辰星"};
 static readonly string[] Marks={"剑","弓","锤"};
 static readonly string[] Styles={"近战  /  连斩突袭","远程  /  穿透控场","重锤  /  击退压阵"};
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
 void HideRoster(){
   for(int i=0;i<3;i++){lineup[i]?.Release();lineup[i]=null;}
 }
 void OpenRoster(){
   Clear();mode=Mode.Roster;Music("Title");
   for(int i=0;i<3;i++)if(SwordActor.Available(i))lineup[i]=new SwordActor(i);
   StageRoster();
 }
 void ChooseRole(int id){role=(id+3)%3;Play("Choose",.3f);}
 void Deploy(){
   if(role!=0&&lineup[role]==null)return;
   StartRun();
 }
 readonly int[] _onStage={-1,-1,-1};
 void LobbyModels(){
   if(showcase!=null||standIn!=null)HideHero();
   for(int i=0;i<3;i++){
     var p=_party.Players[i];
     int wanted=p.Active?p.Kind:-1;
     if(lineup[i]!=null&&_onStage[i]!=wanted){lineup[i].Release();lineup[i]=null;}
     if(wanted>=0&&lineup[i]==null&&SwordActor.Available(wanted))lineup[i]=new SwordActor(wanted);
     _onStage[i]=wanted;
   }
   StageRoster(true);
 }
 void StageRoster(bool lobby=false){
   float k=Max(1,1.6f/cam.aspect);
   cam.orthographicSize=3.54f*k;cam.transform.rotation=Q.Euler(19,0,0);
   cam.transform.position=Y*.74f-cam.transform.forward*29;
   Shader.SetGlobalFloat("_Night",.65f);
   for(int i=0;i<3;i++){
     if(lineup[i]==null)continue;
     V place=X*((i-1)*3.25f);
     var model=lineup[i];model.root.position=place;
     model.root.rotation=Q.Euler(0,159+(i-1)*8+Sin(clock*.6f+i)*5,0);
     model.Idle(clock+i*.65f);
     bool selected=lobby?i==MySeat:role==i;Color tint=Accents[lobby?_onStage[i]:i];
     dark.Disc(place+Y*.018f,1.15f,A(Color.black,.83f),true);
     glow.Halo(place+Y*.03f,1.22f,selected?.025f:.011f,A(tint,selected?.96f:.32f),0,PI*2,96);
     if(selected){
       for(int j=0;j<6;j++)glow.Halo(place+Y*.03f,1.29f,.03f,A(tint,.63f),j*PI/3+clock*.45f,.33f,16);
       Shader.SetGlobalColor("_Torch",tint);
       Shader.SetGlobalVector("_Flare",new Vector4(place.x,1,-.95f,1.55f));
     }
   }
   dark.Flush();glow.Flush();
 }
 void RosterScreen(bool lobby=false){
   Fade(0,0,W,cy-73,Ink(0x07080c,1),A(shadow,0),true);
   Fade(0,cy+4,W,H-cy-4,A(shadow,0),Ink(0x08090e,.99f),true);
   Caption(lobby?"队 伍    "+_party.Count+" / 3":"选 择 英 雄",cy-426);
   for(int i=0;i<3;i++){
     float x=cx+(i-1)*413-186,y=cy-308;
     bool on=lobby?i==MySeat:i==role;
     bool hot=!lobby&&Hot(x,y,372,532);
     int who=lobby?_onStage[i]:i;
     Color c=who<0?brass:Accents[who];
     if(!on)Box(x,y,372,532,A(shadow,hot?.07f:who<0?.62f:.20f));
     Fade(x,y+317,372,215,A(shadow,0),A(shadow,1),true);
     Frame(x,y,372,532,on?c:hot?paper:A(brass,.4f),on?2:1.25f);
     if(on){Ornament(x+186,y,373,c);Box(x+30,y+530,312,2,c);}
     if(lobby){
       T((i==0?"房主":"队员 "+(i+1))+(on?"  ·  我":""),x,y+14,372,40,20,on?gold:ivory);
     }else Cap((i+1).ToString(),x+16,y+17,32,on);
     if(who<0){
       Pin(x+186,y+230,47,brass);
       T("等待加入",x,y+416,372,68,26,fog,0,true);
     }else{
       T(Titles[who],x,y+427,372,54,35,on?c:ivory,0,true);
       T(Styles[who],x,y+478,372,37,18,on?paper:fog);
     }
     if(Tap(hot)){ChooseRole(i);return;}
   }
   if(lobby){
     for(int i=0;i<3;i++)if(Btn((i+1)+"   "+Marks[i],cx-260+i*178,cy+247,164,_party.Players[MySeat].Kind==i,46))_pick=i+1;
     if(Time.unscaledTime<_tipUntil)Mid(_tip,cy+305,19,gold);
     if(Btn(_link.Host?"解散房间":"离开房间",cx-598,cy+354,186,false,54)){CoopLeave();return;}
     if(Btn("复制邀请   C",cx-166,cy+352,332,true,58))CoopCopy();
     if(_link.Host){
       if(Btn("开始出征   Enter",cx+332,cy+349,266,true,64)){CoopBegin();return;}
     }else T("等待房主开始",cx+342,cy+350,254,60,21,paper,2);
     return;
   }
   for(int j=0;j<3;j++){
     float x=cx+(j-1)*296-130,y=cy+250;
     Icon(j*4,x+18,y,50);Frame(x+18,y,50,50,brass);
     T(key[j]+"    "+skills[j],x+87,y,200,50,21,Accents[role],1,true);
     if(Hot(x,y,260,52))T(desc[j],cx-500,y+54,1000,38,18,paper);
   }
   if(Btn("返回   Esc",cx-598,cy+354,182,false,54)){Menu();return;}
   if(Btn("出 征    Enter",cx-172,cy+346,344,true,68)){Deploy();return;}
   if(Btn("试玩",cx+416,cy+354,182,false,54)){EnterPractice(role);return;}
 }
}
