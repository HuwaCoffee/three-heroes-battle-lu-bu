using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    int _wFocus=-1,_wSkill=-1,_wBook;
    static readonly string[] wDays={"第一日","第一夜","第二日","第二夜","决战整备","最终决战"};
    static string WTime(float seconds)
    {
        int n=CeilToInt(Max(0,seconds));
        return (n/60).ToString("00")+":"+(n%60).ToString("00");
    }
    int WSelf=>_inRoom?Max(0,MySeat):0;
    bool WCard=>wh!=null&&wh.source!=-1&&_options.Count>0;
    bool WGuard=>wild.reveal&&wild.phase<5&&wild.guard>=0&&wild.guard<Isles.Length;
    static bool WBit(uint value,int i)=>i>=0&&i<32&&(value&(1u<<i))!=0;
    bool WGift(int i)=>i>=0&&i<wild.drops.Length&&wild.drops[i]!=V.zero&&(wh.taken&(1UL<<i))==0;
    bool WFlag(int i)=>i>=0&&i<3&&wild.ages[i]>0;
    int ConvoyIndex(V pin){
        if(wild==null||wild.phase!=2)return -1;
        for(int i=0;i<wild.convoys.Length;i++){
            V pos=wild.convoys[i];
            if(pos!=V.zero&&Dist(pin,pos)<1)return i;
        }
        return -1;
    }
    bool TrackingConvoy=>wild!=null&&wild.phase==2&&WFlag(WSelf)&&ConvoyIndex(wild.pins[WSelf])>=0;
    bool WSeen(int site)
    {
        var place=Isles[site];
        if(place.type=="spawn"||place.type=="tower"||place.type=="bell"||WBit(wild.done,site)
            ||WGift(site)||(WGuard&&site==wild.guard)||Dist(place.p,h.p)<=90)return true;
        int Zone(V p)=>p.x<-60?-1:p.x>60?1:0;
        for(int j=0;j<Isles.Length;j++)
            if(Isles[j].type=="tower"&&WBit(wild.towers,j)&&Zone(Isles[j].p)==Zone(place.p))return true;
        return false;
    }
    string WSiteName(int i)=>WSeen(i)?Isles[i].name:WType(Isles[i].type);
    static string WType(string symbol)=>symbol switch {
        "spawn"=>"起点","camp"=>"营地","elite"=>"精英据点","forge"=>"锻造场","shrine"=>"神殿",
        "tower"=>"瞭望塔","church"=>"教堂","fort"=>"堡垒","altar"=>"祭坛","beast"=>"巨兽","bell"=>"钟楼",_=>"地标"
    };
    void WildUIReset()
    {
        wildPage=_wBook=0;
        _wFocus=_wSkill=_wOffer=_wSuggestion=-1;
        _sampleRoad41.goal=_wPinned.goal=_wPreview.goal=-1;
        _wHero=null;
    }
    void WildGUI()
    {
        if(wild==null||wh==null||h==null)return;
        if(WCard){wildPage=0;WCards();return;}
        _wOffer=-1;
        if(wildPage==4){DawnPanel();return;}
        if(wildPage==1){WAtlas();return;}
        if(wildPage==2||wildPage==3){WCharacter();return;}
        if(flash>.002f)Box(0,0,W,H,A(wGlow,flash*shakeGain));
        if(hitred>0)Frame(0,0,W,H,A(wBlood,hitred),10);
        if(clean)return;
        if(_dawnSchool){DawnSchoolUI();return;}
        if(_dawnDrill){DrillHUD();return;}
        Unit leader=WEnemyBars(out bool banner);
        string prompt=WildPrompt();
        int destination=PortDestination();
        float actionY=H-259;
        float deliveryY=destination>=0&&prompt!=""?actionY-50:actionY;
        _wTagBottom=deliveryY-44;
        DrawNumbers();
        bool busy=leader!=null;
        if(!busy)foreach(var u in mob)if(u.wildSite==0&&Live(u)&&(u.p-h.p).sqrMagnitude<100){busy=true;break;}
        WNavigation(busy);
        WHealth();
        WProgress(leader,banner,busy);
        PortHUD(leader,destination>=0);
        if(h.hp>0){DawnHUD();}
        else if(!_inRoom)WMessage("已倒地",H-112,23,wBlood);
        if(prompt!="")WMessage(prompt,actionY,21,wWhite);
        if(destination>=0)WMessage("V   交灯  ·  "+PortSkinName(PortSkin(_port.order,destination==1)),deliveryY,20,wWarm);
        if(WHasNotice)
            WMessage(notice,91,19,noticeColor==2?wWarm:wSilver);
        if(_inRoom&&Time.unscaledTime<_tipUntil&&!string.IsNullOrEmpty(_tip))
            WMessage(_tip,WHasNotice?138:91,18,wWarm);
    }
    bool WHasNotice=>noticeT>0&&!string.IsNullOrEmpty(notice)&&
        !notice.StartsWith("守夜  ·")&&!notice.StartsWith("守夜地  ·");
    void WMessage(string word,float y,int size,Color c)
    {
        float half=Min(392,60+word.Length*size*.5f);
        Fade(cx-half,y,half,44,A(wBlack,0),A(wBlack,.96f));
        Fade(cx,y,half,44,A(wBlack,.96f),A(wBlack,0));
        T(word,cx-half,y,half*2,44,size,c,0,true);
    }
    // Use the same pennant over the bearer and beside the instruction.
    static readonly Color wBanner=Ink(0x55dfff);
    void WBannerIcon(XY center,float scale)
    {
        XY pole=center+new XY(-8,13)*scale,tip=pole-XY.up*(26*scale);
        XY flag=tip+XY.up*(9*scale);
        WBegin();
        WGlow(center,26*scale,A(wBlack,.93f));
        WEdge(pole,tip,5*scale,wBlack);
        WEdge(flag,flag+XY.right*(24*scale),20*scale,wBlack,0);
        WEdge(pole,tip,2.4f*scale,wWhite);
        WEdge(flag,flag+XY.right*(21*scale),15*scale,wBanner,0);
        WStar(tip,2.7f*scale,3.8f*scale,wWhite);
        GL.End();
    }
    Unit WEnemyBars(out bool banner)
    {
        banner=false;
        Unit lead=null;
        float near=wild.phase==1||wild.phase==3||wild.phase==5?42:26;
        foreach(var e in mob)if(e.wildLead&&Live(e)){
            float d=Dist(h.p,e.p);
            if(d<near){near=d;lead=e;}
        }
        foreach(var e in mob){
            if(!Live(e)||e==lead)continue;
            bool marked=e.wildBanner&&lead!=null&&e.wildSite==lead.wildSite;
            if(marked)banner=true;
            if(!marked&&e.hp>=e.max&&e.kind<3&&!e.wildLead)continue;
            XY a=Project(e.p+Y*(e.size*2.12f+.17f));
            if(a.x<0||a.x>W||a.y<0||a.y>H)continue;
            if(e.dawnWound>wild.elapsed)DawnWoundBar(e,a.x+(marked?51:e.wildLead?68:e.kind>=3?56:39),a.y+2);
            if(marked){
                WGlassBar(a.x-34,a.y,68,6,e.hp/Max(1,e.max),wBanner);
                WBannerIcon(a-XY.up*(22+1.8f*Sin(clock*4)),1);
                continue;
            }
            if(e.paymaster){
                WGlassBar(a.x-54,a.y,108,6,e.hp/Max(1,e.max),wWarm);
                Fade(a.x-56,a.y-33,114,32,A(wBlack,.88f),A(wBlack,.51f));
                RelicSprite(7,a.x-53,a.y-34,33,33);
                WOneLine("押运官",a.x-14,a.y-33,72,32,18,wWarm,1,true);
                continue;
            }
            float width=e.wildLead?105:e.kind>=3?82:49;
            WGlassBar(a.x-width*.5f,a.y,width,e.wildLead?6:4,e.hp/Max(1,e.max),e.wildLead?wWarm:wBlood);
            if(e.wildLead){
                WBegin();WStar(a-XY.up*7,4,6,wWarm);GL.End();
            }
        }
        if(_inRoom){
            for(int i=0;i<3;i++){
                var c=_fighters[i];
                if(c==null||c.h==null||c.h.hp<=0)continue;
                XY v=Project(c.h.p+Y*(2.54f+c._lift));
                if(v.x<0||v.x>W||v.y<0||v.y>H)continue;
                T(i==WSelf?"我":"P"+(i+1),v.x-30,v.y-34,60,26,16,wSeatTone[i],0,true,true);
                if(i!=WSelf)WGlassBar(v.x-32,v.y-6,64,4,c.h.hp/Max(1,c.h.max),wSeatTone[i]);
                else Diamond(v.x,v.y-4,7,wSeatTone[i]);
            }
        }
        return lead;
    }
    Unit _wHero;
    float _wLastLife;
    void WHealth()
    {
        WHealthRow(this,WSelf,22,true);
        if(!_inRoom)return;
        float y=107;
        for(int i=0;i<3;i++){
            if(i==WSelf||_fighters[i]==null||_fighters[i].h==null||_fighters[i].wh==null)continue;
            WHealthRow(_fighters[i],i,y,false);
            y+=52;
        }
    }
    void WHealthRow(Ash c,int id,float top,bool own)
    {
        var hero=c.h;
        float ratio=Clamp01(hero.hp/Max(1,hero.max));
        Color seat=_inRoom?wSeatTone[id]:wSilver;
        float left=own?95:73,width=own?244:182;
        XY center=new XY(own?54:42,top+(own?28:21));
        WVeil(9,top+(own?31:19),left+width+93,own?76:46);
        WCameo(center,own?28:20,c.role,seat);
        string prefix=_inRoom?"P"+(id+1)+"  ":"";
        if(_inRoom&&hero.hp<=0){
            float y=center.y-14;
            WOneLine(prefix+Titles[c.role],left,y,own?143:119,29,own?19:16,own?wWhite:seat,1,true);
            WOneLine(RescueStatus(_party.Players[id]),left+width-62,y,62,29,own?18:16,AidLilac,2);
            if(own)_wLastLife=0;
            return;
        }
        WOneLine(prefix+Titles[c.role],left,top-3,own?131:115,29,own?19:16,own?wWhite:seat,1,true);
        string rhs=hero.hp>0?(own?CeilToInt(hero.hp)+" / "+CeilToInt(hero.max):"Lv."+c.wh.level):"倒地";
        float numberWidth=own?106:62;
        WOneLine(rhs,left+width-numberWidth,top-3,numberWidth,29,own?18:16,hero.hp>0?wSilver:wBlood,2);
        float barY=top+(own?33:27);
        float ht=own?9:6;
        WGlassBar(left,barY,width,ht,ratio,ratio<=.27f?Ink(0xfb3b55):Ink(0xc43b51));
        float shielding=c.shield+c._dawn.ward;
        if(shielding>0)Box(left,barY-5,width*Clamp01(shielding/Max(1,hero.max)),3,wGlow);
        if(!own)return;
        if(_wHero!=hero){_wHero=hero;_wLastLife=ratio;}
        _wLastLife=Max(ratio,_wLastLife-.34f*Min(.05f,Time.unscaledDeltaTime));
        if(_wLastLife>ratio)Box(left+width*ratio,barY,width*(_wLastLife-ratio),ht,A(wWarm,.85f));
        Diamond(left-5,barY+ht*.5f,7,wSilver);Diamond(left+width+5,barY+ht*.5f,7,wSoft);
        WOneLine("Lv. "+wh.level,left,top+48,65,26,17,wWhite,1,true);
        WKey("G",left+82,top+62,26,wh.pots>0?wSilver:wEdge);
        WBegin();
        XY flask=new XY(left+112,top+62);
        WStar(flask+XY.up*1.8f,7,8,wSoft);WStar(flask+XY.up*1.8f,5,6,wh.pots>0?wBlood:wSlate);
        WEdge(flask-XY.up*4,flask-XY.up*10,4,wSoft);
        WEdge(flask-XY.up*10-XY.right*4,flask-XY.up*10+XY.right*4,2,wSilver);
        GL.End();
        WOneLine(wh.pots+" / "+wh.maxPots,left+127,top+48,64,26,16,wh.pots>0?wWhite:wSoft,1);
        if(shield+_dawn.ward>0)WOneLine("盾 "+CeilToInt(shield+_dawn.ward),left+193,top+48,70,26,16,wGlow,2);
    }
    void WProgress(Unit leader,bool banner,bool busy)
    {
        float x=W-298;
        // On the road, group shortcuts into one compact row. In combat, leave key labels
        // on their actual flasks and actions. The level remains beside health.
        int available=Max(0,wh.level/3-wh.spent);
        if(wh.level<15||!busy){
            WVeil(W-22,46,366,busy?73:108);
            float nextY=18;
            if(wh.level<15){
                float pulse=_experienceGlow.Read(wh.level*100+wh.xp,clock);
                T("经验",x,18,146,29,18,Color.Lerp(wSoft,wWarm,pulse),1);
                T(wh.xp+" / 100",x+105,18,150,29,19,wWhite,2,true);
                WGlassBar(x,54,255,6,wh.xp*.01f,Color.Lerp(wGlow,wWhite,pulse));
                if(pulse>0){
                    WBegin();WGlow(new XY(x+255*wh.xp*.01f,57),16,A(wGlow,.62f*pulse),16);GL.End();
                }
                nextY=66;
            }
            if(!busy){
                if(available>0){
                    WOneLine("K   锻体   × "+available,x-26,nextY,281,32,18,wWarm,2,true);
                    nextY+=33;
                }
                WOneLine("M  地图     P  装配     Tab  赐福",x-52,nextY,307,28,16,wSoft,2);
            }
        }
        bool day=wild.phase==0||wild.phase==2;
        bool timed=day||wild.phase==4;
        string clockLabel=timed?WTime(wild.left):WTime(wild.elapsed);
        bool dangerTime=timed&&wild.left<=60;
        bool outside=wild.inFog(h.p);
        WVeil(cx,7,257,99);
        T(wDays[Clamp(wild.phase,0,5)],cx-168,12,146,34,23,wWhite,2,true);
        WBegin();
        XY moon=new XY(cx,30);
        WArc(moon,10,10,day?wWarm:wSilver,0,2*PI,24);
        if(!day)WArc(moon+new XY(4,-3),9,9,wBlack,0,2*PI,24);
        else for(int i=0;i<8;i++){
            XY d=WDir(i*PI*.25f);WEdge(moon+d*12,moon+d*16,2,wWarm,0);
        }
        GL.End();
        T(clockLabel,cx+23,10,148,38,24,dangerTime?wBlood:wWhite,1,true);
        if(day&&wild.mist.round>0)MistObjective();
        else{
            string objective=wild.phase==5?"击败最终首领":wild.phase==4?"整备后迎战最终首领":
                WGuard?(outside?"离开雾区   ·   ":"守夜   ·   ")+Isles[wild.guard].name:
                "开启瞭望塔，查明守夜点";
            T(objective,cx-275,49,550,32,18,outside?wBlood:WGuard?wWarm:wSilver,0,true);
        }
        if(leader==null)return;
        float half=Min(475,W*.265f),y=H-173;
        bool warded=wild.ward>0&&leader.wildSite>=32;
        bool opening=leader.wildOpening>0&&!warded;
        bool hint=opening||!day||banner||WildPunishable(leader);
        WOneLine(WildBossName(leader),cx-half,y-39,warded||hint?half:half*2,32,20,wWhite,1,true);
        if(warded){
            float right=cx+half;
            Color sigil=Color.Lerp(wWarm,wWhite,.24f+.22f*Sin(clock*5));
            Fade(right-345,y-39,345,33,A(wBlack,0),A(wBlack,.89f));
            XY seal=new XY(right-275,y-23);
            WBegin();WGlow(seal,28,A(wWarm,.62f));WSiteIcon(seal,"shrine",12,sigil);GL.End();
            WOneLine("护印减伤  ·  击杀持印者",right-254,y-40,187,34,17,sigil,1,true);
            WOneLine(CeilToInt(wild.ward)+" 秒",right-62,y-40,58,34,18,wWhite,2,true);
        }else if(hint){
            float right=cx+half;
            Fade(right-344,y-39,344,33,A(wBlack,0),A(wBlack,.92f));
            if(opening){
                WOneLine($"破绽   ·   伤害 +{OpeningBonus(leader)}%",right-286,y-40,210,34,19,wWarm,2,true);
                float seconds=Ceil(leader.wildOpening*10)*.1f;
                WOneLine(seconds.ToString("0.0")+" 秒",right-68,y-40,64,34,18,wWhite,2,true);
                float ratio=Clamp01(leader.wildOpening/Max(.01f,WildOpeningDuration(leader)));
                Box(right-242,y-6,242,2,wSlate);
                Box(right-242,y-6,242*ratio,2,wWarm);
            }else if(!day){
                WOneLine("翻滚穿过重砸，抓住反击时机",right-258,y-40,254,34,17,wGlow,2,true);
            }else if(banner){
                WBannerIcon(new XY(right-250,y-23),.78f);
                WOneLine("击杀蓝旗手，让首领露出破绽",right-230,y-40,226,34,17,wBanner,2,true);
            }else WOneLine("躲开重砸，趁机反击首领",right-245,y-40,241,34,17,wGlow,2,true);
        }
        WGlassBar(cx-half,y,half*2,8,leader.hp/Max(1,leader.max),Ink(0xbf3750));
        DawnWoundBar(leader,cx-half+16,y+27,true);
        if(warded)Box(cx-half,y-3,half*2,1.5f,wWarm);
        WBegin();
        for(int i=-1;i<=1;i+=2){
            XY p=new XY(cx+(half+6)*i,y+4);
            WStar(p,13,5,wSilver);WStar(p,7,3,wBlack);WStar(p,4,1.6f,wWhite);
        }
        GL.End();
    }
    readonly XY[] _wTags=new XY[10];
    float _wTagBottom;
    int _wTagCount,_wSuggestion=-1;
    // Score only benefits this hero can still use. The small preference for the
    // previous suggestion prevents the arrow flickering between two nearby sites.
    readonly WTrail _sampleRoad41=new();
    int WDayGoal()
    {
        if(wild.phase==0&&!WBit(wild.done,1)&&Dist(h.p,Isles[1].p)<64&&FogTimeFor(Isles[1].p))return 1;
        if(wild.phase==0&&wild.mist.round==1&&!WBit(wild.done,13)&&h.p.x<23&&h.p.x> -127&&h.p.z<24){
            if(h.p.z< -108&&h.p.x> -42&&!WBit(wild.towers,12))return 12;
            if(h.p.z< -46&&!WBit(wild.done,29))return 29;
            return 13;
        }
        bool needsRest=wh.pots<=1||h.hp<h.max*.45f;
        bool train=false;
        int choice=-1;
        float best=float.MaxValue;
        for(int i=1;i<Isles.Length;i++){
            var site=Isles[i];
            if(WBit(wild.done,i)||WBit(wild.towers,i)||WGuard&&i==wild.guard)continue;
            float d=Dist(h.p,site.p);
            if(d>158||!FogTimeFor(site.p,Facility(i)?2:i==9||i==19||i==20?50:23))continue;
            float value;
            switch(site.type){
                case "church":case "bell":
                    bool fresh=!WildPrayed(i);
                    if(!train&&(!fresh||!needsRest&&site.type=="bell"))continue;
                    value=fresh&&needsRest?73:train?44:10;break;
                case "tower":value=wild.reveal?17:42;break;
                case "forge":if(hammerCount>=2)continue;value=49;break;
                case "shrine":value=31;break;
                case "camp":value=needsRest?14:4;break;
                case "elite":value=5;break;
                default:value=wild.phase==2?14:-12;break;
            }
            float cost=d+Max(0,d-100)*.85f-value-(i==_wSuggestion?8:0);
            if(cost>=best)continue;
            best=cost;choice=i;
        }
        return choice;
    }
    void WNavigation(bool fight)
    {
        _wTagCount=0;
        if(_inRoom)for(int i=0;i<3;i++){
            var c=_fighters[i];
            if(c==null||c.h==null||i==WSelf||c.h.hp>0)continue;
            var p=_party.Players[i];
            WTag(c.h.p,"P"+(i+1)+" "+RescueStatus(p),AidLilac,true);
        }
        if(wild.phase==5)return;
        if(h.hp>0&&FogUrgent){MistEscapeTag();return;}
        if(!fight)DawnNearbyTag();
        bool personal=WFlag(WSelf);
        bool guardPin=personal&&WGuard&&Dist(wild.pins[WSelf],Isles[wild.guard].p)<4;
        if(!personal)_wPinned.goal=-1;
        for(int i=0;i<3;i++){
            int index=(WSelf+i)%3;
            if(!WFlag(index))continue;
            var spot=wild.pins[index];
            bool convoy=ConvoyIndex(spot)>=0;
            if(convoy&&Dist(h.p,spot)<12)continue;
            int site=WNearestSite(spot,6);
            if(i==0){
                WFollow(_wPinned,spot,h.p);
                int next=_wPinned.next;
                bool turn=next>=0&&next!=site;
                string target=turn?"途经 "+WSiteName(next):guardPin?"守夜点":convoy?"运饷队":site<0?"标记":WSiteName(site);
                bool covered=wild.daylight&&wild.inFog(spot);
                if(covered)target+=" · 雾中";
                if(Dist(h.p,spot)>4)
                    WTag(turn?Isles[next].p:spot,target,covered?MistRose:guardPin?wWarm:wSeatTone[index],false,_wPinned.aim);
                continue;
            }
            if(WGuard&&Dist(spot,Isles[wild.guard].p)<4||Dist(spot,h.p)<4)continue;
            WTag(spot,"P"+(index+1)+" "+(convoy?"运饷队":site<0?"标记":WSiteName(site)),wSeatTone[index]);
        }
        if(WGuard&&!guardPin&&Dist(h.p,Isles[wild.guard].p)>9)
            WTag(Isles[wild.guard].p,"守夜点",wWarm);
        float radius=42;
        int drop=-1;
        for(int j=0;j<wild.drops.Length;j++)if(WGift(j)){
            float d=Dist(h.p,wild.drops[j]);
            if(d<radius){drop=j;radius=d;}
        }
        if(drop>=0&&radius>3)WTag(wild.drops[drop],"待领取",wGlow);
        if(!fight&&(wild.phase==2||wild.phase==4)){
            int post=wild.phase==4?33:32;V stall=DawnSite(post);float reach=Dist(h.p,stall);
            if(drop!=post&&reach>10&&(wild.phase==4||reach<=32))WTag(stall,"守夜行商",wWarm);
        }
        if(personal||fight||drop>=0||h.hp<=0||wild.phase==1||wild.phase>=3||wild.mist.round==3)return;
        if(!_port.quiet&&(_port.guide>0||_port.want>0||PortOrderFocus||PortMoldQuest)){
            int site=PortNextSite();
            if(site>0){
                var point=Isles[site].p;
                bool landing=PortOrderFocus&&PortCargo&&(!_port.planFar||PortFarReady);
                if(FogTimeFor(point,landing?3:25)&&(!WGuard||wild.guard!=site||landing)&&Dist(h.p,point)>(Facility(site)||landing?PortMooring:12)){
                    WFollow(_sampleRoad41,point,h.p);
                    WTag(point,(PortNeedsBorrow(site)?"借潮 · ":"")+Isles[site].name,wGlow,false,_sampleRoad41.aim);
                }
                return;
            }
            if(PortOrderFocus&&PortDestination()>=0)return;
        }
        int goal=_wSuggestion=WDayGoal();
        if(wild.phase==2){
            // Replace the routine suggestion rather than adding another tag.
            float best=goal<0?112:Min(98,Dist(h.p,Isles[goal].p)+10);
            V target=V.zero;
            foreach(V pay in wild.convoys){
                if(pay==V.zero)continue;
                float d=Dist(h.p,pay);if(d<12||d>=best||!FogTimeFor(pay))continue;
                best=d;target=pay;
            }
            if(target!=V.zero){
                WFollow(_sampleRoad41,target,h.p);
                WTag(target,"运饷队",wWarm,false,_sampleRoad41.aim);
                return;
            }
        }
        if(goal>=0&&Dist(h.p,Isles[goal].p)>(Facility(goal)?6:12)){
            if((goal==12||goal==29||goal==13)&&wild.phase==0){
                WFollow(_sampleRoad41,Isles[goal].p,h.p);
                WTag(Isles[goal].p,WSiteName(goal),wSilver,false,_sampleRoad41.aim);
            }else WTag(Isles[goal].p,WSiteName(goal),wSilver);
        }
    }
    void WTag(V pos,string name,Color tint,bool offOnly=false,V? guide=null)
    {
        XY v=Project(pos+Y*1.8f);
        XY mid=new XY(cx,cy),delta=v-mid;
        float span=Max(Abs(delta.x)/(cx-102),Abs(delta.y)/(cy-121));
        if(guide.HasValue&&Dist(h.p,pos)>10){
            // Project both endpoints at ground level, independent of camera tracking lag.
            delta=(Project(guide.Value)-Project(h.p)).normalized*Max(W,H);
            span=Max(Abs(delta.x)/(cx-120),Abs(delta.y)/(cy-131));
        }
        if(span<1&&offOnly)return;
        XY point=mid+delta/Max(1,span);
        float distance=Dist(h.p,pos);
        string text=offOnly?name:name+"  "+CeilToInt(distance)+"m";
        float half=Min(140,14+name.Length*8.8f+(offOnly?0:28));
        point.x=Clamp(point.x,half+22,W-half-22);
        // Keep the whole tag and its direction arrow clear of the HUD, even after stacking.
        float ceiling=0,bottom=H-42;
        if(point.x-half<435){ceiling=_inRoom?246:138;bottom=H-177;}
        if(point.x+half>W-390)ceiling=166;
        if(Abs(point.x-cx)<Max(392,Min(476,W*.265f))+half){
            bool tip=_inRoom&&Time.unscaledTime<_tipUntil&&!string.IsNullOrEmpty(_tip);
            ceiling=Max(ceiling,124+(WHasNotice?52:0)+(tip?52:0));
            bottom=_wTagBottom;
        }
        point.y=Clamp(point.y,ceiling,bottom);
        for(int k=0;k<_wTagCount;k++)
            if(Abs(_wTags[k].x-point.x)<half+100&&Abs(_wTags[k].y-point.y)<36)
                point.y+=point.y>cy?-49:49;
        point.y=Clamp(point.y,ceiling,bottom);
        if(_wTagCount<_wTags.Length)_wTags[_wTagCount++]=point;
        WBegin();
        WGlow(point,half,A(wBlack,.42f));
        if(span>1){
            XY d=delta.normalized;
            XY at=point+d*Min(half/Max(.01f,Abs(d.x)),14/Max(.01f,Abs(d.y)));
            WEdge(at+d*3,at+d*17,17,wBlack,0);
            WEdge(at+d*3,at+d*15,13,tint,0);
            if(guide.HasValue)WEdge(at+d*11,at+d*(23+2*Sin(clock*4)),13,tint,0);
        }else WStar(point+XY.up*20,5,6,tint);
        GL.End();
        Box(point.x-half,point.y-14,2*half,28,A(wBlack,.88f));
        Box(point.x-half,point.y+13,2*half,1,A(tint,.72f));
        WOneLine(text,point.x-half+3,point.y-15,2*half-6,28,16,tint,0,true);
    }
    static int WNearestSite(V point,float max)
    {
        int index=-1;
        for(int i=0;i<Isles.Length;i++){
            float d=(point-Isles[i].p).sqrMagnitude;
            if(d<max*max){max=Sqrt(d);index=i;}
        }
        return index;
    }
}
