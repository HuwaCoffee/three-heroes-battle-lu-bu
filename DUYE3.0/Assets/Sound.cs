using UnityEngine;
public partial class Dusk
{
    AudioSource speaker;
    AudioClip[] sounds=new AudioClip[(int)BellCue.Near+1];
    void InitAudio(){
        speaker=gameObject.AddComponent<AudioSource>();
        for(int k=0;k<(int)BellCue.Swing;k++)sounds[k]=Instrument("Foley"+k);
        SetupScore();
    }
    bool exiting;
    void RequestExit(){
        if(exiting)return;
        exiting=true;StartCoroutine(ClosePlayer());
    }
    System.Collections.IEnumerator ClosePlayer(){
        StopScore();
        if(glass!=null)Destroy(glass);
        yield return new WaitForSecondsRealtime(.4f);
        Application.Quit();
    }
    void OnDestroy(){
        hallStage?.Release();
        StopScore();
        if(glass!=null)Destroy(glass);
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
        PlayCue(k);
    }
}
