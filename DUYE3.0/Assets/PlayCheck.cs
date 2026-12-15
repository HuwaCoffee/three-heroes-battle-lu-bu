using UnityEngine;
using System.Collections;
using System.IO;
using V=UnityEngine.Vector2;

// Opt-in standalone smoke test. Uses the same simulation and rewards, isolated from PlayerPrefs.
public partial class Dusk
{
    RenderTexture checkTarget;
    bool testing,waiting,recordFrames;
    string folder;
    int frames,seen,choices,checkEvades;
    int[] checkHits=new int[4];
    void InitCheck(){
        string[] args=System.Environment.GetCommandLineArgs();
        int k=System.Array.IndexOf(args,"-duyeTest");
        testing=k>=0&&k+1<args.Length;
        recordFrames=System.Array.IndexOf(args,"-duyeFrames")>=0;
        if(testing){folder=args[k+1];Directory.CreateDirectory(folder);Random.InitState(317);quick=System.Array.IndexOf(args,"-duyeQuick")>=0;Application.runInBackground=true;}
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
    int daysVisited,visits,attended;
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
            if(page==Page.Camp){NewRun();continue;}
            if(page==Page.Council){
                if(route.Count==0){Pin(Point(Target().p));Pin(Point(sites[5].p));}
                if(Capture(day==1?12:13,"map"+day))return;
                daysVisited++;Open(Page.Run);continue;
            }
            if(page==Page.Choice){
                if(Capture(1,"choice"))return;
                if(dawn&&Capture(2,"dawn"))return;
                Pick(choices++%3);continue;
            }
            if(page==Page.Exchange){
                if(Capture(17,"exchange"))return;
                Exchange(choices%3==0?-1:(choices%RelicSlots));
                continue;
            }
            if(page==Page.Refuge){
                if(Capture(14,"shelter"))return;
                while(souls>=Cost)Upgrade();
                EnterFinal();continue;
            }
            if(page==Page.Result){
                if(Capture(3,"result"))return;
                Debug.Log("CHECK hits "+string.Join("/",checkHits)+" evades="+checkEvades+" visits="+visits+" altars="+attended);
                Debug.Log("CHECK won="+won+" nightWins="+nightWins+" bank="+bank+" day="+day+" hp="+health);
                bool ok=won&&nightWins==2&&daysVisited==2&&cleared>=4&&order.Count>=4;
                Open(Page.Camp);Buy(0);NewRun();
                ok&=life==112&&order.Count==0&&cleared==0&&route.Count==0;
                Open(Page.Run);souls=123;Fall("test");
                ok&=lost==123&&souls==0;
                StartNight();Fall("test");ok&=health>0&&!revive;Fall("test");
                ok&=page==Page.Result&&!won;
                ok&=CheckWorldRules();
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
            if(!night&&mobs.Exists(e=>e.wind>0)&&Capture(5,"warning"))return;
            if(attack>=0&&hitStop>0&&Capture(6,"strike"))return;
            if(attack==3&&hitStop>0&&Capture(10,"dashcut"))return;
            if(attack==2&&hitStop>0&&Capture(11,"finisher"))return;
            if(night&&day==3&&mobs[0].move==4&&mobs[0].wind>.1f&&Capture(16,"ring"))return;
            if(night&&elapsed>.22f&&Capture(6+day,"boss"+day))return;
            if(!night&&clock<11&&Capture(15,"circle"))return;
            V mv=(goal-hero).magnitude>(near<9999?66:12)?(goal-hero).normalized:V.zero;
            Tick(1/60f,danger?AutoAim(mv):mv,AutoAim(mv),near<192,danger,near<161);
        }
    }
}
