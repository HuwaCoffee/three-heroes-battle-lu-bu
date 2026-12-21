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
        BandUI(24,19,295,92,Gold,.80f);
        Txt(40,24,159,31,RoleName+"   ·   "+level+" 阶",18,Ivory,false,true);
        Txt(205,24,110,31,"魂灰 "+souls+(souls>=Cost?" ↑":""),16,Gold,true);
        Fill(40,59,198,9,Deep);
        float bar=198*Clamp01(health/life);
        Fade(40,59,bar,9,health/life<.3f?Red:Hex(0xe77e61),Hex(0x992c2a));
        Fill(40,59,bar,1,A(Ivory,.57f));
        Txt(244,49,71,26,CeilToInt(health)+"/"+(int)life,15,Ivory,true);
        Txt(40,74,53,29,"E 圣瓶",15,Steel);
        for(int i=0;i<capacity;i++){
            V p=new V(104+i*14,88);Gem(p,5,8,i<flasks?Mint:Steel);
            if(i>=flasks)Gem(p,4,6,Ink);
        }
        Txt(202,74,111,29,"圣物  "+order.Count+" / "+RelicSlots,15,Steel,true);
        if(job==Job.Mage){
            Fill(25,111,293,5,Ink);Fill(25,111,293*mana/MaxMana,5,ElementColor(element));
        }
    }
    void ClockUI(){
        BandUI(480,19,320,67,Gold,.7f);
        Txt(495,21,102,38,"第 "+day+" 日",19,Ivory,false,true);
        Txt(591,21,111,38,"距入夜",16,Steel,true);
        Txt(707,21,80,38,TimeText(clock),24,clock<30?Coral:Gold,true);
        Txt(483,54,314,26,Phase+"   "+TimeText(NextPhase),15,Steel,true);
        Fill(481,84,318*Clamp01(clock/TimeLimit),2,Gold);
    }
    void FieldBar(){
        string cut=attack==3?"冲刺追击":attack==2?"重击":dashLink>0?"接追击":weaponNames[(int)job];
        if(job==Job.Bard){
            if(attack==2&&fullCircle||comboWindow>0&&combo==2&&BardReady&&attack<0)cut="周身回响";
            else if(attack==0||attack==1)cut="定向拨弦";
        }
        string q=CanReturn?"回影 "+shadowWindow.ToString("0.0"):action==KnightAction.Hook?"牵引中":
            skillCd>0?skillCd.ToString("0.0")+" 秒":job==Job.Mage&&mana<FieldCost?"法力不足":SkillName;
        bool charging=action==KnightAction.Charge;
        bool spent=job==Job.Hunter&&trapWindow>0&&charges==0;
        string r=Concert?(CanFinish?"引爆终曲":"聚敌中"):spent?"猎阵 "+CeilToInt(trapWindow)+"s":charging?"蓄力 "+FloorToInt(100*actionTime/BlastFull)+"%":
            MoreTraps?"余 "+charges+"  /  "+CeilToInt(trapWindow)+"s":energy>=100?ArtName:ArtName+" "+energy;
        float amount=Concert?actionTime/roleDuration:spent?1-trapWindow/15:charging?actionTime/BlastFull:MoreTraps?1-trapDelay:energy/100f;
        ActionTile(278,156,"J",cut,1,Ivory,0);
        ActionTile(441,155,"空格",BackReady?"折返":dashCd>0?dashCd.ToString("0.0")+" 秒":Burning?"踏火":"冲刺",
            BackReady?1:1-dashCd/DashDelay,Burning?FlameGold:Mint,1);
        ActionTile(603,170,"Q",q,CanReturn?1:1-skillCd/SkillDelay,Blue,2);
        ActionTile(780,205,"R",r,amount,spent?Steel:MoreTraps||energy==100||Concert?Gold:Coral,3);
        if(MasterArt){Gem(new V(973,648),4,6,PathTint);Gem(new V(973,648),2,4,Ink);}
        if(_training)PracticeBar();
        else{
            BandUI(24,638,231,58,RoleColor);
            Txt(35,641,214,28,RoleStatus()+(job==Job.Mage?"    Z 换元素":Sprinting?"   ·   奔跑中":""),16,RoleColor,true);
            for(int i=0;i<3;i++){
                Color c=school[i]>0?Accent(i):Steel;
                Txt(35+i*70,667,65,24,(HasPair(i)?Signs[i]:groups[i])+" "+school[i],14,c,true);
            }
        }
        GemStatus();
        if(NativePath)StyleBar();else FireHUD();
        if(notice>0){
            BandUI(24,590,_training?267:310,35,Gold);
            Txt(37,590,_training?241:284,35,proc,16,Gold);
        }
    }
    void ActionTile(float x,float width,string key,string label,float fraction,Color c,int id){
        float y=638;
        BandUI(x,y,width,58,c,.93f);
        float u=Clamp01(fraction);
        if(id==3&&u>=1)Glow(new V(x+width*.5f,y+27),width*.65f,42,A(Gold,.14f+.07f*Sin(visual*5)));
        V p=new V(x+25,y+29);
        Color metal=u>=1?c:Steel;
        if(id==0){
            Line(p+new V(-10,10),p+new V(7,-7),3,metal);
            Tri(p+new V(12,-12),p+new V(1,-7),p+new V(7,-1),metal);
            Line(p+new V(-11,0),p+new V(0,11),2,metal);
        }else if(id==1){
            Chevron(p-V.right*5,1,10,metal);Chevron(p+V.right*4,1,10,metal);
        }else if(id==2){
            Seal(p,14,metal,6);Gem(p,5,9,metal);Gem(p,2,5,Ink);
        }else{
            for(int j=0;j<8;j++){
                V d=Dir(j*PI/4);
                Tri(p+Turn(d)*3,p-Turn(d)*3,p+d*(j%2==0?16:10),metal);
            }
            Gem(p,3,4,Ivory);
        }
        Txt(x+42,y+1,38,56,key,16,metal,true);
        Txt(x+83,y,width-89,56,label,16,Ivory,true);
        Fill(x+1,y+55,width-2,2,Deep);Fill(x+1,y+55,(width-2)*u,2,c);
    }
    void CardArt(int id,V p,Color tone){
        Glow(p,104,99,A(tone,.18f));
        Seal(p,58,A(tone,.61f),72);Seal(p,53,A(tone,.25f),48,true);
        for(int j=0;j<4;j++)Gem(p+Dir(j*PI/2)*58,3,5,tone);
        // Family silhouette surrounded by the individual relic's facets.
        if(id<0){Gem(p,14,29,tone);Gem(p,9,23,Ink);Gem(p,4,13,Ivory);return;}
        int n=id%6;
        for(int j=0;j<=n;j++){
            float a=PI*.5f+(j-n*.5f)*.25f;
            Gem(p+Dir(a)*44,2.6f,3.8f,tone);
        }
        if(id<6){
            float a=(n-2.5f)*.13f;
            V d=Dir(a-PI*.5f),right=Turn(d);
            Tri(p+d*36,p-d*9+right*7,p-d*9-right*7,tone);
            Line(p-d*9,p+d*25,1.5f,Deep);
            Line(p-d*10-right*18,p-d*10+right*18,3,tone);
            Line(p-d*10,p-d*27,4,tone);Gem(p-d*28,4,5,Ivory);
        }else if(id<12){
            for(int k=-1;k<=1;k+=2)for(int j=0;j<4;j++){
                V v=p+new V(k*(4+j*3),21-j*8);
                Tri(v,v-V.up*12,v+new V(k*(12+j*4),-10-j*(3+n*.4f)),tone);
            }
            Gem(p,5,18,Ivory);
        }else{
            for(int j=0;j<n+6;j++){
                V d=Dir(j*PI*2/(n+6));
                Tri(p+d*36,p+d*14+Turn(d)*5,p+d*14-Turn(d)*5,tone);
            }
            Seal(p,13,tone,20);Gem(p,5,9,Ivory);
        }
    }

    void ChoicePanel(){
        if(_pathOffer){PathChoice();return;}
        Center(640,49,dawn?"第一夜结束   ·   生命恢复 55":"第 "+day+" 日   ·   营地已攻下",17,Gold);
        Center(640,99,"选 取 圣 物",40,Ivory,true);
        Rule(441,141,398);
        int hover=-1;
        for(int i=0;i<3;i++){
            int id=cards[i];Rect r=Card(i);
            bool hot=r.Contains(MousePoint());
            if(hot&&id>=0)hover=id/6;
            Color c=id<0?Ivory:Accent(id/6);
            float x=r.center.x;
            Panel(r,hot?Ivory:A(c,.5f),.95f);
            Fade(r.x,r.y,r.width,210,A(c,hot?.27f:.115f),A(c,0));
            Fill(r.x,r.y,r.width,hot?4:2,hot?Ivory:c);
            Txt(r.x+19,178,44,36,"0"+(i+1),17,c);
            bool pair=id>=0&&!_pattern.off&&id/6==(int)_pattern.binding&&school[id/6]==1;
            string family=id<0?"补给":groups[id/6];
            Center(x,195,pair?family+"  ·  宝石共鸣 +"+Percent(gemLinks.pairPower-1):family,17,c);
            CardArt(id,new V(x,282),c);
            Center(x,375,CardName(id),30,Ivory,true);
            Txt(r.x+18,399,r.width-36,60,CardInfo(id),18,Steel,true);
            Fill(r.x+33,468,r.width-66,1,A(c,.32f));
            Txt(r.x+16,474,r.width-32,41,id<0?"立即获得":PreviewGift(id),16,c,true);
        }
        Center(640,566,hover>=0?"两件  "+Gifts[hover]+"      四件  "+Masters[hover]:"推荐流派    "+Routes[hunt],16,Steel);
        if(SlotsFor(_tier+order.Count+1)>LinkCount)Center(640,596,"获得圣物后开启第 "+(LinkCount+1)+" 个宝石辅助孔",15,Mint);
        else if(NativePath&&!CanGrow)Center(640,596,day==1?"三项齐备  ·  R 已觉醒  ·  守过第一夜可继续选取":"五项齐备  ·  "+PathList(),15,PathTint);
        Center(640,627,"1、2、3  或点击选择     ·     已装备 "+order.Count+" / "+RelicSlots+(order.Count==RelicSlots?"    可替换或分解":"     ·     计时已暂停"),17,Gold);
    }

    bool helpTab;
    static readonly Rect overviewTab=new Rect(327,121,304,43),controlsTab=new Rect(650,121,304,43);
    void PausePanel(){
        BandUI(203,41,874,620,Gold,.95f);
        Center(640,84,"暂 停",35,Ivory,true);
        WorkshopKey(BenchPause,"G  宝石镶嵌",false,Mint);
        Button(overviewTab,"圣物与流派",!helpTab);
        Button(controlsTab,"操作与技能",helpTab);
        if(helpTab){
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
                Fill(x,y,147,36,A(Accent(id/6),hot?.29f:.12f));Txt(x,y,147,36,nameOf[id],16,Accent(id/6),true);
            }
            if(order.Count==0)Center(640,273,"尚未获得圣物",18,Steel);
            Rule(254,326,772);
            for(int i=0;i<3;i++){
                Txt(254,342+i*34,389,32,groups[i]+" "+school[i]+"    两件   "+Gifts[i],15,HasPair(i)?Accent(i):Steel);
                Txt(666,342+i*34,355,32,"四件   "+Masters[i],15,Master(i)?Accent(i):Steel);
            }
            if(hovered>=0)Center(640,484,nameOf[hovered]+"    ·    "+desc[hovered].Replace("\n","，"),17,Gold);
            else if(OnPath)BuildSummary();
            else for(int i=0;i<3;i++)Txt(254,450+24*i,770,24,groups[i]+" ＋ "+groups[(i+1)%3]+"    "+Links[i]+"   "+LinkedEffect[i],15,Joined(i)?Gold:Steel,true);
        }
        TideSummary(helpTab);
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
        Txt(195,436,890,35,Stats(),16,Steel,true);
        Txt(168,479,944,43,Loadout(),16,Ivory,true);
        if(NativePath){
            Txt(140,517,1000,26,PathList(),16,PathTint,true);
            Txt(160,542,960,22,StyleAction+" "+_styleCasts+" 次    ·    流派伤害 "+RoundToInt(_styleDamage)+"    /    "+LinkState(_pattern)+"    ·    宝石伤害 "+RoundToInt(_stoneHarm),14,Steel,true);
        }else if(Burning){
            Txt(140,517,1000,26,PathList(),16,FlameGold,true);
            Txt(160,542,960,22,"折返 "+_fireTurns+" 次    ·    焚影伤害 "+RoundToInt(_fireDamage)+"    /    "+LinkState(_pattern)+"    ·    宝石伤害 "+RoundToInt(_stoneHarm),14,Steel,true);
        }else Center(640,540,LinkState(_pattern)+"     /     触发 "+_stoneCasts+" 次    ·    宝石伤害 "+RoundToInt(_stoneHarm),16,Mint);
        Button(resume,"避难所    Enter");Button(abandon,"再次出征    R",false);
    }
}
