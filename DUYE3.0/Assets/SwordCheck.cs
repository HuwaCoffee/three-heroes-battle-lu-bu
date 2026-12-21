using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // Opt-in only: -duyeTest <folder> -duyeSword [-duyeMotion].
    // Use the real input, movement and attack clocks, without spending the player's save.
    bool checkSword;
    int swordTick,swordMask,previousMove=-1,previousKey;
    bool CheckSwordFacing(){
        bool ok=true;
        SwordPose Key(int a,int d,int k)=>cuts[a].keys[d*cuts[a].stride+k];
        bool Same(SwordPose a,SwordPose b)=>(a.grip-b.grip).sqrMagnitude<1&&(a.tip-b.tip).sqrMagnitude<1;
        for(int d=0;d<SwordDirections;d++){
            V aim=Dir(d*PI/4);
            var idle=Key(0,d,0);
            bool Aligned(SwordPose key)=>V.Angle(Proj(aim),key.tip-key.grip)<16;
            ok&=Aligned(idle);
            for(int k=0;k<cuts[4].wind;k++)ok&=Aligned(Key(4,d,k));
            for(int a=0;a<4;a++){
                int next=a==3?2:(a+1)%3;
                ok&=Same(Key(a,d,cuts[a].Last),Key(next,d,0));
                ok&=Same(Key(a,d,cuts[a].stride-1),idle);
            }
            ok&=Same(Key(4,d,cuts[4].wind+cuts[4].sweep-1),Key(3,d,0));
        }
        NewRun();mobs.Clear();hero=points["P"].Pos;
        Tick(FordStep,V.zero,V.right,true,false,false);
        for(int i=0;i<30&&attack>=0;i++)Tick(FordStep,V.zero,V.right,false,false,false);
        ok&=lastDirection==0&&combo==1;
        for(int i=0;i<3;i++)Tick(FordStep,V.left,V.left,false,false,false);
        Tick(FordStep,V.zero,V.left,false,false,false);
        ok&=lastDirection<0&&Octant(face)==4&&comboWindow>0;
        Tick(FordStep,V.zero,V.left,true,false,false);
        ok&=attack==1;
        // A diagonal input into the eastern cargo stack must come to rest facing along it.
        NewRun();mobs.Clear();hero=market;
        V diagonal=new V(1,1).normalized;
        bool slid=false;
        for(int i=0;i<60;i++){
            Tick(FordStep,diagonal,diagonal,false,false,false);
            if(!walking||Octant(strideFacing)==Octant(diagonal))continue;
            int last=Octant(strideFacing);
            Tick(FordStep,V.zero,V.right,false,false,false);
            slid=!walking&&Octant(face)==last;break;
        }
        ok&=slid;
        Debug.Log("SWORD guard, gait, recovery, reversal and slide="+ok);
        return ok;
    }
    void SwordReel(){
        if(swordTick==0&&!CheckSwordFacing()){
            Debug.LogError("Sword facing check failed");waiting=true;Application.Quit(7);return;
        }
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
