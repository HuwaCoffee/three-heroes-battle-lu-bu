using System;
using System.Collections;
using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

public partial class Ash
{
    // Run manually with -mistbellAudit <folder> -dawnDrill. Drive the human
    // seat through the same commands, walking to real rewards and shops.
    IEnumerator DawnTrainProof(){
        int prior=_port.runs;role=0;Menu();UnityEngine.Random.InitState(21672);
        WildShot("00-menu");
        var saved=cam.targetTexture;
        var buffer=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
        try{
            cam.targetTexture=buffer;
            ClickMenu(MenuEntry.Expedition);cam.Render();
            WildAssert(mode==Mode.Roster&&!oldTrial,"expedition roster entry");
            WildShot("00-roster");
            UIClick(W-RosterLeft-DetailsWidth-109,cy+378);cam.Render();
            WildAssert(_dawnDrill&&_inRoom&&role==0,"open training from the roster");
        }finally{cam.targetTexture=saved;RenderTexture.ReleaseTemporary(buffer);}
        int last=0;
        void Snap(string name){
            CoopPose(1f/60);WildShot(role+"-"+name);
        }
        void Step(CombatInput input=default){
            if(h.act==0&&(last&CombatInput.Skill)!=0)input.keys&=~CombatInput.Skill;
            input.pressed=input.keys&~last;last=input.keys;
            CoopInput(input);clock+=1/60f;DrillStep();
            if(_party.Tick%25==0){fx.Clear();nums.Clear();}
        }
        void Wait(int t){for(int j=0;j<t;j++)Step();}
        void Do(DawnOp op,int a,int b=0)=>CoopInput(default,DawnRequest(op,a,b));
        void Go(V point,float stop=1.5f){
            for(int i=0;i<650;i++){
                if(Dist(h.p,point)<stop){Step();return;}
                V d=WildApproach(h.p,point);
                int keys=(d.x<-.45f?1:d.x>.45f?2:0)|(d.z>.45f?4:d.z<-.45f?8:0);
                Step(new CombatInput{keys=keys,point=point});
            }
            throw new Exception($"cannot walk from {h.p} to {point}");
        }
        for(int hero=0;hero<3;hero++){
            if(hero>0)DawnTrain(hero);
            WildAssert(DrillFerry&&role==hero&&Gear.cash==100&&Gear.Installed==0&&_drillGifts==0&&DawnNear()==0,"three active seats in drill "+hero);
            Wait(31);Snap("01-wharf");yield return null;
            int first=Token(DrillCards[role,0]).code,x=Token(DrillCards[role,1]).code,y=Token(DrillCards[role,2]).code;
            Do(DawnOp.Buy,first);
            WildAssert(Gear.cores[0]==first,"purchased drill core");
            if(hero==1){
                Do(DawnOp.Want,x);Wait(80);
                WildAssert(wild.stones.Count==1&&wild.stones[0].item==x,"automated shopping request");
                Do(DawnOp.Want,y);
            }else if(hero==0){
                saved=cam.targetTexture;
                buffer=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
                try{
                    cam.targetTexture=buffer;UIClick(W-138,108);
                    WildAssert(_drillButton==1,"mouse orders team purchase");_drillButton=0;
                }finally{cam.targetTexture=saved;RenderTexture.ReleaseTemporary(buffer);}
                DrillCall();
            }else DrillCall();
            Wait(41);Snap("02-throw");
            DrillSail();WildAssert(DrillFerry,"cannot leave goods behind");
            Wait(106);Snap("03-ground");
            WildAssert(_drillGifts==2&&wild.stones.Count==2&&_fighters[1].Gear.cash+_fighters[2].Gear.cash==200-Token(x).price-Token(y).price,"two goods actually paid for and tossed");
            for(int i=0;i<2;i++){
                var s=DawnNearest();
                if(s==null){Go(wild.stones[0].at);s=DawnNearest();}
                if(s==null)throw new Exception("cannot pick up "+wild.stones[0].at);
                Do(DawnOp.Pick,s.serial,s.serial>>8);
            }
            Do(DawnOp.Equip,x);Do(DawnOp.Equip,y,1);
            WildAssert(Gear.Installed==1&&Gear.pack[y]==1&&Gear.open[0]==1,"one live, one in pack");
            DawnPage(-1);Snap("04-pack");wildPage=0;
            for(int j=0;j<2;j++){
                DrillSail();int id=j==0?10:9;
                WildAssert(_drillSite==id&&!DrillClear&&wild.active[id]>0,"arrive at "+id);
                int ticks=0;
                while(ticks<12000&&!DrillClear&&_party.Stage==Party.Fight){
                    if(h.hp<h.max*.52f&&wh.pots>0&&wh.drink<=0)CoopInput(default,2);
                    var e=Nearest(h.p);
                    Step(e==null?default:MeasureInput(this,e));
                    if(ticks==80||ticks==162||ticks==371)Snap(id+"-fight-"+ticks);
                    if(++ticks%400==0)yield return null;
                }
                Debug.Log($"DRILL_EVENT hero={hero} site={id} won={DrillClear} seconds={ticks/60f:F2} positions={h.p} damage={_party.Players[0].Damage}/{_party.Players[1].Damage}/{_party.Players[2].Damage} status={_party.Stage} level={wh.level} C={Gear.cash}");
                WildAssert(DrillClear&&_party.Stage==Party.Fight&&Gear.earned==(j==0?30:90),"real clear and bounty "+id);
                Wait(85);Snap(id+"-paid");
                for(int t=0;t<1000&&Array.Exists(_fighters,k=>k.h.hp<=0);t++){
                    var ally=Array.Find(_fighters,k=>k.h.hp<=0);
                    if(h.hp>0)Step(MeasureInput(this,ally.h));else Step();
                }
                Go(wild.drops[id]);CoopInput(default,1);Wait(125);
                WildAssert(WildTaken(id),"potion reward "+id);
                Go(DawnSite(id));
                WildAssert(DawnNear()==id,"real matching merchant "+id);
                if(j==0){
                    DawnPage(id);StallStock(0,Token("awl"));Snap("05-lock");
                    Do(DawnOp.Store,Token("awl").code,id*4);DawnPage(-1);Do(DawnOp.Unlock,0,1);Do(DawnOp.Equip,y,1);
                    WildAssert(Gear.open[0]==2&&Gear.Installed==2&&Gear.cash==95-Token(first).price,"earned 30, opened with 35, equipped both");
                    _dawnInspect=-1;Snap("06-pair");wildPage=0;Wait(50);
                }else{
                    Snap("07-done");
                    WildAssert(_port.runs==prior&&_party.Players[1].Damage>0&&_party.Players[2].Damage>0,"AI participates without writing progress");
                }
                yield return null;
            }
        }
        DrillSail();
        WildAssert(!_inRoom&&!_dawnDrill&&_port.runs==prior&&wild==null&&mode==Mode.Title,"return to menu without journal");
        DawnStudy();Menu();StartRun(false,true);
        WildAssert(wh.level==1&&Gear.cash==100&&Gear.open[0]==1&&Gear.Installed==0,"no drill items carried into voyage");
        Menu();Debug.Log("DAWN_DRILL_PASS");
    }
}
