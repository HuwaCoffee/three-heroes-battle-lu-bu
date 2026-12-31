using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

public partial class Ash
{
    readonly ForgeBoard[] _forgeDraft=new ForgeBoard[3];
    readonly List<(ForgeBoard board,bool buddy)> _forgeUndo=new();
    int _forgeHero,_forgeSlot,_forgeHole;
    bool _forgeAcross,_forgeWithBuddy,_forgeRight,_forgePrefsRead;
    string _forgeNotice;
    float _forgeNoticeEnd;
    void ForgeNotice(string message){
        _forgeNotice=message;_forgeNoticeEnd=Time.unscaledTime+2.8f;
    }
    ForgeBoard FEdit=>_forgeDraft[_forgeHero];
    static readonly string[] ForgeActionsText={"普攻","技能","大招","冲刺"};
    Rect ForgeToggle=>new(27,got.Count==0?144:192,242,45);
    bool ForgeRoster(float x,float y,float width){
        if(Btn(_forgeClassic?"元素配装   B":"技能强化   B",x,y,216,false,56)){
            if(_forgeClassic)ElemOpen();else ForgeOpen();
            return true;
        }
        if(Soft(_forgeClassic?"切回技能强化":"旧版元素",x+228,y,133,56)){
            _forgeClassic=!_forgeClassic;return true;
        }
        if(width>500)T(_forgeClassic?"旧版试炼":"自由试配",x+368,y,width-368,56,18,_forgeClassic?fog:jade,1);
        return false;
    }
    void ForgeOpen(){
        if(_inRoom||practice||wild!=null||_forgeClassic||!(ElementRoster||_forgeActive)||_forgeActive&&finale>0)return;
        ForgePreferences();
        _forgePanel=true;_forgeWithBuddy=_forgeBuddy;_forgeUndo.Clear();_forgeRight=false;
        for(int i=0;i<3;i++)_forgeDraft[i]=SavedForge(i).Copy();
        ForgeFocusHero(role);
        ElemReleaseInput();
    }
    void ForgeFocusHero(int hero){
        _forgeHero=hero;_forgeSlot=0;_forgeHole=0;
        _forgeDialog=ForgeDialog.None;_forgeNotice=null;
    }
    void ForgeClose(bool save){
        _forgePanel=false;_forgeRight=false;_forgeDialog=ForgeDialog.None;ElemReleaseInput();
        if(!save)return;
        for(int i=0;i<3;i++){
            _forgeSaved[i]=_forgeDraft[i];
            if(!Application.isBatchMode)PlayerPrefs.SetString(ForgeKey+i,_forgeSaved[i].Code());
        }
        if(!Application.isBatchMode){
            PlayerPrefs.SetInt(ForgeKey+"across",_forgeAcross?1:0);
            PlayerPrefs.SetInt(ForgeKey+"companion",_forgeWithBuddy?1:0);
            PlayerPrefs.Save();
        }
        _forgeBuddy=_forgeWithBuddy;
        if(mode==Mode.Roster)ChooseRole(_forgeHero);
        else ForgeRebind(_forgeHero);
    }
    void ForgeRemember(){
        if(_forgeUndo.Count==50)_forgeUndo.RemoveAt(0);
        _forgeUndo.Add((FEdit.Copy(),_forgeWithBuddy));
    }
    void ForgeUndo(){
        int n=_forgeUndo.Count-1;if(n<0)return;
        var step=_forgeUndo[n];_forgeUndo.RemoveAt(n);
        _forgeDraft[step.board.hero]=step.board;_forgeWithBuddy=step.buddy;
        ForgeFocusHero(step.board.hero);ForgeNotice("已撤销上一步");
    }
    void ForgePreset(int n){
        if(n<0)return;
        int i=0;ForgePlan plan=null;
        if(n>0){
            foreach(var p in ForgeBuilds)if(p.hero==_forgeHero&&++i==n){plan=p;break;}
            if(plan==null)return;
        }
        ForgeRemember();
        if(plan==null){
            var plain=new ForgeBoard(_forgeHero);
            foreach(var item in ForgeCards)if(item.kind==0&&(item.hero==_forgeHero||item.hero==-1)){
                plain.row[item.slot].Add(item.id);
                for(int j=1;j<FEdit.row[item.slot].Count;j++)plain.row[item.slot].Add("");
            }
            _forgeDraft[_forgeHero]=plain;
        }else{
            _forgeDraft[_forgeHero]=ForgeBoard.Read(_forgeHero,plan.code,_forgeTuning);
            if(FEdit.Has(1,"JE2A")||FEdit.Has(2,"HR1B"))_forgeWithBuddy=true;
        }
        _forgeSlot=_forgeHero==0?2:_forgeHero==1?0:1;_forgeHole=0;
        ForgeNotice(plan==null?"已恢复原招，保留已开孔位":"已使用「"+plan.title+"」");
    }
    void ForgeChooseSlot(int s,int k,bool open=false){
        _forgeSlot=Clamp(s,0,3);var row=FEdit.row[_forgeSlot];
        if(open&&k>=row.Count&&row.Count<=FEdit.MaxHoles(_forgeSlot,_forgeTuning)){
            ForgeRemember();row.Add("");k=row.Count-1;
            ForgeNotice("孔位已开启，可先留空");
        }
        _forgeHole=Clamp(k,0,row.Count-1);
    }
    void ForgePut(string id){
        var r=FEdit.row[_forgeSlot];
        if(_forgeHole<0||_forgeHole>=r.Count)return;
        if(r[_forgeHole]==id)return;
        string prior=r[_forgeHole];
        ForgeRemember();var prev=_forgeUndo[_forgeUndo.Count-1].board;
        if(!FEdit.Put(_forgeSlot,_forgeHole,id)){_forgeUndo.RemoveAt(_forgeUndo.Count-1);return;}
        string returns="";
        for(int i=1;i<r.Count;i++){
            var old=prev.row[_forgeSlot][i];
            if(old!=""&&r[i]==""&&i!=_forgeHole)returns+=(returns==""?"":"、")+FName(old);
        }
        ForgeNotice(returns!=""?"已退回 "+returns+"，孔位保留":id==""||id==ForgeBase.id?"已卸下 "+FName(prior):ForgeBase.name+" 已装入 "+FName(id));
        if(FItem(id)?.AllyOnly==true&&!_forgeWithBuddy){
            _forgeWithBuddy=true;ForgeNotice("已开启陪练同伴，可观察对友军的效果");
        }
    }
    void ForgeClearSlot(){
        if(_forgeHole<0)return;
        if(_forgeHole==0){
            if(FEdit.Special(_forgeSlot)!="")ForgeShowDialog(ForgeDialog.Remove);
        }else ForgePut("");
    }
    void ForgeRefund(){
        var row=FEdit.row[_forgeSlot];
        if(_forgeHole<=0||_forgeHole>=row.Count||row.Count<=(_forgeSlot<2?2:1))return;
        ForgeRemember();row.RemoveAt(_forgeHole);_forgeHole=Max(0,_forgeHole-1);
        ForgeNotice("已退回此孔，可随时重新开启");
    }
    bool ForgeInput(){
        if(_inRoom||_overlay!=Overlay.None||wild!=null||practice||_forgeClassic)return false;
        if(!ElementRoster&&!(_forgeActive&&finale<=0&&(mode==Mode.Fight||mode==Mode.Pause)))return false;
        bool press=Input.GetMouseButtonDown(0);
        if(!_forgePanel){
            if(mode==Mode.Fight&&Key(KeyCode.Y)){ForgeCycleHealth();return true;}
            if(Key(KeyCode.B)||(mode==Mode.Fight&&!clean&&press&&sc>0&&ForgeToggle.Contains(
                new Vector2(Input.mousePosition.x/sc,H-Input.mousePosition.y/sc)))){
                ForgeOpen();return true;
            }
            if(mode==Mode.Fight&&Key(KeyCode.T)&&h.act!=6&&!high){
                Gain(100);Tell("试配   ·   大招能量已满",2,.8f);return true;
            }
            return false;
        }
        return ForgePanelInput(press);
    }
}
