using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash {
 static string[] swordSkills={"单刀","剑刃风暴","无敌斩","衍生攻击"};
 static string[] swordDesc={"点按一次挥一刀，两种姿态交替。连续斩击可长按。","移动旋斩 3 秒，每 0.3 秒造成范围伤害，期间无法冲刺。","能量满时闪斩 8 次，全程无敌。"};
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
 Dictionary<string,AudioClip> clips=new();AudioSource music;AudioSource[] voices=new AudioSource[16];int voice;Ash _audioOwner;
 float volume=.72f;
 void AudioInit(){
   foreach(var a in Resources.LoadAll<AudioClip>(""))clips[a.name]=a;
   music=gameObject.AddComponent<AudioSource>();music.loop=true;music.volume=.49f;
   for(int i=0;i<voices.Length;i++)voices[i]=gameObject.AddComponent<AudioSource>();
 }
 void Play(string name,float volume=.84f,float pitch=1){
   if(!clips.TryGetValue(name,out var clip))return;
   if(_recording){
     int index=System.Array.IndexOf(CueSounds,name);
     if(index>=0)RecordCue(new Cue{kind=10,value=index,radius=volume,life=pitch});
   }
   var mixer=_audioOwner??this;
   var a=voices[mixer.voice++%voices.Length];a.clip=clip;a.pitch=pitch;a.volume=volume;a.Play();
 }
 void Music(string name){if(!clips.ContainsKey(name))return;music.clip=clips[name];music.Play();}
 void SoundStep(float dt){
   AudioListener.volume=muted||auto?0:volume;
   music.volume=MoveTowards(music.volume,mode==Mode.Pause||mode==Mode.Pick?.12f:.5f,dt*1.6f);
 }
 void InitUI(){
  ink=new Material(Resources.Load<Shader>("Overlay"));glyph=new Material(Resources.Load<Shader>("Letterpress"));
  
  string[] families={"Microsoft YaHei UI","Microsoft YaHei","DengXian","SimHei","Arial"};
  regular=Font.CreateDynamicFontFromOSFont(families,24);
  titleFont=Font.CreateDynamicFontFromOSFont(families,62);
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
  if(mode==Mode.Title&&(Key(KeyCode.F6)||Key(KeyCode.F7)||Key(KeyCode.F8))){EnterPractice(Key(KeyCode.F8)?2:Key(KeyCode.F7)?1:0);return;}
  if(practice&&mode==Mode.Fight){
    PracticeInput(leftPressed);
    if(Key(KeyCode.Escape)){Menu();return;}
    if(Key(KeyCode.F6)||Key(KeyCode.F7)||Key(KeyCode.F8)){EnterPractice(Key(KeyCode.F8)?2:Key(KeyCode.F7)?1:0);return;}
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
   var style=fancy?FontStyle.Bold:FontStyle.Normal;
   int px=Max(11,RoundToInt(size*sc));
   font.RequestCharactersInTexture(text,px,style);glyph.mainTexture=font.material.mainTexture;glyph.SetPass(0);
   float len=0;int start=0;float dy=size*1.39f;
   int rows=1,row=0;
   foreach(char ch in text){
     float advance=font.GetCharacterInfo(ch,out CharacterInfo glyphInfo,px,style)?glyphInfo.advance/sc:0;
     if(len+advance>width+.3f){rows++;len=0;}
     len+=advance;
   }
   len=0;
   GL.Begin(GL.QUADS);
   for(int i=0;i<=text.Length;i++){
    float adv=0;
    if(i<text.Length&&font.GetCharacterInfo(text[i],out CharacterInfo a,px,style))adv=a.advance/sc;
    if(i==text.Length||len+adv>width+.3f){
     float pen=x+(align==0?(width-len)*.5f:align==2?width-len:0);
     float baseline=y+height*.5f+size*.362f+(row++-(rows-1)*.5f)*dy;
     for(int j=start;j<i;j++){
      if(!font.GetCharacterInfo(text[j],out CharacterInfo g,px,style))continue;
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
 bool Btn(string title,float x,float y,float w,bool primary=false,float ht=56)=>Plaque(title,x,y,w,primary,ht);
 void Icon(int i,float x,float y,float s,int hero=-1){
   if(hero<0)hero=role;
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
   Vector2 P(float u,float v)=>center+new Vector2(u,v)*s;
   void Face(Vector2 a,Vector2 b,Vector2 d,Color tint){
     GL.Color(tint);
     GL.Vertex3(a.x,a.y,0);GL.Vertex3(b.x,b.y,0);GL.Vertex3(d.x,d.y,0);GL.Vertex3(d.x,d.y,0);
   }
   Color bright=Color.Lerp(c,Color.white,.78f),deep=Color.Lerp(c,Ink(0x0c1019),.52f);
   void Arrow(Vector2 tail,Vector2 head,float size){
     var f=(head-tail).normalized;var right=new Vector2(f.y,-f.x);
     float m=s*size;
     Vector2 mid=head-f*(.15f*m),back=head-f*(.235f*m),barb=right*(.096f*m);
     Edge(tail,mid,.009f*size,.025f*size,c);
     Edge(tail,mid,0,.009f*size,bright);
     Face(head,back+barb,mid,c);Face(head,mid,back-barb,bright);
   }
   if(hero==1){
     if(group==0){
       // A bent bow, pulled string and a single heavy arrow.
       Vector2 a=P(-.33f,-.245f),b=P(.245f,.33f),n=P(-.224f,.224f);
       Edge(a,n,.008f,.009f,deep);Edge(n,b,.009f,.008f,deep);
       Curve(-1.80f,2.02f,.285f,0,.037f,c);
       Curve(-1.82f,2.07f,.308f,0,.011f,bright);
       Edge(a,Polar(-1.72f,.28f),.012f,.027f,c);
       Edge(b,Polar(.15f,.28f),.012f,.027f,c);
       Arrow(P(-.283f,.283f),P(.305f,-.305f),1);
       for(int k=0;k<2;k++){
         float u=.22f+k*.057f;
         Edge(P(-u,u),P(-u-.096f,u+.01f),.022f,0,c);
         Edge(P(-u,u),P(-u-.01f,u+.096f),.022f,0,bright);
       }
     }else if(group==1){
       for(int j=-1;j<=1;j++){
         var tail=P(-.20f+j*.18f,-.29f-j*.08f);
         var tip=P(.12f+j*.204f,.30f-j*.12f);
         if(j==0){tail+=Vector2.down*s*.098f;tip+=Vector2.up*s*.085f;}
         Arrow(tail,tip,j==0?1:.80f);
         Edge(tail+Vector2.right*.043f*s,Vector2.Lerp(tail,tip,.56f)+Vector2.right*.045f*s,0,.008f,c);
       }
     }else{
       // A cut ice crown above a floating shelf, using the same facets as the world effect.
       for(int j=-1;j<=1;j++){
         float u=j*.17f;
         Vector2 tip=P(j*.32f,j==0?-.413f:-.225f),basePoint=P(u,.153f);
         Vector2 l=P(u-.097f,.096f),r=P(u+.097f,.096f);
         Face(l,tip,basePoint,bright);Face(tip,r,basePoint,c);
         Face(tip,Vector2.Lerp(tip,r,.48f),basePoint,deep);
       }
       Face(P(-.334f,.20f),P(.334f,.20f),P(0,.38f),deep);
       Face(P(-.334f,.20f),P(.334f,.20f),P(.08f,.275f),bright);
       Edge(P(-.30f,.187f),P(.30f,.187f),.014f,.014f,c);
     }
   }else if(hero==2){
     if(group<2){
       // Faceted, flared hammer head and wrapped haft. Starbreaker carries two sweeping trails.
       float size=group==0?1:.78f;
       Vector2 axis=new Vector2(.67f,-.742f),across=new Vector2(-axis.y,axis.x);
       Vector2 H(float side,float along)=>center+(axis*along+across*side)*(s*size);
       Edge(H(0,-.395f),H(0,.21f),.032f*size,.027f*size,c);
       Edge(H(-.016f,-.36f),H(-.016f,.12f),.01f,0,bright);
       for(int j=0;j<3;j++)Edge(H(-.046f,-.39f+.057f*j),H(.046f,-.362f+.057f*j),.013f,.012f,bright);
       Edge(H(-.224f,.20f),H(.224f,.20f),.087f*size,.087f*size,c);
       Edge(H(-.21f,.25f),H(.21f,.25f),.024f*size,.024f*size,bright);
       for(int j=-1;j<=1;j+=2){
         Edge(H(j*.175f,.20f),H(j*.256f,.20f),.11f*size,.138f*size,deep);
         Edge(H(j*.19f,.20f),H(j*.256f,.20f),.087f*size,.116f*size,j<0?bright:c);
       }
       Face(H(-.077f,.20f),H(0,.084f),H(.077f,.20f),deep);
       Face(H(-.077f,.20f),H(0,.316f),H(.077f,.20f),bright);
       if(group==0)Curve(2.93f,1.78f,.414f,.14f,.023f,c);
       else for(int k=0;k<2;k++){
         Curve(.16f+k*PI,2.37f,.42f,.109f,.042f,c);
         Curve(.22f+k*PI,2.01f,.36f,.13f,.012f,bright);
       }
     }else{
       // Radiant sun descending into a shock wave.
       Vector2 core=P(0,-.073f);
       for(int j=0;j<12;j++){
         float a=j*PI/6;
         Vector2 D(float angle,float d)=>core+(Polar(angle,d)-center);
         Face(core,D(a,.142f),D(a+PI/6,.142f),j<6?c:bright);
         Face(D(a-.18f,.176f),D(a,j%3==0?.34f:.267f),D(a+.18f,.176f),j%3==0?bright:c);
       }
       for(int j=-1;j<=1;j+=2){
         Edge(P(.025f*j,.275f),P(.37f*j,.22f),.039f,0,bright);
         Edge(P(.023f*j,.365f),P(.25f*j,.306f),.018f,0,c);
       }
     }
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
   if(_inRoom)CoopPaint();else Paint();
   GL.PopMatrix();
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
 Vector2 Project(V p){var v=cam.WorldToScreenPoint(p);return new Vector2(v.x/sc,H-v.y/sc);}
 void Bar(float x,float y,float w,float ht,float k,Color tint){
   Box(x-2,y-2,w+4,ht+4,shadow);Box(x,y,w,ht,Ink(0x371c1f));Box(x,y,w*Clamp01(k),ht,tint);
   Box(x,y,w*Clamp01(k),ht*.23f,A(Color.white,.25f));
 }
 string Stamp()=>((int)timer/60).ToString("00")+"′"+((int)timer%60).ToString("00")+"″";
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
   Vector2 heroHead=Project(h.p+Y*(2.57f+_lift));
   if(mob.Exists(e=>e.p.z<h.p.z&&Dist(e.p,h.p)<e.size*1.81f)){
    Diamond(heroHead.x,heroHead.y-14,13,shadow);Diamond(heroHead.x,heroHead.y-14,9,ivory);
    Box(heroHead.x-10,heroHead.y-3,20,2,brass);
   }
   DrawNumbers();
   SoloMeters();
 }
 void Choose()=>ChooseGrowth();
 void Report(){
   bool pause=mode==Mode.Pause;
   Sheet(cx-475,cy-411,950,816,brass);
   Mid(pause?"暂歇":mode==Mode.Won?"日蚀已尽":"铸庭失守",cy-384,48,ivory,true);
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
    if(hover>=0)Mid(RewardText(hover),cy+132,19,fog);
    if(Btn(muted?"声音   关":"声音   开",cx-316,cy+232,191,false,44))muted=!muted;
    if(Btn(shakeGain==0?"震屏   关":shakeGain==1?"震屏   强":"震屏   弱",cx-94,cy+232,191,false,44))shakeGain=shakeGain==1?.4f:shakeGain>0?0:1;
    if(Btn("全屏   F11",cx+127,cy+232,191,false,44))Screen.fullScreenMode=Screen.fullScreen?FullScreenMode.Windowed:FullScreenMode.FullScreenWindow;
   }else if(hover>=0)Mid(RewardText(hover),cy+154,19,fog);else Ornament(cx,cy+182,500,brass);
   if(Btn("重选英雄",cx-331,cy+300,200)){OpenRoster();return;}
   if(Btn(pause?"重新挑战":"查看招式",cx-101,cy+300,200)){if(pause)StartRun();else{Menu();mode=Mode.Help;}return;}
   if(Btn(pause?"继续战斗":"再战一局",cx+129,cy+300,200,true)){if(pause)mode=Mode.Fight;else StartRun();}
 }
}
