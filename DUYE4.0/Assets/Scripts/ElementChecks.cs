using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // The archived loadout mode can only run inside the explicit batch audit.
    bool _elementAudit;
    bool _forgeClassic=>_auditWorld&&_elementAudit;
    // -batchmode -mistbellAudit <folder> -elementCheck. No PlayerPrefs reads or writes.
    void CheckCourtElements()
    {
        bool graphics=SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null;
        void ClickAt(float x,float y,string shot){
            pendingClick=mode;
            clickPosition=new Vector2(x*sc,(H-y)*sc);
            WildShot(shot);
        }
        void Show(string shot){
            if(!graphics)return;
            View(1);h.rig.Pose(h,timer,high?highAge:-1);
            foreach(var e in mob)if(e.wait<=0)e.rig.Pose(e,timer);
            DrawFX(0);WildShot(shot);
        }
        void Tick(int count){
            for(int t=0;t<count&&mode==Mode.Fight;t++)Sim(1/120f);
        }
        Unit Setup(int hero,params int[] slots){
            role=hero;oldTrial=true;
            _elSets[role]=slots;
            StartRun();ElemBeginTrial();
            foreach(var e in mob){e.wait=30;e.cool=30;}
            Unit u=mob[0];u.hp=u.max=10000;u.wait=0;u.p=h.p+X*2;
            h.d=X;h.iframe=0;
            return u;
        }

        var restored=ReadElementSlots(WriteElementSlots(_elKits[1]));
        WildAssert(WriteElementSlots(restored)==WriteElementSlots(_elKits[1])&&
            ReadElementSlots("BBZ!MN")[1]==0&&ReadElementSlots("BBZ!MN")[2]==0,
            "Local slot serialization rejects duplicates and invalid IDs");
        UnityEngine.Random.InitState(81741);
        _elementAudit=true;OpenRoster(true);ChooseRole(2);StageRoster();
        WildAssert(ElementEditable&&ElMask(1)==0,"Only solo court offers empty sockets by default");
        if(graphics){
            WildShot("01-roster");
            ClickAt(RosterLeft+308,cy+372,"02-open");
            WildAssert(_elementPanel,"Roster button opens editor");
            WildShot("03-editor");
            float x=cx-629,y=cy-377;
            ClickAt(x+780,y+192,"04-fire");
            ClickAt(x+780,y+390,"05-mist");
            WildAssert(_elDraft[2]==ElFire&&_elDraft[3]==ElPoison,"Click fire and poison into E");
            WildShot("06-pair");
            ClickAt(x+1024,y+686,"07-apply");
            ClickAt(W-RosterLeft-166,cy+370,"08-deploy");
        }else{
            ElemOpen();ElemPreset(0);ElemClose(true);Deploy();
        }
        WildAssert(_elementTrial&&_elementsActive&&!practice&&wild==null&&got.Count==0&&spirit==0,"Deploy preserves normal start");
        Tick(60);
        var target=Nearest(h.p);
        V aim=target.p;
        ApplyCombat(new CombatInput{keys=CombatInput.Skill,pressed=CombatInput.Skill,point=aim});
        Tick(100);
        WildAssert(_elementStats.events[1]==0,"Hammer sweeps do not place fields");
        Tick(98);
        WildAssert(_elementStats.events[1]==1&&_elementStats.zcasts[1]==1,"Hammer slam places one field");
        Tick(85);
        Show("09-fire-zone");
        ElemOpen();_elCursor=2;ElemPut(ElPoison);ElemClose(true);
        WildAssert(_elActions.Count>0&&_elementStats.zcasts[1]==1,"Socket order does not reset the field");
        float hp=h.hp,time=timer,energy=spirit,cool=cd[1];
        ElemOpen();ElemPreset(2);ElemClose(false);
        WildAssert(ElMask(1)==((1<<ElFire)|(1<<ElPoison))&&_elActions.Count>0,"Cancel preserves active effects");
        ElemOpen();ElemPreset(2);ElemClose(true);
        WildAssert(timer==time&&h.hp==hp&&cd[1]==cool&&spirit==energy&&_elActions.Count==0&&_elMarks.Count==0,
            "Changing slots clears old effects without restoring resources");
        ElemAnchor(1,h.p);
        WildAssert(_elementStats.events[1]==0,"Cannot apply new elements to an old cast");
        Show("10-swap");
        Pause();WildShot("11-pause");
        OpenRoster(true);ChooseRole(1);
        WildAssert(ElMask(1)==0,"Heroes keep separate loadouts");
        ChooseRole(2);Deploy();
        WildAssert(ElMask(1)==((1<<ElLightning)|(1<<ElCrystal))&&_elementStats.total==0,"Redeploy retains loadout and resets statistics");
        EnterPractice(2);
        WildAssert(!_elementsActive&&!_elementTrial&&!ElementEditable,"Training does not inherit trial sockets");
        Menu();OpenRoster(false);
        WildAssert(!ElementEditable&&!_elementTrial,"Expedition roster has no element editor");

        var enemy=Setup(2,0,0,ElFire,ElPoison,0,0);
        enemy.p=h.p+X*9;
        uses[1]++;ElemAnchor(1,h.p);ElemAnchor(1,h.p);
        enemy.p=h.p+X;timer+=.3f;ElemStep(.3f);
        WildAssert(_elementStats.enter==1&&_elementStats.late==1&&ElementMarkFor(enemy).burn>timer,"Late mist entrant catches fire");
        enemy.p=h.p+X*9;timer+=.6f;ElemStep(.6f);
        WildAssert(_elementStats.fire>0&&_elementStats.zcasts[1]==1,"Burn follows the target without creating another field");
        enemy=Setup(2,0,0,ElPoison,ElFire,0,0);
        WildAssert(Grant(IndexOfReward("H06")),"H06 can be combined with elements");
        mouseWorld=h.p+X*5;BeginArt(5);Tick(55);
        WildAssert(hammerState==2&&_elementStats.zcasts[1]==1&&Dist(_elActions[0].at,hammerAt)<.01f,"Flying hammer anchors at landing");
        Queue(5);Tick(55);
        WildAssert(hammerState==0&&_elementStats.zcasts[1]==1,"Catching the hammer does not retrigger the field");

        enemy=Setup(1,0,0,0,0,ElCrystal,ElWater);
        spirit=100;CastUltimate();
        WildAssert(high&&_elBowReady&&_elementStats.events[2]==0,"Glacier waits for contact");
        var shot=new Volley{elSerial=++uses[0]};
        Direct(enemy,0,40,0,volley:shot);Direct(enemy,0,40,0,volley:shot);
        WildAssert(_elementStats.mark==1&&_elementStats.shatter==0&&_elementStats.events[2]==1,"One volley cannot shatter its own crystal");
        Direct(enemy,0,40,0,volley:new Volley{elSerial=++uses[0]});
        WildAssert(_elementStats.shatter==1,"Next independent shot breaks the crystal");
        EndHigh();walk=X;Tick(20);
        WildAssert(_elementStats.flow==1&&MoveSpeed()>S("MS"),"Water activates on movement after leaving the glacier");

        enemy=Setup(0,0,0,0,0,ElLight,ElWater);
        spirit=100;CastUltimate();Tick(105);
        WildAssert(h.act==6&&_elShield==0,"Invulnerable slash delays light");
        Tick(205);
        WildAssert(_elementStats.guard==1&&_elShieldEnd>timer&&_elCharge>timer,"Shield is granted on recovery");
        h.iframe=0;hp=h.hp;
        EnemyHit(0,5,enemy.p,enemy);
        WildAssert(_elementStats.absorbed>0&&hp==h.hp&&_elWound==0,"Light absorbs before blood records a wound");

        enemy=Setup(0,ElBlood,ElShadow,ElIce,ElAcid,ElWind,ElRock);
        uses[1]++;Direct(enemy,1,10,0);
        WildAssert(ElemSlow(enemy)<1&&ElemWeaken(enemy,20)<20,"Ice slows and acid weakens");
        hp=h.hp;EnemyHit(0,20,enemy.p,enemy);
        float wounded=h.hp;
        uses[0]++;Direct(enemy,0,10,0);Direct(enemy,0,10,0);
        WildAssert(_elementStats.heal==1&&wounded<h.hp&&h.hp<hp,"Only one recovery per wound");
        timer+=2;ElemStep(.01f);
        WildAssert(_elementStats.turn==1,"Shadow strikes after a gap");
        uses[2]++;ElemAnchor(2,h.p);
        timer+=1;ElemStep(.01f);
        WildAssert(_elementStats.pull==1&&_elementStats.shock==1,"Wind and rock resolve at one anchor");
        int total=_elementStats.total;
        ElemNextWave();
        WildAssert(_elementsActive&&_elMarks.Count==0&&_elActions.Count==0&&_elementStats.total==total,"Wave change drops transients and retains totals");
        enemy=Setup(1,ElLightning,ElPoison,0,0,0,0);
        var volley=new Volley{elSerial=++uses[0]};
        Direct(enemy,0,10,0,volley:volley);Direct(enemy,0,10,0,volley:volley);
        WildAssert(_elementStats.bolt==1&&_elementStats.zcasts[0]==1,"Grouped arrows share one discharge and one field");
        ElemOpen();ElemPreset(1);ElemClose(true);
        Direct(enemy,0,10,0,volley:volley);
        WildAssert(_elementStats.events[0]==0&&ElemSlow(enemy)==1,"Pre-swap volley cannot apply the new sockets");
        ElemOpen();System.Array.Clear(_elDraft,0,6);ElemClose(true);
        WildAssert(_elementTrial&&!_elementsActive&&ElementEditable,"Empty loadout keeps the editor available");
        Menu();
        WildAssert(!_elementTrial&&!_elementPanel&&!_elementsActive,"Exit resets trial mode");
        Debug.Log("ELEMENT_PASS");
    }
}
