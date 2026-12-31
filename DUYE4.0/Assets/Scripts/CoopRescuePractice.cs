using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // F5 uses the normal three seats and 60 Hz host step, with no network or enemies.
    bool _rescuePractice,_assist,_bothDown;
    int _casualty,_assistKeys,_standUp;

    bool _rescueBaseline;
    void OpenRescuePractice(bool baseline=false)
    {
        CoopOpen(true);_rescuePractice=true;_rescueBaseline=baseline;_link=CoopLink.JourneyHost();
        _party=new Party(this);
        for(int i=0;i<3;i++)_party.Occupy(i,true);
        ResetRescuePractice(0);
    }

    void ResetRescuePractice(int hero,bool watch=false,bool both=false)
    {
        _bothDown=both;
        _casualty=watch?0:1;_assist=false;_assistKeys=_standUp=0;
        _stepBank=0;_tipUntil=0;_pick=0;
        var m=_party;
        m.Players[0].Kind=hero;m.Players[1].Kind=hero==1?0:1;
        m.Begin(market:!_rescueBaseline);
        h.p=watch?V.zero:-X*(role==1?7:1.9f);h.d=X;
        _fighters[1].h.p=watch?-X*6:V.zero;
        _fighters[2].h.p=X*(watch?4:1.9f);_fighters[2].h.d=-X;
        spirit=watch?0:100;
        var c=_fighters[_casualty];
        if(both){
            h.p=V.zero;c.h.p=-X*4;c.h.d=X;c.h.hp=0;
            _fighters[2].h.p=X*4;_fighters[2].h.hp=0;
        }else if(watch){c.h.iframe=0;c.h.hp=1;c.Hurt(10,c.h.p-Z);}
        else c.h.hp=0;
        m.Step();_cues.Clear();CoopPose(1f/60);
    }

    void RepeatCasualty()
    {
        if(_standUp==0)return;
        var target=_party.Players[_casualty];
        _assistKeys=_standUp=0;
        _assist=false;
        // Preserve this seat's actual recovery history, including time spent alive.
        target.unit.iframe=0;target.unit.hp=0;
        if(_bothDown){_fighters[2].h.iframe=0;_fighters[2].h.hp=0;}
        if(_casualty!=0){
            StopBlade();h.act=0;h.dash=0;cd[1]=cd[3]=0;spirit=100;
        }
        _party.Step();_cues.Clear();
    }

    void UpdateRescuePractice(float dt)
    {
        if(auto||!Application.isFocused)return;
        if(Input.GetMouseButtonDown(0)){pendingClick=mode;clickPosition=Input.mousePosition;}
        if(Key(KeyCode.Escape)&&!WildModal){CoopLeave("",true);return;}
        bool panel=WildModal;
        int command=CourtInput();
        if(command!=0)_party.CourtCommand(0,command);
        if(panel||WildModal){
            _awaitUp=true;DawnLandings(Market,dt);_cues.Clear();CoopPose(0);return;
        }
        if(Key(KeyCode.F11))FullScreen();
        if(Key(KeyCode.M))ToggleMute();
        for(int i=0;i<3;i++)if(Key(KeyCode.Alpha1+i)){ResetRescuePractice(i,_casualty==0,_bothDown);return;}
        if(Key(KeyCode.T)){ResetRescuePractice(role);return;}
        if(Key(KeyCode.Y)){ResetRescuePractice(role,true);return;}
        if(Key(KeyCode.B)){ResetRescuePractice(role,both:true);return;}
        if(Key(KeyCode.N))RepeatCasualty();
        if(Key(KeyCode.V)&&_standUp==0&&!_bothDown)_assist=!_assist;
        if(!Input.GetMouseButton(0))_awaitUp=false;
        CoopInput(SampleCombat(!_awaitUp&&Input.GetMouseButton(0),!_awaitUp&&Input.GetMouseButtonDown(0)));
        _stepBank+=dt;
        while(_stepBank>=1f/60){StepRescuePractice();_stepBank-=1f/60;}
        CoopPose(dt);
    }

    void StepRescuePractice()
    {
        var m=_party;var fallen=m.Players[_casualty];
        bool join=fallen.CanRescue&&_assist;
        int keys=0;
        if(_bothDown){
            // The pair close ranks using exactly the same inputs as human casualties.
            int left=fallen.CanRescue&&fallen.P.x< -1.4f?2:0;
            m.Input(1,new CombatInput{keys=left},0,m.Wave,m.Cycle);
            if(m.Players[2].CanRescue&&m.Players[2].P.x>1.4f)keys=1;
        }else if(join){
            V delta=fallen.P-_fighters[2].h.p;
            if(delta.magnitude>1.8f){
                if(delta.x<-.45f)keys|=1;if(delta.x>.45f)keys|=2;
                if(delta.z>.45f)keys|=4;if(delta.z<-.45f)keys|=8;
            }else keys=RescueAttackKeys(_fighters[2],m.Tick);
        }
        m.Input(2,new CombatInput{keys=keys,pressed=keys&~_assistKeys,point=fallen.P},0,m.Wave,m.Cycle);
        _assistKeys=keys;
        m.Step();_cues.Clear();
        if(_standUp==0&&fallen.Hp>0&&(!_bothDown||m.Players[2].Hp>0)){
            _standUp=m.FightTicks;
            if(InCourt&&_casualty!=0&&_courtMarket.paid<DB.courtTeam.Length){
                int award=DB.courtTeam[_courtMarket.paid++];
                Gear.cash+=award;Gear.earned+=award;
                WildXP(Max(0,Min(15,_courtMarket.paid*3)-wh.level)*100);
                Play("CoinPay",.43f,1.2f);
                Tell("救援赏金  +"+award+" C    ·    P 配装    K 锻体",2,2.5f);
            }
        }
    }

    void RescuePracticeHUD()
    {
        Fade(cx-310,0,620,121,A(shadow,.93f),A(shadow,0),true);
        var p=_party.Players[_casualty];
        Mid("救援练习",17,25,ivory,true);
        string hint=_standUp>0?"救援成功":
            _bothDown?(p.Hp>0||_party.Players[2].Hp>0?"还有一名队友":role==0?"等两人爬近，按 E 同时救援":"尝试同时救起两人"):
            _casualty==0?(_assist?"WASD  爬行":"WASD  爬行     V  呼叫队友"):
            role==0?"瞄准队友，左键挥刀":role==1?"瞄准队友，左键蓄力后松开":"瞄准队友，按住左键挥锤";
        Mid(hint,59,20,_standUp>0?gold:paper);
        float x=W-306;
        Fade(x,22,285,199,A(shadow,.85f),A(shadow,.52f));
        T("1 主宰     2 游侠     3 辰星",x+16,30,253,32,18,ivory,1);
        T(_standUp>0?"N   再倒一次":_bothDown?"B   重试双人救援":"V   队友协助    "+(_assist?"已开启":"已关闭"),x+16,66,253,32,18,_assist&&_standUp==0?jade:paper,1);
        T("Y   自己倒地      B   两人倒地",x+16,102,253,32,18,ivory,1);
        T("T   重开练习      P   配装",x+16,138,253,32,18,ivory,1);
        T("Esc   返回主菜单",x+16,174,253,32,18,brass,1);
    }
}
