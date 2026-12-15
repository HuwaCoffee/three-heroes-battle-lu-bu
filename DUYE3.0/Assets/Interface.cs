using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Dusk
{
    void Fill(float x,float y,float w,float h,Color c){
        GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    GUIStyle label;
    void Txt(float x,float y,float w,float h,string s,int size,Color c,bool middle=false,bool brush=false){
        label.font=brush?title:font;label.fontSize=size;label.normal.textColor=c;
        label.alignment=middle?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;
        GUI.Label(new Rect(x,y,w,h),s,label);
    }
    void Center(float x,float y,string s,int size,Color c,bool brush=false)=>Txt(x-380,y-40,760,80,s,size,c,true,brush);
    void Panel(Rect r,Color c,float alpha=.94f){
        Fill(r.x-1,r.y-1,r.width+2,r.height+2,A(c,.58f));Fill(r.x,r.y,r.width,r.height,A(Ink,alpha));
    }
    void Button(Rect r,string s,bool primary=true,bool enable=true){
        bool hot=r.Contains(MousePoint())&&enable;
        Color c=enable?Gold:Steel;
        Panel(r,hot?Ivory:c);
        if(primary||hot)Fill(r.x,r.y,r.width,r.height,hot?Ivory:c);
        Txt(r.x,r.y-1,r.width,r.height,s,19,primary||hot?Ink:c,true);
    }
    Rect start=new Rect(82,527,345,59),resume=new Rect(387,550,236,54),abandon=new Rect(655,550,236,54);
    Rect Shop(int i)=>new Rect(82,312+i*60,423,50);
    Rect Card(int i)=>new Rect(166+i*326,229,296,302);
    bool Click(V m){
        switch(page){
            case Page.Camp:
                if(start.Contains(m))NewRun();
                for(int i=0;i<3;i++)if(Shop(i).Contains(m))Buy(i);
                if(new Rect(1173,659,82,42).Contains(m))RequestExit();
                return true;
            case Page.Choice:
                for(int i=0;i<3;i++)if(Card(i).Contains(m))Pick(i);
                return true;
            case Page.Pause:
                if(resume.Contains(m))Open(Page.Run);
                if(abandon.Contains(m))EndRun(false,"带着余火返回营地");
                return true;
            case Page.Result:
                if(resume.Contains(m))Open(Page.Camp);
                if(abandon.Contains(m))NewRun();
                return true;
        }
        return false;
    }
    void OnGUI(){
        if(Event.current.type!=EventType.Repaint)return;
        var prev=RenderTexture.active;
        if(checkTarget!=null)RenderTexture.active=checkTarget;
        DrawUI();
        RenderTexture.active=prev;
    }
    void DrawUI(){
        if(label==null)label=new GUIStyle();
        GUI.matrix=Matrix4x4.TRS(offset,Quaternion.identity,new Vector3(scale,scale,1));
        if(page==Page.Camp){
            Txt(86,59,431,30,"DUYE3.0     /     山 火 营 地",16,Gold);
            Txt(69,77,410,140,"渡夜",121,Ivory,false,true);
            Fill(349,118,29,62,Hex(0xba392c));Txt(349,116,29,64,"试\n剑",20,Ivory,true,true);
            Txt(85,214,520,35,"踏星夺印，守住两夜，带余火归来。",19,Steel);
            Fill(82,269,419,1,A(Steel,.4f));
            Txt(84,272,226,36,"营地修行   /   永久生效",15,Steel);
            Txt(399,272,150,36,"余火   "+bank,17,Gold);
            for(int i=0;i<3;i++){
                Rect r=Shop(i);bool full=camp[i]>=4,ok=!full&&bank>=Price(i);
                Fill(r.x,r.y,r.width,r.height,ok&&r.Contains(MousePoint())?Hex(0x33515a):A(Deep,.8f));
                Fill(r.x,r.y,3,r.height,ok?Gold:Steel);
                Txt(99,r.y,79,49,campNames[i],22,Ivory,false,true);
                Txt(162,r.y,185,49,campInfo[i],15,Steel);
                for(int j=0;j<4;j++)Fill(331+j*12,r.y+21,8,8,camp[i]>j?Gold:Hex(0x41606b));
                Txt(382,r.y,120,49,full?"已圆满":(ok?"修行  ":"")+Price(i)+" 余火",15,ok?Gold:Steel,true);
            }
            Button(start,"提 灯 出 发       ↵");
            Txt(83,598,740,28,"WASD 移动     J 连斩     空格 冲刺     Q 灵爆",16,Ivory);
            Txt(83,631,680,28,"每清一处据点获得 1 余火，结算后可在此修行。",14,Steel);
            Txt(1173,659,82,42,"退出",16,Ivory,true);
            return;
        }
        if(page==Page.Run){
            foreach(var f in fx)if(f.kind==2){
                V z=ScreenPos(f.p)-V.up*24;
                Center(z.x+1,z.y+2,f.text,(int)f.size,Black);
                Center(z.x,z.y,f.text,(int)f.size,A(f.color,Clamp01(f.life*6)));
            }
            if(!night){
                int row=0;
                foreach(var s in sites){
                    if(s.done)continue;
                    if(s.active){
                        int left=0;
                        foreach(var e in mobs)if(e.site==s)left++;
                        Fill(34,118+row*31,152,27,A(Ink,.84f));
                        Txt(43,118+row*31,148,27,groups[s.type]+"据点    剩余 "+left,15,Group(s.type));
                        row++;continue;
                    }
                    V q=ScreenPos(s.p);
                    if(q.x<56||q.x>1225||q.y<225||q.y>645||(q.x>995&&q.y<370))continue;
                    Fill(q.x-42,q.y-109,84,27,A(Ink,.86f));
                    Center(q.x,q.y-96,groups[s.type],15,Group(s.type));
                }
                if(hero.magnitude<112&&elapsed>3)Center(640,593,"E   在此提前入夜",16,Gold);
                MiniMap();
            }
            Txt(36,17,326,32,"DUYE3.0    /    "+(day==1?"壹":"贰")+(night?" · 夜":" · 昼"),21,Ivory,false,true);
            Fill(36,54,248,13,Ink);Fill(38,56,244*Clamp01(health/life),9,health<30?Red:Mint);
            Txt(294,45,130,29,CeilToInt(health)+" / "+(int)life,16,Ivory);
            Txt(36,74,415,30,"据点  "+cleared+"     斩敌  "+kills+"     余火  "+embers,15,Steel);
            if(night&&mobs.Count>0){
                Center(640,34,BossName,24,Ivory,true);
                Fill(450,57,380,10,Ink);Fill(451,58,378*Clamp01(mobs[0].hp/mobs[0].max),8,Red);
            }else{
                int sec=CeilToInt(clock);
                Center(640,36,"入夜   "+(sec/60)+":"+(sec%60).ToString("00"),23,clock<15?Coral:Ivory);
                Fill(503,57,274,4,Ink);Fill(503,57,274*clock/TimeLimit,4,Gold);
                Center(640,82,clock>TimeLimit*.67f?"靠近据点，清敌取印":"夜雾收缩中  ·  向中央灯阵撤离",15,Gold);
            }
            if(hero.magnitude>Safe)Center(640,133,"夜雾侵蚀    /    立即回圈",23,Coral);
            else if(tipTime>0)Center(640,131,tip,19,Ivory);
            string action=attack==3?"冲刺斩":attack>=0?"连斩  "+(attack+1):dashLink>0?"可接冲刺斩":"连斩";
            ActionSlot(35,"J",action,1,Mint);
            ActionSlot(205,"空格",dashCd>0?dashCd.ToString("0.0")+" s":"冲刺",1-dashCd/DashDelay,Gold);
            ActionSlot(365,"Q",skillCd>0?skillCd.ToString("0.0")+" s":"灵爆",1-skillCd/6,Blue);
            Txt(543,646,720,27,"WASD  移动     按住 J 自动瞄准 / 左键定向     冲刺后接攻击",16,Ivory);
            Txt(543,673,720,27,"Esc  暂停与查看构筑      M  "+(muted?"开启音效":"静音")+"      已得 "+order.Count+" 枚灵印",14,Steel);
            return;
        }
        Fill(0,0,1280,720,A(Black,.8f));
        if(page==Page.Choice){
            Center(640,103,dawn?"首夜已渡   /   回复 55 生命":"据点已清   /   余火 +1",18,Gold);
            Center(640,160,"择一枚灵印",46,Ivory,true);
            for(int i=0;i<3;i++){
                int n=cards[i];Rect r=Card(i);bool hot=r.Contains(MousePoint());Color c=Group(n/6);
                Panel(r,c);Fill(r.x,r.y,r.width,hot?6:3,c);
                if(hot)Fill(r.x,r.y,r.width,r.height,A(c,.13f));
                float x=r.center.x;
                Center(x,277,"0"+(i+1)+"     /     "+groups[n/6],16,c);
                Center(x,345,nameOf[n],43,Ivory,true);
                Fill(x-24,387,48,1,c);Center(x,449,desc[n],19,Ivory);
            }
            Center(640,575,"按 1、2、3 或点击选择     /     选择时暂停计时",16,Steel);
            Center(640,624,Loadout(),16,Mint);
        }else{
            Panel(new Rect(278,81,724,555),Steel);
            bool pause=page==Page.Pause;
            Center(640,139,pause?"暂 歇   /   第 "+day+" 日":reason,19,Gold);
            Center(640,205,pause?"行囊与招式":won?"渡夜成功":"归营结算",47,Ivory,true);
            if(pause){
                Center(640,279,"按住 J 自动连斩，左键朝光标挥刀。空格或右键冲刺，接攻击出冲刺斩。",17,Ivory);
                Center(640,317,"Q 灵爆可短暂无敌。清据点取印，缩圈时回中心，守住两夜。",17,Ivory);
                for(int i=0;i<order.Count;i++){
                    int id=order[i];float x=355+(i%5)*142,y=371+(i/5)*37;
                    Center(x,y,nameOf[id],19,Group(id/6));
                    if(new Rect(x-64,y-16,128,32).Contains(MousePoint()))Center(640,495,desc[id].Replace("\n","，"),17,Gold);
                }
                if(order.Count==0)Center(640,436,"尚未获得灵印",18,Steel);
                else Center(640,343,"将鼠标悬停在灵印上查看效果",14,Steel);
                Button(resume,"继续    Esc");Button(abandon,"结束并结算",false);
            }else{
                Center(640,290,"渡夜  "+nightWins+"/2      据点  "+cleared+"      斩敌  "+kills+"      历时  "+(int)runTime+" 秒",20,Ivory);
                Center(640,357,"余火  +"+earned+"     /     现有  "+bank,24,Gold);
                Center(640,442,Loadout(),17,Mint);
                Button(resume,"回营修行    Enter");Button(abandon,"再战    R",false);
            }
        }
    }
    string Loadout(){
        if(order.Count==0)return "尚未获得灵印";
        string s="";
        for(int i=0;i<order.Count;i++)s+=(i==7?"\n":i==0?"":"  ·  ")+nameOf[order[i]];
        return s;
    }
    void ActionSlot(float x,string key,string word,float u,Color c){
        Fill(x,644,147,49,A(Ink,.86f));Fill(x,691,147*Clamp01(u),3,c);
        Txt(x+11,643,46,48,key,17,c);Txt(x+52,643,98,48,word,16,Ivory);
    }
    void MiniMap(){
        V p=new V(1156,123);
        Panel(new Rect(1054,21,204,204),Steel,.82f);
        for(int i=0;i<76;i++){
            V q=p+Dir(i*PI/38)*Safe*.085f;
            Fill(q.x,q.y,2,2,Coral);
        }
        Fill(p.x-3,p.y-3,6,6,Ivory);
        foreach(var s in sites){
            V q=p+s.p*.085f;
            if(!s.done)Center(q.x,q.y,groups[s.type].Substring(0,1),16,Group(s.type));
        }
        V z=p+hero*.085f;
        Fill(z.x-6,z.y-6,12,12,Ink);Fill(z.x-4,z.y-4,8,8,Color.white);
        Center(1155,244,"白点为你  ·  红圈内安全",14,Ivory);
    }
}
