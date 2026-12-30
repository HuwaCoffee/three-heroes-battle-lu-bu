using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    // Two small, colour-coded school signs make a pair readable before the
    // player has learned every dual-boon name. Use the real catalog recipes.
    void PortPairSigil(XY at,float radius,int index){
        var card=catalog[index];
        if(card.type!="双重"){WSigil(at,radius,index);return;}
        int first=PortSchoolCard(card.needs[0]);
        int second=PortSchoolCard(card.also[0]);
        if(first<0||second<0){WSigil(at,radius,index);return;}
        WSigil(at-XY.right*radius*.89f,radius*.81f,first);
        WSigil(at+XY.right*radius*.89f,radius*.81f,second);
        WBegin();WStar(at,radius*.23f,radius*.49f,wBlack);
        WStar(at,radius*.138f,radius*.32f,wLilac);GL.End();
    }
    void PortCodex(){
        float l=PortLeft,y=PortTop,w=PortSpan,x=PortPanel;
        WOneLine("双重赐福    "+PortCount(_port.duos)+" / 15",l,y,w,46,26,wWhite,1,true);
        WOneLine("选择一项，查看前置并带进远征追踪",l,y+5,w,37,17,wSoft,2);
        for(int n=1;n<=21;n++){
            bool dual=n<=15,selected=n==_portRecipe,owned=PortFound(_port,n);
            int index=PortRewardIndex(n);
            if(index<0)continue;
            bool tracking=_port.want==n;
            int j=dual?n-1:n-16;
            float stride=(w+11)/(dual?5:6);
            float a=l+(dual?j%5:j)*stride,b=y+(dual?60+j/5*137:526),cell=stride-11;
            bool hover=Hot(a,b,cell,125);
            Color tint=WGiftTint(index);
            Box(a,b,cell,125,A(wBlack,.93f));
            Fade(a,b,cell,125,A(tint,selected?.32f:hover?.21f:owned?.16f:.06f),A(wSlate,.02f),true);
            Frame(a,b,cell,125,selected?wWarm:hover?wSilver:owned?A(tint,.76f):A(wEdge,.76f),selected?2:1);
            PortPairSigil(new XY(a+cell*.5f,b+48),27,index);
            if(!owned)Box(a+2,b+2,cell-4,79,A(wBlack,.34f));
            WOneLine(catalog[index].name,a+7,b+84,cell-14,32,18,selected?wWarm:owned?wWhite:wSoft,0,true);
            if(owned)Pin(a+14,b+15,10,tint);
            if(tracking)WOneLine("追踪",a+cell-49,b+5,43,24,14,wGlow);
            if(Tap(hover))_portRecipe=n;
        }
        WOneLine("传奇赐福    "+PortCount(_port.legends)+" / 6",l,y+471,w,42,26,wWhite,1,true);
        WOneLine("左上菱印表示已在远征中获得",l,y+474,w,35,16,wSoft,2);
        int goal=PortRewardIndex(_portRecipe);
        WPaper(x,y,442,662,wEdge);
        if(goal<0){T("当前配置未收录此项",x,y+278,442,55,22,wSilver);return;}
        var r=catalog[goal];Color c=WGiftTint(goal);
        PortPairSigil(new XY(x+221,y+89),51,goal);
        WOneLine(r.name,x+20,y+163,402,52,32,wWhite,0,true);
        WOneLine(r.owner+"   ·   "+(PortFound(_port,_portRecipe)?"已发现":"尚未发现"),x+16,y+219,410,35,19,c);
        PortParagraph(WDescription(goal),x+32,y+258,378,80,19,wSilver);
        Ornament(x+221,y+346,378,wEdge);
        WOneLine("两组各选一张",x+30,y+361,380,37,22,wWarm,1,true);
        bool firstTaken=PortInField&&PortLearned(r.needs),secondTaken=PortInField&&PortLearned(r.also);
        WOneLine((firstTaken?"已取   ":"一   ")+PortRecipe(r.needs),x+30,y+410,380,31,19,firstTaken?wGlow:wWhite,1);
        WOneLine((secondTaken?"已取   ":"二   ")+PortRecipe(r.also),x+30,y+453,380,31,19,secondTaken?wGlow:wWhite,1);
        PortParagraph(_portRecipe<=15?"给两系各留一个不同的技能位。前置齐备后，首夜奖励优先抽双重，仍有随机性。":
            "先拿主位，再拿指定被动。前置齐备后，巨兽巢优先抽传奇，仍有随机性。",x+30,y+501,382,74,17,wSilver);
        if(Btn(_port.want==_portRecipe?"取消追踪    E":"追踪这张牌    E",x+31,y+589,380,_port.want!=_portRecipe,51))PortAction();
    }
    static string PortRecap(PortEntry e)=>e.won?"长夜已尽":wDays[Clamp(e.phase,0,5)]+"折戟";
    static string PortBoonNames(PortEntry entry){
        string names="";
        for(int n=1;n<=21;n++){
            int mask=n<=15?entry.duos:entry.legends;
            int bit=1<<(n<=15?n-1:n-16);
            if((mask&bit)==0)continue;
            int i=PortRewardIndex(n);if(i<0)continue;
            names+=(names==""?"":"、")+catalog[i].name;
        }
        return names==""?"尚未获得双重或传奇赐福":names;
    }
    void PortJournal(){
        if(_portDetailed&&_port.log.Count>0){PortReplay();return;}
        float l=PortLeft,y=PortTop,w=PortSpan,x=PortPanel;
        WOneLine("最近八次远征",l,y,w,51,30,wWhite,1,true);
        WOneLine($"出征  {_port.runs}     胜利  {_port.wins}     印记  {_port.Seals} / 18",l,y+5,w,42,19,gold,2);
        WOneLine("胜负都记录。选中一局按 E，回顾路线和当时的配装。",l,y+53,w,34,17,wSilver,1);
        if(_port.log.Count==0){
            WPaper(l,y+116,w,465,wEdge);
            PortFrontIcon(l+w*.5f,y+265,true);
            WOneLine("还没有归航记录",l,y+308,w,59,27,ivory,0,true);
            WOneLine("从白帆渡往北走，哨营里的第一车煤还在等你。",l+24,y+390,w-48,37,19,wSilver);
        }
        for(int i=0;i<_port.log.Count;i++){
            var row=_port.log[i];float b=y+109+i*69;
            bool active=_portRecord==i,hover=Hot(l,b,w,62);
            Color tone=row.won?wWarm:wSilver;
            Box(l,b,w,62,A(wBlack,.87f));
            Fade(l,b,w,62,A(tone,active?.22f:hover?.13f:.05f),A(tone,.02f));
            Box(l,b,3,62,active?wWarm:row.won?wGlow:wEdge);
            WOneLine("#"+(_port.runs-i),l+15,b,w*.11f,62,17,wSoft,1);
            WOneLine(Titles[row.hero],l+w*.137f,b,w*.18f,62,21,Accents[row.hero],1,true);
            WOneLine(row.party==3?"三人":"单人",l+w*.33f,b,w*.10f,62,18,wSilver,1);
            WOneLine(PortRecap(row),l+w*.44f,b,w*.23f,62,19,tone,1,true);
            WOneLine(WTime(row.seconds),l+w*.69f,b,w*.12f,62,18,wSilver,1);
            WOneLine("攻克 "+row.sites+" 处",l+w*.815f,b,w*.155f,62,18,wSilver,2);
            if(Tap(hover)){
                if(active)PortStudyAction();
                else _portRecord=i;
            }
        }
        WPaper(x,y,442,662,wEdge);
        WOneLine("守灯人",x+30,y+22,380,54,29,ivory,1,true);
        WOneLine("胜利    /    印记",x+30,y+30,380,40,17,wSoft,2);
        for(int hero=0;hero<3;hero++){
            float pos=y+87+hero*48;
            WOneLine(Titles[hero],x+30,pos,111,39,19,Accents[hero],1,true);
            for(int n=0;n<6;n++){
                var item=(Relic)(n+1);
                Pin(x+155+21*n,pos+19,13,PortHas(_port.letters[hero],item)?Story(item).tint:wEdge);
            }
            WOneLine(_port.heroWins[hero]+"    /    "+PortCount(_port.letters[hero])+" 枚",x+276,pos,134,39,18,wSilver,2);
        }
        Ornament(x+221,y+245,382,wEdge);
        if(_port.log.Count>0){
            _portRecord=Clamp(_portRecord,0,_port.log.Count-1);
            var row=_port.log[_portRecord];
            WOneLine("第 "+(_port.runs-_portRecord)+" 次出征",x+30,y+255,378,55,24,wWarm,1,true);
            WOneLine("个人伤害  "+row.damage,x+30,y+266,380,36,17,wSilver,2);
            if(row.gear!=0)PortIcon((Relic)row.gear,x+54,y+350,63);
            else PortFrontIcon(x+54,y+350,false);
            WOneLine(PortName((Relic)row.gear),x+104,y+303,295,39,22,wWhite,1,true);
            if(row.gear!=0&&row.measured){
                int pick=string.IsNullOrEmpty(row.special)?-1:PortPickIndex(row.special);
                WOneLine(PortEffectLine((Relic)row.gear,row.uses,row.impact,pick),x+104,y+339,299,34,17,wGlow,1);
            }
            WOneLine($"点亮 {PortCount(row.lights)} 处    ·    新增印记 {PortCount(row.letters)} 枚",x+104,y+371,295,32,17,wSilver,1);
            WOneLine(row.delivery!=0?"成型赐福     ·     帆纹 "+PortSkinName(row.delivery):"成型赐福",x+30,y+418,380,35,19,wWarm,1,true);
            T(PortBoonNames(row),x+30,y+457,380,90,18,wSilver,1);
        }else{
            T("点灯后，在信物匣带上一件信物。依照回信的要求完成一次实践，就能留下这位英雄的印记。",x+31,y+302,380,158,20,wSilver,1);
        }
        Ornament(x+221,y+567,379,wEdge);
        if(_port.log.Count>0){
            if(Btn("复盘这次远征    E",x+31,y+589,380,true,51))PortStudyAction();
        }else WOneLine(PortClosing(_port.Seals,_port.Letters),x+26,y+590,390,45,18,wWarm);
    }
}
