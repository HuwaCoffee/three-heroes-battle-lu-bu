using System;
using System.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// -batchmode -partyJourney -tripDir <folder> [-photos] [-tripSeed 81741] [-restBell]
// This is one authoritative simulation with three local input streams, no remote network.
internal sealed partial class CoopLink
{
    internal static CoopLink JourneyHost()=>new CoopLink{Seat=0,_serve=true};
}

public partial class Ash
{
    IEnumerator MeasureFullParty()
    {
        yield return null;
        var args=Environment.GetCommandLineArgs();
        bool checkExit=Array.IndexOf(args,"-quitOnWipe")>=0;
        try{
            int at=Array.IndexOf(args,"-tripSeed");
            int seed=at>=0?int.Parse(args[at+1]):81741;
            UnityEngine.Random.InitState(seed);
            Debug.Log("TRIP seed="+seed+" restBell="+(Array.IndexOf(args,"-restBell")>=0));
            muted=true;Menu();CoopOpen();_link=CoopLink.JourneyHost();
            var m=_party=new Party(this);m.SetExpedition(true);
            for(int i=0;i<3;i++)m.Occupy(i,true);
            m.Begin();
            foreach(var c in _fighters)c.MeasureChoose();
            MeasureFullRoute(m);
            Debug.Log("COOP_JOURNEY end="+m.Stage+" kills="+m.Kills);
            CoopLeave("",true);Application.Quit();
        }
        catch(Exception ex){
            if(checkExit&&_party!=null&&_party.Stage==Party.Lost){
                Debug.Log("COOP_JOURNEY direct quit after team wipe");
                // Deliberately skip CoopLeave to exercise scene and process teardown.
                Application.Quit();
            }else{
                Debug.LogException(ex);
                if(_inRoom)CoopLeave("",true);
                Application.Quit(12);
            }
        }
    }
    void MeasureFullRoute(Party m)
    {
        var args=Environment.GetCommandLineArgs();
        int arg=Array.IndexOf(args,"-tripDir");
        if(arg<0||arg+1>=args.Length||!System.IO.Directory.Exists(args[arg+1]))
            throw new ArgumentException("Expected -tripDir followed by an existing test directory");
        _proofDir=args[arg+1];
        bool restBell=Array.IndexOf(args,"-restBell")>=0;
        bool pics=Array.IndexOf(args,"-photos")>=0;
        _dawnPool=Array.IndexOf(args,"-dawnPool")>=0;
        if(_dawnPool){wild.seed=85360;wild.course.Begin(wild);}
        _dawnRoute=_dawnPool||Array.IndexOf(args,"-dawnRoute")>=0;
        int[] prior=new int[3],downs=new int[3],drank=new int[3];
        float[] walked=new float[3];
        int walking=0,waiting=0,heals=0;
        string Items(Func<Ash,string> f)=>string.Join("/",Array.ConvertAll(_fighters,c=>f(c)));
        void Log(string note){
            Debug.Log($"TRIP {note} ticks={m.FightTicks} elapsed={wild.elapsed:F1} phase={wild.phase} left={wild.left:F1} lv={Items(c=>c.wh.level.ToString())} hp={Items(c=>c.h.hp.ToString("F0"))} pots={Items(c=>c.wh.pots.ToString())} downs={string.Join("/",downs)}");
        }
        void Snap(string title){
            if(!pics)return;
            var state=UnityEngine.Random.state;
            focus=h.p+Z*.8f;
            CoopPose(1f/60);CoopShot("party-"+title);
            UnityEngine.Random.state=state;
        }
        void Send(int i,CombatInput input){
            Ash c=_fighters[i];
            if(c.h.hp>0&&c.h.hp<c.h.max*.52f&&c.wh.pots>0&&c.wh.drink<=0){
                int was=c.wh.pots;WildCommand(i,2,V.zero);drank[i]+=was-c.wh.pots;
            }
            if(c.h.act==0&&(prior[i]&CombatInput.Skill)!=0)input.keys&=~CombatInput.Skill;
            input.pressed=input.keys&~prior[i];prior[i]=input.keys;
            m.Input(i,input,0,m.Wave,m.Cycle);
        }
        void Advance(){
            bool a=h.hp>0,b=_fighters[1].h.hp>0,d=_fighters[2].h.hp>0;
            m.Step();clock+=1/60f;
            if(a&&h.hp<=0)downs[0]++;
            if(b&&_fighters[1].h.hp<=0)downs[1]++;
            if(d&&_fighters[2].h.hp<=0)downs[2]++;
            if(m.Stage==Party.Lost||m.FightTicks>230000){Log("FAIL");throw new Exception("lost or time exceeded");}
            if(pics){
                TickNumbers(1f/60);
                for(int i=fx.Count-1;i>=0;i--){
                    var f=fx[i];f.life-=1f/60;
                    if(f.life<=0){fx.RemoveAt(i);continue;}
                    if(f.kind<=1){f.v.y-=19f/60;f.p+=f.v/60;
                        if(f.p.y<.052f){f.p.y=.052f;f.v.y=Abs(f.v.y)*.32f;f.v*=.51f;}
                    }
                }
            }else{fx.Clear();nums.Clear();}
            _cues.Clear();
        }
        CombatInput Walk(Ash c,V destination,float tolerance){
            V v=WildApproach(c.h.p,destination);int keys=0;
            if(Dist(c.h.p,destination)>tolerance){
                if(v.x<-.38f)keys|=1;if(v.x>.38f)keys|=2;
                if(v.z>.38f)keys|=4;if(v.z<-.38f)keys|=8;
            }
            return new CombatInput{keys=keys,point=destination};
        }
        int lastRescuePhoto=-1;
        bool Help(){
            Ash fallen=Array.Find(_fighters,c=>c.h.hp<=0);
            if(fallen==null)return false;
            for(int i=0;i<3;i++){
                Ash c=_fighters[i];if(c.h.hp<=0)continue;
                CombatInput input=Walk(c,fallen.h.p,1.55f);
                if(Dist(c.h.p,fallen.h.p)<=1.55f)input.keys|=RescueAttackKeys(c,m.Tick);
                Send(i,input);
            }
            Advance();if(fallen.h.hp>0)heals++;
            else if(pics&&lastRescuePhoto!=heals&&Array.Exists(m.Players,p=>m.RescueFraction(p)>=.45f)){
                lastRescuePhoto=heals;Snap("rescue-"+heals);
            }
            return true;
        }
        void March(V goal,float stop,bool road,int site){
            int tick=m.FightTicks,phase=wild.phase;
            var paths=new WTrail[]{new(),new(),new()};
            V[] was=new V[3];
            if(road)WildCommand(0,7,goal);
            while(true){
                if(wild.phase!=phase||m.FightTicks-tick>15000){
                    Log("TRAVEL-FAIL site="+site);
                    for(int i=0;i<3;i++)Debug.Log($"TRIP stuck seat={i} p={_fighters[i].h.p} aim={paths[i].aim} goal={goal} next={paths[i].next} hp={m.Players[i].Hp}");
                    throw new Exception("stuck");
                }
                if(m.FightTicks%360==0) Debug.Log($"TRIP path={site} pos={Items(c=>c.h.p.ToString())} aim={paths[0].aim} hp={Items(c=>c.h.hp.ToString("F0"))}");
                if(Help())continue;
                bool all=true;
                for(int i=0;i<3;i++){
                    Ash c=_fighters[i];V p=was[i]=c.h.p;
                    if(Dist(p,goal)<=stop){ Send(i,default);continue;}
                    all=false;
                    V target=goal;if(road){WFollow(paths[i],goal,p);target=paths[i].aim;}
                    Send(i,Walk(c,target,0));
                }
                if(all)break;
                Advance();walking++;
                for(int i=0;i<3;i++)walked[i]+=Dist(_fighters[i].h.p,was[i]);
            }
            if(road)Log($"reach={site} duration={(m.FightTicks-tick)/60f:F1} distance={walked[0]:F0}");
        }
        void Take(int site){
            for(int i=0;i<3;i++){
                var c=_fighters[i];
                WildCommand(i,1,V.zero);c.MeasureChoose();DawnRouteVisit(i,site);
                for(int j=0;j<5&&c.wh.spent<c.wh.level/3;j++){
                    int prev=c.wh.spent;WildCommand(i,1,V.zero);c.MeasureChoose();if(prev==c.wh.spent)break;
                }
            }
            Log($"gifts={site} build={Items(c=>c.hammerCount+":"+c.godCount+":"+c.wh.spent)}");
        }
        void Rest(int id){March(Isles[id].p,4,true,id);Take(id);}
        void WaitForNext(){
            // If this guard site was used earlier, an optional stop at the bell
            // replenishes supplies through the normal F interaction.
            if(restBell&&wild.phase!=4&&WildPrayed(wild.guard)&&!WildPrayed(15)
                &&Array.Exists(_fighters,c=>c.wh.pots<3))Rest(15);
            Rest(wild.guard);
            int phase=wild.phase;Log($"together guard={wild.guard}");
            Snap("regroup-"+phase);
            while(wild.phase==phase){
                if(Help())continue;
                for(int i=0;i<3;i++)Send(i,default);
                Advance();waiting++;
            }
            foreach(var c in _fighters)Debug.Log($"TRIP_BUILD seat={c.role} Lv={c.wh.level} "+string.Join("/",c.got.ConvertAll(c.RewardName)));
        }
        void Fight(int site){
            if(site<32)March(Isles[site].p,12,true,site);
            var lead=mob.Find(e=>e.wildLead&&e.wildSite==site);
            if(lead==null)throw new Exception($"no leader {site}");
            int tick=m.FightTicks,phase=wild.phase,wardFrames=0;
            var before=Array.ConvertAll(m.Players,p=>p.Damage);
            bool bossSite=site>=32||site==9||site==19||site==20;
            while(m.Stage==Party.Fight&&lead.hp>0){
                int elapsed=m.FightTicks-tick;
                if(wild.phase!=phase||elapsed>60*360){Log($"FAILED site={site} leader hp={lead.hp}");throw new Exception("fight timeout");}
                if(bossSite&&(elapsed==80||elapsed==210||elapsed==420||elapsed%840==720||wild.ward>0&&wardFrames++==34))
                    Snap($"fight-{site}-{elapsed}");
                if(Help())continue;
                Unit ward=wild.ward>0?mob.Find(e=>e.kind==3&&Live(e)&&e.wildSite==site):null;
                for(int i=0;i<3;i++){
                    var c=_fighters[i];
                    var target=Nearest(c.h.p);
                    Unit selected=ward??(target!=null&&Dist(target.p,c.h.p)<4?target:lead);
                    Send(i,MeasureInput(c,selected));
                }
                Advance();
            }
            Log($"kill={site} seconds={(m.FightTicks-tick)/60f:F2} damage={m.Players[0].Damage-before[0]}/{m.Players[1].Damage-before[1]}/{m.Players[2].Damage-before[2]} drank={string.Join("/",drank)}");
            for(int j=0;j<6&&m.Stage==Party.Fight;j++){
                for(int i=0;i<3;i++)Send(i,default);Advance();
            }
            if(site==WildEnd)return;
            March(wild.drops[site],3.2f,false,site);Take(site);
            if(Array.IndexOf(DawnLocations,site)>=0)Browse(site);
            for(int j=0;j<150;j++){
                if(Help())continue;
                for(int i=0;i<3;i++)Send(i,default);Advance();
            }
        }
        Log("START");
        void Browse(int site){
            if(!_dawnRoute||!DawnOpen(site))return;
            if(site!=0)March(DawnSite(site),3.45f,true,site);
            for(int tick=0;tick<(site==0?24:9)*60;tick++){
                bool donating=_dawnPool&&site==0;
                if(donating)DawnPool(tick);
                if(tick==100)for(int seat=0;seat<3;seat++)DawnRouteVisit(seat,site);
                for(int i=0;i<3;i++){
                    if(donating&&tick>221&&i==0&&wild.stones.Count>0&&!DawnReachable(wild.stones[0]))
                        Send(i,Walk(this,wild.stones[0].at,0));
                    else Send(i,default);
                }
                Advance();
            }
        }
        Browse(0);
        foreach(int site in new[]{1,3,4,13,11,9,8,17}){
            if(site==3)Rest(2);if(site==13)Rest(5);if(site==9)Rest(14);Fight(site);
        }
        WaitForNext();Fight(WildFirst);Rest(12);
        for(int i=1;i<32;i++)if(IsRaid(i))Fight(i);
        Rest(14);
        foreach(int site in new[]{19,28,20,26}){if(site==26)Rest(23);Fight(site);}
        WaitForNext();Fight(WildSecond);WaitForNext();Fight(WildEnd);
        if(m.Stage!=Party.Won)throw new Exception("unfinished trip");
        Log($"WIN walked={walked[0]:F0}/{walked[1]:F0}/{walked[2]:F0} march={walking/60f:F1} idle={waiting/60f:F1} saves={heals} totals={m.Players[0].Damage}/{m.Players[1].Damage}/{m.Players[2].Damage}");
        Snap("won");_reviewTrail=true;Snap("path1");_trailDay=1;Snap("path2");
    }
}
