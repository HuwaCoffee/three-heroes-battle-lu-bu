using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    // A selection can also point at the next opening or a locked socket. Only
    // ForgeChooseSlot(..., true) creates a real socket, after explicit confirmation.
    enum ForgeDialog { None, Main, Equip, Open, Quota, Overview, Preset, Reset, Help, Details, Remove }
    ForgeDialog _forgeDialog;
    int _forgeIndex;
    readonly List<ForgeItem> _forgeOffers=new();
    readonly List<ForgePlan> _forgePlans=new();
    List<string> ForgeRow=>FEdit.row[_forgeSlot];
    // -1 is the read-only skill illustration, 0 is the blue special slot,
    // 1..N are additional yellow sockets. No illustration is serialized.
    ForgeItem ForgeBase=>ForgeOriginal(_forgeHero,_forgeSlot);
    string ForgeCurrentId=>_forgeHole<0?ForgeBase.id:_forgeHole==0?FEdit.Special(_forgeSlot):
        _forgeHole<ForgeRow.Count?ForgeRow[_forgeHole]:null;
    bool ForgeCanOpen(int skill)=>FEdit.row[skill].Count<=FEdit.MaxHoles(skill,_forgeTuning);
    bool ForgeCanRefund=>_forgeHole>0&&_forgeHole<ForgeRow.Count&&ForgeRow.Count>(_forgeSlot<2?2:1);
    bool ForgeReady=>_forgeHole==ForgeRow.Count&&ForgeCanOpen(_forgeSlot);
    void ForgeCount(out int opened,out int available){
        opened=available=0;
        for(int s=0;s<4;s++){
            int used=FEdit.row[s].Count-1;
            opened+=used;available+=FEdit.MaxHoles(s,_forgeTuning)-used;
        }
    }
    void ForgeFocus(int slot,int hole){
        _forgeSlot=Clamp(slot,0,3);
        _forgeHole=Clamp(hole,-1,_forgeTuning.Limit(_forgeSlot));
    }
    void ForgePickCell(int slot,int hole,bool right){
        bool repeat=slot==_forgeSlot&&hole==_forgeHole;
        ForgeFocus(slot,hole);
        if(right){if(_forgeHole<ForgeRow.Count)ForgeClearSlot();return;}
        if(_forgeHole==0||ForgeReady||ForgeCurrentId==""||repeat)ForgeInspect();
    }
    void ForgeInspect(){
        if(_forgeHole<0)ForgeShowDialog(ForgeDialog.Details);
        else if(_forgeHole==0)ForgeShowDialog(ForgeDialog.Main);
        else if(_forgeHole<ForgeRow.Count){
            ForgeShowDialog(ForgeDialog.Equip);
            if(ForgeCurrentId==""&&!_forgeOffers.Exists(item=>!ForgeRow.Contains(item.id))){
                ForgeShowDialog(ForgeDialog.Overview);
                ForgeNotice("适用强化已装齐，可先卸下再换孔");
            }
        }
        else if(ForgeReady)ForgeShowDialog(ForgeDialog.Open);
        else if(ForgeCanOpen(_forgeSlot)){
            ForgeFocus(_forgeSlot,ForgeRow.Count);
            ForgeShowDialog(ForgeDialog.Open);
        }else{
            ForgeFocus(_forgeSlot,0);ForgeShowDialog(ForgeDialog.Main);
        }
    }
    void ForgeCompanionToggle(){
        ForgeRemember();_forgeWithBuddy=!_forgeWithBuddy;
        ForgeNotice(_forgeWithBuddy?"已开启射箭陪练，可测试友军强化":"已关闭陪练");
    }
    void ForgeApply(bool deploy){
        bool start=deploy&&mode==Mode.Roster;
        ForgeClose(true);
        if(start)Deploy();
    }
    int ForgeChoiceCount=>_forgeDialog switch{
        ForgeDialog.Main or ForgeDialog.Equip=>_forgeOffers.Count,
        ForgeDialog.Preset=>_forgePlans.Count+1,
        ForgeDialog.Quota=>4,ForgeDialog.Overview=>ForgeRow.Count,
        _=>0
    };
    bool ForgeOptionEnabled(int index)=>_forgeDialog switch{
        ForgeDialog.Main or ForgeDialog.Equip=>!ForgeRow.Contains(_forgeOffers[index].id),
        ForgeDialog.Quota=>ForgeCanOpen(index),
        _=>true
    };
    void ForgeShowDialog(ForgeDialog page){
        _forgeDialog=page;_forgeIndex=0;
        if(page==ForgeDialog.Main||page==ForgeDialog.Equip){
            _forgeOffers.Clear();
            foreach(var v in ForgeCards)
                if(page==ForgeDialog.Main?v.kind==1&&v.IsMain(_forgeHero,_forgeSlot):v.Fits(ForgeRow[0]))_forgeOffers.Add(v);
            if(_forgeOffers.Count==0){
                _forgeDialog=ForgeDialog.None;
                ForgeNotice(page==ForgeDialog.Main?"此技能暂无特殊强化":"当前招式暂无可用的黄孔强化");
                return;
            }
        }else if(page==ForgeDialog.Preset){
            _forgePlans.Clear();
            foreach(var plan in ForgeBuilds)if(plan.hero==_forgeHero)_forgePlans.Add(plan);
        }
        for(int i=0;i<ForgeChoiceCount;i++)if(ForgeOptionEnabled(i)){_forgeIndex=i;break;}
    }
    void ForgeConfirm(){
        if(_forgeDialog==ForgeDialog.Main&&ForgeChoiceCount>0&&!ForgeOptionEnabled(_forgeIndex)){
            ForgeClearSlot();return;
        }
        if(ForgeChoiceCount>0&&!ForgeOptionEnabled(_forgeIndex))return;
        switch(_forgeDialog){
            case ForgeDialog.None:ForgeInspect();return;
            case ForgeDialog.Remove:ForgePut(ForgeBase.id);break;
            case ForgeDialog.Main:
            case ForgeDialog.Equip:
                ForgePut(_forgeOffers[_forgeIndex].id);break;
            case ForgeDialog.Quota:
                if(!ForgeCanOpen(_forgeIndex))return;
                ForgeFocus(_forgeIndex,FEdit.row[_forgeIndex].Count);ForgeShowDialog(ForgeDialog.Open);return;
            case ForgeDialog.Open:
                if(!ForgeReady)return;
                ForgeChooseSlot(_forgeSlot,_forgeHole,true);
                ForgeShowDialog(ForgeDialog.Equip);return;
            case ForgeDialog.Overview:
                ForgeFocus(_forgeSlot,_forgeIndex);
                break;
            case ForgeDialog.Preset:ForgePreset(_forgeIndex==_forgePlans.Count?0:_forgeIndex+1);break;
            case ForgeDialog.Reset:
                ForgeRemember();_forgeDraft[_forgeHero]=DefaultForge(_forgeHero);
                ForgeFocusHero(_forgeHero);ForgeNotice("已重置「"+Titles[_forgeHero]+"」的配置");break;
        }
        _forgeDialog=ForgeDialog.None;
    }

    static readonly KeyCode[] ForgePanelKeys={
        KeyCode.Escape,KeyCode.Return,KeyCode.KeypadEnter,KeyCode.B,KeyCode.H,KeyCode.V,KeyCode.P,
        KeyCode.Tab,KeyCode.Backspace,KeyCode.Delete,KeyCode.Z,KeyCode.Q,KeyCode.E,KeyCode.R,KeyCode.Space,
        KeyCode.LeftArrow,KeyCode.RightArrow,KeyCode.UpArrow,KeyCode.DownArrow,
        KeyCode.Alpha0,KeyCode.Alpha1,KeyCode.Alpha2,KeyCode.Alpha3,KeyCode.Alpha4,KeyCode.Alpha5,
        KeyCode.F6,KeyCode.F7,KeyCode.F8
    };
    bool ForgePanelInput(bool press){
        foreach(var code in ForgePanelKeys)if(Key(code)){ForgePanelKey(code);return true;}
        _forgeRight=Input.GetMouseButtonDown(1);
        if(press||_forgeRight){pendingClick=mode;clickPosition=Input.mousePosition;}
        return true;
    }
    void ForgePanelKey(KeyCode code){
        int number=code-KeyCode.Alpha0;
        int x=code==KeyCode.RightArrow?1:code==KeyCode.LeftArrow?-1:0;
        int y=code==KeyCode.DownArrow?1:code==KeyCode.UpArrow?-1:0;
        if(code==KeyCode.Escape){
            if(_forgeDialog==ForgeDialog.None)ForgeClose(false);
            else _forgeDialog=ForgeDialog.None;
            return;
        }
        if(code==KeyCode.Return||code==KeyCode.KeypadEnter){ForgeConfirm();return;}
        if(_forgeDialog!=ForgeDialog.None){
            if(_forgeDialog==ForgeDialog.Preset&&number>=0&&number<=_forgePlans.Count){
                _forgeIndex=number==0?_forgePlans.Count:number-1;ForgeConfirm();return;
            }
            if(code==KeyCode.H&&_forgeDialog==ForgeDialog.Help)_forgeDialog=ForgeDialog.None;
            int count=ForgeChoiceCount;
            if(count<1)return;
            bool grid=_forgeDialog==ForgeDialog.Equip||_forgeDialog==ForgeDialog.Main||_forgeDialog==ForgeDialog.Preset;
            int delta=code==KeyCode.Tab?1:x+y*(grid?2:1);
            _forgeIndex=(_forgeIndex+delta+count*2)%count;
            return;
        }
        if(number>=1&&number<=3){ForgeFocusHero(number-1);return;}
        if(code>=KeyCode.F6&&code<=KeyCode.F8){ForgeFocusHero(code-KeyCode.F6);return;}
        switch(code){
            case KeyCode.B:ForgeApply(true);break;
            case KeyCode.V:_forgeAcross=!_forgeAcross;break;
            case KeyCode.H:ForgeShowDialog(ForgeDialog.Help);break;
            case KeyCode.P:ForgeShowDialog(ForgeDialog.Preset);break;
            case KeyCode.Alpha0:ForgePreset(0);break;
            case KeyCode.Z:ForgeUndo();break;
            case KeyCode.Delete:case KeyCode.Backspace:ForgeClearSlot();break;
            case KeyCode.Q:ForgeFocus(0,0);break;
            case KeyCode.E:ForgeFocus(1,0);break;
            case KeyCode.R:ForgeFocus(2,0);break;
            case KeyCode.Space:ForgeFocus(3,0);break;
            case KeyCode.Tab:ForgeFocus(_forgeSlot,_forgeHole>=FEdit.MaxHoles(_forgeSlot,_forgeTuning)?0:_forgeHole+1);break;
            default:if(x!=0||y!=0)ForgeFocus(_forgeSlot+(_forgeAcross?y:x),_forgeHole+(_forgeAcross?x:y));break;
        }
    }
}
