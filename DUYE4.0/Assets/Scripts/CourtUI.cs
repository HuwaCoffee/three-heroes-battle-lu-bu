using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    static readonly Color coal=Ink(0x100f13), paper=Ink(0xffe7b7), ochre=Ink(0xddaf6c), cinnabar=Ink(0x9b3923);
    float MenuX=>W*.239f;
    enum MenuEntry { Expedition, Team, Harbor, Court, Rescue }
    Rect MenuArea(MenuEntry item){
        int i=(int)item;
        return i<3?new Rect(MenuX-204,cy-92+i*66,408,62):
            new Rect(MenuX-204+(i-3)*204,cy+128,204,86);
    }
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
    static readonly string[] mainWords={"雾钟远征","三人联机","白帆渡","铸庭试炼","救援练习"};
    static readonly string[] menuKeys={"Enter","F9","L"};
    void TrialMark(MenuEntry item,float x,float y,Color tone){
        WBegin();
        Vector2 p=new(x,y);
        if(item==MenuEntry.Court){
            // Forging hammer, with a thin, polished edge on the striking face.
            Vector2 down=new(-.71f,.71f),across=new(.71f,.71f),head=p-down*5;
            WEdge(head,p+down*17,4,tone);
            WEdge(head-across*11,head+across*11,11,tone);
            WEdge(head+across*13,head+across*16,14,tone);
            WStar(p+new Vector2(12,-9),3,5,tone);
        }else{
            for(int i=0;i<3;i++)WArc(p,15,2,tone,i*PI*2/3+.12f,PI*2/3-.24f,16);
            WEdge(p-Vector2.up*8,p+Vector2.up*8,4,tone);
            WEdge(p-Vector2.right*8,p+Vector2.right*8,4,tone);
        }
        GL.End();
    }
    void FrontEntry(MenuEntry item,bool focus){
        Rect r=MenuArea(item);
        int i=(int)item;
        float x=r.center.x,y=r.y;
        string label=item==MenuEntry.Team&&_portPreview?"单人预览":mainWords[i];
        if(i>=3){
            if(i>3)Fade(r.x,y+17,1,50,A(brass,.42f),A(brass,.08f),true);
            TrialMark(item,x,y+24,focus?gold:ochre);
            ForgeText(label,r.x,y+44,r.width,36,22,focus?gold:ivory,0,2);
            if(focus)Ornament(x,r.yMax,117,ochre);
            return;
        }
        Color tone=focus?gold:ochre;
        if(focus){
            Fade(r.x,y,r.width,r.height,A(cinnabar,.48f),A(cinnabar,0));
            Fade(r.x,y,r.width,1,A(ochre,.56f),A(ochre,0));
            Fade(r.x,r.yMax,r.width,1,A(ochre,.7f),A(ochre,0));
            Pin(r.x,r.center.y,12,gold);
        }
        if(item==MenuEntry.Harbor){
            PortFrontIcon(x-153,r.center.y,focus);
            bool mail=_port.unread!=0;
            WOneLine(mail?"有新信":"港灯 "+PortCount(_port.lights)+" / 6",x+12,y,91,r.height,16,mail?gold:wGlow,2);
        }else Insignia(i,x-153,r.center.y,tone);
        ForgeText(label,x-107,y,151,r.height,30,focus?gold:ivory,1,3);
        float width=i==0?62:38;
        Cap(menuKeys[i],x+154-width*.5f,y+18,width,focus);
    }
    void Front()
    {
        Mist();
        if(mode==Mode.Help){Manual();return;}
        float x=MenuX;
        ForgeText("渡夜",x-248,cy-348,496,182,142,ivory,0,18);
        Ornament(x,cy-141,457,ochre,178);
        ForgeText("雾钟半岛",x-120,cy-166,240,50,25,ochre,0,7);
        MenuEntry? hover=null;
        for(int i=0;i<mainWords.Length;i++)
            if(MenuArea((MenuEntry)i).Contains(mp))hover=(MenuEntry)i;
        for(int i=0;i<mainWords.Length;i++)
            FrontEntry((MenuEntry)i,(hover??MenuEntry.Expedition)==(MenuEntry)i);
        if(hover.HasValue&&Tap(true)){
            switch(hover.Value){
                case MenuEntry.Expedition:OpenRoster();break;
                case MenuEntry.Team:CoopOpen();break;
                case MenuEntry.Harbor:OpenPort();break;
                case MenuEntry.Court:OpenRoster(true);break;
                case MenuEntry.Rescue:OpenRescuePractice();break;
            }
            return;
        }
        Ornament(x,cy+231,450,A(brass,.74f));
        if(Soft("游戏设置",x-214,cy+241,126,49)){_overlay=Overlay.Settings;return;}
        Diamond(x-73,cy+265,5,brass);
        if(Soft("招式与操作",x-63,cy+241,138,49)){mode=Mode.Help;return;}
        Diamond(x+85,cy+265,5,brass);
        if(Soft("退出游戏",x+94,cy+241,119,49))_overlay=Overlay.Quit;
        string hint=hover switch{
            MenuEntry.Rescue=>"F5    练习救起倒地的队友",
            MenuEntry.Court=>"单人试炼    ·    进场后按 F 逛行商",
            _=>null
        };
        if(hint!=null&&_bookWarning=="")WOneLine(hint,x-210,cy+298,420,30,17,ochre);
        if(_bookWarning!="")WOneLine(_bookWarning,43,H-132,W-86,30,18,Ink(0xffad86),1);
        if(_portStore.status!="")WOneLine(_portStore.status,43,H-100,W-86,30,17,gold,1);
        T("DUYE    4.2.4    ·    余烬行路试玩版"+(_portPreview?"    ·    单人预览，退出即重置":""),43,H-68,510,36,16,brass,1);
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
        for(int i=0;i<4;i++){
            var core=Token(DB.basic[role,i]);
            float v=y+172+i*77;RelicItem(core,x-272,v,64);
            WOneLine((i<3?SkillKeys[i]:"空格")+"   ·   "+core.name,x-188,v-3,446,34,21,DawnHues[i],1,true);
            WOneLine(core.play,x-188,v+31,446,32,18,ivory,1);
        }
        Ornament(x,y+490,564,brass);
        WOneLine("WASD 移动     F 互动     P 装配    K 锻体     G 饮药",x-286,y+506,572,32,18,ivory);
        WOneLine("落地 "+DB.start+" C，可留到下家。宝石能转交，锻具仅限本人。",x-286,y+548,572,30,18,ochre);
        if(Btn("返回",x-269,y+606,132,false,51)){mode=Mode.Title;return;}
        if(Btn("配装试招",x-120,y+606,151,false,51)){DawnStudy(role);return;}
        if(Btn("选择英雄",x+48,y+606,221,true,51))OpenRoster();
    }
}
