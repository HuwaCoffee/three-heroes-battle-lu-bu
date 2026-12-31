using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // -batchmode -wildBalance. Three local seats pass their inputs into the same
    // authoritative 60 Hz loop. Only travel and idle day timers are skipped.
    IEnumerator MeasureParty()
    {
        yield return null;
        try{
            UnityEngine.Random.InitState(81741);
            muted=true;Menu();CoopOpen();_link=new CoopLink{Seat=0};
            var m=_party=new Party(this);m.SetExpedition(true);
            for(int i=0;i<3;i++)m.Occupy(i,true);
            m.Begin();
            foreach(var c in _fighters)c.MeasureChoose();
            MeasureRoute(m);
            Debug.Log("COOP_BALANCE end="+m.Stage+" kills="+m.Kills);
            CoopLeave("",true);Application.Quit();
        }catch(Exception ex){Debug.LogException(ex);Application.Quit(12);}
    }
    void MeasureChoose()
    {
        if(_portMeasure&&wh.source!=-1&&PortCanFlip(wh.source)&&!wh.port.back)PortFlip();
        var wish=new[]{"J01","J02","R05","R01","R02","H01","H04","D04","W10","L01","L02","W01","W02","W08","F02","G02","HP","ATK","AS","DR"};
        while(wh.source!=-1&&_options.Count!=0){
            int choice=0,best=int.MaxValue;
            for(int i=0;i<_options.Count;i++){
                int n=_options[i],rank=Array.IndexOf(wish,n<catalog.Length?catalog[n].id:stats[n-catalog.Length].id);
                if(rank>=0&&rank<best){best=rank;choice=i;}
            }
            int prev=got.Count;WildChoose(choice);
            if(got.Count==prev)throw new InvalidOperationException("Could not select a legal option");
        }
    }
    void MeasureRoute(Party m)
    {
        void Gather(V p){
            for(int i=0;i<3;i++)_fighters[i].h.p=WildBound(p+X*(i-1)*1.8f);
            wild.sweep=0;
        }
        void Rest(int id){
            Gather(Isles[id].p);
            foreach(var c in _fighters)if(c.h.hp>0){
                c.WildInteract();c.MeasureChoose();
                while(c.wh.spent<c.wh.level/3){
                    int old=c.wh.spent;c.WildInteract();c.MeasureChoose();if(old==c.wh.spent)break;
                }
            }
        }
        bool Fight(int id){
            if(id<32){Gather(Isles[id].p-Z*5);m.Step();}
            var lead=mob.Find(e=>e.wildLead&&e.wildSite==id);
            if(lead==null)throw new InvalidOperationException("Missing leader "+id);
            int start=m.FightTicks,falls=0,drinks=0,level=wh.level;
            int[] prior={0,0,0},before=new int[3];
            for(int i=0;i<3;i++)before[i]=m.Players[i].Damage;
            float minimum=1;
            while(m.Stage==Party.Fight&&lead.hp>0&&m.FightTicks-start<60*420){
                for(int i=0;i<3;i++){
                    var c=_fighters[i];
                    if(c.h.hp<=0)continue;
                    minimum=Min(minimum,c.h.hp/c.h.max);
                    if(c.h.hp<c.h.max*.52f&&c.wh.pots>0&&c.wh.drink<=0){WildCommand(i,2,V.zero);drinks++;}
                    var request=MeasureInput(c,lead);
                    // A dodge can cancel the draw before any cooldown starts. A fresh
                    // press is required to begin the next E instead of holding forever.
                    if(c.h.act==0&&(prior[i]&CombatInput.Skill)!=0)request.keys&=~CombatInput.Skill;
                    request.pressed=request.keys&~prior[i];prior[i]=request.keys;
                    m.Input(i,request,0,m.Wave,m.Cycle);
                }
                bool a=h.hp>0,b=_fighters[1].h.hp>0,d=_fighters[2].h.hp>0;
                m.Step();
                if(a&&h.hp<=0)falls++;
                if(b&&_fighters[1].h.hp<=0)falls++;
                if(d&&_fighters[2].h.hp<=0)falls++;
                fx.Clear();nums.Clear();_cues.Clear();
            }
            Debug.Log($"COOP_TTK site={id} hp={lead.max} level={level} seconds={(m.FightTicks-start)/60f:F2} remaining={lead.hp} falls={falls} drinks={drinks} minHP={minimum:P0} damage={m.Players[0].Damage-before[0]}/{m.Players[1].Damage-before[1]}/{m.Players[2].Damage-before[2]}");
            if(lead.hp>0||m.Stage==Party.Lost)return false;
            foreach(var p in m.Players)p.Input=default;
            m.Step();
            if(id==WildEnd)return true;
            // Give surviving players time to walk up and revive a fallen teammate
            // before taking the group to the next location.
            for(int t=0;t<700&&Array.Exists(m.Players,p=>p.Hp==0)&&m.Stage==Party.Fight;t++){
                for(int i=0;i<3;i++)if(m.Players[i].Hp>0){
                    var help=MeasureInput(_fighters[i],lead);
                    help.pressed=help.keys&~prior[i];prior[i]=help.keys;
                    m.Input(i,help,0,m.Wave,m.Cycle);
                }
                m.Step();
            }
            foreach(var p in m.Players)p.Input=default;
            Gather(wild.drops[id]);
            foreach(var c in _fighters)if(c.h.hp>0){c.WildInteract();c.MeasureChoose();}
            // Finish real casts and any knockback at the old camp. Moving a hero
            // midway through Skyfall would pull them back to the previous target.
            if(id<32)for(int n=0;n<5*60&&m.Stage==Party.Fight;n++){
                m.Step();fx.Clear();nums.Clear();_cues.Clear();
            }
            return true;
        }
        void EndDay(){
            wild.reveal=true;Rest(wild.guard);
            foreach(var c in _fighters)Debug.Log($"COOP_BUILD {c.role} Lv={c.wh.level} "+string.Join("/",c.got.ConvertAll(c.RewardName)));
            wild.left=.001f;m.Step();
        }
        foreach(int site in new[]{1,3,4,13,11,9,8,17}){
            if(site==3)Rest(2);
            if(site==9)Rest(14);
            if(!Fight(site))return;
        }
        EndDay();if(!Fight(WildFirst))return;
        for(int i=1;i<32;i++)if(IsRaid(i)&&!Fight(i))return;
        Rest(14);
        foreach(int i in new[]{19,20,28,26}){
            if(i==26)Rest(23);
            if(!Fight(i))return;
        }
        EndDay();if(!Fight(WildSecond))return;
        EndDay();Fight(WildEnd);
    }
    // Exercise normal press/release edges and target selection in the journey and wire checks.
    static int RescueAttackKeys(Ash c,int tick)
    {
        if(c.h.dash>0)return 0;
        // Charged hammer needs a fresh press after every recovery. Re-pressing
        // during the first half of the swing loses the edge and cannot auto-repeat.
        bool held=c.role==1?(c.Drawing?c.h.phase<1:c.h.act==0):
            c.role==2?!c.Has("H03")||c.h.act==0||c.h.act==2&&c.h.phase<1:
            c.DawnAutoBlade||tick%6<3;
        return held?CombatInput.LeftMouse:0;
    }
    CombatInput MeasureInput(Ash c,Unit lead)
    {
        var self=c.h;
        int keys=0;
        V destination=lead.p;
        bool rescue=false;
        foreach(var ally in _fighters)if(ally.h.hp<=0){
            destination=ally.h.p;rescue=true;break;
        }
        V delta=destination-self.p;
        float reach=rescue?(c.role==1?4f:1.55f):c.role==1?3.8f:1.7f;
        if(wild!=null&&WildBlocked(self.p,destination)){
            // A blocked rescue and a shot into cover both need a new angle.
            var steer=WildApproach(self.p,destination);
            int walk=(steer.x<-.38f?1:steer.x>.38f?2:0)|(steer.z>.38f?4:steer.z<-.38f?8:0);
            return new CombatInput{point=destination,keys=walk};
        }
        bool danger=false;
        foreach(var e in mob){
            float left=(ImpactTime(e)-e.phase)*e.duration;
            if(e.kind>=3&&e.act!=0&&!e.fired&&left>.01f&&left<.2f&&Dist(e.move==1||e.move==2?e.target:e.p,self.p)<ImpactRadius(e)+.3f)danger=true;
        }
        foreach(var j in jobs)if(j.kind==4&&j.delay<.18f&&Dist(j.p,self.p)<j.r+.2f)danger=true;
        if(!rescue&&danger&&c.cd[3]<=0&&c.zone==null&&self.iframe<.1f){
            keys|=CombatInput.Roll;
            delta=(Z*delta.x-X*delta.z).normalized*9;
        }
        if(delta.magnitude>reach){
            if(delta.x<-.5f)keys|=1;if(delta.x>.5f)keys|=2;
            if(delta.z>.5f)keys|=4;if(delta.z<-.5f)keys|=8;
        }
        if(rescue){
            if(delta.magnitude<=reach)keys|=RescueAttackKeys(c,_party.Tick);
            return new CombatInput{keys=keys,point=destination};
        }
        float gap=Dist(lead.p,self.p);
        if(self.dash>0||(keys&CombatInput.Roll)!=0)
            return new CombatInput{keys=keys,point=destination};
        if(!rescue&&c.spirit>=100&&gap<7&&_party.Tick%18==0)keys|=CombatInput.Ultra;
        else if(c.role==1&&c.Drawing&&self.act==5){
            if(self.phase<1)keys|=CombatInput.Skill;
        }else if(c.cd[1]<=0&&gap<(c.role==1?9:3.7f)&&self.act==0)keys|=CombatInput.Skill;
        else if(gap<(c.role==1?9:c.role==0?2.65f:3.25f)){
            if(c.role==1){
                if(c.Drawing?self.phase<1:self.act==0&&self.dash<=0)keys|=CombatInput.LeftMouse;
            }
            else if(c.role==2?!c.Has("H03")||self.act==0||self.act==2&&self.phase<1:c.DawnAutoBlade||_party.Tick%8<4)keys|=CombatInput.LeftMouse;
        }
        return new CombatInput{keys=keys,point=lead.p};
    }
}
