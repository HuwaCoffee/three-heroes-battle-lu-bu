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
 void StageRoster(){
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
     bool selected=role==i;
     dark.Disc(place+Y*.018f,1.15f,A(Color.black,.83f),true);
     glow.Halo(place+Y*.03f,1.22f,selected?.025f:.011f,A(Accents[i],selected?.96f:.32f),0,PI*2,96);
     if(selected){
       for(int j=0;j<6;j++)glow.Halo(place+Y*.03f,1.29f,.03f,A(Accents[i],.63f),j*PI/3+clock*.45f,.33f,16);
       Shader.SetGlobalColor("_Torch",Accents[i]);
       Shader.SetGlobalVector("_Flare",new Vector4(place.x,1,-.95f,1.55f));
     }
   }
   dark.Flush();glow.Flush();
 }
 void RosterScreen(){
   Box(0,0,W,H,A(shadow,.08f));
   ink.mainTexture=Texture2D.whiteTexture;ink.SetPass(0);GL.Begin(GL.QUADS);
   void Shade(float y,float alpha,float bottom,float endAlpha){
     GL.Color(A(shadow,alpha));Vertex(0,y,0,0);Vertex(W,y,1,0);
     GL.Color(A(shadow,endAlpha));Vertex(W,bottom,1,1);Vertex(0,bottom,0,1);
   }
   Shade(0,1,cy-334,1);Shade(cy-334,1,cy-119,0);
   Shade(cy+46,0,cy+245,.88f);Shade(cy+245,.88f,H,.98f);
   GL.End();
   Mid("选 择 英 雄",cy-412,46,ivory,true);
   Rule(cx,cy-331,500);
   for(int i=0;i<3;i++){
     float x=cx+(i-1)*413-189,y=cy-298;
     bool on=i==role,hot=Hot(x,y,378,540);
     Color c=Accents[i];
     if(!on)Box(x,y,378,540,A(shadow,hot?.09f:.22f));
     Box(x,y+414,378,126,A(shadow,.89f));
     Frame(x,y,378,540,on?c:hot?ivory:line,on?2:1);
     if(on){Box(x+1,y+1,376,3,c);Diamond(x+189,y,12,c);}
     Diamond(x+34,y+34,27,brass);Diamond(x+34,y+34,25,shadow);
     T((i+1).ToString(),x+11,y+14,46,39,20,ivory);
     T(Titles[i],x,y+424,378,57,35,on?c:ivory,0,true);
     T(lineup[i]==null?"本地模型未载入":Styles[i],x,y+482,378,39,19,on?ivory:fog);
     if(hot&&click){ChooseRole(i);click=false;}
   }
   for(int j=0;j<3;j++){
     float x=cx+(j-1)*413-192;
     T(key[j]+"   "+skills[j],x,cy+254,384,37,21,Accents[role]);
     T(desc[j],x-5,cy+293,394,39,16,ivory);
   }
   if(Btn("返回标题   Esc",cx-573,cy+360,200)) {Menu();return;}
   if(Btn("进 入 战 斗    Enter",cx-172,cy+351,344,true,70)){Deploy();return;}
   T("←  →   或   1  2  3   切换",cx+295,cy+363,300,48,18,fog);
 }
}
