using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    static readonly Color coal=Ink(0x100f13), paper=Ink(0xffe7b7), ochre=Ink(0xddaf6c), cinnabar=Ink(0x9b3923);
    float MenuX=>W*.239f;
    float MenuRow(int i)=>cy-79+(i==4?1:i==0?0:i+1)*58;
    void OnPreRender()
    {
        bool solo=mode==Mode.Title||mode==Mode.Help;
        bool portrait=_inRoom?!Connected:solo;
        bool selecting=_inRoom?Connected&&!InTrial:mode==Mode.Roster;
        Shader.SetGlobalVector("_CourtSun",selecting?_rosterSun:
            portrait?new Vector4(.675f,.56f,.42f*Min(1,cam.aspect/1.6f),1):Vector4.zero);
    }
    void Fade(float x,float y,float w,float h,Color start,Color end,bool vertical=false)
    {
        ink.mainTexture=Texture2D.whiteTexture;ink.SetPass(0);GL.Begin(GL.QUADS);
        GL.Color(start);Vertex(x,y,0,0);GL.Color(vertical?start:end);Vertex(x+w,y,1,0);
        GL.Color(end);Vertex(x+w,y+h,1,1);GL.Color(vertical?end:start);Vertex(x,y+h,0,1);
        GL.End();
    }
    void Stroke(float ax,float ay,float bx,float by,float weight,Color tint)
    {
        var offset=new Vector2(ay-by,bx-ax).normalized*(weight*.5f);
        ink.mainTexture=Texture2D.whiteTexture;ink.SetPass(0);GL.Begin(GL.QUADS);GL.Color(tint);
        Vertex(ax+offset.x,ay+offset.y,0,0);Vertex(bx+offset.x,by+offset.y,1,0);
        Vertex(bx-offset.x,by-offset.y,1,1);Vertex(ax-offset.x,ay-offset.y,0,1);GL.End();
    }
    void Pin(float x,float y,float s,Color c)
    {
        Diamond(x,y,s,c);Diamond(x,y,s*.78f,coal);Diamond(x,y,s*.39f,c);
    }
    void Ornament(float x,float y,float width,Color c,float gap=0)
    {
        float a=width*.5f,b=gap*.5f+10;
        Fade(x-a,y,a-b,1.4f,A(c,0),c);Fade(x+b,y,a-b,1.4f,c,A(c,0));
        if(gap>0){Diamond(x-b,y,6,c);Diamond(x+b,y,6,c);}
        else Pin(x,y,12,c);
    }
    void Sheet(float x,float y,float w,float h,Color c,float opacity=.95f)
    {
        Box(x-4,y-3,w+8,h+9,A(Color.black,.27f));Box(x,y,w,h,A(coal,opacity));
        Fade(x,y,w,Min(h*.5f,142),A(c,.105f),A(c,0),true);
        Frame(x,y,w,h,A(c,.46f),1.3f);
        for(int i=0;i<4;i++)
        {
            float u=i%2==0?1:-1,v=i<2?1:-1,px=u>0?x:x+w,py=v>0?y:y+h;
            Stroke(px,py,px+27*u,py,2,c);Stroke(px,py,px,py+19*v,2,c);
            Stroke(px+4*u,py+14*v,px+14*u,py+4*v,1.4f,c);
        }
    }
    void Cap(string k,float x,float y,float w,bool active=false)
    {
        var c=active?gold:Ink(0xcabca5);
        Box(x,y,w,26,A(shadow,.72f));Frame(x,y,w,26,A(c,.49f),1.2f);
        T(k,x,y-1,w,26,15,c);
    }
    bool Tap(bool hot)
    {
        if(!hot||!click)return false;
        click=false;Play("Click",.38f);return true;
    }
    bool Soft(string word,float x,float y,float w,float ht=40)
    {
        bool focus=Hot(x,y,w,ht);
        T(word,x,y,w,ht,19,focus?gold:Ink(0xe3d4bd));
        if(focus)Ornament(x+w*.5f,y+ht,w,brass);
        return Tap(focus);
    }
    bool Plaque(string text,float x,float y,float w,bool main=false,float ht=56)
    {
        bool hot=Hot(x,y,w,ht);
        Color edge=hot?paper:main?ochre:Ink(0x8c7352);
        Box(x,y,w,ht,hot?Ink(0x7f3c26):main?Ink(0x632619):A(coal,.93f));
        Fade(x,y,w,ht,A(edge,main?.2f:.08f),A(edge,0),true);
        Frame(x,y,w,ht,edge,1.35f);
        if(main){Box(x+4,y+4,w-8,1,A(edge,.66f));Box(x+4,y+ht-5,w-8,1,A(edge,.6f));}
        if(main||hot){Diamond(x+14,y+ht*.5f,6,edge);Diamond(x+w-14,y+ht*.5f,6,edge);}
        T(text,x,y-1,w,ht,ht>50?23:19,hot?Color.white:ivory,0,true);
        return Tap(hot);
    }
    void Mist()
    {
        Fade(0,0,W*.58f,H,Ink(0x07090e,.98f),A(shadow,0));
        Fade(0,0,W,H*.16f,A(shadow,.62f),A(shadow,0),true);
        Fade(0,H*.67f,W,H*.33f,A(shadow,0),Ink(0x070709,.96f),true);
        for(int i=0;i<68;i++)
        {
            float y=Repeat(i*137-clock*(17+i%13),H);
            float x=Repeat(i*263+Sin(i+clock*.32f)*29,W);
            float p=.5f+.5f*Sin(i*2+clock*1.6f);
            Diamond(x,y,1.5f+2*p,A(gold,.62f*p));
        }
    }
    void Caption(string text,float y)
    {
        T(text,0,y,W,76,49,ivory,0,true);
        Ornament(cx,y+86,570,brass);
    }
    void Insignia(int kind,float x,float y,Color c)
    {
        void L(float a,float b,float d,float e,float t=2)=>Stroke(x+a,y+b,x+d,y+e,t,c);
        if(kind==0){
            L(-12,12,11,-11,3);L(-11,2,-2,11);L(-6,5,10,-15);L(10,-15,12,-8);
            Diamond(x-13,y+13,5,c);
        }else if(kind==1){
            Diamond(x,y-10,8,c);Diamond(x-12,y-4,6,c);Diamond(x+12,y-4,6,c);
            L(-8,11,-6,1);L(-6,1,0,-3);L(0,-3,6,1);L(6,1,8,11);
            L(-18,10,-16,3);L(-16,3,-10,1);L(18,10,16,3);L(16,3,10,1);
        }else{
            Pin(x,y,18,c);L(-17,0,-8,0);L(8,0,17,0);L(0,-17,0,-8);L(0,8,0,17);
        }
    }
    static readonly string[] mainWords={"雾钟远征","三人联机","训练场","铸庭试炼","白帆渡"};
    void Front()
    {
        Mist();
        if(mode==Mode.Help){Manual();return;}
        float x=MenuX;
        T("渡夜",x-260,cy-324,520,185,138,ivory,0,true);
        Ornament(x,cy-108,486,ochre,191);
        T("雾钟半岛",x-124,cy-134,248,49,28,ochre,0,true);
        int selected=0;
        for(int i=0;i<mainWords.Length;i++)if(Hot(x-190,MenuRow(i),398,57))selected=i;
        for(int i=0;i<mainWords.Length;i++){
            float y=MenuRow(i);
            bool on=selected==i;
            Color tint=on?gold:Ink(0xd8bc92);
            if(on){
                Fade(x-171,y,305,57,A(cinnabar,.31f),A(cinnabar,0));
                Stroke(x-175,y+23,x-159,y+34,2.6f,gold);
                Stroke(x-175,y+45,x-159,y+34,2.6f,gold);
                Diamond(x-176,y+34,8,gold);
                Fade(x-163,y+56,330,1.4f,A(tint,.75f),A(tint,0));
            }
            if(i==4)PortFrontIcon(x-115,y+30,on);
            else Insignia(i,x-115,y+30,on?gold:ochre);
            T(i==1&&_portPreview?"单人预览":mainWords[i],x-72+(on?4:0),y,192,57,30,on?gold:ivory,1,true);
            if(i==4)WOneLine(_port.unread!=0?"港口有新信   L":"港灯  "+PortCount(_port.lights)+"/6    L",x+49,y+2,119,57,16,_port.unread!=0?gold:wGlow,2);
            if(i<2&&on)T(i==0?"Enter":"F9",x+100,y,66,57,17,ochre,2);
            if(Tap(Hot(x-190,y,398,57))){
                if(i==0)OpenRoster();else if(i==1)CoopOpen();else if(i==2)EnterPractice(role);else if(i==4)OpenPort();else OpenRoster(true);
                return;
            }
        }
        Ornament(x,cy+216,420,brass);
        if(Soft("游戏设置",x-214,cy+241,126,49)){_overlay=Overlay.Settings;return;}
        Diamond(x-73,cy+265,5,brass);
        if(Soft("招式与操作",x-63,cy+241,138,49)){mode=Mode.Help;return;}
        Diamond(x+85,cy+265,5,brass);
        if(Soft("退出游戏",x+94,cy+241,119,49))_overlay=Overlay.Quit;
        if(_bookWarning!="")T(_bookWarning,35,H-123,W-70,50,19,Ink(0xffad86),1);
        T("DUYE    4.1.4    ·    白帆渡    ·    "+(_portPreview?"单人预览，退出即重置":"归港试玩"),43,H-68,510,36,16,brass,1);
        if(_portStore.status!="")WOneLine(_portStore.status,43,H-94,550,30,17,gold,1);
        if(Soft("F5   救援练习",W-449,H-71,148)){OpenRescuePractice();return;}
        if(Soft("F11   全屏",W-275,H-71,112))FullScreen();
        if(Soft(muted?"M   开声":"M   静音",W-148,H-71,110))ToggleMute();
    }
    void Manual()
    {
        float x=W*.258f,y=cy-346;
        Sheet(x-320,y,640,692,brass);
        T("招式与操作",x-280,y+24,560,69,36,ivory,0,true);
        for(int i=0;i<3;i++)
            if(Btn(Titles[i],x-273+i*186,y+110,174,i==role,44)&&role!=i){HideHero();ChooseRole(i);return;}
        for(int i=0;i<3;i++){
            float v=y+192+i*100;Icon(i*4,x-270,v,69);Frame(x-270,v,69,69,brass);
            T(key[i]+"   "+SkillName(role,i),x-175,v-6,433,35,22,hue[i],1,true);
            T(SkillBriefs[role][i],x-175,v+30,438,43,19,fog,1);
        }
        Ornament(x,y+490,564,brass);
        T("WASD 移动      空格闪避      Q / J 自动瞄准",x-286,y+508,572,32,18,ivory);
        T("左键普攻      右键特攻      F6 / F7 / F8 试玩",x-286,y+548,572,30,18,fog);
        if(Btn("返回",x-269,y+606,132,false,51)){mode=Mode.Title;return;}
        if(Btn("试玩",x-120,y+606,151,false,51)){EnterPractice(role);return;}
        if(Btn("选择英雄",x+48,y+606,221,true,51))OpenRoster();
    }
}
