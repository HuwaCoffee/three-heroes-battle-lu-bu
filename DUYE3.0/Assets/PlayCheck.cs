using UnityEngine;
using System.Collections;
using System.IO;
using V=UnityEngine.Vector2;

// Opt-in standalone smoke test. Uses the same simulation and rewards, isolated from PlayerPrefs.
public partial class Dusk
{
    RenderTexture checkTarget;
    bool testing,waiting,recordFrames,recordMotion;
    int motionFrame;
    Texture2D film;
    RenderTexture filmTarget;
    string folder;
    int frames,seen,choices,checkEvades;
    int[] checkHits=new int[4];
    void InitCheck(){
        string[] args=System.Environment.GetCommandLineArgs();
        int k=System.Array.IndexOf(args,"-duyeTest");
        testing=k>=0&&k+1<args.Length;
        recordFrames=System.Array.IndexOf(args,"-duyeFrames")>=0;
        recordMotion=System.Array.IndexOf(args,"-duyeMotion")>=0;
        if(testing){
            hunt=System.Array.IndexOf(args,"-duyeIron")>=0?1:System.Array.IndexOf(args,"-duyeTide")>=0?2:0;
            folder=args[k+1];Directory.CreateDirectory(folder);Random.InitState(317);quick=System.Array.IndexOf(args,"-duyeQuick")>=0;Application.runInBackground=true;}
    }
    IEnumerator Snap(string tag){
        waiting=true;
        checkTarget=RenderTexture.GetTemporary(Screen.width,Screen.height,24);
        Camera camera=GetComponent<Camera>();
        camera.targetTexture=checkTarget;
        camera.Render();
        camera.targetTexture=null;
        yield return new WaitForEndOfFrame();
        var prev=RenderTexture.active;
        RenderTexture.active=checkTarget;
        var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);tex.Apply();
        File.WriteAllBytes(Path.Combine(folder,tag+".png"),tex.EncodeToPNG());Destroy(tex);
        Debug.Log("CHECK "+tag+" t="+runTime+" hp="+health+" kills="+kills+" cleared="+cleared+" build="+Loadout());
        RenderTexture.active=prev;
        RenderTexture.ReleaseTemporary(checkTarget);checkTarget=null;
        waiting=false;
    }
    bool Capture(int n,string tag){
        if((seen&(1<<n))!=0)return false;
        seen|=1<<n;
        if(recordFrames){StartCoroutine(Snap(tag));return true;}
        Debug.Log("CHECK "+tag+" t="+runTime+" hp="+health+" kills="+kills+" cleared="+cleared+" build="+Loadout());return true;
    }
    // Optional silent, one-to-one footage of the first encounter and final arena at 60 Hz.
    void MotionFrame(){
        if(!film){
            film=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
            filmTarget=RenderTexture.GetTemporary(film.width,film.height,24);
        }
        var camera=GetComponent<Camera>();
        var prev=RenderTexture.active;
        camera.targetTexture=filmTarget;camera.Render();camera.targetTexture=null;
        RenderTexture.active=filmTarget;
        film.ReadPixels(new Rect(0,0,film.width,film.height),0,0,false);
        RenderTexture.active=prev;
        File.WriteAllBytes(Path.Combine(folder,"take"+motionFrame.ToString("0000")+".jpg"),film.EncodeToJPG(94));
        motionFrame++;
    }
    int daysVisited,visits,attended;
    bool VerifyPowers(){
        NewRun();Open(Page.Run);
        foreach(int id in new[]{0,1,2,3,6,7,12,13}){order.Add(id);have.Add(id);}
        SyncBuild();
        bool ok=Joined(0)&&Joined(1)&&Joined(2);
        Enemy iron=Spawn(6,hero+V.right*92);
        OnBlade(iron,2);
        ok&=iron.ward==0&&iron.stun>0&&iron.fracture>0;
        order.Remove(2);order.Remove(3);order.Add(14);order.Add(15);SyncBuild();
        float prev=iron.hp;Fire(hero,V.left,false,1);OnPulse();
        ok&=iron.hp<prev&&iron.fracture==0&&shots.Count==1&&shots[0].ally;
        order.Remove(14);order.Remove(15);order.Add(8);order.Add(9);SyncBuild();
        Enemy bell=Spawn(5,hero+V.left*110);bell.move=4;bell.wind=.6f;
        OnBlade(bell,3);ok&=bell.wind==0&&bell.stun>0&&bell.fracture>0;
        Enemy queen=Spawn(7,focus+V.up*168);
        QueenShift(queen);ok&=queen.move==1&&queen.wind>0&&queen.p.y<focus.y;
        NewRun();
        var altar=sites.Find(x=>x.type==Altar);
        Pin(Point(altar.p));Depart();hero=altar.p;Interact();
        ok&=souls==Bounty&&pledge==null;
        NewRun();altar=sites.Find(x=>x.type==Altar);Pin(Point(altar.p));Depart();
        elapsed=TimeLimit*.34f;hero=altar.p;Interact();ok&=souls==0;
        Debug.Log("CHECK timed pledge, steel, pursuit, prayer, cross-school effects, three boss abilities = "+ok);
        return ok;
    }
    bool CheckWorldRules(){
        NewRun();
        Site a=sites[0],b=sites[1],c=sites[2];
        Click(Point(a.p));Click(Point(b.p));Click(Point(c.p));
        bool ok=route.Count==3&&route[0]==a&&route[2]==c;
        Click(Point(b.p));ok&=route.Count==2&&route[1]==c;
        Click(depart.center);ok&=page==Page.Run&&elapsed==0;
        var supply=sites.Find(x=>x.type==Chapel);
        hero=supply.p;Interact();Interact();
        ok&=capacity==3&&supply.done&&embers==1;
        var treasure=sites.Find(x=>x.type==0);
        hero=treasure.p;
        for(int i=0;i<treasure.waves;i++){
            if(i==0)SpawnWave(treasure);
            mobs.RemoveAll(e=>e.site==treasure);
            CheckSites();
        }
        ok&=treasure.ready&&!treasure.done&&cleared==1;
        var guard=sites.Find(x=>x.type==Keep);
        SpawnWave(guard);
        Enemy wounded=mobs[0];wounded.hp=11;
        elapsed=TimeLimit*.51f;
        ok&=Mathf.Abs(Safe-3280)<.5f;
        elapsed=TimeLimit;
        AdvanceDay(.01f);
        ok&=night&&mobs.Count==1&&mobs[0].boss;
        mobs.Clear();DefeatBoss();Pick(0);
        ok&=day==2&&page==Page.Council&&treasure.ready&&supply.done&&mobs.Contains(wounded)&&wounded.hp==11;
        Click(depart.center);hero=treasure.p;Interact();
        ok&=page==Page.Choice&&treasure.done;
        Pick(0);int balance=embers;Interact();
        ok&=balance==embers&&order.Count==2&&page==Page.Run;
        for(int i=0;order.Count<RelicSlots;i++)if(have.Add(i))order.Add(i);
        Offer(0);Pick(0);int old=order[0],replacement=pending;
        ok&=page==Page.Exchange;
        Click(Slot(0).center);ok&=order.Count==RelicSlots&&!Has(old)&&Has(replacement);
        Offer(0);Pick(1);int previous=souls;Click(SalvageButton.center);
        ok&=souls==previous+Salvage&&order.Count==RelicSlots&&!Has(pending);
        for(int i=0;i<nameOf.Length;i++)have.Add(i);
        Offer(0);ok&=cards[0]==-1&&cards[1]==-2&&cards[2]==-3;
        Debug.Log("CHECK map, one-time loot, wounded patrol, overnight persistence, exchange, salvage, empty deck = "+ok);
        return ok;
    }
    void CheckFrame(){
        if(waiting||Time.frameCount<5)return;
        if(Capture(0,"camp"))return;
        for(int i=0;i<65;i++){
            if(frames++>110000){Debug.LogError("Check timed out at "+runTime+" / "+page+" / day "+day+" / "+hero);Application.Quit(2);return;}
            if(page==Page.Camp){Click(QuarryButton(hunt).center);Click(start.center);continue;}
            if(page==Page.Council){
                if(route.Count==0){
                    var closest=Target();
                    if(closest!=null)Pin(Point(closest.p));
                    var counter=sites.Find(s=>!s.done&&s.type==CounterType&&s!=closest&&!Outside(s.p));
                    if(counter!=null)Pin(Point(counter.p));
                }
                if(Capture(day==1?12:13,"map"+day))return;
                daysVisited++;Depart();continue;
            }
            if(page==Page.Choice){
                if(Capture(1,"choice"))return;
                if(dawn&&Capture(2,"dawn"))return;
                int pick=choices++%3;
                if(!Master(CounterType))for(int j=0;j<3;j++)if(cards[j]/6==CounterType){pick=j;break;}
                Pick(pick);continue;
            }
            if(page==Page.Exchange){
                if(Capture(17,"exchange"))return;
                int remove=order.FindIndex(id=>id/6!=CounterType);
                Exchange(pending/6==CounterType&&!Master(CounterType)?remove:-1);
                continue;
            }
            if(page==Page.Pause){page=Page.Run;continue;}
            if(page==Page.Refuge){
                if(Capture(14,"shelter"))return;
                Debug.Log("CHECK hunt "+hunt+" build "+string.Join("/",school));
                while(souls>=Cost)Upgrade();
                EnterFinal();continue;
            }
            if(page==Page.Result){
                if(Capture(3,"result"))return;
                Debug.Log("CHECK hits "+string.Join("/",checkHits)+" evades="+checkEvades+" visits="+visits+" altars="+attended);
                Debug.Log("CHECK contract="+hunt+" won="+won+" nightWins="+nightWins+" bank="+bank+" day="+day+" hp="+health);
                bool ok=won&&nightWins==2&&daysVisited==2&&cleared>=4&&order.Count>=4;
                Open(Page.Camp);Buy(0);NewRun();
                ok&=life==112&&order.Count==0&&cleared==0&&route.Count==0;
                Open(Page.Run);souls=123;Fall("test");
                ok&=lost==123&&souls==0;
                StartNight();Fall("test");ok&=health>0&&!revive;Fall("test");
                ok&=page==Page.Result&&!won;
                ok&=CheckWorldRules();ok&=VerifyPowers();
                if(filmTarget!=null){RenderTexture.ReleaseTemporary(filmTarget);Destroy(film);}
                if(!ok){Debug.LogError("CHECK failed");Application.Quit(3);}
                else{Debug.Log("CHECK PASS expedition, reset, death, revival");RequestExit();}
                waiting=true;return;
            }

            if(health<life-49)Drink();
            V goal=focus;
            bool danger=false;
            bool retreat=!night&&(clock<14||Outside(hero));
            if(!night&&!retreat){
                Site nearest=null;float best=float.MaxValue;
                foreach(var s in sites){
                    if(s.done||Outside(s.p))continue;
                    float d=(s.p-hero).magnitude;
                    if(s==pledge)d=0;
                    else if(s.type==CounterType&&!Master(CounterType))d*=.4f;
                    if(d<best){nearest=s;best=d;}
                }
                if(nearest!=null)goal=nearest.p;
                var nearby=Nearby();
                if(nearby!=null&&!nearby.done&&!nearby.active&&(nearby.ready||!nearby.combat)){
                    Interact();visits++;
                    if(nearby.type==Altar){attended++;while(souls>=Cost)Upgrade();}
                    continue;
                }
            }
            float near=9999;
            foreach(var e in mobs){
                float d=(e.p-hero).magnitude;
                if(d<near&&d<575){near=d;if(!retreat)goal=e.p;}
                if(e.wind>0&&e.wind<.115f&&d<225&&e.move!=4)danger=true;
            }
            if(!night&&elapsed>.25f&&Capture(4,"day"))return;
            if(!night&&day==2&&elapsed>4&&(seen&(1<<18))==0){
                page=Page.Pause;Capture(18,"pause");return;
            }
            if(!night&&mobs.Exists(e=>e.wind>0)&&Capture(5,"warning"))return;
            if(attack>=0&&hitStop>0&&Capture(6,"strike"))return;
            if(attack==3&&hitStop>0&&Capture(10,"dashcut"))return;
            if(attack==2&&hitStop>0&&Capture(11,"finisher"))return;
            if(night&&day==3&&mobs[0].move==4&&mobs[0].wind>.1f&&Capture(16,"ring"))return;
            if(night&&elapsed>.22f&&Capture(6+day,"boss"+day))return;
            if(!night&&clock<11&&Capture(15,"circle"))return;
            V mv=(goal-hero).magnitude>(near<9999?66:12)?(goal-hero).normalized:V.zero;
            if(recordMotion&&((day==1&&choices==0&&motionFrame<460)||(day==3&&elapsed<4.5f&&motionFrame<830))){
                if(elapsed==0&&day==3)Debug.Log("CHECK final footage starts at "+motionFrame);
                visual=motionFrame/60f;
                MotionFrame();
            }
            Tick(1/60f,danger?AutoAim(mv):mv,AutoAim(mv),near<192,danger,near<161);
        }
    }
}
