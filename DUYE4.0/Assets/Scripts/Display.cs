using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash {
 static string[] swordSkills={"单刀","剑刃风暴","无敌斩","衍生攻击"};
 static string[] swordDesc={"点按一次挥一刀，两种姿态交替。连续斩击可长按。","移动旋斩 3 秒，每 0.3 秒造成一次范围伤害。","能量满时闪斩 8 次，全程无敌。"};
 string BasicKey=>role==1?"按住 Q 蓄力，松开射出 ":role==0&&!Has("J01")?"点按 Q ":"按住 Q ";
 string ActionName(int i)=>role==2&&h!=null&&i==0&&h.unarmed?"空手":role==2&&i==1&&Has("H06")?
    (hammerState==1||hammerState==2?"飞身拾锤":hammerState==3?"回锤":"飞星神锤"):i==0&&h!=null?basicForm.name:skills[i];
 static string[] key={"Q","E","R","空格"};
 static Color[] hue={Ink(0xffd686),Ink(0xff8844),Ink(0x61ffec),Ink(0xf4eee0)};
 static Color ivory=Ink(0xffefd3),fog=Ink(0xc4c4c3),brass=Ink(0xc7a365),shadow=Ink(0x0a0b0f),line=Ink(0x605142);
 Font titleFont,regular;float W,H,sc,cx,cy,pickTime;Vector2 mp;
 bool click;Material ink,glyph;
 Mode? pendingClick;
 Vector2 clickPosition;
 Dictionary<string,AudioClip> clips=new();AudioSource music;AudioSource[] voices=new AudioSource[16];int voice;
 float volume=.72f;
 void AudioInit(){
   foreach(var a in Resources.LoadAll<AudioClip>(""))clips[a.name]=a;
   music=gameObject.AddComponent<AudioSource>();music.loop=true;music.volume=.49f;
   for(int i=0;i<voices.Length;i++)voices[i]=gameObject.AddComponent<AudioSource>();
 }
 void Play(string name,float volume=.84f,float pitch=1){
   if(!clips.TryGetValue(name,out var clip))return;
   var a=voices[voice++%voices.Length];a.clip=clip;a.pitch=pitch;a.volume=volume;a.Play();
 }
 void Music(string name){if(!clips.ContainsKey(name))return;music.clip=clips[name];music.Play();}
 void SoundStep(float dt){
   AudioListener.volume=muted||auto?0:volume;
   music.volume=MoveTowards(music.volume,mode==Mode.Pause||mode==Mode.Pick?.12f:.5f,dt*1.6f);
 }
 void InitUI(){
  ink=new Material(Resources.Load<Shader>("Overlay"));glyph=new Material(Resources.Load<Shader>("Letterpress"));
  
  regular=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","SimHei","Arial"},24);
  titleFont=Font.CreateDynamicFontFromOSFont(new[]{"STZhongsong","SimSun","Microsoft YaHei"},62);
 }
 void MenuInput(){
  if(auto)return;
  // Capture the press during Update. The editor may render after the input edge has cleared.
  bool leftPressed=Input.GetMouseButtonDown(0);
  ReadLeftButton(Input.GetMouseButton(0),leftPressed);
  if(mode!=Mode.Fight&&leftPressed){
    pendingClick=mode;
    clickPosition=Input.mousePosition;
  }
  if(Key(KeyCode.F11))Screen.fullScreenMode=Screen.fullScreen?FullScreenMode.Windowed:FullScreenMode.FullScreenWindow;
  if(Key(KeyCode.M))muted=!muted;
  if(Key(KeyCode.F2)&&mode==Mode.Fight)clean=!clean;
  if(mode==Mode.Title&&(Key(KeyCode.F6)||Key(KeyCode.F7)||Key(KeyCode.F8))){StartPractice(Key(KeyCode.F8)?2:Key(KeyCode.F7)?1:0);return;}
  if(practice&&mode==Mode.Fight){
    if(Key(KeyCode.Escape)){Menu();return;}
    if(Key(KeyCode.F6)||Key(KeyCode.F7)||Key(KeyCode.F8)){StartPractice(Key(KeyCode.F8)?2:Key(KeyCode.F7)?1:0);return;}
    for(int i=0;i<9;i++)if(Key(KeyCode.Alpha1+i)){PracticePick(i);return;}
  }
  if(mode==Mode.Roster){
    if(Key(KeyCode.Escape)){Menu();return;}
    if(Key(KeyCode.LeftArrow)||Key(KeyCode.A))ChooseRole(role-1);
    if(Key(KeyCode.RightArrow)||Key(KeyCode.D))ChooseRole(role+1);
    for(int i=0;i<3;i++)if(Key(KeyCode.Alpha1+i))ChooseRole(i);
    if(Key(KeyCode.Return))Deploy();
    return;
  }
  if(mode==Mode.Pick){
   if(Key(KeyCode.LeftArrow)||Key(KeyCode.A))SwitchPool(-1);
   if(Key(KeyCode.RightArrow)||Key(KeyCode.D)||Key(KeyCode.Tab))SwitchPool(1);
   if(Time.realtimeSinceStartup-pickTime>.24f)for(int i=0;i<3;i++)if(Key(KeyCode.Alpha1+i)){Pick(i);break;}
   return;
  }
  if(Key(KeyCode.Escape)){
    if(mode==Mode.Fight)Pause();else if(mode==Mode.Pause)mode=Mode.Fight;
    else if(mode==Mode.Help)mode=Mode.Title;else if(mode==Mode.Lost||mode==Mode.Won)Menu();else Application.Quit();
  }else if(Key(KeyCode.Return)){
    if(mode==Mode.Pause)mode=Mode.Fight;
    else if(mode==Mode.Title||mode==Mode.Help)OpenRoster();
    else if(mode==Mode.Lost||mode==Mode.Won)StartRun();
  }
 }
 void Box(float x,float y,float w,float h,Color c){
   if(w<=0||h<=0)return;
   RectTex(x,y,w,h,c,Texture2D.whiteTexture,0,0,1,1);
 }
 static void Vertex(float x,float y,float u,float v){GL.TexCoord2(u,v);GL.Vertex3(x,y,0);}
 void RectTex(float x,float y,float w,float h,Color c,Texture tex,float u,float v,float du,float dv){
   ink.mainTexture=tex;ink.SetPass(0);GL.Begin(GL.QUADS);GL.Color(c);
   Vertex(x,y,u,v+dv);Vertex(x+w,y,u+du,v+dv);Vertex(x+w,y+h,u+du,v);Vertex(x,y+h,u,v);GL.End();
 }
 void Frame(float x,float y,float w,float h,Color c,float a=1.3f){
   Box(x,y,w,a,c);Box(x,y+h-a,w,a,c);Box(x,y,a,h,c);Box(x+w-a,y,a,h,c);
 }
 // Thin dark edge and a second face pass keep digits readable over the hit flash.
 static readonly Vector2[] _digitPasses={
   new(-1.25f,-1.25f),new(2,-1.25f),new(-1.25f,2),new(2,2),new(.85f,0),Vector2.zero
 };
 static readonly Vector2[] _labelPasses={new(1,2),Vector2.zero};
 void T(string text,float x,float y,float width,float height,int size,Color c,int align=0,bool fancy=false,bool combat=false){
   var passes=combat?_digitPasses:_labelPasses;
   Font font=fancy?titleFont:regular;
   int px=Max(11,RoundToInt(size*sc));
   font.RequestCharactersInTexture(text,px,FontStyle.Normal);glyph.mainTexture=font.material.mainTexture;glyph.SetPass(0);
   float len=0;int start=0;float dy=size*1.39f;
   int rows=1,row=0;
   foreach(char ch in text){
     float advance=font.GetCharacterInfo(ch,out CharacterInfo glyphInfo,px)?glyphInfo.advance/sc:0;
     if(len+advance>width+.3f){rows++;len=0;}
     len+=advance;
   }
   len=0;
   GL.Begin(GL.QUADS);
   for(int i=0;i<=text.Length;i++){
    float adv=0;
    if(i<text.Length&&font.GetCharacterInfo(text[i],out CharacterInfo a,px))adv=a.advance/sc;
    if(i==text.Length||len+adv>width+.3f){
     float pen=x+(align==0?(width-len)*.5f:align==2?width-len:0);
     float baseline=y+height*.5f+size*.362f+(row++-(rows-1)*.5f)*dy;
     for(int j=start;j<i;j++){
      if(!font.GetCharacterInfo(text[j],out CharacterInfo g,px))continue;
      float xx=Round(pen*sc)/sc,yy=Round(baseline*sc)/sc;
      float l=xx+g.minX/sc,r=xx+g.maxX/sc,t=yy-g.maxY/sc,b=yy-g.minY/sc;
      for(int k=0;k<passes.Length;k++){
       float dx=passes[k].x,offsetY=passes[k].y;
       GL.Color(k<(combat?4:1)?A(Color.black,c.a*.87f):c);
       Vertex(l+dx,t+offsetY,g.uvTopLeft.x,g.uvTopLeft.y);Vertex(r+dx,t+offsetY,g.uvTopRight.x,g.uvTopRight.y);
       Vertex(r+dx,b+offsetY,g.uvBottomRight.x,g.uvBottomRight.y);Vertex(l+dx,b+offsetY,g.uvBottomLeft.x,g.uvBottomLeft.y);
      }
      pen+=g.advance/sc;
     }
     len=0;start=i;
    }
    len+=adv;
   }
   GL.End();
 }
 void Mid(string s,float y,int size,Color c,bool title=false)=>T(s,0,y,W,size*1.5f,size,c,0,title);
 void Diamond(float x,float y,float size,Color c){
   float a=size*.71f;ink.mainTexture=Texture2D.whiteTexture;ink.SetPass(0);GL.Begin(GL.QUADS);GL.Color(c);
   GL.Vertex3(x-a,y,0);GL.Vertex3(x,y-a,0);GL.Vertex3(x+a,y,0);GL.Vertex3(x,y+a,0);GL.End();
 }
 void Rule(float x,float y,float len){
   Box(x-len*.5f,y,len,1.3f,line);Diamond(x,y,12,shadow);Diamond(x,y,7,brass);
 }
 bool Hot(float x,float y,float w,float h)=>new Rect(x,y,w,h).Contains(mp);
 bool Btn(string title,float x,float y,float w,bool primary=false,float ht=56){
   bool hot=Hot(x,y,w,ht);
   Box(x,y,w,ht,hot?Ink(0x835328):primary?Ink(0x67301e):A(shadow,.92f));
   Frame(x,y,w,ht,hot?ivory:primary?brass:line,1.5f);
   if(primary){Frame(x+4,y+4,w-8,ht-8,A(brass,.61f),1);Diamond(x+20,y+ht*.5f,6,brass);Diamond(x+w-20,y+ht*.5f,6,brass);}
   T(title,x,y,w,ht,22,hot?Color.white:ivory);
   if(hot&&click){click=false;Play("Choose",.39f);return true;}return false;
 }
 void Icon(int i,float x,float y,float s){
   int group=i/4,variant=i%4;
   Color c=hue[group];
   Box(x,y,s,s,Ink(0x130f10));
   ink.mainTexture=Texture2D.whiteTexture;ink.SetPass(0);GL.Begin(GL.QUADS);
   Vector2 center=new(x+s*.5f,y+s*.5f);
   Vector2 Polar(float a,float r)=>center+new Vector2(Cos(a),Sin(a))*s*r;
   void Edge(Vector2 a,Vector2 b,float w,float v,Color col){
     Vector2 m=(b-a).normalized;Vector2 d=new Vector2(-m.y,m.x)*s;
     void Pt(Vector2 p){GL.Vertex3(p.x,p.y,0);}
     GL.Color(col);Pt(a+d*w);Pt(b+d*v);Pt(b-d*v);Pt(a-d*w);
   }
   void Curve(float start,float len,float r,float drop,float width,Color tint){
     Vector2 a=Polar(start,r);
     for(int j=1;j<=32;j++){
       float t=j/32f;Vector2 b=Polar(start+t*len,r-t*drop);
       Edge(a,b,width*Sin((t-.03125f)*PI),width*Sin(t*PI),tint);a=b;
     }
   }
   for(int k=0;k<48;k++)Edge(Polar(k*PI/24,.444f),Polar((k+1)*PI/24,.444f),.004f,.004f,A(c,.42f));
   if(role==1){
     int fan=group==0?0:group==1?1:2;
     for(int j=-fan;j<=fan;j++){
       float z=-.84f+j*.42f;
       var p=Polar(z+PI,.31f);var q=Polar(z,.39f);
       Edge(p,q,.017f,.012f,c);
       Edge(Polar(z-.27f,.23f),q,.032f,0,ivory);
       Edge(Polar(z+.27f,.23f),q,.032f,0,ivory);
     }
   }else if(role==2){
     Edge(Polar(2.3f,.37f),Polar(-.84f,.25f),.029f,.035f,c);
     Edge(Polar(-1.68f,.315f),Polar(.03f,.315f),.099f,.099f,c);
     if(group>0)Curve(.08f,2.65f,.38f,.12f,.034f,ivory);
     if(group==2)Curve(-3.08f,2.8f,.4f,.02f,.021f,c);
   }else if(group==0){
     for(int k=0;k<2;k++){
       float z=-.8f+.28f*k;Vector2 a=Polar(z+PI,.35f),b=Polar(z,.4f);
       Edge(a,b,.044f,0,c);Edge(a,b,.017f,0,ivory);
     }
     Curve(2.55f,2.18f,.37f,.15f,.019f,c);
   }else if(group==1){
     for(int k=0;k<3;k++){
       Curve(k*2.094f,2.85f,.41f,.275f,.055f,c);
       Curve(k*2.094f+.21f,2.04f,.43f,.23f,.012f,ivory);
     }
   }else{
     for(int k=0;k<3;k++){
       Vector2 a=Polar(-1.1f+k*2.094f,.417f),b=Polar(.994f+k*2.094f,.28f);
       Edge(a,b,.002f,.043f,c);Edge(a,b,0,.017f,ivory);
     }
   }
   if(variant==1)Edge(Polar(-2.32f,.37f),Polar(.82f,.38f),.039f,0,ivory);
   if(variant==2)Curve(.22f,2.7f,.41f,.01f,.026f,ivory);
   if(variant==3)for(int j=-1;j<=1;j++)Edge(center,Polar(-.65f+j*.58f,.43f),.027f,0,ivory);
   GL.End();
 }
 void OnPostRender(){
   paints++;
   GL.PushMatrix();
   sc=Min(Screen.width/1440f,Screen.height/900f);W=Screen.width/sc;H=Screen.height/sc;cx=W*.5f;cy=H*.5f;
   GL.LoadPixelMatrix(0,W,H,0);
   click=pendingClick==mode;
   pendingClick=null;
   Vector2 pointer=click?clickPosition:(Vector2)Input.mousePosition;
   mp=new Vector2(pointer.x/sc,H-pointer.y/sc);
   Paint();GL.PopMatrix();
 }
 void Paint(){ 
   if(mode==Mode.Title||mode==Mode.Help){Front();return;}
   if(mode==Mode.Roster){RosterScreen();return;}
   if(h==null)return;
   if(mode==Mode.Fight){HUD();return;}
   Box(0,0,W,H,A(shadow,.79f));
   if(mode==Mode.Pick)Choose();
   else Report();
 }
 void Front(){
   Box(0,0,W,H,A(shadow,.15f));
   ink.mainTexture=Texture2D.whiteTexture;ink.SetPass(0);GL.Begin(GL.QUADS);
   for(int i=0;i<32;i++){
     float a=i/32f,b=(i+1)/32f;
     GL.Color(A(shadow,.92f*(1-SmoothStep(0,1,a))));Vertex(a*W*.68f,0,0,1);Vertex(a*W*.68f,H,0,0);
     GL.Color(A(shadow,.92f*(1-SmoothStep(0,1,b))));Vertex(b*W*.68f,H,1,0);Vertex(b*W*.68f,0,1,1);
   }
   GL.End();
   float x=W*.233f;
   for(int j=0;j<46;j++){
    float y=Repeat(j*179-clock*(11+j*.27f),H);float pos=Repeat(j*393+clock*13+Sin(j+clock)*17,W);
    Box(pos,y,2,3.8f,A(gold,.31f+.3f*Sin(j+clock*1.6f)));
   }
   if(mode==Mode.Title){
    T("D  U  Y  E      /      T H E    F O U N D R Y",x-300,cy-273,600,37,16,brass);
    T("渡 夜",x-328,cy-236,656,151,116,ivory,0,true);
    Rule(x,cy-62,358);
    T("焚 日 铸 庭",x-240,cy-41,480,62,34,gold,0,true);
    if(Btn("开 始 游 戏    Enter",x-158,cy+39,316,true,61)){OpenRoster();return;}
    if(Btn("剑 圣 试 招    F6",x-158,cy+110,316,false,49)){StartPractice();return;}
    if(Btn("射 手 试 招    F7",x-158,cy+168,316,false,49)){StartPractice(1);return;}
    if(Btn("大 锤 试 招    F8",x-158,cy+226,316,false,49)){StartPractice(2);return;}
    if(Btn("招 式 与 操 作",x-158,cy+284,316,false,49))mode=Mode.Help;
    if(Btn("退 出",x-158,cy+342,316,false,49))Application.Quit();
    T("DUYE  4.0    /    三英雄战斗样板",40,H-61,400,37,17,fog,1);
   }else{
    Box(0,0,W,H,A(shadow,.78f));Mid(Titles[role],cy-352,47,ivory,true);Rule(cx,cy-260,558);
    Mid("W A S D   移动      ·      Q 或 J 自动瞄准攻击      ·      空格向移动方向闪避",cy-215,23,ivory);
    for(int i=0;i<3;i++){
     float y=cy-134+i*93;Icon(i*4,cx-388,y,69);Frame(cx-388,y,69,69,brass);
     T(key[i]+"    "+skills[i],cx-293,y,177,69,26,hue[i],1,true);T(desc[i],cx-125,y,585,69,21,fog,1);
    }
    Mid("左键瞄准，右键发动特攻。剑圣连斩可长按，射手松开左键发射。",cy+176,20,fog);
    Mid("过关回复 70 点生命并重置冷却。清剿四波敌人后挑战铸钟之王。",cy+218,20,fog);
    if(Btn("返 回",cx-258,cy+293,228))mode=Mode.Title;
    if(Btn("选择英雄",cx+30,cy+293,228,true))OpenRoster();
   }
   T("F11   全屏       M   "+(muted?"开启声音":"静音"),W-416,H-61,375,37,17,fog,2);
 }
 Vector2 Project(V p){var v=cam.WorldToScreenPoint(p);return new Vector2(v.x/sc,H-v.y/sc);}
 void Bar(float x,float y,float w,float ht,float k,Color tint){
   Box(x-2,y-2,w+4,ht+4,shadow);Box(x,y,w,ht,Ink(0x371c1f));Box(x,y,w*Clamp01(k),ht,tint);
   Box(x,y,w*Clamp01(k),ht*.23f,A(Color.white,.25f));
 }
 string Stamp()=>((int)timer/60).ToString("00")+"′"+((int)timer%60).ToString("00")+"″";
 void PracticePanel(){
   float x=W-288,y=122;
   Box(x,y,257,415,A(shadow,.84f));Frame(x,y,257,415,line);
   T("试招锤子    "+hammerCount+" / 2",x+18,y+7,218,38,20,brass,1);
   int split=role==2?5:role==1?6:4;
   for(int i=0;i<trialKeys.Length;i++){
     string id=trialKeys[i];
     bool on=i==0?(role!=0?hammerCount==0:basicForm==forms[0]):Has(id);
     float row=y+46+34*i+(i>=split?12:0);
     if(i==split)Box(x+17,row-7,221,1,line);
     if(on)Box(x+9,row,239,33,A(brass,.18f));
     T((i+1)+"    "+(i==0?(role==2?"基础重锤":role==1?"基础蓄力箭":"单次斩击"):RewardName(IndexOfReward(id))),x+20,row,190,33,19,on?gold:ivory,1);
     if(on)Diamond(x+225,row+16,9,jade);
   }
   T(role!=0?"1 清空    ·    再按卸下":"再按一次可卸下",x,y+369,257,34,17,fog);
   T(role==2?"左键挥锤    Q 自动瞄准    E 特殊技":role==1?"左键蓄力    松开发射    Q 自动瞄准":"左键瞄准    Q 自动瞄准    E 风暴",34,H-96,450,36,18,ivory,1);
   T(role==2?"R 指向落点    绿色标记为友军":role==1?"松开 E / 右键放箭雨    空格闪避    R 高地":"WASD 移动    空格闪避    R 无敌斩",34,H-62,450,36,18,fog,1);
 }
 readonly List<Rect> _numberBoxes=new(DamageLimit);
 Transform _numberAnchor;
 void DrawNumbers(){
   _numberBoxes.Clear();
   if(nums.Count==0)return;
   // A lunging pose can place the visible body away from the gameplay pivot.
   if(!_numberAnchor||_numberAnchor.parent!=h.rig.root)
     _numberAnchor=h.rig.root.Find(role==2?"pelvis":"root");
   Vector2 player=Project(_numberAnchor?_numberAnchor.position:h.p+Y*1.1f);
   Rect body=new Rect(player.x-41,player.y-53,82,99);
   foreach(var n in nums){
     if(n.source<0)continue;
     float age=Max(0,n.full-n.life),progress=Clamp01(age/n.full);
     float rise=1-(1-progress)*(1-progress);
     float pop=1-Clamp01(age/.13f);
     float scale=1+pop*pop*(n.critical ? .36f : .21f)+n.pulse*1.4f;
     Vector2 u=Project(n.p);
     if(u.x<0||u.x>W||u.y>H+60||u.y<0)continue;
     u+=n.offset+new Vector2(n.drift*rise,-rise*(n.source==3?30:48));
     float halfWidth=n.size*.31f*n.text.Length*scale+4,halfHeight=n.size*.49f*scale+2;
     float ceiling=boss!=null&&Abs(u.x-cx)<300?105:8;
     u.x=Clamp(u.x,halfWidth+4,W-halfWidth-4);
     u.y=Max(u.y,ceiling+halfHeight);
     Rect box=new Rect(u.x-halfWidth,u.y-halfHeight,2*halfWidth,2*halfHeight);
     // Reserve a slot once. Older numbers leaving must not make a new number snap back.
     if(!n.placed){
       // Keep the player's silhouette clear without shifting the number every time the hero moves.
       if(box.Overlaps(body)){
         float shiftX=u.x<player.x?body.xMin-box.xMax-4:body.xMax-box.xMin+4;
         if(box.xMin+shiftX>=0&&box.xMax+shiftX<=W){
           box.x+=shiftX;n.offset.x+=shiftX;
         }
       }
       for(int pass=0;pass<3;pass++){
         float shift=0;
         foreach(var other in _numberBoxes)if(box.Overlaps(other))shift=Max(shift,box.yMax-other.yMin+3);
         if(shift<=0||box.yMin-shift<ceiling||box.yMin-shift<u.y-halfHeight-90)break;
         box.y-=shift;n.offset.y-=shift;
       }
       n.placed=true;
     }
     _numberBoxes.Add(box);
     GL.PushMatrix();
     GL.MultMatrix(Matrix4x4.TRS(box.center,Quaternion.identity,new V(scale,scale,1)));
     T(n.text,-128,-30,256,60,n.size,A(n.c,n.life/.16f),combat:true);
     GL.PopMatrix();
   }
   // Player damage, healing and the ready prompt stay above enemy damage.
   foreach(var n in nums)if(n.source<0){
     Vector2 u=Project(n.p);
     T(n.text,u.x-86,u.y-28,172,48,n.big?32:21,A(n.c,n.life*3.8f),0,true);
   }
 }
 void HUD(){
   if(flash>.002f)Box(0,0,W,H,A(gold,flash*shakeGain));
   if(hitred>0)Frame(0,0,W,H,A(danger,hitred),11);
   if(clean)return;
   foreach(var a in allies){
     Vector2 p=Project(a.p+Y*2.2f);
     Bar(p.x-40,p.y,80,6,a.hp/a.max,jade);
     T("友军  "+CeilToInt(a.hp),p.x-65,p.y-30,130,28,17,jade);
   }
   foreach(var e in mob){
    if(e.wait>0)continue;
    Vector2 u=Project(e.p+Y*(e.size*2.08f));
    if(e.kind!=4&&(e.hp<e.max||e.kind==3)){
     float w=e.kind==3?106:49;
     Bar(u.x-w*.5f,u.y-4,w,e.kind==3?6:4,e.hp/e.max,Ink(0xc23723));
     if(e.kind==3)T("执锤卫",u.x-94,u.y-35,188,26,17,ivory);
    }
    if(e==movingTarget&&e.quakeUntil>timer)T($"减速 {1-QuakeSpeed(e):0%}",u.x-55,u.y-37,110,28,17,gold);
    Vector2 bodyPos=Project(e.p+Y*e.size);
    if(bodyPos.x<0||bodyPos.x>W||bodyPos.y<0||bodyPos.y>H)Diamond(Clamp(bodyPos.x,24,W-24),Clamp(bodyPos.y,24,H-24),12,danger);
   }
   Vector2 heroHead=Project(h.p+Y*2.57f);
   if(mob.Exists(e=>e.p.z<h.p.z&&Dist(e.p,h.p)<e.size*1.81f)){
    Diamond(heroHead.x,heroHead.y-14,13,shadow);Diamond(heroHead.x,heroHead.y-14,9,ivory);
    Box(heroHead.x-10,heroHead.y-3,20,2,brass);
   }
   DrawNumbers();
   Box(31,29,343,74,A(shadow,.81f));Frame(31,29,343,74,line);
   Diamond(67,66,46,brass);Diamond(67,66,43,shadow);T(Marks[role],37,34,60,62,29,ivory,0,true);
   T(Titles[role],108,36,170,31,19,ivory,1);T(CeilToInt(h.hp)+" / "+CeilToInt(h.max),209,36,145,31,18,fog,2);
   Bar(107,72,247,13,h.hp/h.max,Ink(0xae2221));
   Box(107,90,247*(1-Clamp01(cd[3]/cap[3])),3,brass);
   for(int i=0;i<got.Count;i++){Badge(got[i],37+i*47,115,39);Frame(37+i*47,115,39,39,brass);}
   GrowthHUD();
   Box(W-288,29,257,74,A(shadow,.81f));Frame(W-288,29,257,74,line);
   if(practice)PracticePanel();
   T(practice?(role==2?"大锤试招":role==1?"射手试招":"剑圣试招"):round<5?"第 "+round+" / 4 波":"终  战",W-268,36,145,32,21,ivory,1);
   T(Stamp(),W-196,36,145,32,20,fog,2);
   T(practice?(role==2?"F8":role==1?"F7":"F6")+" 重置    ·    Esc 返回":"击破  "+kills+"     ·     暂停  Esc",W-268,67,226,26,17,fog,1);
   if(boss!=null&&finale==0){
    T("铸 钟 之 王     "+(boss.enraged?"Ⅱ":"Ⅰ"),cx-240,22,480,42,27,ivory,0,true);
    Bar(cx-289,73,578,13,boss.hp/boss.max,boss.enraged?sun:Ink(0xb92f22));
    Frame(cx-292,70,584,19,brass);Diamond(cx,79,9,brass);
   }
   if(chain>=3){
    T("× "+chain,W-265,143,214,80,53,ivory,2,true);T("连  破",W-265,213,214,32,20,gold,2);
    Box(W-51-125*burstTime/2.55f,253,125*burstTime/2.55f,2,brass);
   }
   if(noticeT>0){
    float y=boss==null?108:120;
    Box(cx-244,y,488,46,A(shadow,Min(.69f,noticeT*1.6f)));
    T(notice,cx-257,y,514,46,22,A(noticeColor==2?gold:ivory,noticeT*3));
   }
   float yy=H-102;
   Box(cx-191,yy-40,382,133,A(shadow,.86f));
   Bar(cx-168,yy-17,336,7,spirit/100,jade);
   T(Energy[role]+(spirit>=100?"已满   ·   R":"    "+FloorToInt(spirit)+" / 100"),cx-152,yy-43,304,26,16,spirit>=100?jade:ivory);
   for(int i=0;i<3;i++){
     float x=cx-155+i*119;
     Icon(i*4,x,yy,72);
     bool locked=i==1&&cd[1]>0&&!(role==2&&(hammerState==1||hammerState==2))||i==2&&spirit<100;
     if(locked){
       Box(x,yy,72,72,A(shadow,.7f));
       T(i==1?cd[1].ToString("0.0"):FloorToInt(spirit)+"%",x,yy,72,72,24,ivory);
     }
     Frame(x,yy,72,72,locked?line:hue[i],1.6f);
     T(key[i]+"  "+ActionName(i),x-23,yy+69,118,25,16,ivory);
   }
   if(!practice&&round==1&&timer<18)T(role==1?"WASD 移动    松开左键射击    空格闪避":"WASD   移动     "+BasicKey+"  普攻     空格   闪避",39,H-76,487,42,18,ivory,1);
   if(cd[3]>0)T("闪避   "+cd[3].ToString("0.0"),cx+208,H-90,176,54,18,fog,1);
 }
 void Choose()=>ChooseGrowth();
 void Report(){
   bool pause=mode==Mode.Pause;
   Mid(pause?"战斗暂停":mode==Mode.Won?"日 蚀 已 尽":"铸 庭 失 守",cy-384,48,ivory,true);
   Mid("用时  "+Stamp()+"       击破  "+kills+"       最高连破  "+best+"       "+Titles[role],cy-298,23,gold);
   Rule(cx,cy-234,815);
   float x=cx-420;
   string[] columns={"招式","施放","命中人次","有效伤害"};
   for(int j=0;j<4;j++)T(columns[j],x+210*j,cy-207,210,42,19,fog);
   for(int i=0;i<4;i++){
    float y=cy-156+i*46;Box(x,y,840,44,A(shadow,.69f));
    T(ActionName(i),x,y,210,44,21,hue[i]);
    T(uses[i].ToString(),x+210,y,210,44,21,ivory);T(hits[i].ToString(),x+420,y,210,44,21,ivory);T(amount[i].ToString(),x+630,y,210,44,21,gold);
   }
   int hover=-1;if(got.Count==0)Mid("尚未获得强化",cy+64,18,fog);
   for(int i=0;i<got.Count;i++){
     float a=cx-got.Count*107+i*214;if(Hot(a,cy+55,205,55))hover=got[i];Badge(got[i],a,cy+55,55);T(RewardName(got[i]),a+65,cy+55,149,55,18,ivory,1);
   }
   if(pause){
    Mid($"攻击 {S("ATK")}    攻速 +{BonusSpeed():0.#}%    暴击 {S("CR")}%    减伤 {S("DR")}%    充能 {S("ER")}%",cy+193,17,brass);
    Mid(hover>=0?RewardText(hover):BasicKey+ActionName(0)+"    ·    E "+skills[1]+"    ·    R "+skills[2]+"    ·    空格闪避",cy+140,21,fog);
    if(Btn(muted?"声音   关":"声音   开",cx-316,cy+232,191,false,44))muted=!muted;
    if(Btn(shakeGain==0?"震屏   关":shakeGain==1?"震屏   强":"震屏   弱",cx-94,cy+232,191,false,44))shakeGain=shakeGain==1?.4f:shakeGain>0?0:1;
    if(Btn("全屏   F11",cx+127,cy+232,191,false,44))Screen.fullScreenMode=Screen.fullScreen?FullScreenMode.Windowed:FullScreenMode.FullScreenWindow;
   }else Mid(hover>=0?RewardText(hover):mode==Mode.Won?"铸钟之王已陨落。下一场，试试另一组强化。":"红圈即将填满时用空格穿过攻击，先解决外围的祭司。",cy+171,22,fog);
   if(Btn("重选英雄",cx-331,cy+300,200)){OpenRoster();return;}
   if(Btn(pause?"重新挑战":"查看招式",cx-101,cy+300,200)){if(pause)StartRun();else{Menu();mode=Mode.Help;}return;}
   if(Btn(pause?"继续战斗":"再战一局",cx+129,cy+300,200,true)){if(pause)mode=Mode.Fight;else StartRun();}
 }
}
