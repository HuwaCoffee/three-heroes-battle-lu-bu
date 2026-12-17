using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Dusk
{
    // UI and world share the same pixel matrix, including in the offscreen player check.
    void Fill(float x,float y,float w,float h,Color c)=>Box(x,y,w,h,c);
    static void LetterPoint(V uv,float x,float y){GL.TexCoord2(uv.x,uv.y);GL.Vertex3(x,y,0);}
    void Txt(float x,float y,float w,float h,string s,int size,Color c,bool middle=false,bool brush=false){
        Font faceFont=brush?title:font;
        GL.End();
        int px=Max(10,RoundToInt(size*scale));
        faceFont.RequestCharactersInTexture(s,px,FontStyle.Normal);
        glyph.mainTexture=faceFont.material.mainTexture;
        glyph.SetPass(0);GL.Begin(GL.TRIANGLES);GL.Color(c);
        string[] lines=s.Split('\n');
        float lineHeight=size*1.38f;
        float baseline=y+h*.5f+size*.35f-(lines.Length-1)*lineHeight*.5f;
        foreach(string row in lines){
            float length=0;
            foreach(char ch in row)if(faceFont.GetCharacterInfo(ch,out CharacterInfo info,px))length+=info.advance/scale;
            float shrink=Min(1,w/Max(length,1));
            float pen=middle?x+(w-length*shrink)*.5f:x;
            foreach(char ch in row){
                if(!faceFont.GetCharacterInfo(ch,out CharacterInfo g,px))continue;
                float x0=pen+g.minX*shrink/scale,x1=pen+g.maxX*shrink/scale;
                float y0=baseline-g.maxY/scale,y1=baseline-g.minY/scale;
                LetterPoint(g.uvTopLeft,x0,y0); LetterPoint(g.uvTopRight,x1,y0); LetterPoint(g.uvBottomRight,x1,y1);
                LetterPoint(g.uvTopLeft,x0,y0); LetterPoint(g.uvBottomRight,x1,y1); LetterPoint(g.uvBottomLeft,x0,y1);
                pen+=g.advance*shrink/scale;
            }
            baseline+=lineHeight;
        }
        GL.End();mat.SetPass(0);GL.Begin(GL.TRIANGLES);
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
    Rect start=new Rect(73,543,414,52),resume=new Rect(374,568,245,52),abandon=new Rect(661,568,245,52);
    Rect lengthButton=new Rect(73,433,414,40),depart=new Rect(848,565,323,53);
    Rect QuarryButton(int i)=>new Rect(554+i*189,558,180,43);
    Rect Shop(int i)=>new Rect(73,271+i*49,414,43);
    Rect Card(int i)=>new Rect(156+i*328,205,312,327);
    Rect Slot(int i)=>new Rect(133+(i%3)*343,225+(i/3)*102,328,89);
    Rect SalvageButton=>new Rect(646,566,328,50);
    Rect Reconsider=>new Rect(303,566,328,50);
    Rect Vow(int i)=>new Rect(87,278+i*62,542,53);
    Rect LevelButton=>new Rect(87,480,265,47);
    Rect TrialButton=>new Rect(87,554,409,56);
    bool Click(V m){
        switch(page){
            case Page.Camp:
                if(choosing){PickBeach(m);return true;}
                if(beachButton.Contains(m)){choosing=true;invalidBeach=false;return true;}
                for(int i=0;i<3;i++)if(QuarryButton(i).Contains(m)){hunt=i;return true;}
                if(start.Contains(m))NewRun();
                else if(lengthButton.Contains(m))quick=!quick;
                else for(int i=0;i<3;i++)if(Shop(i).Contains(m))Buy(i);
                if(new Rect(1150,650,105,46).Contains(m))RequestExit();
                return true;
            case Page.Run:
                if(!mapOpen)return false;
                if(depart.Contains(m))mapOpen=false;else Pin(m);
                blockMouse=true;return false;
            case Page.Refuge:
                for(int i=0;i<3;i++)if(Vow(i).Contains(m))vow=i;
                if(TrialButton.Contains(m))EnterFinal();
                else if(LevelButton.Contains(m))Upgrade();
                return true;
            case Page.Exchange:
                if(Reconsider.Contains(m))Open(Page.Choice);
                else if(SalvageButton.Contains(m))Exchange(-1);
                else for(int i=0;i<RelicSlots;i++)if(Slot(i).Contains(m)){Exchange(i);break;}
                return true;
            case Page.Choice:
                for(int i=0;i<3;i++)if(Card(i).Contains(m))Pick(i);
                return true;
            case Page.Pause:
                if(resume.Contains(m))Open(Page.Run);
                else if(abandon.Contains(m))EndRun(false,"你带着钟灰离开了领地。");
                return true;
            case Page.Result:
                if(resume.Contains(m))Open(Page.Camp);
                else if(abandon.Contains(m))NewRun();
                return true;
        }
        return false;
    }
    void DrawUI(){
        if(page==Page.Camp){if(choosing)BeachMap();else Home();return;}
        if(page==Page.Refuge){Shelter();return;}
        if(mapOpen){Atlas();return;}
        if(page==Page.Run){HUD();return;}
        Fill(0,0,1280,720,A(Black,page==Page.Result?.74f:.83f));
        if(page==Page.Exchange){
            Center(640,64,"圣物已满   /   选择要卸下的圣物",19,Gold);
            Center(640,112,"新圣物  ·  "+nameOf[pending],33,Ivory,true);
            Center(640,160,desc[pending].Replace("\n","，"),18,Group(pending/6));
            Center(640,195,Routes[hunt]+"   ·   已装备 "+school[CounterType]+" 件",15,Gold);
            for(int i=0;i<RelicSlots;i++){
                int id=order[i];Rect r=Slot(i);bool hot=r.Contains(MousePoint());
                Panel(r,hot?Ivory:Group(id/6),.92f);
                if(hot)Fill(r.x,r.y,r.width,r.height,A(Gold,.17f));
                int g=id/6;
                string lost=g==pending/6?"":school[g]==4?"   失去专精":school[g]==2?"   失去"+Signs[g]:"";
                Center(r.center.x,r.y+25,(i+1)+"   "+nameOf[id]+lost,17,Group(g));
                Center(r.center.x,r.y+59,desc[id].Replace("\n","，"),14,Ivory);
            }
            Button(Reconsider,"重新选择    Esc",false);
            Button(SalvageButton,"分解新圣物  +"+Salvage+" 魂灰    F");
            Center(640,656,"按 1 至 9 或点击替换，卸下的圣物可再次出现。",16,Steel);
            return;
        }
        if(page==Page.Choice){
            Center(640,94,dawn?"第一夜结束    /    恢复 55 生命":"遗物已收回     /     "+(day==1?"第一日":"第二日"),17,Gold);
            Center(640,146,"选取圣物",41,Ivory,true);
            for(int i=0;i<3;i++){
                int id=cards[i];Rect r=Card(i);bool hot=r.Contains(MousePoint());
                Color c=id<0?Ivory:Group(id/6);
                Panel(r,hot?Ivory:c,.92f);
                if(hot)Fill(r.x,r.y,r.width,r.height,A(c,.12f));
                float x=r.center.x;
                Center(x,246,"0"+(i+1)+"     /     "+(id<0?"补给":groups[id/6]),16,c);
                Medal(x,309,id,c);
                Center(x,383,CardName(id),31,Ivory,true);
                Center(x,443,CardInfo(id),18,Steel);
                Center(x,502,PreviewGift(id),15,Gold);
                if(id>=0&&hot){
                    int g=id/6;
                    Center(640,55,groups[g]+"    两件  "+Gifts[g]+"     /     四件  "+Masters[g],16,Gold);
                }
            }
            Center(640,557,"终战目标   "+Quarry[hunt]+"     /     "+Routes[hunt],16,Steel);
            Center(640,596,"1、2、3  或点击选择     ·     圣物 "+order.Count+" / "+RelicSlots+(order.Count==RelicSlots?"     ·     可替换或分解":"     ·     计时暂停"),17,Gold);
            Center(640,650,Loadout(),15,Steel);return;
        }
        if(page==Page.Pause){
            Panel(new Rect(271,70,738,580),Steel,.93f);
            Center(640,112,"誓 约",36,Ivory,true);
            Center(640,157,"按住 J 自动连击    左键定向    空格冲刺    冲刺后接攻击",17,Ivory);
            Center(640,188,"Q 丧钟震波    E 圣瓶    F 交互    M 行军图    F1 "+(muted?"开启音效":"静音"),17,Gold);
            Center(640,222,Stats(),16,Steel);
            for(int i=0;i<order.Count;i++){
                int id=order[i];float x=366+(i%5)*138,y=261+(i/5)*32;
                Center(x,y,nameOf[id],18,Group(id/6));
                if(new Rect(x-65,y-15,130,32).Contains(MousePoint()))Center(640,530,desc[id].Replace("\n","，"),17,Gold);
            }
            if(order.Count==0)Center(640,278,"尚未获得圣物",18,Steel);
            for(int i=0;i<3;i++){
                Txt(300,315+i*31,397,28,groups[i]+" "+school[i]+"    两件 · "+Signs[i]+"    "+Gifts[i],15,HasPair(i)?Gold:Steel);
                Txt(707,315+i*31,273,28,"四件 · "+Masters[i],15,Master(i)?Gold:Steel);
                Txt(324,412+i*31,634,28,groups[i]+"＋"+groups[(i+1)%3]+"   "+Links[i]+"     "+LinkedEffect[i],15,Joined(i)?Gold:Steel);
            }
            Button(resume,"继续   Esc");Button(abandon,"返回避难所并结算",false);
        }else{
            Center(640,118,won?"钟 楼 已 寂":"远 征 终 结",57,Ivory,true);
            Center(640,199,reason,22,Gold);
            Center(640,268,"守夜  "+nightWins+"/2       据点  "+cleared+"       斩敌  "+kills+"       历时  "+TimeText(runTime),21,Ivory);
            Center(640,326,"钟灰  +"+earned+"      /      持有 "+bank,20,Gold);
            Center(640,392,Stats(),17,Steel);
            Center(640,476,Loadout(),17,Ivory);
            Button(resume,"避难所    Enter");Button(abandon,"再次出征    R",false);
        }
    }
    string Stats()=>"誓阶 "+level+"    /    伤害 +"+RoundToInt(100*(Power-1))+"%    /    铸炉 "+forges+"    /    圣物 "+order.Count+"    /    魂灰 "+souls;
    string TimeText(float seconds){int t=Max(0,CeilToInt(seconds));return (t/60)+":"+(t%60).ToString("00");}
    string CardName(int i)=>i>=0?nameOf[i]:i==-1?"圣者遗骨":i==-2?"魂灰匣":"圣血";
    string CardInfo(int i)=>i>=0?desc[i]:i==-1?"生命上限 +8":i==-2?"获得 100 魂灰":"恢复 40 生命";
    string Loadout(){
        if(order.Count==0)return "尚未获得圣物";
        string s="";
        for(int i=0;i<order.Count;i++)s+=(i==0?"":i%6==0?"\n":"  ·  ")+nameOf[order[i]];
        return s;
    }
    void Portrait(V foot,int target,float height){
        if(target==0)SpriteAt(lords,foot,new Rect(1144,1,628,883),1774,887,height,1,Color.white);
        else DrawPose(nemesis,rivals[(target-1)*4],foot,height/435f,-1,Color.white);
    }
    void Home(){
        Txt(74,41,580,28,"D U Y E      /      T H E   A S H E N   B E L L",14,Gold);
        Txt(64,65,440,108,"渡 夜",85,Ivory,false,true);
        Txt(75,169,440,42,"灰  钟  挽  歌",27,Gold,false,true);
        Fill(74,225,415,1,A(Gold,.64f));
        Txt(74,230,422,36,"破誓骑士    /    避难所                          钟灰  "+bank,16,Steel);
        for(int i=0;i<3;i++){
            Rect r=Shop(i);bool full=camp[i]>=4;
            bool hot=r.Contains(MousePoint());
            Fill(r.x,r.y,r.width,r.height,A(hot?Gold:Black,hot?.18f:.49f));
            Fill(r.x,r.y,2,r.height,A(Gold,.7f));
            Txt(r.x+13,r.y,120,43,campNames[i]+"  "+camp[i],17,Ivory);
            Txt(r.x+131,r.y,211,43,campInfo[i],14,Steel);
            Txt(r.x+331,r.y,82,43,full?"圆满":Price(i)+" 钟灰",15,Gold,true);
        }
        Button(lengthButton,quick?"短途     ·     90 秒 / 105 秒     ↔":"远征     ·     9 分钟 / 9 分钟     ↔",false);
        Button(beachButton,"落点    "+beachNames[beach]+"      /      M  更换",false);
        Button(start,"出   征       Enter");
        Fill(535,499,600,186,A(Ink,.89f));
        Fill(535,499,600,1,A(Gold,.74f));
        Txt(555,509,548,38,"讨 伐 契 约      /      1、2、3  选择终战首领",17,Gold);
        for(int i=0;i<3;i++)Button(QuarryButton(i),Quarry[i],hunt==i);
        Txt(555,612,550,31,Advice[hunt],17,Ivory);
        Txt(555,644,550,28,Routes[hunt],15,Gold);
        Txt(74,602,416,30,"↑ ↓  切换落点      ·      出征后按 M 查看行军图",15,Gold);
        Txt(74,628,650,36,"WASD  移动     J  连击     空格  冲刺     Q  震波     F1  "+(muted?"开启音效":"静音"),15,Steel);
        Button(new Rect(1150,650,105,46),"退出",false);
    }
    void Shelter(){
        Fill(0,0,702,720,A(Ink,.82f));
        Txt(87,65,560,38,"第三日   /   钟塔前厅      ·      整备期间不计时",18,Gold);
        Txt(83,105,599,81,Quarry[hunt],48,Ivory,false,true);
        Txt(87,185,590,42,Advice[hunt],18,Steel);
        Txt(87,234,580,34,"选择最后的誓言     1 / 2 / 3",17,Gold);
        for(int i=0;i<3;i++)Button(Vow(i),Vows[i]+"       "+VowInfo[i],vow==i);
        Button(LevelButton,"F 升级   ·   "+Cost+" 魂灰",false,souls>=Cost);
        Txt(373,480,310,47,"誓阶 "+level+"     持有 "+souls+" 魂灰",17,Ivory);
        Button(TrialButton,"推开钟楼大门     Enter");
        Txt(87,627,615,36,"进入终战时补满生命与圣瓶。",17,Steel);
        Fill(780,250,380,284,A(Ink,.85f));
        Portrait(new V(970,483),hunt,213);
        Center(970,508,Master(CounterType)?groups[CounterType]+"专精已激活":groups[CounterType]+"专精未激活   ·   可凭操作应战",16,Gold);
    }
    void HUD(){
        foreach(var f in fx)if(f.kind==2){
            V z=ScreenPos(f.p)-V.up*24;
            Center(z.x+1,z.y+2,f.text,(int)f.size,Black);
            Center(z.x,z.y,f.text,(int)f.size,A(f.color,Clamp01(f.life*6)));
        }
        Fill(20,19,307,89,A(Black,.71f));
        Txt(36,23,285,29,"破誓骑士   ·   "+level+" 阶            魂灰 "+souls+(souls>=Cost?"  ↑":""),17,Gold);
        Fill(36,58,192,9,Deep);Fill(36,58,192*Clamp01(health/life),9,health<30?Red:Hex(0xb54c40));
        Txt(236,48,106,29,CeilToInt(health)+" / "+(int)life,15,Ivory);
        Txt(36,72,284,30,"E   圣瓶  "+flasks+" / "+capacity+"     圣物 "+order.Count+"     钟灰 "+embers,15,Steel);
        if(night&&mobs.Count>0){
            var boss=mobs[0];Fill(922,19,338,89,A(Black,.76f));Center(1091,40,BossName,21,Ivory,true);
            Fill(939,58,304,8,Ink);Fill(940,59,302*Clamp01(boss.hp/boss.max),7,Red);
            Center(1091,88,(day==3?"终战":"第 "+day+" 夜")+"   /   "+(revive?"替身圣烛尚存":"圣烛已熄灭"),15,Gold);
            V bossPoint=ScreenPos(boss.p);
            if(bossPoint.x<32||bossPoint.x>1248||bossPoint.y<58||bossPoint.y>688){
                V dir=(bossPoint-HeroScreen).normalized;
                V mark=HeroScreen+dir*135;
                Center(mark.x,mark.y+23,"首领",15,Ivory);
            }
            if(boss.type==6){
                for(int i=0;i<6;i++)Fill(943+50*i,115,46,5,i<boss.ward?Blue:Deep);
                Center(1090,139,boss.ward>0?(Master(0)?"第三击破盾":"第三击削盾 3 格"):"已破盾   "+Max(0,boss.wardDelay).ToString("0.0")+" 秒",15,Gold);
            }
            if(boss.wind>0&&boss.move==4)Center(640,52,"靠近首领，避开外环",20,Gold);
        }else if(!night){
            Fill(453,18,374,83,A(Black,.59f));
            Center(640,35,"第 "+day+" 日    ·    "+Phase+"    "+TimeText(NextPhase),21,Gold);
            Center(640,69,"距入夜  "+TimeText(clock),17,clock<30?Coral:Ivory);
            Fill(503,90,274,3,Ink);Fill(503,90,274*clock/TimeLimit,3,Gold);
            Site near=Nearby();
            int row=0;
            foreach(var s in sites){
                V z=ScreenPos(s.p);
                if(s.done&&s.type!=Altar)continue;
                if(s.active){
                    if((s.p-hero).magnitude>(s.type==Keep?1840:1050))continue;
                    Fill(27,123+row*38,222,34,A(Black,.77f));
                    Txt(38,123+row++*38,222,34,s.name+" · "+(s.type==Keep?"核心 ":"守军 ")+s.left,16,Gold);
                }else{
                    if(z.x<92||z.x>1188||z.y<205||z.y>634||z.x>975&&z.y<378)continue;
                    if(Mathf.Abs(z.x-HeroScreen.x)<126&&Mathf.Abs(z.y-77-HeroScreen.y+42)<86)continue;
                    Fill(z.x-88,z.y-90,176,27,A(Black,.77f));
                    Center(z.x,z.y-77,s.name+" · "+s.status,14,SiteColor(s));
                }
            }
            if(near!=null&&!near.active){
                string prompt=near.type==Altar?(near.done?"升级   "+souls+" / "+Cost+" 魂灰":"祷告，恢复生命与圣瓶"):near.Prize;
                Fill(416,548,448,41,A(Black,.88f));Center(640,568,"F     "+prompt,18,Gold);
            }
            Navigate();
        }
        if(night&&mobs.Count>0){
            V toward=ScreenPos(mobs[0].p)-HeroScreen;
            if(toward.magnitude>345)Arrow(HeroScreen+toward.normalized*135,toward,Gold,14);
        }
        if(!night&&onBridge){Fill(460,135,360,32,A(Black,.76f));Center(640,151,crossingNames[spanIndex]+"  ·  高桥    /    沿桥面通往两岸",16,Gold);}
        if(Outside(hero))Center(640,119,"灰雨侵蚀   ·   立即回圈",21,Coral);
        else if(tipTime>0&&(!night||mobs.Count==0||mobs[0].move!=4||mobs[0].wind<=0)){
            Fill(391,night?34:102,498,34,A(Black,.68f));Center(640,night?51:119,tip,17,Gold);
        }
        for(int i=0;i<3;i++){
            float x=30+i*111;
            Fill(x,599,104,31,A(Black,.74f));
            Txt(x,598,104,31,Master(i)?Signs[i]+" · 专精":HasPair(i)?Signs[i]+" "+school[i]+"/4":groups[i]+"  "+school[i]+"/2",15,HasPair(i)?Group(i):Steel,true);
        }
        if(notice>0){Fill(29,556,310,32,A(Black,.76f));Txt(39,556,300,32,proc,16,Gold);}
        ActionSlot(30,"J",attack==3?"冲刺斩":attack>=0?"连击 "+(attack+1):dashLink>0?"可接冲刺斩":"连击",1,Ivory);
        ActionSlot(201,"空格",dashCd>0?dashCd.ToString("0.0")+" s":"冲刺",1-dashCd/DashDelay,Gold);
        ActionSlot(372,"Q",skillCd>0?skillCd.ToString("0.0")+" s":"丧钟震波",1-skillCd/(day==3&&vow==2?3:6),Blue);
        Txt(561,650,690,39,"WASD  移动     按住 J 自动连击     左键定向     E 圣瓶     "+(night?"":"M 行军图     ")+"Esc 暂停",16,Steel);
    }
    void ActionSlot(float x,string key,string word,float u,Color c){
        Fill(x,644,147,49,A(Ink,.86f));Fill(x,691,147*Clamp01(u),3,c);
        Txt(x+11,643,46,48,key,17,c);Txt(x+52,643,98,48,word,16,Ivory);
    }
}
