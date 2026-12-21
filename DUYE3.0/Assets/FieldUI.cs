using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Dusk {
    static Color Accent(int g)=>g switch{0=>Hex(0xf2c789),1=>Hex(0x8fdbc6),_=>Hex(0xbfcaff)};
    void BandUI(float x,float y,float width,float height,Color color,float opacity=.85f){
        Fade(x,y,width,height,A(Ink,opacity),A(Black,opacity*.94f));
        Fill(x,y,width,1,A(color,.47f));Fill(x,y+height-1,width,1,A(color,.23f));
        Fill(x,y,2,height,A(color,.39f));
    }
    void PlayerVitals(){
        BandUI(24,19,345,69,Gold,.84f);
        if(_nocturne){
            Color rim=health/life<.30f?Coral:Gold;
            Fill(28,22,62,63,A(rim,.75f));
            Picture(_nocturne,new V(29,23),60,61,PortraitCrop((int)job,true),Color.white);
            if(job==Job.Knight&&!night&&lastStand){
                Gem(new V(86,75),7,10,Ink);Gem(new V(86,75),4,7,Mint);
            }
        }
        Fill(105,36,166,10,Deep);
        float bar=166*Clamp01(health/life);
        Fade(105,36,bar,10,health/life<.3f?Red:Hex(0xe77e61),Hex(0x992c2a));
        Fill(105,36,bar,1,A(Ivory,.57f));
        Txt(277,25,83,29,CeilToInt(health)+"/"+(int)life,17,Ivory,true);
        Txt(105,53,53,29,"E 圣瓶",15,Ivory);
        for(int i=0;i<capacity;i++){
            V p=new V(171+i*14,68);Gem(p,5,8,i<flasks?Mint:Steel);
            if(i>=flasks)Gem(p,4,6,Ink);
        }
        if(job==Job.Mage){
            Fill(91,86,276,5,Ink);Fill(91,86,276*mana/MaxMana,5,ElementColor(element));
            Txt(250,53,109,29,"Z  "+RoleStatus(),15,ElementColor(element),true);
        }else if(job==Job.Bard&&(Concert||inspired>0)||job==Job.Hunter&&quality>0)
            Txt(244,53,114,29,RoleStatus(),15,RoleColor,true);
        else if(ShowStats&&!night)Txt(244,53,114,29,"魂灰  "+souls+(souls>=Cost?" ↑":""),15,Gold,true);
    }
    void ClockUI(){
        BandUI(528,19,224,44,Gold,.79f);
        Txt(536,20,121,40,"第 "+day+" 日   距入夜",15,Ivory,true);
        Txt(658,20,87,40,TimeText(clock),23,clock<30?Coral:Gold,true);
        Fill(529,61,222*Clamp01(clock/TimeLimit),2,Gold);
    }
    void FieldBar(){
        bool charging=action==KnightAction.Charge;
        bool spent=job==Job.Hunter&&trapWindow>0&&charges==0;
        string q=CanReturn?"回影 "+shadowWindow.ToString("0.0"):action==KnightAction.Hook?"牵引":
            skillCd>0?skillCd.ToString("0.0"):job==Job.Mage&&mana<FieldCost?"缺蓝":"技能";
        string r=Concert?(CanFinish?"引爆":"聚敌"):spent?CeilToInt(trapWindow)+"s":charging?FloorToInt(100*actionTime/BlastFull)+"%":
            MoreTraps?charges+"枚 "+CeilToInt(trapWindow)+"s":energy>=100?"绝技":energy+"%";
        float amount=Concert?actionTime/roleDuration:spent?1-trapWindow/15:charging?actionTime/BlastFull:MoreTraps?1-trapDelay:energy/100f;
        string cut=attack==3?"追击":attack==2?"重击":dashLink>0?"追击":"普攻";
        if(job==Job.Bard&&(attack==2&&fullCircle||comboWindow>0&&combo==2&&BardReady&&attack<0))cut="回响";
        ActionTile(0,AttackKey,cut,1,weaponNames[(int)job]);
        ActionTile(1,EvadeKey,BackReady?"折返":dashCd>0?dashCd.ToString("0.0"):Burning?"踏火":"冲刺",BackReady?1:1-dashCd/DashDelay,"冲刺");
        ActionTile(2,"Q",q,CanReturn?1:1-skillCd/SkillDelay,SkillName);
        ActionTile(3,"R",r,amount,ArtName);
        if(MasterArt)Gem(new V(856,647),4,6,PathTint);
        if(_training)PracticeBar();
        GemStatus();
        if(NativePath)StyleBar();else FireHUD();
        if(notice>0&&!string.IsNullOrEmpty(proc)&&(_training||proc.Contains("阻挡")||proc.Contains("不足")||proc.Contains("太近")||
            proc.Contains("中断")||proc.Contains("无法")||proc.Contains("破盾")||proc.Contains("脱开")||proc.Contains("只能")||
            proc.Contains("需要")||proc.Contains("正面")||proc.Contains("护命")||proc.Contains("挂点"))){
            BandUI(24,590,278,35,Gold);
            Txt(36,590,254,35,proc,16,Gold);
        }
    }
    void ActionTile(int id,string key,string label,float fraction,string titleText){
        float x=414+114*id, u=Clamp01(fraction);
        Color c=_markTones[id];
        bool hot=new Rect(x,638,110,58).Contains(MousePoint());
        BandUI(x,638,110,58,hot?Ivory:c,.92f);
        if(id==3&&u>=1)Glow(new V(x+55,666),70,42,A(c,.25f+.09f*Sin(visual*5)));
        MarkGlyph(new V(x+26,666),18,(MoveMark)id,u>=1?c:Steel);
        Txt(x+45,641,60,24,key,17,Ivory,true);
        Txt(x+43,663,63,26,hot?titleText:label,15,u>=1?c:Steel,true);
        Fill(x,693,110*u,3,c);
    }
    void ChoicePanel()=>RewardDeck(false);
    bool helpTab;
    static readonly Rect overviewTab=new Rect(250,121,250,43),controlsTab=new Rect(515,121,250,43);
    void PausePanel(){
        BandUI(203,41,874,620,Gold,.95f);
        Center(640,84,"暂 停",35,Ivory,true);
        WorkshopKey(BenchPause,"G  宝石镶嵌",false,Mint);
        Button(overviewTab,"圣物与流派",!helpTab&&!_mixTab);
        Button(controlsTab,"操作与技能",helpTab);
        Button(MixTab,"声音与震屏",_mixTab);
        if(_mixTab)MixPanel();
        else if(helpTab){
            Txt(252,188,754,43,RoleName+"    /    "+weaponNames[(int)job],24,Gold,true,true);
            void Row(int y,string key,string value){
                Txt(258,y,169,39,key,17,Gold);
                Txt(423,y,590,39,value,17,Ivory);
            }
            Row(242,"被动",job==Job.Hunter?string.Format(passives[4],RoundToInt(travellers.findUpgrade*100)):passives[(int)job]);
            Row(283,"Q    "+SkillName,job==Job.Knight&&legacyPulse?"近身释放震波":techniques[(int)job]);
            Row(324,"R    "+ArtName,MasterArt?ultimates[(int)job]+"\n觉醒  ·  "+MasterText:ultimates[(int)job]);
            Rule(260,379,760);
            Row(390,"移动与攻击","WASD 持续移动自动奔跑，J 自动瞄准，左键朝鼠标攻击");
            Row(431,"冲刺与技能","空格冲刺后攻击接追击，Q 指向施放，L 朝前施放"+(job==Job.Mage?"，Z 换元素":""));
            Row(472,"探索","E 圣瓶     F 交互     M 行军图     F1 "+(muted?"开启音效":"静音"));
        }else{
            Center(640,200,Stats(),17,Gold);
            int hovered=-1;
            for(int i=0;i<order.Count;i++){
                int id=order[i];float x=255+(i%5)*155,y=233+(i/5)*43;
                var r=new Rect(x,y,147,36);bool hot=r.Contains(MousePoint());
                if(hot)hovered=id;
                Fill(x,y,147,36,A(Accent(id/6),hot?.29f:.12f));
                var mark=_relicMarks[id];
                MarkGlyph(new V(x+19,y+18),12,mark,_markTones[(int)mark]);
                Txt(x+31,y,108,36,nameOf[id],16,Accent(id/6),true);
            }
            if(order.Count==0)Center(640,273,"尚未获得圣物",18,Steel);
            Rule(254,326,772);
            if(!Inspecting){
                int group=-1;
                for(int i=0;i<3;i++){
                    float x=256+260*i;var box=new Rect(x,349,246,42);
                    if(box.Contains(MousePoint()))group=i;
                    BandUI(x,349,246,42,Accent(i),.61f);
                    Txt(x+7,349,97,42,groups[i]+"  "+school[i],16,Accent(i),true);
                    for(int j=0;j<4;j++){
                        V p=new V(x+131+j*24,370);
                        Gem(p,5,7,j<school[i]?Accent(i):Steel);
                        if(j>=school[i])Gem(p,4,6,Ink);
                    }
                }
                if(group>=0)Center(640,418,"两件  "+Gifts[group]+"    /    四件  "+Masters[group],15,Accent(group));
                else Center(640,418,"悬停查看效果     ·     按住 Shift 查看套装",15,Steel);
            }else for(int i=0;i<3;i++){
                Txt(254,342+i*34,389,32,groups[i]+" "+school[i]+"    两件   "+Gifts[i],15,HasPair(i)?Accent(i):Steel);
                Txt(666,342+i*34,355,32,"四件   "+Masters[i],15,Master(i)?Accent(i):Steel);
            }
            if(hovered>=0)Center(640,484,nameOf[hovered]+"    ·    "+desc[hovered].Replace("\n","，"),17,Gold);
            else if(OnPath)BuildSummary();
            else if(Inspecting)for(int i=0;i<3;i++)Txt(254,450+24*i,770,24,groups[i]+" ＋ "+groups[(i+1)%3]+"    "+Links[i]+"   "+LinkedEffect[i],15,Joined(i)?Gold:Steel,true);
        }
        if(!_mixTab)TideSummary(helpTab);
        Button(resume,"继续    Esc");Button(abandon,"返回避难所并结算",false);
        Center(640,640,"Tab 切换页面      ·      "+LinkState(_pattern)+"      ·      宝石伤害  "+RoundToInt(_stoneHarm),14,Steel);
    }
    void ResultPanel(){
        Center(640,91,won?"钟 楼 已 寂":"远 征 终 结",53,Ivory,true);
        Center(640,165,RoleName+"    /    "+reason,20,Gold);
        Rule(326,210,628);
        string[] values={nightWins+"/2",cleared.ToString(),kills.ToString(),TimeText(runTime)};
        string[] labels={"守夜","攻下据点","击败敌人","远征历时"};
        for(int i=0;i<4;i++){
            float x=362+i*185;
            Center(x,261,labels[i],17,Steel);Center(x,309,values[i],31,Ivory,true);
            if(i<3)Fill(x+92,254,1,66,A(Gold,.42f));
        }
        Rule(326,362,628);
        Center(640,403,"钟灰   +"+earned+"      /      现有 "+bank,23,Gold);
        if(!Inspecting){
            Center(640,463,OnPath?PathTitle+"    ·    圣物 "+order.Count+" 件":"圣物 "+order.Count+" 件",19,OnPath?PathTint:Ivory);
            Center(640,510,"按住 Shift   远征详情",16,Steel);
        }else ResultDetails();
        Button(resume,"避难所    Enter");Button(abandon,"再次出征    R",false);
    }
    void ResultDetails(){
        Txt(195,431,890,35,Stats(),16,Steel,true);
        Txt(168,468,944,43,Loadout(),16,Ivory,true);
        if(NativePath){
            Txt(140,517,1000,26,PathList(),16,PathTint,true);
            Txt(160,542,960,22,StyleAction+" "+_styleCasts+" 次    ·    流派伤害 "+RoundToInt(_styleDamage)+"    /    "+LinkState(_pattern)+"    ·    宝石伤害 "+RoundToInt(_stoneHarm),14,Steel,true);
        }else if(Burning){
            Txt(140,517,1000,26,PathList(),16,FlameGold,true);
            Txt(160,542,960,22,"折返 "+_fireTurns+" 次    ·    焚影伤害 "+RoundToInt(_fireDamage)+"    /    "+LinkState(_pattern)+"    ·    宝石伤害 "+RoundToInt(_stoneHarm),14,Steel,true);
        }else Center(640,540,LinkState(_pattern)+"     /     触发 "+_stoneCasts+" 次    ·    宝石伤害 "+RoundToInt(_stoneHarm),16,Mint);
    }
}
