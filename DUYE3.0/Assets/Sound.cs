using UnityEngine;
using static UnityEngine.Mathf;
public partial class Dusk
{
    AudioSource speaker;
    AudioClip[] sounds=new AudioClip[7];
    void InitAudio(){
        speaker=gameObject.AddComponent<AudioSource>();
        var rng=new System.Random(481);
        for(int k=0;k<7;k++){
            int len=(int)(44100*new float[]{.14f,.23f,.22f,.32f,.185f,.35f,.32f}[k]);
            var data=new float[len];float filtered=0,low=0;
            for(int i=0;i<len;i++){
                float u=i/(float)len,t=i/44100f;
                float raw=(float)rng.NextDouble()*2-1;
                filtered+=(raw-filtered)*(.06f+.45f*(1-u));low+=(filtered-low)*.06f;
                float thud=Sin(t*6.283f*(119-65*u))*Exp(-u*7);
                float wind=(filtered-low)*Sin(PI*Pow(u,.69f))*(1-u);
                float sample=k switch {
                    0=>wind,1=>wind+low*.32f*(1-u),2=>low*2*Sin(PI*u),
                    3=>thud*.85f+filtered*Exp(-u*4),
                    4=>raw*Exp(-57*u)+thud*.83f+filtered*Exp(-8*u),
                    5=>(raw-filtered)*Exp(-u*5)*.4f+wind*.4f,
                    _=>low*Sin(PI*u)*1.7f
                };
                data[i]=Clamp(sample*Min(1,i/26f),-1,1);
            }
            sounds[k]=AudioClip.Create("fx"+k,len,1,44100,false);
            sounds[k].SetData(data,0);
        }
    }
    bool exiting;
    void RequestExit(){
        if(exiting)return;
        exiting=true;StartCoroutine(ClosePlayer());
    }
    System.Collections.IEnumerator ClosePlayer(){
        speaker.Stop();speaker.enabled=false;
        yield return new WaitForSecondsRealtime(.4f);
        Application.Quit();
    }
    void OnDestroy(){
        if(speaker!=null)speaker.Stop();
        foreach(var clip in sounds)if(clip!=null)Destroy(clip);
        if(glyph!=null)Destroy(glyph);
        if(paint!=null)Destroy(paint);
        if(mat!=null)Destroy(mat);
        if(hillside!=null)Destroy(hillside);
        if(atlasMap!=null)Destroy(atlasMap);
        if(shoreMap!=null)Destroy(shoreMap);
        if(font!=null)Destroy(font);
        if(title!=null)Destroy(title);
    }
    void Sound(int k){
        if(!muted&&!testing)speaker.PlayOneShot(sounds[k],k==4?.65f:.51f);
    }
}
