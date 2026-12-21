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
    Rect resume=new Rect(374,568,245,52),abandon=new Rect(661,568,245,52);
    Rect depart=new Rect(805,576,379,48);
    Rect Card(int i)=>new Rect(153+i*329,166,316,356);
    Rect Slot(int i)=>new Rect(133+(i%3)*343,225+(i/3)*102,328,89);
    Rect SalvageButton=>new Rect(646,566,328,50);
    Rect Reconsider=>new Rect(303,566,328,50);
    Rect Vow(int i)=>new Rect(87,278+i*62,542,53);
    Rect LevelButton=>new Rect(87,480,265,47);
    Rect TrialButton=>new Rect(87,554,409,56);
    bool Click(V m){
        switch(page){
            case Page.Camp:case Page.Table:case Page.Plan:case Page.Shrine:case Page.Shore:
                MenuClick(m);return true;
            case Page.Run:
                if(!mapOpen&&BenchHUD.Contains(m)){EditGems();return true;}
                if(_training&&TrialClick(m))return true;
                if(!mapOpen)return false;
                if(depart.Contains(m))mapOpen=false;else Pin(m);
                blockMouse=true;return false;
            case Page.Refuge:
                if(BenchRefuge.Contains(m)){EditGems();return true;}
                for(int i=0;i<3;i++)if(Vow(i).Contains(m))vow=i;
                if(TrialButton.Contains(m))EnterFinal();
                else if(LevelButton.Contains(m))Upgrade();
                return true;
            case Page.Exchange:
                if(Reconsider.Contains(m))Open(Page.Choice);
                else if(SalvageButton.Contains(m))Exchange(-1);
                else for(int i=0;i<RelicSlots;i++)if(Slot(i).Contains(m)){Exchange(i);break;}
                return true;
            case Page.Tide:
                for(int i=0;i<3;i++)if(Card(i).Contains(m)){TakeTide(i);break;}
                return true;
            case Page.Choice:
                for(int i=0;i<3;i++)if(Card(i).Contains(m))Pick(i);
                return true;
            case Page.Pause:
                if(MixClick(m))return true;
                if(BenchPause.Contains(m))EditGems();
                else if(overviewTab.Contains(m))helpTab=_mixTab=false;
                else if(controlsTab.Contains(m)){helpTab=true;_mixTab=false;}
                else if(resume.Contains(m))Open(Page.Run);
                else if(abandon.Contains(m))EndRun(false,"你带着钟灰离开了领地。");
                return true;
            case Page.Gems:BenchClick(m);return true;
            case Page.Result:
                if(resume.Contains(m))Open(Page.Camp);
                else if(abandon.Contains(m))EnterTable();
                return true;
        }
        return false;
    }
    void DrawUI(){
        if(page==Page.Gems){BenchPanel();return;}
        if(AtMenu){DrawMenu();return;}
        if(page==Page.Refuge){Shelter();return;}
        if(mapOpen){Atlas();return;}
        if(page==Page.Run){HUD();return;}
        Fill(0,0,1280,720,A(Black,page==Page.Result?.74f:.83f));
        if(page==Page.Exchange){
            Center(640,61,"圣物已满    /    选择要替换的圣物",20,Gold);
            Center(640,112,"新圣物  ·  "+nameOf[pending],33,Ivory,true);
            Center(640,160,desc[pending].Replace("\n","，"),18,Group(pending/6));
            Rule(220,195,840);
            for(int i=0;i<RelicSlots;i++){
                int id=order[i];Rect r=Slot(i);bool hot=r.Contains(MousePoint());
                BandUI(r.x,r.y,r.width,r.height,hot?Ivory:Accent(id/6),.93f);
                if(hot)Fill(r.x,r.y,r.width,r.height,A(Gold,.17f));
                int g=id/6;
                string lost=g==pending/6?"":school[g]==4?"   失去专精":school[g]==2?"   失去"+Signs[g]:"";
                Txt(r.x+13,r.y+7,r.width-26,34,(i+1)+"   "+nameOf[id]+lost,17,Accent(g),true);
                Txt(r.x+12,r.y+42,r.width-24,33,hot||Inspecting?Plain(desc[id]):_relicBrief[id],15,Ivory,true);
            }
            Button(Reconsider,"重新选择    Esc",false);
            Button(SalvageButton,"分解新圣物  +"+Salvage+" 魂灰    F");
            Center(640,651,_pathOffer&&_pathPicked>=0?"替换或分解均获得「"+NodeName(_pathCards[_pathPicked])+"」    ·    重新选择不会结算":"按 1 至 9 或点击替换，卸下的圣物可再次出现。",16,Steel);
            return;
        }
        if(page==Page.Tide){TidePanel();return;}
        if(page==Page.Choice){
            ChoicePanel();return;
        }
        if(page==Page.Pause){
            PausePanel();
        }else ResultPanel();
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
        Txt(87,627,590,36,OnPath?PathList():"进入终战时补满生命与圣瓶。",17,OnPath?PathTint:Steel);
        Glow(new V(970,330),389,375,A(Black,.85f));
        Glow(new V(970,473),195,45,A(Black,.93f));
        Portrait(new V(970,473),hunt,338);
        Rule(794,506,350);
        Center(970,545,Master(CounterType)?groups[CounterType]+"专精已激活":groups[CounterType]+"专精未激活   ·   可凭操作应战",16,Gold);
        WorkshopKey(BenchRefuge,"G   宝石镶嵌   /   "+GemTitle(_pattern),false,Mint);
    }
    void HUD(){
        foreach(var f in fx)if(f.kind==2){
            V z=ScreenPos(f.p)-V.up*24;
            Center(z.x+1,z.y+2,f.text,(int)f.size,Black);
            Center(z.x,z.y,f.text,(int)f.size,A(f.color,Clamp01(f.life*6)));
        }
        if(_training){PracticeUI();return;}
        PlayerVitals();
        if(night&&mobs.Count>0){
            var boss=mobs[0];BandUI(922,19,338,89,Coral);Center(1091,40,BossName,21,Ivory,true);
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
            ClockUI();
            Site near=Nearby();
            int row=0;
            foreach(var s in sites){
                V z=ScreenPos(s.p);
                if(s.done&&s.type!=Altar)continue;
                if(s.active){
                    if((s.p-hero).magnitude>(s.type==Keep?1840:1050))continue;
                    BandUI(24,97+row*36,176,32,Gold,.8f);
                    Txt(32,97+row++*36,160,32,(s.hasCore?"金菱守卫":"守军")+"  ×  "+s.left,16,Gold,true);
                }else{
                    if(_inCombat||s==near||z.x<92||z.x>1188||z.y<205||z.y>634||z.x>975&&z.y<378)continue;
                    if(Mathf.Abs(z.x-HeroScreen.x)<126&&Mathf.Abs(z.y-77-HeroScreen.y+42)<86)continue;
                    Fill(z.x-88,z.y-90,176,27,A(Black,.77f));
                    Center(z.x,z.y-77,s.name+" · "+s.status,14,SiteColor(s));
                }
            }
            if(near!=null&&!near.active){
                string prompt=near.type==Altar?(near.done?"升级   "+souls+" / "+Cost+" 魂灰":"祷告，恢复生命与圣瓶"):near.Prize;
                if(GrowthSite(near))prompt="选取强化";
                if(Teaching&&near.ready&&near.type<=Keep)prompt="选取强化";
                BandUI(483,557,314,41,Gold);Txt(489,557,302,41,"F     "+prompt,18,Gold,true);
            }
            if(near==null)TidePrompt();
            BellHUD();
            Navigate();FirstPointer();
        }
        if(night&&mobs.Count>0){
            V toward=ScreenPos(mobs[0].p)-HeroScreen;
            if(toward.magnitude>345)Arrow(HeroScreen+toward.normalized*135,toward,Gold,14);
        }
        if(!night&&onBridge){Fill(460,135,360,32,A(Black,.76f));Center(640,151,crossingNames[spanIndex]+"  ·  高桥    /    到岸后再攻击、施法",16,Gold);}
        if(Outside(hero))Center(640,119,"灰雨侵蚀   ·   立即回圈",21,Coral);
        else GuideBand();
        FlashBenefitUI();
        FieldBar();
    }
}
