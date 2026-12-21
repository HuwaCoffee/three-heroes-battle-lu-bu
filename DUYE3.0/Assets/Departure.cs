using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    bool AtMenu=>page==Page.Camp||page==Page.Plan||page==Page.Shrine||page==Page.Shore||page==Page.Table;
    int homeFocus;
    Page shoreBack,planBack;
    static readonly Rect start=new Rect(100,328,318,64),planLink=new Rect(100,464,318,50),
        shrineLink=new Rect(100,520,318,50),quitLink=new Rect(100,576,318,50),
        soundLink=new Rect(92,643,187,44),returnLink=new Rect(38,28,132,43);
    static readonly Rect lengthButton=new Rect(91,359,471,52),beachButton=new Rect(91,428,471,52),
        planCommit=new Rect(91,575,471,60),tablePlan=new Rect(880,521,348,60);
    static Rect QuarryButton(int i)=>new Rect(91+160*i,197,151,46);
    static Rect Shop(int i)=>new Rect(91,253+98*i,471,80);
    static Rect MenuItem(int i)=>i switch{0=>start,1=>BenchHome,2=>planLink,3=>shrineLink,_=>quitLink};
    void OpenPlan(){
        planBack=page;Open(Page.Plan);
    }
    void OpenShore(){
        shoreBack=page;invalidBeach=false;Open(Page.Shore);
    }
    void MenuBack(){
        switch(page){
            case Page.Plan:Open(planBack);break;
            case Page.Shore:invalidBeach=false;Open(shoreBack);break;
            case Page.Table:case Page.Shrine:Open(Page.Camp);break;
        }
    }
    void HomeAction(int index){
        switch(index){
            case 0:EnterTable();break;
            case 1:EnterPractice();break;
            case 2:OpenPlan();break;
            case 3:Open(Page.Shrine);break;
            case 4:RequestExit();break;
        }
    }
    void MenuInput(bool enter,bool map){
        if(map&&page!=Page.Shrine){
            if(page==Page.Shore)MenuBack();else OpenShore();
            return;
        }
        int vertical=(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S)?1:0)-
                     (Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W)?1:0);
        int horizontal=(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D)?1:0)-
                       (Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A)?1:0);
        switch(page){
            case Page.Camp:
                if(Input.GetKeyDown(KeyCode.V)){PreviewStyle();return;}
                homeFocus=(homeFocus+vertical+5)%5;
                if(enter)HomeAction(homeFocus);
                return;
            case Page.Table:
                if(horizontal!=0)SelectJob((int)job+horizontal);
                if(Input.GetKeyDown(KeyCode.X)){SwitchPath();return;}
                if(Input.GetKeyDown(KeyCode.V)){PreviewAtTable();return;}
                if(Input.GetKeyDown(KeyCode.F))OpenPlan();
                else if(enter)NewRun();
                return;
            case Page.Plan:
                hunt=(hunt+horizontal+3)%3;
                for(int i=0;i<3;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i))hunt=i;
                if(vertical!=0)SelectShore(beach+vertical);
                if(Input.GetKeyDown(KeyCode.Space))quick=!quick;
                if(enter)EnterTable();
                return;
            case Page.Shrine:
                for(int i=0;i<3;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i))Buy(i);
                if(enter)MenuBack();
                return;
            case Page.Shore:
                if(vertical!=0)SelectShore(beach+vertical);
                if(enter)MenuBack();
                return;
        }
    }
    void MenuClick(V m){
        if(page==Page.Shore){PickBeach(m);return;}
        if(page!=Page.Camp&&returnLink.Contains(m)){MenuBack();return;}
        switch(page){
            case Page.Camp:
                if(FireHome.Contains(m)){PreviewStyle();return;}
                for(int i=0;i<5;i++)if(MenuItem(i).Contains(m)){HomeAction(i);return;}
                if(soundLink.Contains(m)){muted=!muted;Save();}
                break;
            case Page.Plan:
                if(beachButton.Contains(m))OpenShore();
                else if(lengthButton.Contains(m))quick=!quick;
                else if(planCommit.Contains(m))EnterTable();
                else for(int i=0;i<3;i++)if(QuarryButton(i).Contains(m))hunt=i;
                break;
            case Page.Shrine:
                if(planCommit.Contains(m))MenuBack();
                else for(int i=0;i<3;i++)if(Shop(i).Contains(m))Buy(i);
                break;
            case Page.Table:
                if(SelectPathRegion.Contains(m)){SwitchPath();return;}
                if(PreviewRegion.Contains(m)){PreviewAtTable();return;}
                if(BenchTable.Contains(m)){EnterPractice();return;}
                if(commit.Contains(m)){NewRun();return;}
                if(tablePlan.Contains(m)){OpenPlan();return;}
                if(previousSeat.Contains(m)){SelectJob((int)job-1);return;}
                if(nextSeat.Contains(m)){SelectJob((int)job+1);return;}
                for(int i=0;i<roles.Length;i++)if(SeatDot(i).Contains(m)){SelectJob(i);return;}
                int seat=SeatAt(m);
                if(seat>=0)SelectJob(seat);
                break;
        }
    }
    void DrawMenu(){
        switch(page){
            case Page.Camp:Home();return;
            case Page.Shore:BeachMap();return;
            case Page.Table:TableUI();break;
            case Page.Plan:PlanUI();break;
            case Page.Shrine:ShrineUI();break;
        }
        bool hot=returnLink.Contains(MousePoint());
        Fill(returnLink.x,returnLink.y,returnLink.width,returnLink.height,A(Black,hot?.88f:.49f));
        Chevron(new V(57,49),-1,6,hot?Ivory:Gold);
        Txt(77,28,89,43,"返回   Esc",16,hot?Ivory:Gold);
        if(page==Page.Table)Fill(0,0,1280,720,A(Black,1-Smooth((visual-arriveAt)/.24f)));
    }
    static void Chevron(V p,int side,float h,Color color){
        V tip=p+V.right*side*h*.5f,tail=p-V.right*side*h*.5f;
        Line(tail-V.up*h,tip,1.8f,color);Line(tail+V.up*h,tip,1.8f,color);
    }
    static void Rule(float x,float y,float w){
        float m=x+w*.5f;
        Color c=A(Gold,.56f);
        Box(x,y,w*.5f-15,1,c);Box(m+15,y,w*.5f-15,1,c);
        Gem(new V(m,y),4,6,Gold);
        Gem(new V(m-10,y),2,2,Gold);Gem(new V(m+10,y),2,2,Gold);
    }
    void MainButton(Rect r,string text,bool active=true){
        bool hot=r.Contains(MousePoint());
        if(active||hot){
            Fill(r.x-3,r.y-3,r.width+6,r.height+6,A(Black,.68f));
            Fill(r.x-2,r.y-2,r.width+4,r.height+4,A(Gold,.78f));
            Fill(r.x-1,r.y-1,r.width+2,r.height+2,Ink);
            Fade(r.x,r.y,r.width,r.height,hot?Ivory:Hex(0xf4dbad),hot?Gold:Hex(0xc99e61));
            Gem(new V(r.x+22,r.center.y),4,7,A(Ink,.75f));
        }else Panel(r,Gold,.55f);
        Color tone=active||hot?Ink:Gold;
        Txt(r.x+42,r.y-1,r.width-130,r.height,text,25,tone,false,true);
        if(active)Txt(r.xMax-86,r.y,57,r.height,"Enter",16,tone,true);
        Chevron(new V(r.xMax-21,r.center.y),1,6,tone);
    }
    void Home(){
        const float x=100,w=318;
        Txt(x-5,91,w+10,134,"渡 夜",112,Ivory,true,true);
        Rule(x+16,242,w-32);
        Txt(x,253,w,40,"灰  钟  挽  歌",23,Gold,true,true);
        MainButton(start,"出   征",homeFocus==0);
        FireHomeTile();
        for(int i=1;i<5;i++){
            Rect r=MenuItem(i);
            bool active=r.Contains(MousePoint())||i==homeFocus;
            if(i==1){
                BenchCell(r,StoneTone(Stone.Anchor),active);
                CutStone(new V(r.x+24,r.center.y),Stone.Anchor,17);
                Txt(r.x+48,r.y,175,r.height,"宝 石 试 炼",21,active?Ivory:StoneTone(Stone.Anchor),false,true);
                Txt(r.x+205,r.y,101,r.height,homeFocus==1?"Enter":"G   试配",16,Mint,true);
                continue;
            }
            if(active){
                Fill(r.x,r.y,r.width,r.height,A(Gold,.14f));
                Gem(new V(r.x+21,r.center.y),4,7,Gold);
                Chevron(new V(r.xMax-20,r.center.y),1,6,Gold);
                if(i==homeFocus)Txt(r.xMax-86,r.y,57,r.height,"Enter",16,Gold,true);
            }
            Txt(r.x+41,r.y,242,r.height,i==2?"行 程 设 置":i==3?"誓 词 强 化":"退 出 游 戏",21,active?Gold:Ivory,false,true);
            if(i==2&&homeFocus!=2)Txt(r.x+191,r.y,102,r.height,quick?"短途":"标准远征",15,Steel,true);
        }
        Txt(100,643,186,44,muted?"F1    音效已关":"F1    音效已开",15,soundLink.Contains(MousePoint())?Gold:Steel);
    }
    void PlanUI(){
        Fill(0,0,652,720,A(Black,.69f));
        Txt(90,90,470,60,"行 程 设 置",39,Ivory,false,true);
        Txt(91,155,430,34,"讨伐契约    /    1、2、3",17,Gold);
        for(int i=0;i<3;i++)Button(QuarryButton(i),Quarry[i],i==hunt);
        Txt(91,251,480,34,Advice[hunt],16,Ivory);
        Txt(91,282,480,34,Routes[hunt],15,Steel);
        Rule(91,335,471);
        Option(lengthButton,"时长",quick?"短途   ·   90 秒 / 105 秒":"远征   ·   9 分钟 / 9 分钟","空格");
        Option(beachButton,"落点",beachNames[beach],"M");
        MainButton(planCommit,planBack==Page.Table?"回到圆桌":"前往圆桌");
        V foot=new V(947,557);
        Glow(foot-V.up*170,360,365,A(Black,.78f));
        Glow(foot,224,54,A(Black,.96f));Portrait(foot,hunt,377);
        Center(947,606,Quarry[hunt],26,Gold,true);
    }
    void Option(Rect r,string name,string value,string key){
        bool hot=r.Contains(MousePoint());
        Fill(r.x,r.y,r.width,r.height,A(hot?Gold:Steel,hot?.19f:.085f));
        Txt(r.x+18,r.y,69,r.height,name,17,Gold);
        Txt(r.x+94,r.y,270,r.height,value,18,Ivory);
        Txt(r.xMax-85,r.y,50,r.height,key,15,Steel,true);
        Chevron(new V(r.xMax-19,r.center.y),1,6,Gold);
    }
    void ShrineUI(){
        Fill(0,0,652,720,A(Black,.69f));
        Txt(90,103,420,60,"誓 词 强 化",39,Ivory,false,true);
        Txt(93,169,300,42,"持有钟灰   "+bank,21,Gold);
        Rule(91,224,471);
        for(int i=0;i<3;i++){
            Rect r=Shop(i);
            bool full=camp[i]>=4,can=!full&&bank>=Price(i),hot=r.Contains(MousePoint())&&can;
            Fill(r.x,r.y,r.width,r.height,A(hot?Gold:Steel,hot?.2f:.09f));
            Txt(r.x+18,r.y,31,80,(i+1).ToString(),17,Gold);
            Txt(r.x+54,r.y+6,221,34,campNames[i],21,Ivory,false,true);
            Txt(r.x+54,r.y+39,265,31,campInfo[i],16,Steel);
            for(int k=0;k<4;k++)Gem(new V(r.x+192+k*16,r.y+24),5,8,k<camp[i]?Gold:Hex(0x675d50));
            Txt(r.x+314,r.y,144,80,full?"已圆满":Price(i)+"  钟灰",18,can?Gold:Steel,true);
        }
        Txt(92,556,475,34,"按 1、2、3 或点击强化，效果跨局保留。",16,Steel);
        Button(planCommit,"返回避难所     Enter",false);
    }
}
