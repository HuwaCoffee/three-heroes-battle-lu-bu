using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    static readonly Color ForgeTeal=Ink(0x96e4d3),ForgeOrange=Ink(0xffbe82);
    static readonly string[] ForgeTypes={"原技能","特殊强化","专属强化","通用强化"};
    string ForgeBrief(ForgeBoard board,int s){
        var specialId=board.Special(s);
        string extra=specialId==""?"":FName(specialId);
        for(int k=1;k<board.row[s].Count;k++){
            var id=board.row[s][k];if(id=="")continue;
            extra+=(extra==""?"":"  ·  ")+FName(id);
        }
        if(extra!="")return extra.Length>30?extra.Replace("  ·  "," · "):extra;
        return SkillBriefs[board.hero][s];
    }
    string ForgeDiff(ForgeItem selected){
        var row=FEdit.row[_forgeSlot];string id=selected.id,main=row[0];
        if(selected.kind<=1&&(_forgeDialog==ForgeDialog.Main||_forgeDialog==ForgeDialog.Remove)){
            string lost="";
            for(int k=1;k<row.Count;k++)if(row[k]!=""&&!FItem(row[k]).Fits(id))lost+=(lost==""?"":"、")+FName(row[k]);
            if(lost!="")return "将卸下「"+lost.Replace("、","」「")+"」。已开的黄孔会保留。";
            if(id==ForgeBase.id)return "已开黄孔和孔内的强化都会保留。";
        }
        if(selected.kind!=3)return selected.note.Replace("单人不出。","开启陪练后可试。");
        string Scale(float v,float next,string unit)=>$"{v:0.##} {unit}   →   {next:0.##} {unit}";
        if(id=="U04")return Scale(100,100+_forgeTuning.damage,"点");
        if(id=="U03")return main=="JQ1"?"每刀剑气    1 道   →   2 道":"每次射击    1 支   →   2 支";
        if(id=="U06"){
            float v=_forgeSlot==3?1.05f:main=="HE1"?7:kit[_forgeHero*4+2].cd;
            if(_forgeActive&&_forgeSlot==1)v*=1-S("CD")*.01f;
            return Scale(v,v*(1-_forgeTuning.cooldown*.01f),"秒");
        }
        if(id=="U09"){
            float v=main=="RR1"?5.5f:main=="RR"?kit[7].life:main=="HE3"?_forgeTuning.tremor.y:kit[2].life;
            return Scale(v,v+_forgeTuning.duration,"秒");
        }
        float r=main switch{
            "JE" or "JE1" or "JE2"=>kit[2].radius,"RR"=>kit[7].radius,"RR1"=>4.2f,
            "RQ3"=>2.4f*(row.Contains("RQ3B")&&row[_forgeHole]!="RQ3B"?.8f:1),
            "HE1"=>2.4f,"HE3"=>row.Contains("HE3A")&&row[_forgeHole]!="HE3A"?2:_forgeTuning.tremor.x,
            "HE" or "HE2"=>StarSlamRadius,"HR"=>kit[11].radius,"HR1"=>4.5f,_=>0
        };
        if(r>0)return Scale(r,r*(1+_forgeTuning.area*.01f),"米");
        float a=main switch{"JQ2" or "JQ3" or "HQ1"=>120,"JQ" or "JQ1"=>100,"RE"=>RainArc,"RE1"=>RainArc*.75f,"RE2"=>RainArc*.22f,_=>150};
        return Scale(a,a*(1+_forgeTuning.area*.01f),"°");
    }
    string ForgeEffect(ForgeItem item){
        var t=_forgeTuning;
        return item.id switch{
            "JQ1A"=>$"首次命中分出 2 道剑气，追击 {t.swordSplit.y:0.#} 米内其他敌人，各造成原剑气 {t.swordSplit.x:0.#}% 伤害。",
            "JQ1B"=>item.effect.Replace("2 秒",t.swordSplit.z.ToString("0.#")+" 秒"),
            "JR1"=>item.effect.Replace("30%",t.markPercent.ToString("0.#")+"%"),
            "HE3"=>$"砸地留下半径 {t.tremor.x:0.#} 米的震区，持续 {t.tremor.y:0.#} 秒，每 {t.pulseSeconds:0.##} 秒造成攻击力 {t.tremor.z:0.#}% 的伤害。",
            "U04"=>$"本招伤害提高 {t.damage:0.#}%。以 100 点伤害为例。",
            "U01"=>$"本招的作用范围扩大 {t.area:0.#}%。",
            "U06"=>$"本招的冷却时间缩短 {t.cooldown:0.#}%。",
            "U09"=>$"本招的持续时间增加 {t.duration:0.#} 秒。",
            "U03"=>ForgeRow[0]=="JQ1"?"每刀多发一道剑气。两道命中同一目标只计一次伤害。":"每次多发一支箭。同一目标只计一次伤害。",
            _=>item.effect
        };
    }
    void ForgeButton(Rect r,string label,bool goldButton,bool enabled=true,bool dialog=false,int size=22){
        bool hot=enabled&&(dialog||_forgeDialog==ForgeDialog.None)&&r.Contains(mp);
        ForgeImage(goldButton?"accept":"other",r.x,r.y,r.width,r.height,enabled?1:.48f);
        if(hot){
            Box(r.x,r.y,r.width,r.height,Ink(0xd9ad69,.13f));
            Frame(r.x,r.y,r.width,r.height,FsGold);
        }
        ForgeText(label,r.x+7,r.y,r.width-14,r.height,size,enabled?(hot?FsIvory:goldButton?FsGold:FsPaper):FsGrey,0,2);
    }
    void ForgeDrawDetail(){
        var item=FItem(ForgeCurrentId);
        bool original=_forgeHole<0,blue=_forgeHole==0,empty=ForgeCurrentId=="",can=ForgeCanOpen(_forgeSlot);
        string skill=ForgeBase.name;
        string name=item!=null?FName(item.id):blue?"选择强化":empty?"空孔":ForgeReady?"开启孔位":"尚未开启";
        string type=item!=null?ForgeTypes[item.kind]:blue?"特殊强化":"黄孔 "+_forgeHole;
        string note=original?ForgeActionsText[_forgeSlot]+"    "+key[_forgeSlot]:item?.kind==2?FName(ForgeRow[0]):skill;
        string desc=item!=null?ForgeEffect(item):blue?"选择 1 项特殊强化，改变「"+skill+"」的出招效果。蓝槽可随时卸下或更换。":
            empty?"可装入 1 件专属或通用强化。":
            ForgeReady?"为「"+skill+"」开启第 "+_forgeHole+" 个黄孔。单人试配可自由开孔。":
            can?"按顺序开孔。先开启第 "+ForgeRow.Count+" 孔，即可继续解锁后面的孔位。":
            "当前可用黄孔已全部开启。更换蓝槽中的特殊强化，可尝试其他搭配。";
        bool values=item?.kind==3;
        string compare=values?ForgeDiff(item):"";
        float lines=desc.Length<=39?0:desc.Length<=55?30:62;
        float top=lines+(values?32:0);
        ForgeImage("shade",1328,524-top,592+ForgeOrigin.x/sc,464+top+ForgeOrigin.y/sc);
        ForgeImage("trophy",1343,540-top);
        if(item!=null)ForgePicture(ForgeArt(item.id),1379,577-top,106,108);
        else ForgeImage(empty||ForgeReady?"plus":"lock",1400,602-top,60,60);
        ForgeText(name,1503,585-top,341,58,37,FsPaper,1,3);
        var kind=item?.kind??(blue?1:3);
        ForgeImage(kind==1?"rare":kind==0?"special":"normal",1499,649-top,28,28);
        ForgeText(type,1530,644-top,135,38,20,ForgeHue(kind),1,1.4f);
        Box(1635,652-top,1.5f,20,Ink(0x8c887c,.65f));
        ForgeText(note,1650,644-top,192,38,19,FsGrey,1);
        ForgeImage("etch",1378,708-top);
        ForgeText(desc,1380,733-top,464,94+lines,23,FsPaper,1,.6f,true,true,1.57f);
        if(values)ForgeText(compare,1380,798,464,36,22,FsGold,1);
        string primary=original?"技能详情":blue?(empty?"选择特殊强化":"更换特殊强化"):item!=null?"更换强化":empty?"选择强化":ForgeReady?"开启孔位":can?"前往可开孔位":"选择特殊强化";
        ForgeButton(ForgePrimary,primary,true);
        if(ForgeSecondary)ForgeButton(FsSecondAction,original?"已装强化":empty?"退回此孔":"卸下",false);
        if(item!=null&&ForgeHover(new Rect(1375,548,478,289)))
            ForgeText("查看详情",1638,544-top,205,39,19,FsGold,2);
        if(item!=null&&ForgeCanRefund)
            ForgeText("退回此孔",FsRefund.x,FsRefund.y,FsRefund.width,FsRefund.height,18,ForgeHover(FsRefund)?FsIvory:FsGrey,2);
    }
    void ForgeCommands(){
        Box(0,989,1920,91,Ink(0x06090d,.82f));
        Box(74,989,1770,Max(1,1/sc),A(FsGold,.34f));
        void ActionLabel(Rect r,string word){
            bool hot=ForgeHover(r);
            if(hot)Box(r.x,r.y,r.width,r.height,A(FsGold,.09f));
            ForgeText(word,r.x,r.y,r.width,r.height,21,hot?FsGold:FsGrey);
        }
        ActionLabel(FsBack,"Esc  返回");
        Box(229,1020,1.5f,28,A(FsGold,.42f));
        ForgeButton(FsPlans,"P  快捷搭配",false,true,false,21);
        ForgeButton(FsBuddy,_forgeWithBuddy?"陪练  开":"陪练  关",_forgeWithBuddy,true,false,21);
        ActionLabel(FsReset,"重置配置");
        if(_forgeUndo.Count>0)ActionLabel(FsUndo,"Z  撤销");
        if(mode==Mode.Roster)ForgeButton(FsSave,"仅应用",false,true,false,21);
        ForgeButton(FsApply,mode==Mode.Roster?"B  应用并开打":role==_forgeHero?"B  应用配置":"B  换人并应用",true);
    }
}
