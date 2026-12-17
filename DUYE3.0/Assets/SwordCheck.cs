using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // Opt-in only: -duyeTest <folder> -duyeSword [-duyeMotion].
    // Use the real input, movement and attack clocks, without spending the player's save.
    bool checkSword;
    int swordTick,swordMask,previousMove=-1,previousKey;
    void SwordReel(){
        const int segment=144;
        for(int batch=0;batch<12;batch++){
            int sample=swordTick/segment,f=swordTick%segment;
            if(sample==16){
                if(filmTarget!=null){RenderTexture.ReleaseTemporary(filmTarget);Destroy(film);}
                Debug.Log("SWORD pass=True clips=4 directions=8 builds=2 frames="+motionFrame);
                waiting=true;RequestExit();return;
            }
            int direction=sample%8;
            V aim=Dir(direction*PI/4);
            if(f==0){
                NewRun();mobs.Clear();tipTime=0;hero=points["S1"].Pos-aim*158;face=aim;
                if(sample>=8){have.Add(2);have.Add(5);SyncBuild();}
                SnapCamera();swordMask=0;previousMove=-1;
            }
            bool held=f>=9&&f<(sample>=8?38:46);
            visual=swordTick/60f;
            Tick(1f/60,V.zero,aim,held||f==89,f==85,false);
            if(attack>=0){
                int key=RoundToInt(SwordSample(attack,attackTime));
                if(Octant(face)!=direction||key<0||key>cuts[attack].Last||
                   (previousMove==attack&&previousKey>key)){
                    Debug.LogError("Bad sword sample "+sample+" frame="+f);
                    waiting=true;Application.Quit(7);return;
                }
                swordMask|=1<<attack;
                previousKey=key;
            }
            previousMove=attack;
            if(recordMotion&&sample<8)MotionFrame();
            if(f==segment-1){
                Debug.Log("SWORD case="+sample+" mask="+swordMask+" settled="+(attack<0&&dash<=0));
                if(swordMask!=15||attack>=0||dash>0){
                    Debug.LogError("Incomplete sword sequence");waiting=true;Application.Quit(7);return;
                }
            }
            swordTick++;
        }
    }
}
