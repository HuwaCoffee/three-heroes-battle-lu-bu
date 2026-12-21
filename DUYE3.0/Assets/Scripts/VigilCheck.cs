using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Dusk {
    bool _pathRun,_vigilCheck;
    int _vigilSlide,_showcase;
    bool CheckPaths(){
        int cash=bank,checks=0,patterns=0;bool ok=true;
        void Expect(bool pass,string note){
            checks++;
            if(pass)return;
            ok=false;Debug.LogError("VIGIL error "+note);
        }
        void Step(int count,bool slash=false,bool roll=false,bool q=false){
            for(int n=0;n<count;n++)Tick(1f/60,V.zero,V.right,slash,n==0&&roll,n==0&&q,false,false,125,V.right);
        }
        _chooseEmbers=false;SelectShore(0);Open(Page.Camp);job=Job.Knight;
        Click(start.center);Click(SelectPathRegion.center);Expect(_chooseEmbers,"switch to fire");
        Click(SelectPathRegion.center);Click(PreviewRegion.center);
        Expect(_training&&NativePath&&!Burning,"role practice");
        for(int i=0;i<5;i++){
            Expect((int)job==i&&_pathCount==5,"role "+i);
            for(int mask=0;mask<256;mask++){
                int selected=0;
                for(int j=0;j<8;j++)if((mask&(1<<j))!=0)selected++;
                if(selected!=5)continue;
                ResetPath();_practicePath=true;
                for(int j=0;j<8;j++)if((mask&(1<<j))!=0)LearnNode((PathNode)j);
                LearnNode(PathNode.Step);
                Expect(_pathCount==5&&_pathBits==mask&&PathList().Length>9,"unique "+i+"/"+mask);
                ResetPractice();_pattern.off=false;
                for(int f=0;f<175;f++){
                    bool dash=f==0||f==117;
                    V aim=AutoAim(V.zero);
                    Tick(1/60f,V.zero,aim,f>=13,dash,f==49||f==89,false,false,125,aim);
                }
                Expect(_styleDamage>0&&!float.IsNaN(_styleDamage)&&_fireDamage==0&&_pegs.Count<=StakeCap,"combat "+i+"/"+mask);
                patterns++;
            }
            PreviewStyle();
            _pattern.off=true;
            Enemy dummy=mobs[0];
            if(i==0){
                Step(12,false,true);Step(13);Expect(_force>0&&_whirl>0&&_styleDamage>0,"moving whirl");
                ClassSwing(2);Expect(_force==0&&_edges.Count>=3,"split cut");
            }else if(i==1){
                AddVerse(dummy,3);Sing(hero,false);
                Expect(dummy.hp<dummy.max&&Marks(dummy)==1,"chorus in isolation");
                dummy.hp=0;VerseDeath(dummy);Expect(Marks(mobs[1])>0,"spreading verse");
            }else if(i==2){
                AddVerse(dummy,3);Expect(dummy.stun>0,"freeze");
                Shatter(dummy);Expect(dummy.hp<dummy.max&&Marks(dummy)==0,"shatter");
                dummy.type=3;dummy.stun=0;
                AddVerse(dummy,3);Shatter(dummy);
                Expect(dummy.stun<=0&&dummy.hp<dummy.max-200,"boss shatters without stun");
                _traces.Clear();float hp=dummy.hp;
                Stamp(SealFx.Quiet,hero,dummy.p,.02f,80,72);
                for(int j=0;j<100;j++)Stamp(SealFx.Spark,hero,hero,.18f,21);
                StepStyle(.03f);
                Expect(dummy.hp<hp&&_traces.Count<=84,"late hit survives effect saturation");
            }else if(i==3){
                V start=hero;Step(26,false,false,true);
                Expect(CanReturn&&Marks(dummy)>=2,"ambush poison");
                Step(19,false,false,true);
                Expect(!CanReturn&&_styleDamage>0&&Marks(dummy)==0&&V.Distance(start,hero)<1,"poison extraction");
            }else{
                Step(12,false,true);Expect(_pegs.Count==2,"stake pair");
                OrderMine(hero,hero);Step(31);
                Expect(_pegs.Count==0&&_styleDamage>0,"triggered stakes");
                PlantPeg(dummy.p);StepPegs(.30f);
                OrderMine(dummy.p,dummy.p);
                Expect(_pegs[0].forced&&_pegs[0].delay<=.05f,"manual trigger during trip");
                StepPegs(.06f);
            }
            Expect(_fireDamage==0&&_rings.Count==0&&!Burning,"isolated "+i);
            ResetPractice();
            Tick(1/60f,V.zero,V.right,false,false,false,true,false,125,V.right);
            for(int tick=1;tick<66;tick++)
                Tick(1/60f,V.zero,V.right,false,false,false,i==1&&tick==38,false,125,V.right);
            bool paid=energy<100;
            bool response=job==Job.Knight?_force==3:job==Job.Hunter?_styleCasts>0||_pegs.Count>0:_styleDamage>0;
            Expect(paid&&response,"awakened R "+job);
            onBridge=true;StepStyle(.02f);
            Expect(_pegs.Count==0&&_edges.Count==0&&_traces.Count==0&&_force==0,"bridge "+i);
            onBridge=false;
            if(i<4)Click(trialSwap.center);
        }
        LeavePractice(true);
        _chooseEmbers=false;job=Job.Knight;Click(commit.center);
        Expect(!OnPath&&!_training&&_pathCount==0,"fresh start");
        Interact();Click(Card(1).center);
        Expect(NativePath&&BladeTide&&!Burning,"shore");
        var a=sites.Find(s=>s.ford);
        hero=a.p;a.left=0;CheckSites();Interact();
        Expect(_pathOffer&&NodeName(_pathCards[0])=="踏浪","class pickup");
        Pick(0);int old=embers;Interact();Expect(_pathCount==1&&embers==old,"pickup once");
        mapOpen=true;Click(PathPin(0).center);
        Expect(marker!=null&&SitePreview(marker).Contains("铁幕"),"route by technique");mapOpen=false;
        for(int n=0;n<2;n++){OfferNodes(sites.Find(s=>s.key=="S2"));Pick(0);}
        Expect(_pathCount==3&&!CanGrow&&!RouteTabs,"first daylight cap");
        StartNight();mobs.Clear();DefeatBoss();Pick(0);
        Expect(_pathCount==4&&day==2&&CanGrow,"night reward");
        OfferNodes(sites.Find(s=>s.key=="S3"));Pick(1);int kept=_pathBits;
        Fall("test");EnterFinal();
        Expect(NativePath&&_pathCount==5&&kept==_pathBits&&_force==0,"final");
        NewRun();Expect(bank==cash&&_pathCount==0&&!OnPath&&_styleDamage==0,"reset");
        Debug.Log($"VIGIL pass={ok} checks={checks} patterns={patterns} profile={bank}/{cash}");
        return ok;
    }

    // -duyeTest <dir> -duyeVigil -duyeStorm [-duyeMotion]
    bool _stormTest;
    void StormReview(){
        const int section=144;
        int clip=_showcase/section,n=_showcase%section;
        if(clip==6){
            if(filmTarget){RenderTexture.ReleaseTemporary(filmTarget);Destroy(film);}
            Debug.Log("STORM pass="+(glass!=null)+" frames="+motionFrame);
            waiting=true;RequestExit();return;
        }
        if(n==0){
            job=clip==0?Job.Mage:clip<=2?Job.Knight:clip==3?Job.Rogue:clip==4?Job.Hunter:Job.Bard;
            PreviewStyle();_pattern.off=true;
            if(clip==2)mobs[0].armour=5;
        }
        for(int k=0;k<6&&n<section;k++,n++){
            bool roll=clip==2&&n==63||clip==4&&n==15;
            bool ult=clip==1&&n==9||clip==3&&n==72||clip==5&&(n==6||n==87);
            bool q=clip==0&&n==16||clip==3&&(n==12||n==53)||clip==4&&n==61;
            bool slash=clip==0&&n>55||clip==2&&n>7||clip==4&&n>38;
            V d=AutoAim(V.zero);
            Tick(1/60f,V.zero,d,slash,roll,q,ult,clip==1&&n<67,125,d);
            visual=_showcase++/60f;
            if(recordMotion&&n%2==0)MotionFrame();
            if(recordFrames&&(n==19||n==23||n==25||n==41||n==68||n==76||n==97||n==116)){
                Debug.Log("FX "+clip+" "+n+" count="+shockCount+" kind="+(shockCount>0?echoes[0].kind.ToString():"none"));
                StartCoroutine(Snap("impact"+clip+"-"+n));return;
            }
        }
    }
    void VigilCheck(){
        if(_vigilSlide==0){
            if(!CheckPaths()){waiting=true;Application.Quit(16);return;}
            _vigilSlide++;job=Job.Knight;Open(Page.Camp);
            _stormTest=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-duyeStorm")>=0;
            if(_stormTest&&!glass){Debug.LogError("Missing StormGlass shader");Application.Quit(18);return;}
            if(!recordMotion&&!recordFrames&&!_stormTest){waiting=true;RequestExit();return;}
        }
        if(_stormTest){StormReview();return;}
        if(recordMotion){
            for(int k=0;k<6;k++){
                const int length=270;
                int role=_showcase/length,t=_showcase%length;
                if(role==5){
                    FinishFireFilm();
                    if(filmTarget!=null){RenderTexture.ReleaseTemporary(filmTarget);Destroy(film);}
                    waiting=true;RequestExit();return;
                }
                if(t==0){if(role==0)PreviewStyle();else NextPracticeRole();}
                bool roll=role==0?t==18||t==92||t==169:role==4?t==21||t==94||t==173:t==130;
                bool skill=role==3?t==11||t==61:role==2?t==48:role==4?t==50:t==107;
                V dir=AutoAim(V.zero);bool attack=t>18&&t<248;
                if(t%2==0){_lastRecorded=_showcase;MotionFrame();}
                playedTicks=_showcase;
                bool art=t==184||role==1&&t==237;
                Tick(1/60f,V.zero,dir,attack,roll,skill,art,false,125,dir);
                visual=_showcase++/60f;
            }
            return;
        }
        if(_vigilSlide==1){_vigilSlide++;EnterTable();visual+=1;StartCoroutine(Snap("table"));return;}
        int index=_vigilSlide-2;
        if(index>=5){waiting=true;RequestExit();return;}
        if(index==0)PreviewStyle();else NextPracticeRole();
        for(int tick=0;tick<new[]{26,43,36,22,23}[index];tick++){
            V aim=AutoAim(V.zero);
            Tick(1/60f,V.zero,aim,true,tick==0&&(index==0||index==4),index==3&&tick==0,false,false,125,aim);
        }
        StartCoroutine(Snap("form"+index));_vigilSlide++;
    }
}
