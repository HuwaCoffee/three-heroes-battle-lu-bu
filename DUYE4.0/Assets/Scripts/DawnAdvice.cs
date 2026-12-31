using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    int _dawnFor=-1;
    Ash DawnSubject{
        get{
            if(!_inRoom||_dawnFor<0||_dawnFor>=3||_dawnTab!=0&&_dawnTab!=3)return this;
            var target=WorldDawn.WildPlayer(_dawnFor);
            return target!=null&&target.Gear!=null?target:this;
        }
    }
    bool DawnCanOrder(int hero){
        if(!_inRoom||hero<0)return false;
        for(int i=0;i<3;i++){
            var mate=WorldDawn.WildPlayer(i);
            if(mate!=null&&mate!=this&&mate.h!=null&&mate.Gear!=null&&mate.role==hero)return true;
        }
        return false;
    }
    void DawnAudience(float x,float y){
        WOneLine(_dawnTab==3?"查看招式":"选购对象",x,y,95,38,17,DawnMuted,1);
        int offset=0;
        for(int id=0;id<3;id++){
            var a=WorldDawn.WildPlayer(id);if(a==null||a.Gear==null)continue;
            bool own=a==this;
            var request=Token(a.Gear.wish);
            string label=request!=null?"P"+(id+1)+" 求 "+request.name:(own?"自己 · ":"")+Titles[a.role];
            if(DawnButton(label,x+94+offset++*148,y,141,38,own?DawnActive:wWarm,a==DawnSubject,true,16)){
                _dawnFor=own?-1:id;_dawnSelected=_dawnPage=_dawnShelf=0;_dawnInspect=_dawnSlot=-1;
                if(request!=null)DawnBrowse(request,a.Gear.wishRow,_dawnTab);
                else Play("MarketTick",.47f);
            }
        }
        WOneLine(DawnSubject==this?"开槽只限本人":"代购后放到地上",x+538,y,188,38,16,wWarm,2);
    }
    string DawnPartnerNote(DawnItem a,int row,Ash who){
        var kit=who.Gear;var main=kit.Row(row);
        string lead=Titles[who.role]+"的"+DawnLines[row]+"「"+main.name+"」";
        if(a.Core){
            if(main==a)return Titles[who.role]+"已装备这个核心";
            if(kit.Carries(a.code))return Titles[who.role]+"的背包里已有这个核心";
            return lead+"可换成「"+a.name+"」";
        }
        string reason=kit.Reason(row,a);
        if(reason!="")return lead+"未生效  ·  "+reason;
        if(kit.Spare(row)<0)return lead+"已满，要换下一颗或本人花 C 开槽";
        return lead+"有空槽，拾取后即可装上";
    }
    // Break on a clause where possible. Never orphan punctuation at narrow resolutions.
    void DawnText(string text,float x,float y,float width,float height,int size,Color tint){
        if(string.IsNullOrEmpty(text))return;
        float chars=0;
        for(int i=0;i<text.Length;i++)chars+=text[i]<128?.54f:1;
        if(chars<=width/size*.99f){WOneLine(text,x,y,width,height,size,tint,1);return;}
        float merit=float.MaxValue,seen=0;int cut=0;
        const string close="，。、；： ·」）%＋×〉！？";
        for(int i=1;i<text.Length;i++){
            char prev=text[i-1],next=text[i];
            seen+=prev<128?.54f:1;
            if(close.Contains(next)||"「（〈".Contains(prev)||prev<128&&next<128)continue;
            float rank=Abs(seen-chars*.5f)-("，。；、".Contains(prev)?5:prev==' '?2:0);
            if(Max(seen,chars-seen)>width/size+.4f)rank+=50;
            if(rank<merit){merit=rank;cut=i;}
        }
        if(cut==0){WOneLine(text,x,y,width,height,size,tint,1);return;}
        float split=Min(height*.5f,size*1.51f);
        WOneLine(text.Substring(0,cut).TrimEnd(),x,y-split*.5f,width,height,size,tint,1);
        WOneLine(text.Substring(cut).TrimStart(),x,y+split*.5f,width,height,size,tint,1);
    }
    void DawnBrowse(DawnItem a,int row,int tab){
        int at=DawnNear();
        if(tab==0&&(at<0||!DawnStock(at,a,DawnSubject.role)))tab=3;
        DawnTab(tab);_dawnShop=tab==0?at:-1;
        if(AtStall){
            _dawnRow=row;StallEnter(-1,a);
            Play("MarketOpen",.59f);return;
        }
        _dawnRow=row;_dawnShelf=a.Core?0:a.Universal?2:1;
        DawnList();int index=_dawnGoods.IndexOf(a.code);
        _dawnPage=Max(0,index/6);_dawnSelected=a.code;
        Play("MarketTick",.42f,1.1f);
    }
    void DawnRelated(float x,float y,int n){
        if(n<1||n>4||_dawnTab==2)return;
        var a=_dawnInspect>=16?Gear.Row(_dawnInspect-16):_dawnInspect>=0&&_dawnInspect<16?Token(Gear.socket[_dawnInspect]):Token(_dawnSelected);
        if(a==null)a=Gear.Row(_dawnRow);
        var who=_dawnInspect>=0?this:DawnSubject;
        int row=a.Universal?_dawnRow:a.slot;
        DawnItem core=a.Core?a:a.Universal?who.Gear.Row(row):Token(a.parent);
        int tab=_dawnTab==0?0:3;
        DawnItem go=null;
        if(n<=2){
            Box(x,y+8,536,1,A(DawnPanelEdge,.72f));
            if(core==a&&(a.id=="q0"||a.id=="d0")){
                WOneLine("原招强化   ·   可用下方通用宝石",x+1,y+13,480,32,17,DawnTint(a),1,true);
                string guide=a.id=="q0"?"范围、伤害、出手速度、回能、会心、首击溅射":"冷却缩减和距离延伸。延伸距离不会延长无敌时间。";
                WOneLine(guide,x+1,y+50,534,41,17,wSilver,1);
            }else if(!a.Universal){
                WOneLine(core.name+"  ·  专属强化",x+1,y+15,316,29,16,DawnTint(core),1,true);
                WOneLine("点图标查看",x+336,y+15,199,29,15,DawnMuted,2);
                int i=0;
                foreach(var g in DB.items){
                    if(g.kind!=2||g.parent!=core.id)continue;
                    float left=x+i++*135;bool hot=Hot(left,y+45,130,50);
                    Box(left,y+45,130,50,hot?DawnBlock:A(DawnBlock,.41f));
                    DawnIcon(g.icon,left+3,y+49,42);
                    WOneLine(g.name,left+48,y+44,78,51,16,hot?creamDawn:DawnTint(g),1);
                    if(Tap(hot))go=g;
                }
            }else{
                WOneLine("当前招式  ·  "+a.name,x,y+11,535,30,16,wSilver,1,true);
                for(int i=0;i<4;i++){
                    var c=who.Gear.Row(i);bool ok=who.Gear.Reason(i,a)=="";
                    float left=x+i*135;
                    DawnIcon(c.icon,left,y+48,43,ok?1:.45f);
                    WOneLine(c.name,left+47,y+43,82,25,15,ok?wWhite:DawnMuted,1);
                    WOneLine(ok?"适用":"未生效",left+47,y+67,81,25,14,ok?DawnActive:DawnNo,1);
                }
            }
        }
        Box(x,y+106,536,59,A(DawnPanelDeep,.46f));
        WOneLine("可用通用",x+10,y+119,81,32,16,DawnMuted,1);
        float gap=Min(51,432f/Max(1,core.valid.Length));
        for(int j=0;j<core.valid.Length;j++){
            var g=Token(core.valid[j].ToString());
            float left=x+96+gap*j;bool hot=Hot(left,y+108,gap-1,54);
            float size=Min(gap,hot?50:43);
            DawnIcon(g.icon,left+(gap-size)*.5f,y+135-size*.5f,size,hot?1:.92f);
            if(Tap(hot))go=g;
        }
        if(go!=null){
            if(!go.Universal&&go.hero!=who.role){
                DawnSay("这是"+Titles[go.hero]+"的专属宝石，放到地上可转交");return;
            }
            if(who==this)_dawnFor=-1;
            DawnBrowse(go,row,tab);
        }
    }
}
