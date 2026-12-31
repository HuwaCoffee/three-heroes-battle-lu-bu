using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    // Record only team checkpoint order and the local player's choice ids.
    // The detailed walking trace and other players' builds stay in the match.
    bool _portDetailed;
    int _portDay;
    static string PortPickKey(int n)=>n<catalog.Length?catalog[n].id:
        n<catalog.Length+stats.Length?"$"+stats[n-catalog.Length].id:"$heal";
    static int PortPickIndex(string id){
        if(id.StartsWith("$",System.StringComparison.Ordinal)){
            var key=id.Substring(1);
            int n=System.Array.FindIndex(stats,s=>s.id==key);
            return n>=0?catalog.Length+n:-1;
        }
        return System.Array.FindIndex(catalog,r=>r.id==id);
    }
    int PortSuggestion(out bool ready){
        // Prefer the player's unfinished plan, then an eligible card they did
        // not see yet. A suggestion never modifies the loadout or the decks.
        int result=0,best=0;
        ready=false;
        for(int i=1;i<=21;i++){
            int n=PortRewardIndex(i);
            if(n<0||Has(catalog[n].id))continue;
            var goal=catalog[n];
            bool a=PortLearned(goal.needs),b=PortLearned(goal.also);
            if(!a&&!b&&_port.want!=i)continue;
            int score=(_port.want==i?16:0)+(a&&b?8:1)+(PortFound(_port,i)?0:4)+(i<=15?1:0);
            if(score<=best)continue;
            result=i;ready=a&&b;best=score;
        }
        return result;
    }
    void PortStudyAction(){
        if(_port.log.Count==0)return;
        if(!_portDetailed){_portDetailed=true;_portDay=0;_dawnLast=null;return;}
        var entry=_port.log[_portRecord];
        if(entry.target>0&&PortRewardIndex(entry.target)>=0){PortPage(2);_portRecipe=entry.target;}
        else {PortPage(1);PortSelect(entry.gear!=0?(Relic)entry.gear:Relic.Mold);}
    }
    void PortReplay(){
        var entry=_port.log[_portRecord];
        float x=PortLeft,y=PortTop,span=PortSpan,right=PortPanel;
        WOneLine($"第 {_port.runs-_portRecord} 次  ·  "+PortRecap(entry),x,y,span-294,53,28,wWhite,1,true);
        if(Btn("第一日",x+span-272,y+7,130,_portDay==0,44))_portDay=0;
        if(entry.phase>=2){
            if(Btn("第二日",x+span-130,y+7,130,_portDay==1,44))_portDay=1;
        }else WOneLine("第二日",x+span-130,y+7,130,44,19,wEdge);
        string modeText=entry.party==1?"单人":"三人";
        WOneLine($"{modeText}    {WTime(entry.seconds)}    攻克 {entry.sites} 处      地图编号为攻克顺序，星形代表守夜点。",x,y+57,span,33,17,wSilver,1);

        float height=Min(504,(span-270)*.8f),width=height*1.25f,top=y+121;
        var old=_wOrigin;float previous=_wScale;
        _wOrigin=new XY(x+width*.5f,top+height*.5f);_wScale=height/480f;
        WPaper(x-5,top-5,width+10,height+10,wEdge);
        Box(x,top,width,height,Ink(0x0f2233));WTerrain();WRoads(null);
        Color marker=_portDay==0?wWarm:wGlow;
        WBegin();
        for(int i=0;i<Isles.Length;i++){
            var p=WLand(Isles[i].p);
            WArc(p,8.4f,8.4f,wPanel);WSiteIcon(p,Isles[i].type,5.5f,wSoft);
        }
        GL.End();
        int total=0;
        var route=entry.route??System.Array.Empty<int>();
        foreach(int item in route)if(((item>>6)&1)==_portDay)total++;
        float step=Min(43,height/Max(total,1));
        int count=0,number=0;
        float l=x+width+21,w=span-width-21;
        foreach(int stamp in route){
            if(((stamp>>6)&1)!=_portDay)continue;
            int site=stamp&31;
            bool night=(stamp&32)!=0;
            float pos=top+step*count;
            var p=WLand(Isles[site].p);
            string label=night?"守夜":(++number).ToString("00");
            bool hover=Hot(l,pos,w,step)||Hot(p.x-13,p.y-13,26,26);
            if(hover)Box(l,pos,w,step,A(marker,.16f));
            WBegin();WGlow(p,hover?48:21,A(marker,hover?.68f:.35f));
            if(night){WStar(p,10,19,marker);WStar(p,19,10,marker);WStar(p,6,7,wBlack);}
            else {WArc(p,13,13,wBlack);WArc(p,13,hover?3:1.4f,marker);}
            GL.End();
            if(!night)WOneLine(label,p.x-11,p.y-13,22,26,14,wWhite);
            WOneLine(label,l+2,pos,38,step,16,marker);
            WOneLine(Isles[site].name,l+47,pos,w-117,step,17,hover?marker:wWhite,1);
            WOneLine(WTime(stamp>>8),l+w-69,pos,66,step,16,wSilver,2);
            count++;
        }
        if(total==0)PortParagraph("这一天还没有攻克据点。",l,top+31,w-5,80,18,wSoft);
        _wOrigin=old;_wScale=previous;
        Frame(x,top,width,height,A(wEdge,.92f));
        WOneLine("左右键切换日期    ·    Esc 返回航海志",x,y+637,span,31,16,wSoft,1);
        WPaper(right,y,442,662,wEdge);
        float pane=right+30;
        WOneLine(Titles[entry.hero],pane,y+16,185,54,28,Accents[entry.hero],1,true);
        WOneLine(PortName((Relic)entry.gear),pane+177,y+25,201,38,19,wWarm,2);
        if(!DawnJournal(entry,pane,y)){
        if(entry.dawn==null||_dawnRecall==null)WOneLine("个人配装    /    按选择顺序",pane,y+74,380,32,17,wSilver,1);
        var picks=entry.picks;
        int size=picks?.Length??0;
        if(size==0)WOneLine("未记录强化",pane,y+135,380,40,18,wSoft,1);
        float pitch=Min(39,308f/Max(1,(size+1)/2));
        for(int i=0;i<size;i++){
            int n=PortPickIndex(picks[i]);
            Color tone=n>=0?WGiftTint(n):wSoft;
            string text=picks[i]=="$heal"?"恢复生命":n<0?"旧版强化":RewardName(n);
            float ux=pane+(i%2)*196,v=y+114+(i/2)*pitch;
            WOneLine((i+1).ToString("00"),ux,v,27,pitch,14,wSoft,1);
            WOneLine(text,ux+32,v,148,pitch,17,tone,1,true);
        }
        }
        Ornament(right+221,y+439,380,wEdge);
        int target=PortRewardIndex(entry.target);
        WOneLine(target<0?"下次出征":"下次试试  ·  "+RewardName(target),pane,y+450,380,45,23,wWarm,1,true);
        string note=target<0?"可以带一件信物换种打法。等级和本局的强化会重新开始。":
            entry.prerequisites?"那一局的前置都已凑齐。再试时可追踪这张牌，实际掉落仍有随机性。":
            "根据这局的赐福推荐。查看两组前置，决定下次出征先去哪里。";
        PortParagraph(note,pane,y+496,380,76,18,wSilver);
        if(Btn((target<0?"查看信物匣":"查看前置")+"    E",pane,y+589,382,true,51))PortStudyAction();
    }
}
