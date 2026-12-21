using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

// Opt-in standalone checks. -duyeTest already disables PlayerPrefs reads and writes.
public partial class Dusk {
    bool checkGems;
    int _gemSlide,_reelFrame;
    bool CheckGemLinks(){
        int startBank=bank,loadouts=0,actions=0;
        bool ok=true;
        void Expect(bool valid,string note){
            if(valid)return;
            Debug.LogError("GEMTEST failed: "+note);ok=false;
        }
        void TimeSteps(int n){
            for(int i=0;i<n;i++)Tick(FordStep,V.zero,V.right,false,false,false);
        }
        bool Nearly(float a,float b)=>Abs(a-b)<.03f;
        void ClearLinks(){
            _pattern.first=_pattern.second=_pattern.third=Support.Empty;
        }

        Open(Page.Camp);Click(BenchHome.center);
        Expect(_training&&page==Page.Gems&&LinkCount==3,"home to practice");
        Click(StoneBox(1).center);Click(SuggestGem.center);
        Click(SupportPoint(0));Click(SupportBox((int)Support.Focus).center);
        Expect(_draft.first==Support.Focus&&_draft.second==Support.Draw,"swap instead of copy");
        Click(SupportPoint(0));Click(SupportBox((int)Support.Focus).center);
        Expect(_draft.first==Support.Empty,"remove gem");
        Click(CancelGem.center);
        Expect(!_training&&page==Page.Camp&&!_remembered[0].HasValue,"cancel first preview");
        Click(start.center);Click(BenchTable.center);Click(SuggestGem.center);Click(ApplyGem.center);
        Expect(_training&&page==Page.Run&&mobs.Count==5,"round table drill");
        Click(trialSize.center);Expect(_solo&&mobs.Count==1,"switch targets");
        Click(QuickPattern(0).center);
        Enemy dummy=mobs[0];
        ClearLinks();
        TriggerStone(Binding.Step,hero);
        Expect(_stoneCasts==0,"foreign action");
        var contact=new TideCast{move=3};
        TideContact(contact,dummy);TideContact(contact,dummy);
        Expect(_stoneCasts==1&&Nearly(_stoneHarm,gemLinks.anchorStrike)&&_imprints[0].left==3,"planting and fan share one cast");
        for(int j=0;j<4;j++)TideContact(new TideCast(),dummy);
        Expect(_imprints.Count==0&&Nearly(_stoneHarm,gemLinks.anchorStrike+3*gemLinks.anchorCharge),"anchor limit");
        Click(QuickPattern(1).center);ClearLinks();
        _pattern.first=Support.Echo;
        TriggerStone(Binding.Technique,hero);
        TimeSteps(6);
        float clockBefore=_gemWait;
        Click(BenchHUD.center);Click(StoneBox(2).center);Click(CancelGem.center);
        Expect(_pattern.stone==Stone.Meteor&&Nearly(_gemWait,clockBefore),"cancel leaves clocks");
        TimeSteps(72);
        Expect(Nearly(_stoneHarm,gemLinks.meteor*gemLinks.techniquePower*(1+gemLinks.echoPower))&&_echoes.Count==0,"delayed echo, no recursion");
        PracticePreset(2);energy=0;health=life-21;
        TriggerStone(Binding.Step,hero);TimeSteps(93);
        Expect(Nearly(_stoneHarm,3*gemLinks.blade*gemLinks.focusPower)&&energy==gemLinks.energy&&
               Nearly(health,life-21+gemLinks.heal)&&_seekers.Count==0,"3 seekers, one drain");
        float baseHit=_stoneHarm;
        Click(trialPair.center);
        TriggerStone(Binding.Step,hero);TimeSteps(93);
        Expect(Nearly(_stoneHarm,baseHit*gemLinks.pairPower)&&order.Count==0,"training resonance, no relic granted");
        Click(trialPair.center);
        health=life;
        PracticePreset(1);ClearLinks();
        Tick(FordStep,V.zero,V.right,false,false,true,false,false,-1,V.right);TimeSteps(90);
        Expect(_stoneCasts==1&&_stoneHarm>0,"knight single target in hook range");
        ResetPractice();
        TriggerStone(Binding.Technique,hero);
        mobs[0].p+=V.right*255;
        TimeSteps(60);
        Expect(_stoneHarm==0,"stationary meteor can miss");
        ResetPractice();_pattern.first=Support.Track;
        TriggerStone(Binding.Technique,hero);mobs[0].p+=V.right*255;TimeSteps(60);
        Expect(_stoneHarm>0,"tracking follows movement");
        ResetPractice();onBridge=true;TriggerStone(Binding.Technique,hero);
        Expect(_stoneCasts==0,"bridge");onBridge=false;
        _solo=false;ResetPractice();
        // Exercise every distinct triple of support types with each stone and trigger.
        for(int s=0;s<3;s++)for(int b=0;b<3;b++)for(int i=0;i<4;i++)for(int j=i+1;j<5;j++)for(int k=j+1;k<6;k++){
            ResetPractice();
            _pattern=new Pattern{stone=(Stone)s,binding=(Binding)b,first=(Support)i,second=(Support)j,third=(Support)k};
            TriggerStone((Binding)b,hero);TriggerStone((Binding)b,hero);
            for(int t=0;t<240;t++)StepStones(FordStep);
            Expect(_stoneCasts==1&&_stoneHarm>0&&Nearly(_stoneHarm,_practiceDamage)&&
                   _imprints.Count+_seekers.Count+_echoes.Count==0,"one discharge, resolved "+s+"/"+b+"/"+i+j+k);
            // Check the workshop readout against damage, without relying on a fixed frame rate.
            _solo=true;
            ResetPractice();
            TriggerStone((Binding)b,hero);
            for(int f=0;f<3;f++)StoneContact(0,mobs[0]);
            int rate=loadouts%2==0?24:120;
            for(int f=0;f<rate*4;f++)StepStones(1f/rate);
            Expect(Nearly(_stoneHarm,SoloDamage(_pattern,3)),"solo preview "+s+"/"+b+"/"+i+j+k+" result="+_stoneHarm);
            _solo=false;
            loadouts++;
        }
        // Use the actual attack windups, Q completion gates and dash end for all 5 roles.
        for(int r=0;r<5;r++){
            job=(Job)r;SetupPractice();
            for(int s=0;s<3;s++)for(int b=0;b<3;b++){
                _pattern=Recipe((Stone)s);_pattern.binding=(Binding)b;ResetPractice();
                V aim=Unit(mobs[1].p-hero,V.right);float length=V.Distance(mobs[1].p,hero);
                for(int f=0;f<156;f++){
                    Tick(FordStep,V.zero,b==0?AutoAim(V.zero):aim,b==0&&f<108,b==1&&f==0,b==2&&f==0,false,false,length,aim);
                }
                Expect(_stoneCasts==1&&_stoneHarm>0&&_practiceDamage>=_stoneHarm-.01f,
                    job+" / "+(Stone)s+" / "+(Binding)b+" casts "+_stoneCasts+" damage "+_stoneHarm);
                actions++;
            }
        }
        PracticePreset(0);Click(trialDepart.center);
        Expect(!_training&&bank==startBank&&page==Page.Table&&job==Job.Hunter,"exit without settlement");
        SelectShore(0);Click(commit.center);
        Expect(LinkCount==1&&_pattern.stone==Stone.Anchor&&_stoneHarm==0&&!_previewPair,"pattern only");
        Click(BenchHUD.center);Click(StoneBox(1).center);Click(ApplyGem.center);
        Expect(page==Page.Run&&_pattern.stone==Stone.Meteor,"expedition apply");
        Interact();Click(Card(0).center);Interact();
        Expect(LinkCount==2&&_tier==1&&order.Count==0,"one beacon, one unlock");
        foreach(int id in new[]{0,1,6}){
            cards[0]=id;Open(Page.Choice);Pick(0);
        }
        Expect(LinkCount==3&&Resonant(_pattern)&&Nearly(GemPower(_pattern,3),gemLinks.pairPower),"third socket and steel");
        Open(Page.Pause);Click(BenchPause.center);Click(TriggerBox(2).center);Click(ApplyGem.center);
        Expect(page==Page.Pause&&_pattern.binding==Binding.Technique&&!Resonant(_pattern),"trigger re-evaluates family");
        Click(resume.center);
        var g=mobs[0];TriggerStone(Binding.Technique,g.p,g);
        float wait=_gemWait;
        EditGems();Click(StoneBox(0).center);Click(SwitchGem.center);Click(ApplyGem.center);
        Expect(_pattern.off&&_imprints.Count==1&&_imprints[0].stone==Stone.Meteor&&Nearly(_gemWait,wait),"in-flight loadout snapshot");
        StepStones(.7f);Expect(_stoneHarm>0,"old meteor finishes");
        Fall("check");Expect(LinkCount==3&&_pattern.off&&_imprints.Count+_seekers.Count+_echoes.Count==0,"revive cleanup");
        StartNight();mobs.Clear();DefeatBoss();Pick(0);
        Expect(day==2&&_pattern.off&&LinkCount==3,"overnight persistence");
        NewRun();Expect(!_pattern.off&&_pattern.stone==Stone.Anchor&&LinkCount==1&&_stoneCasts==0&&bank==startBank,"new expedition");
        job=Job.Knight;NewRun();mobs.Clear();
        var wall=new V(-12544,8448);hero=wall-V.right*164;
        var guard=Spawn(0,wall+V.right*164);
        guard.home=guard.p;PostGuard(guard,new Watch(),V.left,V.zero);
        _pattern=Recipe(Stone.Blades);
        TriggerStone(Binding.Step,guard.p,guard);
        Expect(!StoneAwake&&_stoneCasts==0,"first reward awakens stones");
        _tier=1;_tides[0]=0;
        TriggerStone(Binding.Step,hero);
        Expect(!Visible(hero,guard.p)&&_stoneCasts==0,"initial line of sight");
        var relay=Spawn(0,hero+V.left*5);relay.home=relay.p;PostGuard(relay,new Watch(),V.left,V.zero);
        relay.hp=relay.max=400;_pattern=Recipe(Stone.Anchor);
        TriggerStone(Binding.Finisher,relay.p,relay);
        Expect(guard.hp==guard.max&&relay.hp<400,"no chain through cover");
        System.Array.Clear(_remembered,0,_remembered.Length);
        Open(Page.Camp);_solo=false;
        Debug.Log($"GEMTEST pass={ok} patterns={loadouts} soloPreviews={loadouts} roleActions={actions} wallet={startBank}/{bank}");
        return ok;
    }

