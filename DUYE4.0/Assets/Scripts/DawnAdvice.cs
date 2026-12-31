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
            if(RuneButton(label,x+94+offset++*187,y,181,38,a==DawnSubject,true,16)){
                _dawnFor=own?-1:id;_dawnSelected=_dawnPage=_dawnShelf=0;_dawnInspect=_dawnSlot=-1;
                if(request!=null)DawnBrowse(request,a.Gear.wishRow,_dawnTab);
                else Play("MarketTick",.47f);
            }
        }
        WOneLine(DawnSubject==this?"锻具仅限本人":"代购后放到地上",x+665,y,211,38,16,RelicBrass,2);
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
        if(kit.Spare(row)<0)return lead+"已满，需替换或用刻印凿开孔";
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
        _dawnPage=Max(0,index/(tab==1?PouchPageSize:6));_dawnSelected=a.code;
        Play("MarketTick",.42f,1.1f);
    }
}
