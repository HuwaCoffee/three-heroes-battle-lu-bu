using UnityEngine;
using System.Collections;
using System.IO;
using V=UnityEngine.Vector2;

// Opt-in standalone smoke test. Uses the same simulation and rewards, isolated from PlayerPrefs.
public partial class Dusk
{
    RenderTexture checkTarget;
    bool testing,waiting,checkLoss,recordFrames;
    string folder;
    int frames,seen,choices,checkEvades;
    int[] checkHits=new int[4];
    void InitCheck(){
        string[] args=System.Environment.GetCommandLineArgs();
        int k=System.Array.IndexOf(args,"-duyeTest");
        testing=k>=0&&k+1<args.Length;
        recordFrames=System.Array.IndexOf(args,"-duyeFrames")>=0;
        if(testing){folder=args[k+1];Directory.CreateDirectory(folder);Random.InitState(317);Application.runInBackground=true;}
    }
    IEnumerator Snap(string tag){
        waiting=true;
        checkTarget=RenderTexture.GetTemporary(Screen.width,Screen.height,24);
        GetComponent<Camera>().targetTexture=checkTarget;
        GetComponent<Camera>().Render();
        yield return new WaitForEndOfFrame();
        var prev=RenderTexture.active;
        RenderTexture.active=checkTarget;
        var tex=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);tex.Apply();RenderTexture.active=prev;
        File.WriteAllBytes(Path.Combine(folder,tag+".png"),tex.EncodeToPNG());Destroy(tex);
        GetComponent<Camera>().targetTexture=null;
        RenderTexture.ReleaseTemporary(checkTarget);checkTarget=null;
        Debug.Log("CHECK "+tag+" t="+runTime+" hp="+health+" kills="+kills+" cleared="+cleared+" build="+Loadout());
        waiting=false;
    }
    bool Capture(int n,string tag){
        if((seen&(1<<n))!=0)return false;
        seen|=1<<n;
        if(recordFrames){StartCoroutine(Snap(tag));return true;}
        Debug.Log("CHECK "+tag+" t="+runTime+" hp="+health+" kills="+kills+" cleared="+cleared+" build="+Loadout());return true;
    }
    void CheckFrame(){
        if(waiting||Time.frameCount<5)return;
        if(Capture(0,"camp"))return;
        for(int i=0;i<12;i++){
            if(frames++>25000){Debug.LogError("Check timed out");Application.Quit(2);return;}
            if(page==Page.Camp){NewRun();continue;}
            if(page==Page.Choice){
                if(Capture(1,"choice"))return;
                if(dawn&&Capture(2,"dawn"))return;
                Pick(choices++%3);continue;
            }
            if(page==Page.Result){
                if(!checkLoss){
                    if(Capture(3,"result"))return;
                    Debug.Log("CHECK hit counts "+string.Join("/",checkHits)+" evasions="+checkEvades);
                    Debug.Log("CHECK won="+won+" nightWins="+nightWins+" bank="+bank);
                    Open(Page.Camp);Buy(0);NewRun();checkLoss=true;continue;
                }
                Debug.Log("CHECK loss="+(!won)+" bank="+bank+" max="+life+" cause="+reason);NewRun();
                Debug.Log("CHECK retry="+page+" hp="+health+" cards="+order.Count);
                RequestExit();waiting=true;return;
            }
            if(checkLoss){Tick(1/60f,elapsed<1.4f?V.right:V.zero,V.right,false,false,false);continue;}
            V goal=V.zero;
            float min=9999;
            foreach(var site in sites){
                float d=(site.p-hero).magnitude;
                if(!site.done&&site.p.magnitude<Safe-20&&d<min){min=d;goal=site.p;}
            }
            float near=9999;bool danger=false;
            foreach(var e in mobs){
                float d=(e.p-hero).magnitude;
                if(d<near){near=d;goal=e.p;}
                if(e.wind>0&&e.wind<.115f&&d<225)danger=true;
            }
            if(!night&&elapsed>.25f&&Capture(4,"day"))return;
            if(!night&&mobs.Count>0&&mobs.Exists(e=>e.wind>0)&&Capture(5,"warning"))return;
            if(attack>=0&&hitStop>0&&Capture(6,"strike"))return;
            if(attack==3&&hitStop>0&&Capture(10,"dashcut"))return;
            if(attack==2&&hitStop>0&&Capture(11,"finisher"))return;
            if(night&&day==1&&mobs[0].wind>.02f&&mobs[0].wind<.31f&&Capture(7,"night"))return;
            if(night&&day==2&&attack>=0&&hitStop>0&&Capture(8,"final"))return;
            if(!night&&clock<11&&Capture(9,"circle"))return;
            V mv=(goal-hero).magnitude>(near<9999?76:12)?(goal-hero).normalized:V.zero;
            Tick(1/60f,danger?AutoAim(mv):mv,AutoAim(mv),near<192,danger,near<161);
        }
    }
}