    void GemReel(){
        if(_gemSlide==0){
            if(!CheckGemLinks()){waiting=true;Application.Quit(12);return;}
            if(!recordFrames&&!recordMotion){waiting=true;RequestExit();return;}
        }
        if(recordMotion){RecordGems();return;}
        string label;
        void Advance(int count,bool attack=false,bool evade=false,bool skill=false){
            V aim=Unit(mobs[1].p-hero,V.right);
            for(int f=0;f<count;f++)Tick(FordStep,V.zero,attack?AutoAim(V.zero):aim,attack,evade&&f==0,skill&&f==0,false,false,-1,skill?V.right:aim);
        }
        switch(_gemSlide++){
            case 0:label="home";break;
            case 1:Click(start.center);visual+=1;label="round";break;
            case 2:Click(BenchTable.center);label="workshop";break;
            case 3:Click(ApplyGem.center);Advance(53,true);label="anchor";break;
            case 4:PracticePreset(1);Advance(51,false,false,true);label="fall";break;
            case 5:Advance(12);label="burst";break;
            case 6:PracticePreset(2);Advance(20,false,true);label="blades";break;
            case 7:Advance(62,true);label="meter";break;
            case 8:LeavePractice(true);Click(commit.center);EditGems();label="expedition";break;
            case 9:CloseGems(true);Interact();label="tide";break;
            case 10:Click(Card(0).center);label="unlocked";break;
            case 11:EditGems();Click(StoneBox(1).center);Click(SuggestGem.center);label="queued";break;
            default:waiting=true;RequestExit();return;
        }
        StartCoroutine(Snap(label));
    }
    void RecordGems(){
        if(_gemSlide==0){
            _gemSlide++;job=Job.Knight;EnterPractice();
        }
        const int clip=264;
        for(int j=0;j<6;j++){
            int number=_reelFrame/clip,k=_reelFrame%clip;
            if(number==3){
                if(filmTarget!=null){RenderTexture.ReleaseTemporary(filmTarget);Destroy(film);}
                Debug.Log("GEMTEST film completed "+motionFrame);waiting=true;RequestExit();return;
            }
            visual=_reelFrame*FordStep;
            if(k==0){if(number>0)EditGems();SetMain(number);Suggest();}
            if(k==94)CloseGems(true);
            if(k>=94){
                V aim=Unit(mobs[1].p-hero,V.right);
                bool strike=number==0||number==1&&k>=177||number==2&&k>=131;
                Tick(FordStep,V.zero,strike?AutoAim(V.zero):aim,strike,number==2&&k==104,number==1&&k==101,false,false,-1,number==1?V.right:aim);
            }
            if(k%2==0)MotionFrame();
            _reelFrame++;
        }
    }
}
