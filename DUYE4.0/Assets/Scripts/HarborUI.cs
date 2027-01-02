using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    Texture2D _portSky,_portAtlas;
    bool _portOpen;
    Relic _portSelected=Relic.Mold;
    int _portTab,_portHero,_portRecord,_portRecipe=1;
    string _portToast="",_portHint="";
    float _portToastUntil,_portHintUntil;
    // Bounds of each painted cutout in the source atlas, in pixels from the top.
    static readonly Rect[] PortIcons={
        new(41,53,436,388),new(576,4,376,456),new(1115,22,388,438),
        new(122,468,369,544),new(576,487,427,466),new(1131,485,291,522)
    };
    void PortIcon(Relic item,float x,float y,float size,float alpha=1){
        if(item==Relic.None)return;
        if(!_portAtlas)_portAtlas=Resources.Load<Texture2D>("HarborRelics");
        if(!_portAtlas)return;
        var a=PortIcons[(int)item-1];float k=size/Max(a.width,a.height);
        RectTex(x-a.width*k*.5f,y-a.height*k*.5f,a.width*k,a.height*k,A(Color.white,alpha),_portAtlas,
            a.x/1536f,1-a.yMax/1024f,a.width/1536f,a.height/1024f);
    }
    void PortFrontIcon(float x,float y,bool on){
        WBegin();
        XY p=new(x,y);
        if(_port.unread!=0)WGlow(p,35,A(gold,.3f+.16f*Sin(clock*3)));
        WSiteIcon(p,"tower",14,on?gold:wGlow);
        WStar(p-XY.up*9,5,4,gold);
        GL.End();
    }
    bool PortInField=>wild!=null&&wh!=null&&!_rescuePractice&&(_inRoom?InExpedition:mode==Mode.Fight||mode==Mode.Pause);
    // Mid-run recruits start empty-handed, even if a loadout is saved at home.
    Relic PortCarried=>PortInField?wh.port.held:_port.Equipped(_portHero);
    bool PortEntryAllowed=>PortInField?wh.source==-1&&h!=null&&h.hp>0:
        _inRoom?Connected&&_party.Expedition&&(_party.Stage==Party.Waiting||_party.Stage>=Party.Won):
        mode==Mode.Title||mode==Mode.Roster&&!oldTrial||wild!=null&&(mode==Mode.Won||mode==Mode.Lost);
    bool PortLocked=>_inRoom&&Connected&&_party.Stage==Party.Waiting&&MySeat>0&&_party.Players[MySeat].Ready;
    void PortCelebrate(int mask,bool letter){
        var first=PortFirst(mask);
        _portToast=letter?"收到回信  ·  "+Story(first).place:"点亮"+Story(first).place+"  ·  获得"+PortName(first);
        if(PortCount(mask)>1)_portToast+="  等 "+PortCount(mask)+" 件";
        _portToastUntil=clock+5f;
        if(!Application.isBatchMode)Play("Choose",.48f,letter?1.33f:1.12f);
    }
    void PortPrompt(string message){
        _portHint=message;_portHintUntil=clock+3.3f;
    }
    void PortGuideToggle(){
        _port.quiet=!_port.quiet;
        PortSave();
        PortPrompt(_port.quiet?"已隐藏委托指引，仍可完成。":"已开启委托指引。");
    }
    void PortSelect(Relic item){
        _portSelected=item;
        if(PortHas(_port.unread,item)){
            _port.unread&=~PortBit(item);PortSave();
        }
    }
    void OpenPort(int page=0){
        if(!PortEntryAllowed)return;
        _portHero=PortInField?wh.port.hero:_inRoom?_party.Players[MySeat].Kind:role;
        _portOpen=true;_portDawn=false;_portTab=page;_portRecord=0;_portDetailed=false;_portDay=0;
        if(PortInField){wildPage=0;wildClick=0;}
        if(_port.order!=0){_portSailing=_port.order;_portDistant=_port.planFar;}
        else if(wh!=null&&wh.port.delivery!=0){
            _portSailing=PortFamily(wh.port.delivery);_portDistant=(wh.port.delivery%2)==0;
        }else{_portSailing=Max(1,(int)PortFirst(_port.Letters));_portDistant=false;}
        _portRecipe=_port.want>0?_port.want:1;
        _portHint="";pendingClick=null;
        Relic focus=PortFirst(_port.unread);
        if(focus==Relic.None)focus=PortCarried;
        if(focus==Relic.None)focus=PortTask();
        if(focus==Relic.None)focus=Relic.Mold;
        PortSelect(focus);
        if(page==0&&PortShowEnding)PortOpenDawn();
        Play("Choose",.45f,.91f);
    }
    void ClosePort(){
        _portOpen=false;_portDawn=false;pendingClick=null;click=false;_portHint="";
    }
    void PortStart(){
        ClosePort();
        if(_inRoom||PortInField)return;
        if(mode==Mode.Title){
            role=_portHero;OpenRoster();return;
        }
        if(mode==Mode.Roster){ChooseRole(_portHero);Deploy();return;}
        role=_portHero;StartRun(false,true);
    }
    void PortAction(){
        if(_portTab==4){PortSailingAction();return;}
        if(_portTab==2){
            bool off=_port.want==_portRecipe;
            _port.want=off?0:_portRecipe;_port.guide=0;_port.quiet=false;
            PortSave();PortPrompt(off?"已恢复委托指引":"已追踪  ·  "+RewardName(PortRewardIndex(_portRecipe)));
            return;
        }
        if(_portTab==3){PortStudyAction();return;}
        var pick=_portSelected;
        if(PortHas(_port.lights,pick)){
            if(PortInField){PortPrompt("回港后才能更换信物。");return;}
            if(PortLocked){PortPrompt("返回大厅取消准备后，可更换信物。");return;}
            var next=_port.Equipped(_portHero)==pick?Relic.None:pick;
            if(!_port.Wear(_portHero,next))return;
            _sendAt=0;
            PortPrompt(Titles[_portHero]+(next==Relic.None?"  ·  已卸下信物":"  ·  已带上"+PortName(next)));
            Play("Choose",.53f,1.14f);
        }else{
            bool cancel=_port.guide==(int)pick;
            _port.want=0;_port.guide=cancel?0:(int)pick;_port.quiet=false;
            PortPrompt(cancel?"已恢复自动指引":"已追踪  ·  "+Story(pick).quest);
        }
        PortSave();
    }
    void PortPage(int page){
        _portTab=(page+PortTabs.Length)%PortTabs.Length;_portHint="";_portDetailed=false;
    }
    bool PortInput(){
        if(_dawnSchool)return false;
        if(!_portOpen){
            if(PortEntryAllowed&&Key(KeyCode.L)){OpenPort();return true;}
            if(PortEntryAllowed&&!PortInField&&Key(KeyCode.E)&&PortAcceptNext())return true;
            return false;
        }
        if(!PortEntryAllowed||Key(KeyCode.L)){ClosePort();return true;}
        if(Key(KeyCode.Return)||Key(KeyCode.KeypadEnter)){PortStart();return true;}
        if(_portDawn){PortDawnInput();return true;}
        if(Key(KeyCode.Escape)&&_portTab==3&&_portDetailed){_portDetailed=false;return true;}
        if(Key(KeyCode.Escape)){ClosePort();return true;}
        if(Key(KeyCode.C)){PortOpenDawn();return true;}
        if(Key(KeyCode.Tab))PortPage(_portTab+(Down(KeyCode.LeftShift)?-1:1));
        if(Key(KeyCode.H)){PortGuideToggle();return true;}
        if(Key(KeyCode.E)){PortAction();return true;}
        int diff=Key(KeyCode.RightArrow)||Key(KeyCode.D)?1:Key(KeyCode.LeftArrow)||Key(KeyCode.A)?-1:0;
        int vertical=Key(KeyCode.UpArrow)||Key(KeyCode.W)?-1:Key(KeyCode.DownArrow)||Key(KeyCode.S)?1:0;
        if(_portTab<2){
            if(diff!=0||vertical!=0)PortSelect((Relic)(1+((int)_portSelected+5+diff+vertical*3)%6));
            for(int j=0;j<6;j++)if(Key(KeyCode.Alpha1+j))PortSelect((Relic)(j+1));
        }else if(_portTab==4){
            if(vertical!=0)_portSailing=1+(_portSailing+5+vertical)%6;
            for(int j=0;j<6;j++)if(Key(KeyCode.Alpha1+j))_portSailing=j+1;
            if(diff!=0)PortPlanShore(diff>0);
            if(Key(KeyCode.R))PortWearSail(PortSkin(_portSailing,_portDistant));
        }else if(_portTab==2)_portRecipe=1+(_portRecipe+20+diff+vertical*5)%21;
        else if(_port.log.Count>0){
            if(_portDetailed){
                if(_port.log[_portRecord].phase>=2&&diff!=0)_portDay=diff>0?1:0;
            }else _portRecord=(_portRecord+diff+vertical+_port.log.Count)%_port.log.Count;
        }
        return true;
    }
    bool PortRosterEntry(bool lobby,int hero,float left,float bottom,float stage){
        // In a team the keepsake already appears directly below its owner.
        var k=lobby?Relic.None:_port.Equipped(hero);
        float x=left+(lobby?533:183),w=Min(442,stage-(x-left)-(lobby?0:185));
        if(k!=Relic.None)PortIcon(k,x+19,bottom+27,41);
        string text=k==Relic.None?(lobby?"白帆渡":"白帆渡  ·  "+(_port.lights!=0?"选信物":"查看委托")):PortName(k);
        if(!lobby&&k!=Relic.None)text="白帆渡  ·  "+text;
        float ax=x+(k!=Relic.None?45:0);
        if(Soft(text+"    L",ax,bottom,w-(ax-x),55)){OpenPort(1);return true;}
        return false;
    }
    // An explicit, non-destructive shortcut at the moment the reward is earned.
    // It only fills an empty slot and never silently changes the next run.
    Relic PortNextChoice(out bool ship){
        ship=false;
        if(wh==null||!wh.port.reported||wh.port.newSail||_reviewTrail||_portStore.status!=""||
           (_inRoom?!Connected||_party.Stage<Party.Won:mode!=Mode.Lost&&mode!=Mode.Won))return Relic.None;
        var t=wh.port;
        if(t.newLetters!=0&&_port.order==0&&_port.guide==0&&_port.want==0&&!_port.quiet){
            Relic letter=PortFirst(t.newLetters);
            int both=3<<(((int)letter-1)*2);
            if((_port.banners&both)!=both){
                ship=true;return letter;
            }
        }
        return _port.Equipped(t.hero)==Relic.None?PortFirst(t.newLights):Relic.None;
    }
    bool PortAcceptNext(){
        Relic item=PortNextChoice(out bool ship);
        if(item==Relic.None)return false;
        _port.unread&=~PortBit(item);
        if(ship){
            _portSailing=(int)item;_portDistant=false;PortSailingAction();
        }else{
            if(!_port.Wear(wh.port.hero,item))return false;
            PortSave();Play("Choose",.53f,1.14f);
        }
        return true;
    }
    string PortTakeaway(Relic item)=>item switch{
        Relic.Mold=>"首颗专属宝石少收 10 C，每局一次",
        Relic.Compass=>"神殿按 Tab 借对岸赐福，每局一次",
        Relic.Flask=>$"喝药先回 {PortSip*100:0}%，{PortSipWindow:0.##} 秒内特殊技命中再回 {PortSip*100:0}%",
        Relic.Clasp=>"趁首领露出破绽，普攻缩短特殊技冷却",
        Relic.Bell=>"精准翻滚后接普攻，大招充能加快",
        Relic.Lantern=>"大招留灯，离开再回来可以回血",
        _=>""
    };
    bool PortNextPanel(float x,float y,float width,int count){
        Relic item=PortNextChoice(out bool ship);
        if(item==Relic.None)return false;
        var route=ship?Ferries[(int)item-1]:null;
        string text=ship?"收到"+Story(item).place+"的回信"+(count>0?"   ·   "+count+" 件新信物":""):
            "获得 "+PortName(item)+(count>1?" 等 "+count+" 件信物":"");
        string tip=ship?route.name+"   ·   去"+Isles[route.load].name+"领奖接灯":PortTakeaway(item);
        Fade(x,y,width,62,A(wSlate,.84f),A(wPanel,.3f));
        PortIcon(item,x+29,y+31,49);
        WOneLine(text,x+61,y-1,width-416,32,19,wWarm,1,true);
        WOneLine(tip,x+61,y+29,width-416,31,16,wSilver,1);
        if(Btn(ship?"接航单    E":"带上信物   E",x+width-345,y+6,172,true,50)){
            PortAcceptNext();return true;
        }
        if(Btn("白帆渡   L",x+width-161,y+6,156,false,50)){OpenPort();return true;}
        return false;
    }
    string PortEffectLine(Relic item,int count,float benefit,int pick){
        if(count==0)return item==Relic.Mold?"本局还没买专属宝石":item==Relic.Compass?"本局没有借潮":"未触发";
        string card=pick>=0&&pick<catalog.Length?RewardName(pick):"已使用";
        return item switch{
            Relic.Mold=>benefit>=10?"专属宝石  ·  省下 10 C":"旧铸模  ·  "+card,
            Relic.Compass=>"借潮  ·  "+card,
            Relic.Flask=>$"二段治疗 {count} 次  ·  回血 {benefit:0.#}",
            Relic.Clasp=>$"触发 {count} 次  ·  减冷却 {benefit:0.#} 秒",
            Relic.Bell=>$"回响 {count} 次  ·  充能 +{benefit:0.#}",
            Relic.Lantern=>$"折返 {count} 次  ·  回血 {benefit:0.#}",
            _=>""
        };
    }
    bool PortResult(float x,float y,float width){
        var t=wh.port;
        int total=PortCount(t.newLights),fresh=PortCount(t.newDuos)+PortCount(t.newLegends);
        if(PortNextChoice(out _)!=Relic.None)return PortNextPanel(x,y,width,total);
        Relic first=PortFirst(t.newLights|t.newLetters);
        if(first==Relic.None)first=t.held;
        string line=total>0?"获得 "+PortName(PortFirst(t.newLights))+(total>1?" 等 "+total+" 件信物":""):
            t.newLetters!=0?"收到"+Story(PortFirst(t.newLetters)).place+"的回信":
            fresh>0?"新发现 "+fresh+" 种赐福":t.held!=Relic.None?PortName(t.held)+"  ·  "+PortEffectLine(t.held,t.procs,t.impact,t.picked):
            _port.lights==0?"下次到渡口哨营领补给，就能点亮铁匠铺":"去白帆渡挑选下次出征的信物";
        if(total>0&&t.newLetters!=0)line+="   ·   收到回信";
        else if((total>0||t.newLetters!=0)&&fresh>0)line+="   ·   新发现 "+fresh;
        if(t.delivery!=0)line="送灯  ·  "+PortSkinName(t.delivery)+(total>0||t.newLetters!=0||fresh>0?"   /   "+line:"");
        Relic next=_port.Equipped(t.hero);
        if(_port.order>0&&PortHas(t.newLetters,(Relic)_port.order)){
            first=(Relic)_port.order;
            line="已接 "+PortOrder.name+"   ·   下局去"+Isles[PortOrder.load].name+"领奖";
        }else if(next!=Relic.None&&PortHas(t.newLights,next)){
            first=next;
            line="已带上 "+PortName(next)+"   ·   "+(next==Relic.Mold?"下局首颗专属减 10 C":"下次出征生效");
        }
        if(PortShowEnding)line="六家来送行了  ·  回港看「天亮那班船」";
        if(_portStore.status!="")line=_portStore.status;
        Fade(x,y,width,56,A(wSlate,.68f),A(wPanel,.27f));
        if(first!=Relic.None)PortIcon(first,x+31,y+28,45);
        else PortFrontIcon(x+30,y+28,false);
        WOneLine(line,x+62,y,width-298,56,19,total>0||t.newLetters!=0?gold:wSilver,1,true);
        if(Btn(PortShowEnding?"看尾声    L":"白帆渡    L",x+width-219,y+4,212,PortShowEnding||total>0||t.newLetters!=0,48)){
            OpenPort(!PortShowEnding&&t.delivery>0&&_port.unread==0?4:0);return true;
        }
        return false;
    }

    void PortHUD(Unit leader,bool landing){
        if(h.hp<=0)return;
        var t=wh.port;
        bool toast=clock<_portToastUntil&&_portToast.Length>0;
        bool live=t.until>wild.elapsed||t.ready>wild.elapsed||
            t.held==Relic.Clasp&&leader!=null&&leader.wildOpening>0;
        string quest=!toast&&!live&&!landing&&leader==null&&PortSeaDay&&!TrackingConvoy&&!FogUrgent&&wild.mist.round!=3?PortQuestHint():"";
        string held=live||(!toast&&quest==""&&leader==null)?PortRelicHint():"";
        if(!toast&&quest==""&&held=="")return;
        // Keep a live relic window visible even when a reward arrives.
        string extra="";
        if(toast){
            if(held!="")extra=_portToast;
            else if(_portStore.status!="")extra=_portStore.status;
            else if(t.newSail)extra="L   回港查看尾声";
            else if(PortCargo&&!landing)extra="M   选岸    ·    V   到岸交灯";
        }
        float height=extra==""?42:72,top=H-54-height;
        float span=Min(378,cx-275);
        Color tint=toast||t.until>wild.elapsed?wWarm:held!=""?wGlow:wSilver;
        Fade(0,top,span+57,height,A(wBlack,.92f),A(wBlack,0));
        Box(23,top+5,2,height-10,tint);
        if(held!=""){
            PortIcon(t.held,56,top+21,36);
            WOneLine(PortName(t.held)+"   "+held,82,top,span-50,42,17,tint,1,true);
        }else if(toast)WOneLine(_portToast,37,top,span-10,42,19,tint,1,true);
        else{
            PortFrontIcon(54,top+21,false);
            WOneLine(quest,81,top,span-49,42,17,tint,1);
        }
        if(extra!="")WOneLine(extra,37,top+38,span-10,29,16,wSilver,1);
    }
    bool WatchGuide=>MovingAtlas&&wild.mist.round==3&&!(PortOrderFocus&&PortCargo&&!_port.quiet);
    void PortMapGuide(float x,float y,float span,string mark){
        // The route and its cancel action always refer to the local seat.
        bool marked=wildClick==7||WFlag(WSelf);
        bool escort=wildClick==7?ConvoyIndex(wildPoint)>=0:TrackingConvoy;
        if(escort){
            int seconds=wildClick==7?120:CeilToInt(wild.ages[WSelf]);
            WOneLine("截获军饷     ·     标记剩余 "+seconds+" 秒",x,y+620,span,34,18,wWarm);
            if(RuneButton("取消标记",x+24,y+665,span-48,49,false,true,19))WildClick(ClearFieldPin);
            return;
        }
        float guideWidth=marked?span-164:span-24;
        bool toggle=Hot(x+12,y+694,guideWidth,38);
        WOneLine(_port.quiet?"H    显示委托指引":"H    隐藏委托指引",x+12,y+694,guideWidth,38,16,toggle?wWarm:wSoft);
        if(Tap(toggle))PortGuideToggle();
        if(marked&&RuneButton("取消标记",x+span-144,y+696,134,35,false,true,16))WildClick(ClearFieldPin);
        if(WatchGuide){
            bool here=wild.mist.toSafety(h.p)<=0;
            string watch=Isles[wild.guard].name;
            if(here)WOneLine("已在守夜圈内",x,y+625,span,47,19,wGlow,0,true);
            else if(marked&&Dist(wildClick==7?wildPoint:wild.pins[WSelf],wild.mist.goal)<4)
                WOneLine("已标记  ·  "+watch,x,y+625,span,47,19,wWarm,0,true);
            else{
                WOneLine("入夜前赶到  ·  "+watch,x,y+615,span,28,18,wWarm);
                if(Btn("标记守夜点",x+10,y+650,span-20,false,42)){
                    _wFocus=wild.guard;WildClick(7,wild.mist.goal);
                }
            }
            return;
        }
        int target=PortNextSite();
        string goal=PortQuestHint();
        if(PortSeaDay&&PortOrderFocus&&PortCargo&&!_port.quiet){
            WOneLine("选择标记  ·  到岸后按 V 交灯",x,y+615,span,28,16,wWarm);
            for(int j=0;j<2;j++){
                int spot=PortOrder.Site(j==1);
                float step=span*.5f;
                string name=(j==0?"近  ":"远  ")+Isles[spot].name;
                if(wild.inFog(Isles[spot].p))name+=" · 雾中";
                if(Btn(name,x+3+j*step,y+650,step-6,false,42)){
                    _portSailing=_port.order;PortPlanShore(j==1);_wFocus=spot;
                    WildClick(7,WGift(spot)?wild.drops[spot]:Isles[spot].p);
                }
            }
            return;
        }
        if(target<0){
            WOneLine(goal!=""?goal:"点击地名或空地标记",x,y+623,span,32,18,wWhite);
            WOneLine(mark,x,y+659,span,27,16,wSoft);
            return;
        }
        WOneLine(goal!=""?goal:"前往工坊完成试铸",x,y+615,span,28,16,wWarm);
        if(Btn((PortNeedsBorrow(target)?"借潮  ·  ":"标记  ·  ")+Isles[target].name,x+10,y+650,span-20,false,42)){
            _wFocus=target;
            WildClick(7,WGift(target)?wild.drops[target]:Isles[target].p);
        }
    }
    void PortMapMarkers(){
        int goal=WatchGuide?-1:PortNextSite();
        if(goal>0){
            XY at=WLand(Isles[goal].p);
            WBegin();WGlow(at,34,A(gold,.27f));WArc(at,21,2,wWarm);
            WStar(at-XY.up*25,7,10,wWarm);WStar(at-XY.up*25,3,5,wBlack);GL.End();
        }
        if(PortSeaDay&&PortCargo&&!_port.quiet){
            for(int i=0;i<2;i++){
                int at=PortOrder.Site(i==1);
                XY tag=WLand(Isles[at].p)+XY.right*34;
                Box(tag.x-12,tag.y-12,24,24,A(wBlack,.95f));
                WOneLine(i==0?"近":"远",tag.x-11,tag.y-13,22,25,16,i==0?wGlow:wWarm,0,true);
            }
        }
        if(wh.port.held!=Relic.Compass||wh.port.Has(PortFact.Flipped)||wild.pairs==null)return;
        foreach(int site in PortShrines){
            if(WildTaken(site)||!PortCanFlip(site))continue;
            XY at=WLand(Isles[site].p)+new XY(0,-33);
            string school=WildSchool(PortPair(site)).Replace("神","");
            Box(at.x-29,at.y-12,58,23,A(wBlack,.93f));
            WOneLine("借"+school,at.x-26,at.y-13,52,24,15,wGlow,0,true);
        }
    }
}
