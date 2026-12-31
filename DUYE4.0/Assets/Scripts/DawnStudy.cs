using System;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // The workshop runs the expedition's input, moves, effects and hit detection.
    // It has its own transient gear and no voyage, money, save, enemy spawns or night clock.
    bool _dawnSchool,_dawnSentry,_dawnCrowd;
    int _dawnStyle;
    float _dawnNextShot;
    static V DawnYard=>WildFinal-Z*4.3f;
    static readonly string[,] DawnSets={
        {"绯雨","截潮","御阵","重锋"},
        {"飞羽","霜爆","逐光","霜线"},
        {"裂山","落星","双响","守岸"}
    };
    // Slashes separate actions. Within a line, the core always comes first.
    static readonly string[,] DawnStyles={
        {
            "q1 n n q11 q13/e1 e12 e14 t/r2 r21 r22 r23/d1 d11 d13 d14",
            "q2 q21 q22 q23 q24/e2 e21 e22 e23 e24/r1 r11 r12 r13 r14/d2 d21 d22 d23 d24",
            "q3 q31 q32 q33 q34/e3 e31 e32 e33 e34/r3 r31 r32 r33 r34/d3 d31 d32 d33 d34",
            "q4 q41 q42 q43 q44/e1 e11 e13 a c/r1 l r12 r13/d1 d12 l c"
        },{
            "bq1 bq11 bq12 bq13 n/be1 be11 be12 be13 n/br2 br21 br22 t/bd1 bd11 bd12 c",
            "bq2 bq21 bq22 bq23 n/be2 be21 be22 be23 n/br1 br11 br12 a/bd2 bd21 bd22 a",
            "bq3 bq31 bq32 bq33 n/be1 be12 d c/br2 br22 t/bd1 bd11 l",
            "bq1 l bq12 v/be1 c be13 g/br1 br11 a t/bd2 bd21 bd22 c"
        },{
            "hq2 hq21 hq22 hq23 d/he1 he11 he12 he13 a/hr2 hr21 hr22 a/hd1 hd11 hd12 l",
            "hq1 hq11 hq12 a/he2 he21 he22 he23 l/hr1 hr11 hr12 a/hd2 hd21 hd22 a",
            "hq3 hq31 hq32 d/he2 he21 he23 v/hr2 hr21 hr22 d/hd2 hd21 hd22 t",
            "hq1 a hq11 g/he1 he13 he12 c/hr1 hr11 hr12 a/hd2 hd21 hd22 t"
        }
    };
    static readonly string[,] DawnLessons={
        {
            "Q  三道剑气撕裂，触墙或飞至尽头后折返。R  蓄力时可转向。",
            "空格冲刺后可再按一次折返。按 E 架刀，前 0.2 秒反斩更强。",
            "走满 2 米，下一刀环斩。再按 E 收痕。R  布下随身剑阵。",
            "普攻第三刀跳劈，落地时地裂向前延伸。"
        },{
            "按住 Q 或鼠标左键蓄力，松手放箭。R  进入鹰眼。",
            "正中目标触发爆炸。空格前后各留一片减速冰面。",
            "箭在不同目标间折射，试试站在敌群侧面。",
            "空格拉开距离，在两片霜圈外用穿云箭瞄准远处。"
        },{
            "按住 Q 蓄力至满，松手重击。R  连续震地三次。",
            "按 E 飞锤，再按一次 E 追锤落地。空格结束时获得护盾。",
            "点按 Q 连击两锤。E 出手后可再按一次追锤。",
            "用 E 把敌群聚到身边。向队友冲刺加护盾，R 落地治疗。"
        }
    };
    Mode _yardFrom;
    bool _yardFromLog,_yardOldTrial;
    int _yardRecord,_yardDay,_yardHero;
    void DawnStudy(int hero=0){
        if(_inRoom)return;
        _yardFrom=mode;_yardOldTrial=oldTrial;
        _yardFromLog=_portOpen&&_portTab==3&&_portDetailed;
        _yardRecord=_portRecord;_yardDay=_portDay;_yardHero=role;
        role=Clamp(hero,0,2);_overlay=Overlay.None;_portOpen=false;
        StartRun(false,true,true);DawnPreset(role,0);
        WildView(1);DrawFX(0);
    }
    void DawnPreset(int hero,int style){
        DropComparison();
        role=hero;_dawnRehearsal=false;_dawnStyle=style;_dawnCrowd=hero==0?style!=0:hero==2&&style!=1;_dawnSentry=role==0&&(style==1||style==2);
        got.Clear();wh=new WildHero(role);Gear.cash=0;
        InitGrowth();wh.level=15;WildStats();
        Gear.open[0]=Gear.open[1]=Gear.open[2]=Gear.open[3]=4;
        var sample=DawnExample(style);
        Array.Copy(sample.cores,Gear.cores,4);Array.Copy(sample.socket,Gear.socket,16);
        wild.stones.Clear();DawnResetView();DawnStudyReset();
        Tell(DawnLessons[role,style],2,6.2f);
    }
    void DawnStudyReset(){
        while(mob.Count>0)WildRemove(mob[0]);
        ClearThrown();ClearFX();StopBlade();ResetCombat();ResetReward();WildUIReset();
        if(h!=null)h.rig.Dispose();
        focus=DawnYard;h=new Unit(0,DawnYard,role);h.d=Z;h.v=walk=V.zero;
        high=false;mouseAim=hammerHeld=_attackPressed=_repeatTwin=false;
        _rainVolley=null;_queuedTwinManual=false;_dawnNextShot=2.1f;
        clean=false;wildClick=0;shake=flash=flare=hitred=hold=shakeZoom=bufTime=0;
        spirit=100;wh.pots=wh.maxPots;wh.drink=0;
        wh.travelRamp=0;wh.travelBlocked=false;
        kills=chain=best=slashes=0;
        Array.Clear(uses,0,4);Array.Clear(hits,0,4);Array.Clear(amount,0,4);Array.Clear(cd,0,4);
        DawnRefit(true);h.hp=h.max;h.rig.Pose(h,timer);
        if(_dawnCrowd){
            DawnTargetDummy(2,0,3.85f);
            DawnTargetDummy(1,-1.56f,1.68f);
            DawnTargetDummy(1,1.56f,1.68f);
            DawnTargetDummy(3,0,2.04f);
            DawnTargetDummy(1,.28f,-2.2f);
        }else{
            DawnTargetDummy(2,0,7.8f);
            DawnTargetDummy(1,-2.42f,8.35f);
            DawnTargetDummy(1,2.42f,8.35f);
            DawnTargetDummy(3,-8.2f,1.7f);
            DawnTargetDummy(1,8.2f,1.7f);
        }
        Tell("靶位已重置   ·   保留配装，冷却归零，能量充满",2,2);
    }
    Unit DawnTargetDummy(int kind,float dx,float dz){
        var e=Spawn(kind,Reach41(h.p,h.p+Z*dz+X*dx));e.wait=0;e.wildSite=WildEnd;
        e.hp=e.max=500000;e.d=(h.p-e.p).normalized;e.rig.root.gameObject.SetActive(true);
        return e;
    }
    string YardDestination=>_yardFromLog?"航海志":_yardFrom==Mode.Roster?"选角":_yardFrom==Mode.Help?"招式与操作":"主菜单";
    void DawnLeaveStudy(){
        if(!_dawnSchool)return;
        pendingClick=null;DropComparison();
        if(_yardFromLog)role=_yardHero;
        if(_yardFrom==Mode.Roster)OpenRoster(_yardOldTrial);
        else {Menu();if(_yardFrom==Mode.Help)mode=Mode.Help;}
        if(_yardFromLog&&_port.log.Count>0&&PortEntryAllowed){
            _portOpen=true;_portDawn=false;_portTab=3;
            _portRecord=Clamp(_yardRecord,0,_port.log.Count-1);
            _portDay=_yardDay;_portDetailed=true;_portHint="";
            _dawnPicks=false;_dawnLast=null;
        }
    }
    bool DawnStudyKeys(){
        if(mode==Mode.Title||mode==Mode.Roster){
            if(mode==Mode.Roster&&!oldTrial&&!_portOpen&&_overlay==Overlay.None&&Key(KeyCode.F1)){DawnTrain(role);return true;}
            if(!_portOpen&&_overlay==Overlay.None&&Key(KeyCode.F3)){DawnStudy(role);return true;}
            return false;
        }
        if(!_dawnSchool||mode!=Mode.Fight||WildModal)return false;
        if(Key(KeyCode.Escape)){DawnLeaveStudy();return true;}
        for(int i=0;i<3;i++)if(Key(KeyCode.Alpha1+i)){DawnPreset(i,0);return true;}
        if(Key(KeyCode.Z)){DawnSelectAction();return true;}
        if(Key(KeyCode.V)){DawnCompareNext();return true;}
        if(Key(KeyCode.T)){_priorDamage=-1;DawnStudyReset();return true;}
        if(Key(KeyCode.C)){_priorDamage=-1;_dawnCrowd=!_dawnCrowd;DawnStudyReset();Tell(_dawnCrowd?"近身阵  ·  试试环斩或范围技":"远靶阵  ·  试试齐射或突进",2);return true;}
        if(Key(KeyCode.Y)){DawnPreset(role,(_dawnStyle+1)%4);return true;}
        if(Key(KeyCode.H)){
            _dawnSentry=!_dawnSentry;_dawnNextShot=.65f;
            Tell(_dawnSentry?"弩手开始还击  ·  正面架刀或冲刺闪避":"停止还击",2);return true;
        }
        return false;
    }
    void DawnSchoolStep(float dt){
        if(Dist(h.p,WildFinal)>18.75f)h.p=WildFinal+(h.p-WildFinal).normalized*18.7f;
        if(h.hp<h.max*.15f){h.hp=h.max;Play("Heal",.28f);}
        if(!_dawnSentry||mob.Count==0)return;
        _dawnNextShot-=dt;
        if(_dawnNextShot>0)return;
        _dawnNextShot=2.6f;
        var shooter=mob[0];
        jobs.Add(new Job{kind=3,elCaster=shooter,p=shooter.p+Y*.86f,d=(h.p-shooter.p).normalized,delay=4.7f});
        PlayFrom("FoeBolt",shooter.p,.61f,.91f);
        Ring(shooter.p,1.18f,DawnRed,.41f);
    }
    void DawnDummy(Unit e,float dt){
        e.Tick(dt);TickStatus(e,dt);
        if(e.hp<e.max*.1f)e.hp=e.max;
        if(!e.pulling&&h.act!=6&&!(h.act==1&&h.jump&&strikeIndex==0)&&Dist(h.p,e.p)<.85f){
            V away=e.p-h.p;
            e.p=Reach41(e.p,e.p+(away.sqrMagnitude<.0001f?h.d:away.normalized)*dt*3.7f);
        }
        e.d=Dist(h.p,e.p)>.005f?(h.p-e.p).normalized:Z;
    }
    void DawnSchoolUI(){
        WEnemyBars(out _);DrawNumbers();WHealth();DawnHUD();
        WVeil(cx,35,295,88);
        WOneLine("试招场     ·     "+(Gear.stamp>0?"自由配装":_dawnRehearsal?"航海志复现":DawnSets[role,_dawnStyle]),cx-241,12,482,44,25,wWarm,0,true);
        WOneLine("临时配装    离开后清空    ·    Esc 回到"+YardDestination,cx-268,53,536,31,16,wSilver);
        float x=W-293;
        Fade(x-52,14,344,243,A(wBlack,0),A(wBlack,.89f));
        WOneLine("F   免费试装     P   背包",x,20,263,35,18,DawnActive,2,true);
        WOneLine("1 / 2 / 3   切换角色",x,56,263,32,17,wSilver,2);
        WOneLine("Y   换一套配装",x,88,263,32,17,wSilver,2);
        WOneLine("T   重置靶位与冷却",x,120,263,32,17,wSilver,2);
        WOneLine("H   弩手还击   "+(_dawnSentry?"开":"关"),x,152,263,32,17,_dawnSentry?wWarm:wSilver,2);
        WOneLine(_dawnCrowd?"C   切到远靶阵":"C   切到近身阵",x,184,263,32,17,wSilver,2);
        WOneLine("F2   隐藏界面",x,216,263,32,16,DawnMuted,2);
        DrawComparison();
        if(WHasNotice)WMessage(notice,89,18,noticeColor==2?wWarm:wSilver);
    }
}
