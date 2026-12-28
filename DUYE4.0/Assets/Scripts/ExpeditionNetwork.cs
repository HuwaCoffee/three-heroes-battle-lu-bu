using System;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    sealed partial class Party
    {
        internal const int WorldSlots=32;
        internal bool Expedition {get;private set;}
        byte _spawnId;

        internal void SetExpedition(bool active)
        {
            if(Expedition==active)return;
            Expedition=active;
            Foes=new Body[active?WorldSlots:MaxFoes];
            for(int i=0;i<Foes.Length;i++)Foes[i]=new Body();
            foreach(var p in Players)p.Ready=false;
        }

        // No trial batch number in the overworld. Give a reused slot a new identity
        // even when two enemies of the same type spawn in one camp between packets.
        internal Unit PlaceFoe(int kind,V at,int hp,int site)
        {
            int i=Array.FindIndex(Foes,e=>!e.Active);
            if(i<0)return null;
            for(int id=0;id<Players.Length;id++)world._ailments[id,i]=new Ailments();
            var u=world.AddFoe(i,kind,at);
            u.hp=u.max=hp;u.wildSite=site;
            Foes[i]=new Body{Active=true,Kind=kind,Group=++_spawnId,unit=u};
            if(kind==4)world.SyncTeam();
            return u;
        }

        internal void ResetRescue()
        {
            Array.Clear(_rescueHeld,0,_rescueHeld.Length);
            foreach(var p in Players){
                p.Rescue=0;p.Rescued=false;p.Down=false;
            }
        }
    }

    Unit TeamSpawn(int kind,V at,int hp,int group=0)=>_party.PlaceFoe(kind,at,hp,group);

    // Retreating, unloading or closing a camp must not trigger a kill or a drop.
    void TeamDespawn(Unit u)
    {
        if(u==null||_hostiles[u.foeIndex]!=u)return;
        int i=u.foeIndex;
        _party.Foes[i]=new Party.Body();
        _hostiles[i]=null;mob.Remove(u);u.rig.Dispose();
        if(u==boss){boss=null;SyncTeam();}
    }

    void TeamClearFoes()
    {
        DisposeFoes();
        for(int i=0;i<_party.Foes.Length;i++)_party.Foes[i]=new Party.Body();
        jobs.Clear();SyncTeam();
    }

    void TeamResetRescue()=>_party.ResetRescue();

    void TeamEnd(bool won)
    {
        if(_party.Stage!=Party.Fight)return;
        _party.Stage=won?Party.Won:Party.Lost;
        jobs.Clear();pendingClick=null;_pick=0;
    }

    void ExpeditionSelector()
    {
        float x=RosterLeft+216,y=cy+350;
        string name=_party.Expedition?"雾钟远征":"六波试炼";
        if(!_link.Host){T("模式    "+name,x,y,315,56,21,ochre,1);return;}
        if(!Btn(name+"    切换模式",x,y,300,false,56))return;
        _party.SetExpedition(!_party.Expedition);
        _snapshotAt=0;
        CoopNote("已切换模式，请队员重新准备",2.5f);
    }

    void TeamSummary()
    {
        if(_reviewTrail){WildTrailReport();return;}
        Box(0,0,W,H,A(shadow,.78f));
        Sheet(cx-502,cy-377,1004,754,brass);
        Caption(_party.Stage==Party.Won?"长夜已尽":"雾钟沉寂",cy-358);
        int cleared=0,seconds=(int)wild.elapsed;
        for(int i=1;i<Isles.Length;i++)if(HasWildBit(wild.done|wild.raids,i))cleared++;
        Mid($"远征  {seconds/60:00}∶{seconds%60:00}      攻克  {cleared} 处      全队击破  {_party.Kills}",cy-268,21,paper);
        for(int i=0;i<3;i++){
            var p=_party.Players[i];if(!p.Active)continue;
            float x=cx-456+304*i;
            T((i==MySeat?"我  ":"P"+(i+1)+"  ")+Titles[p.Kind]+"   Lv."+p.fighter.wh.level,x,cy-213,304,40,23,Accents[p.Kind],0,true);
            T(p.Damage+" 伤害",x,cy-173,304,33,19,ivory);
        }
        Ornament(cx,cy-116,872,brass);
        Mid($"我的强化      武器 {hammerCount}      赐福 {godCount}      锻体 {wh.spent}",cy-101,20,ochre);
        for(int i=0;i<got.Count&&i<28;i++){
            float x=cx-438+i%4*221,y=cy-41+i/4*42;
            T(RewardName(got[i]),x,y,214,36,19,WGiftTint(got[i]));
        }
        if(Btn("返回主菜单",cx-444,cy+288,280)){
            if(_link.Host&&_party.Count>1)_overlay=Overlay.LeaveRoom;else CoopLeave("",true);
            return;
        }
        if(Btn("远征足迹",cx-140,cy+288,280)){_reviewTrail=true;return;}
        if(_link.Host){if(Btn("再度出征   Enter",cx+164,cy+288,280,true))Regroup();}
        else T("等待房主返回备战",cx+164,cy+288,280,56,21,ivory);
    }
}
