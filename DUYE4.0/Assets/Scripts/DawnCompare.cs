using System;
using UnityEngine;
using static UnityEngine.Mathf;

// F3 only. The equipment in the backpack, saved plan and voyage never change.
// For a fair comparison we also reset the dummies, stance, cooldowns and energy.
public partial class Ash
{
    DawnKit _sampleKit;
    int _sampleRow,_sampleSlots,_priorDamage=-1;
    int SampleDamage=>amount[0]+amount[1]+amount[2]+amount[3];

    void DropComparison(){
        _sampleKit=null;_sampleRow=_sampleSlots=0;_priorDamage=-1;
    }
    int SampleNext(){
        int first=_sampleRow*4;
        for(int j=_sampleKit==null?0:_sampleSlots;j<4;j++)if(wh.gear.socket[first+j]!=0)return j;
        return -1;
    }
    void DawnSelectAction(){
        if(!_dawnSchool||_inRoom)return;
        _sampleRow=(_sampleRow+1)%4;
        _sampleKit=null;_sampleSlots=0;_priorDamage=-1;
        DawnStudyReset();
        var action=Gear.Row(_sampleRow);
        Play("MarketTick",.49f,1.02f+.045f*_sampleRow);
        Tell("对照"+DawnLines[_sampleRow]+"   ·   "+action.name+(SampleNext()>=0?"    V  从核心开始试":"    F  先选宝石"),2,2.3f);
    }
    void DawnCompareNext(){
        if(!_dawnSchool||_inRoom)return;
        var source=wh.gear;int row=_sampleRow,first=row*4;
        int next=SampleNext();
        if(next<0){Tell("这行还没有宝石   ·   按 F 免费试装，或按 Z 换一行",2,2.6f);return;}
        _priorDamage=SampleDamage;
        if(_sampleKit==null){
            _sampleKit=new DawnKit(role){stamp=source.stamp,cash=source.cash};
            Array.Copy(source.cores,_sampleKit.cores,4);
            Array.Copy(source.open,_sampleKit.open,4);
            Array.Copy(source.socket,_sampleKit.socket,16);
            Array.Clear(_sampleKit.socket,first,4);
            _sampleSlots=0;
        }else{
            _sampleKit.socket[first+next]=source.socket[first+next];
            _sampleSlots=next+1;
            if(SampleNext()<0)_sampleKit=null;
        }
        DawnStudyReset();
        string title=source.Row(row).name+"    ·    ";
        if(_sampleKit!=null&&_sampleSlots==0){
            title+="只试核心";
            Play("JadeFree",.63f,.91f);
        }else{
            var stone=Token(source.socket[first+next]);
            bool live=Gear.lit[first+next];
            title+="装入"+stone.name+(live?(_sampleKit==null?"    ·    配装已还原":""):"    ·    占格未生效");
            Play(live?"JadeSet":"MarketTick",.66f,live?.95f+.04f*next:.8f);
        }
        Tell(title,2,2.45f);
    }
    void DrawComparison(){
        var baseKit=wh.gear;
        int row=_sampleRow,next=SampleNext();
        float x=22,y=H-208;
        var tint=DawnHues[row];
        Box(x,y,322,184,A(DawnPanelDeep,.88f));Frame(x,y,322,184,A(tint,.5f),1);
        Box(x,y,3,42,tint);
        WOneLine("Z   换行",x+16,y+4,85,36,17,DawnMuted,1);
        WOneLine(DawnKeys[row]+"   "+baseKit.Row(row).name,x+106,y+4,198,36,19,tint,2,true);
        DawnIcon(baseKit.Row(row).icon,x+12,y+40,50);
        for(int j=0;j<4;j++){
            int n=row*4+j;float gx=x+81+j*59;
            var gem=Token(baseKit.socket[n]);
            if(gem==null){
                Box(gx,y+44,43,43,A(wBlack,.41f));
                Frame(gx,y+44,43,43,A(wEdge,.67f),1);
                WOneLine("·",gx,y+42,43,43,20,wEdge,0);continue;
            }
            bool shown=Gear.socket[n]!=0;
            Color c=shown?(Gear.lit[n]?DawnTint(gem):DawnNo):j==next?wWarm:wEdge;
            DawnIcon(gem.icon,gx-2,y+42,46,shown?1f:.32f);
            Box(gx+4,y+89,35,2.5f,A(c,shown||j==next?1:.36f));
        }
        string action=next<0?"F   选宝石":_sampleKit==null?"V   从核心开始逐颗试":"V   加入 "+Token(baseKit.socket[row*4+next]).name;
        WOneLine(action,x+15,y+96,294,37,18,DawnActive,1,true);
        Box(x+14,y+135,294,1,A(wEdge,.64f));
        WOneLine("伤害  "+SampleDamage,x+15,y+139,148,39,17,wWarm,1,true);
        WOneLine(_priorDamage<0?"T   清零":"上次  "+_priorDamage,x+161,y+139,143,39,16,wSilver,2);
    }
}
