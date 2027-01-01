using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    static readonly int[] SmithList={1,2,3,12,0,6,7,8,5,9,10};
    static readonly string[] SmithHead={"攻伐","生存","身法与技艺"};
    // Show a gain in the unit used by the list. In particular HP and ATK
    // scale from the hero's starting stat, not the displayed level bonus.
    string SmithGain(Stat attr){
        if(!CanGrow(attr))return "已达上限";
        float change=Max(0,NextValue(attr)-S(attr.id));
        return "+"+change.ToString("0.##")+attr.unit;
    }
    void PhysiquePanel(float x,float y){
        int free=Max(0,wh.level/3-wh.spent);
        ForgeText("可用锻体点",x+42,y+101,170,50,24,RelicText,1,1.2f);
        ForgeText(free.ToString(),x+207,y+98,58,55,32,free>0?RelicLight:RelicAsh,1);
        for(int n=0;n<5;n++){
            float u=x+285+n*45;
            var color=n<wh.spent?RelicBrass:n<wh.level/3?RelicLight:RelicLine;
            WBegin();var p=new Vector2(u,y+126);
            if(n>=wh.spent&&n<wh.level/3)WGlow(p,24,A(RelicFire,.47f),19);
            WStar(p,10,13,color);
            if(n>=wh.level/3)WStar(p,7,10,RelicInk);
            GL.End();
        }
        ForgeText("当前",x+535,y+110,125,36,18,RelicAsh);
        ForgeText("提升后",x+728,y+110,142,36,18,RelicBrass);
        RuneLine(x+20,y+159,906,RelicBrass);
        for(int g=0;g<3;g++){
            float s=y+170+g*222;int length=g==2?3:4;
            float ht=length*53;
            Fade(x+22,s,181,ht,A(RelicInk,.18f),A(RelicBrass,.053f));
            Box(x+201,s+2,1,ht-6,A(RelicBrass,.36f));
            ForgeText(SmithHead[g],x+22,s+ht*.5f-25,179,48,22,RelicBrass,0,2);
            if(g!=2)RuneLine(x+28,s+ht+3,884,RelicLine,.64f);
            for(int j=0;j<length;j++){
                int id=SmithList[g*4+j];var st=stats[id];
                float l=x+214,t=s+j*53;
                bool hot=Hot(l,t,697,51),selected=_dawnSelected==id+1,ok=CanGrow(st);
                if(hot||selected){
                    Fade(l,t,698,50,A(Ink(0x655038),selected?.59f:.32f),A(RelicInk,.34f));
                    Box(l,t+3,2.4f,43,selected?RelicLight:RelicLine);
                    if(selected)RuneLine(l,t+49,697,RelicBrass,.69f);
                }else if((j&1)==0)Box(l,t,698,50,A(RelicSteel,.058f));
                DawnIcon(138+id,l+17,t+2,46,ok?1:.61f);
                ForgeText(st.name,l+84,t,235,49,21,selected?RelicLight:RelicText,1,1);
                ForgeText(S(st.id).ToString("0.##")+st.unit,x+535,t,125,49,20,RelicText);
                if(ok)ForgeText("→",x+663,t,59,49,17,RelicSteel);
                ForgeText(ok?NextValue(st).ToString("0.##")+st.unit:"已满",x+728,t,142,49,20,ok?RelicBrass:RelicSteel);
                if(levels[st.id]>0)ForgeText("×"+levels[st.id],x+853,t,56,49,16,RelicLight,2);
                if(Tap(hot)&&!PouchWaiting){_dawnSelected=id+1;Play("MarketTick",.42f);}
            }
        }
        int index=System.Array.IndexOf(SmithList,_dawnSelected-1)>=0?_dawnSelected-1:SmithList[0];
        var attr=stats[index];
        Etch(x+948,y+444,476,350,RelicLine,.93f);
        DawnIcon(138+index,x+983,y+464,87);
        ForgeText(attr.name,x+1090,y+475,292,46,29,RelicText,1,2);
        ForgeText(SmithGain(attr),x+1092,y+522,288,31,19,RelicLight,1);
        RuneLine(x+970,y+570,431,RelicBrass);
        string rule=attr.id switch{
            "ATK"=>"提高招式的基础伤害。","CR"=>"暴击时造成额外伤害。","DR"=>"降低受到的伤害。",
            "MS"=>"提高移动速度。","ALL"=>"提高直接伤害与持续伤害。","CD"=>"减少技能的冷却时间。",_=>attr.rule
        };
        ForgeText(rule,x+982,y+582,403,68,19,RelicAsh,1,.6f,true);
        string now=S(attr.id).ToString("0.##")+attr.unit;
        string change=CanGrow(attr)?now+"     →     "+NextValue(attr).ToString("0.##")+attr.unit:"当前    "+now;
        ForgeText(change,x+982,y+655,404,45,24,RelicText,1);
        bool can=free>0&&CanGrow(attr)&&!PouchWaiting;
        string btn=can?"锻体    "+attr.name+" "+SmithGain(attr):PouchWaiting?"等待确认":!CanGrow(attr)?"已达上限":wh.level>=15?"锻体点已用完":"下次获得    Lv. "+(wh.level/3+1)*3;
        if(RuneButton(btn,x+969,y+722,430,53,can,can))PouchSend(DawnOp.Body,index,0,-1,0);
    }
    void LexiconRow(int row,int where){
        if(_dawnRow!=row){_dawnPage=0;_dawnSelected=0;}
        _dawnRow=row;_dawnSlot=where;_dawnInspect=-1;
        if(where>=0&&_dawnShelf==0){_dawnShelf=2;_dawnPage=0;_dawnSelected=0;}
        if(where<0){_dawnShelf=0;_dawnPage=0;_dawnSelected=DawnSubject.Gear.Row(row).code;}
    }
    void LexiconPanel(float x,float y){
        bool trial=_dawnTab==0;
        int tab=_dawnTab;
        if(StallTeam)DawnAudience(x+33,y+93);
        else ForgeText(trial?"试招场   /   不消耗钱币，离开后清空":"行商随行录   /   "+Titles[DawnSubject.role],x+35,y+89,820,40,20,RelicBrass,1,1);
        for(int row=0;row<4;row++){
            float l=x+25+row*225,t=y+146;
            bool chosen=row==_dawnRow,hot=Hot(l,t,214,87);
            var c=DawnSubject.Gear.Row(row);
            Etch(l,t,214,87,chosen?RelicLight:hot?RelicBrass:RelicLine,.88f,chosen);
            MoveIllustration(c.id,l+5,t+9,94,67);
            ForgeText(DawnLines[row],l+107,t+9,98,27,16,RelicAsh,1);
            ForgeText(c.name,l+106,t+38,98,38,21,chosen?RelicLight:RelicText,1);
            if(Tap(hot))LexiconRow(row,-1);
        }
        for(int j=0;j<3;j++)if(RuneButton(DawnShelves[j],x+29+j*169,y+249,161,44,j==_dawnShelf)){
            _dawnShelf=j;_dawnPage=_dawnSelected=0;
        }
        DawnList();
        int pages=Max(1,(_dawnGoods.Count+5)/6);_dawnPage=Clamp(_dawnPage,0,pages-1);
        PouchPages(x+694,y+255,pages,Hot(x+20,y+254,900,384));
        int first=_dawnPage*6,last=Min(_dawnGoods.Count,first+6);
        int selected=_dawnGoods.IndexOf(_dawnSelected);
        if(selected<first||selected>=last)_dawnSelected=last>first?_dawnGoods[first]:0;
        for(int k=first;k<last;k++){
            var a=Token(_dawnGoods[k]);int j=k-first;
            float l=x+26+300*(j%3),t=y+313+j/3*127;
            bool hot=Hot(l,t,288,117),chosen=_dawnSelected==a.code;
            Etch(l,t,288,117,chosen?RelicLight:hot?RelicBrass:RelicLine,.9f,chosen);
            RelicItem(a,l+6,t+15,83);
            ForgeText(a.name,l+99,t+12,174,35,21,RelicTint(a),1);
            ForgeText(a.Core?a.play:a.Universal?a.tag:Token(a.parent).name+"专属",l+99,t+46,174,34,16,RelicAsh,1,.25f);
            bool held=DawnSubject.Gear.Carries(a.code);
            ForgeText(a.price==0?"初始招式":held?"已持有":trial?"免费试装":a.price+" C",l+99,t+78,173,28,16,held?RelicBlue:RelicBrass,1);
            if(hot&&!chosen)_pouchHover=a;
            if(Tap(hot)){_dawnSelected=a.code;MixCue("RelicInspect",.27f,1,0,false);}
        }
        if(first==last){
            ForgeText("此行没有专属宝石，可查看通用宝石",x+23,y+359,886,88,22,RelicAsh);
            return;
        }
        var current=Token(_dawnSelected);
        if(trial){
            ForgeText("替换位置   /   "+DawnLines[_dawnRow],x+36,y+579,680,48,19,RelicBrass,1);
            PouchRow(_dawnRow,x+20,y+644,true);
        }else LexiconMatch(current,x+29,y+576);
        if(tab!=_dawnTab||_dawnSelected!=current.code)return;
        LexiconDetail(current,x+968,y+414,trial);
    }
    void LexiconMatch(DawnItem item,float x,float y){
        var c=item.Core?item:item.Universal?DawnSubject.Gear.Row(_dawnRow):Token(item.parent);
        RuneLine(x,y,888,RelicLine);
        ForgeText("搭配「"+c.name+"」",x+3,y+12,250,44,22,RelicText,1,1);
        ForgeText("点击图标查看词条",x+578,y+12,299,44,17,RelicAsh,2);
        int k=0;
        foreach(var t in DB.items){
            if(t.Archived||t.Tool||t.Core||!c.Allows(t)||t.rank>1)continue;
            float l=x+3+k%5*177,top=y+60+k/5*72;k++;
            bool hot=Hot(l,top,172,69);
            if(hot)Box(l,top,172,69,A(RelicBrass,.12f));
            RelicItem(t,l+4,top+2,63);
            ForgeText(t.name,l+69,top+6,100,56,17,RelicTint(t),1,.4f);
            if(hot)_pouchHover=t;
            if(Tap(hot)){DawnBrowse(t,_dawnRow,3);return;}
        }
    }
    void LexiconDetail(DawnItem a,float x,float y,bool trial){
        int row=_dawnRow;
        Etch(x-18,y,474,379,RelicLine,.94f);
        RelicItem(a,x+3,y+9,90);
        ForgeText(a.name,x+113,y+12,316,48,28,RelicTint(a),1,2);
        ForgeText(ItemCat(a),x+114,y+59,313,32,17,RelicAsh,1);
        RuneLine(x+3,y+101,428,RelicBrass);
        ForgeText(a.tag,x+5,y+108,424,36,19,RelicBrass,1,.42f);
        ForgeText(a.desc,x+5,y+147,424,82,18,RelicText,1,.61f,true,false,1.38f);
        int dest=trial?DawnTrialSlot(row):-1;
        string r=DawnSubject.Gear.Reason(row,a,dest);
        string note=DawnSubject!=this?DawnPartnerNote(a,row,DawnSubject):r!=""?"未生效  ·  "+r:
            a.Core?a==Gear.Row(row)?"当前核心   ·   "+DawnCoreMetric(a):"将替换「"+Gear.Row(row).name+"」":
            trial&&dest<0?"本行已满，先选择要替换的孔位。":"适用于「"+Gear.Row(row).name+"」";
        ForgeText(note,x+5,y+235,423,57,17,r==""?RelicBlue:RelicRed,1,.55f,true,false,1.38f);
        if(trial){
            bool same=a.Core&&a==Gear.Row(row);
            bool direct=!same&&!DawnLocked&&(a.Core||dest>=0&&r=="");
            if(RuneButton("放入背包",x,y+307,166,52,false,!same))DawnClick(DawnOp.Store,a.code,row);
            if(RuneButton(same?"已在使用":!direct?"请先放入背包":a.Core?"免费试装":"试装第 "+(dest%4+1)+" 孔",x+174,y+307,258,52,direct,direct))DawnClick(DawnOp.Buy,a.code,row);
        }else{
            bool ask=StallTeam&&DawnSubject==this&&a.price>0&&(!a.Core||!Gear.Carries(a.code));
            if(ask){
                bool wanted=Gear.wish==a.code;
                if(RuneButton(wanted?"取消求购":"向队友求购",x,y+307,176,52,wanted))DawnClick(DawnOp.Want,wanted?0:a.code,row);
            }else if(RuneButton("查看背包",x,y+307,176,52)){
                if(Gear.pack[a.code]>0)DawnBrowse(a,row,1);else SatchelPage(1);return;
            }
            int site=DawnNear();bool onShelf=site>=0&&DawnStock(site,a,DawnSubject.role);
            bool sold=onShelf&&!_dawnSchool&&Gear.sold.Contains(DawnSku(site,a.code));
            string label=_dawnSchool?"前往试装":SingleShelf&&NeedsPartner(a)?"仅组队时出售":a.price==0?"自带招式":sold?"本批已售罄":onShelf?"在行商处查看":site>=0?"本批没有到货":"行商处随机出现";
            if(RuneButton(label,x+184,y+307,248,52,onShelf&&!sold,onShelf&&!sold))DawnBrowse(a,row,0);
        }
    }
}
