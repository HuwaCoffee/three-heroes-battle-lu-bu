using UnityEngine;
using static UnityEngine.Mathf;
public partial class Dusk
{
    AudioSource speaker;
    AudioClip[] sounds=new AudioClip[17];
    void InitAudio(){
        speaker=gameObject.AddComponent<AudioSource>();
        var rng=new System.Random(481);
        for(int k=0;k<sounds.Length;k++){
            int len=(int)(44100*new float[]{.14f,.23f,.22f,.32f,.185f,.35f,.32f,.18f,.27f,.57f,.29f,.44f,.38f,.6f,.35f,.29f,.47f}[k]);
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
                    7=>(raw-filtered)*Exp(-28*u)*.75f+thud*.85f,
                    8=>((raw-filtered)*Pow(Max(0,Cos(u*46)),5)+wind*.6f)*(1-u),
                    9=>(thud+low*2.2f+filtered*.54f)*Exp(-3*u),
                    10=>(wind*.74f+low*1.6f)*Sin(PI*Pow(u,.53f))+(raw-filtered)*Exp(-12*u)*.12f,
                    11=>(low*2.3f+filtered*.44f+thud*.69f)*Exp(-5*u)+raw*Pow(Max(0,raw),17)*.16f*(1-u),
                    12=>(wind*1.42f+low*1.8f+thud*.52f)*(1-u),
                    13=>(low*1.74f+filtered*.6f)*Exp(-u*3)+wind*.52f,
                    14=>((raw-filtered)*.61f+thud*.53f)*Exp(-11*u)+Pow(Abs(raw),24)*filtered*.73f*(1-u),
                    15=>(raw-filtered)*.52f*Exp(-25*u)+wind*.95f+low*Exp(-5*u),
                    16=>(thud*.83f+low*1.95f+filtered*.63f)*Exp(-4*u)+raw*.4f*Exp(-60*Abs(u-.19f)),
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
        hallStage?.Release();
        if(speaker!=null)speaker.Stop();
        foreach(var clip in sounds)if(clip!=null)Destroy(clip);
        if(glyph!=null)Destroy(glyph);
        if(paint!=null)Destroy(paint);
        if(mat!=null)Destroy(mat);
        if(_firePaint!=null)Destroy(_firePaint);
        if(hillside!=null)Destroy(hillside);
        if(atlasMap!=null)Destroy(atlasMap);
        if(shoreMap!=null)Destroy(shoreMap);
        if(font!=null)Destroy(font);
        if(title!=null)Destroy(title);
    }
    void Sound(int k){
        if(testing&&recordMotion&&(_burnRun||_pathRun||_vigilCheck))FilmSound(k);
        if(!muted&&!testing)speaker.PlayOneShot(sounds[k],k==4?.65f:.51f);
    }
}
