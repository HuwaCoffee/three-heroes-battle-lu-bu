using UnityEngine;
using V=UnityEngine.Vector3;
using static UnityEngine.Mathf;

// Test driver only. All three copies use the normal replicated command path.
public partial class Ash
{
    bool _sawWant,_dawnWireFinished,_sawGem,_sawSpare,_sawOrder;
    bool _dawnLateVolley,_dawnSplitHeard,_dawnLateOK;
    bool DawnLateInput(){
        if(wild.phase!=2||_fighters[0]?.Gear==null)return false;
        var a=_fighters[0];int cmd=0,keys=0;
        if(MySeat==0){
            int at=DawnNear();
            if(Gear.open[0]==1&&at>=0)cmd=Chisels>0?DawnRequest(DawnOp.Unlock,0,1):DawnRequest(DawnOp.Store,Token("awl").code,at*4);
            else if(Gear.open[0]==2&&!Art("q11"))cmd=DawnRequest(DawnOp.Equip,Token("q11").code,1);
            else if(Art("q11")&&_party.FightTicks%52<6)keys=CombatInput.LeftMouse;
        }
        if(a.Gear.open[0]==2&&a.Art("q11")&&a.Gem(0,'n')==1&&a.Gear.paid==125&&a.Gear.earned==DB.night1&&a.Gear.cash==DB.start+DB.night1-125){
            if(a.shots.Count==2&&!_dawnLateVolley&&Dist(a.shots[0].p,a.h.p)>5.3f){
                _dawnLateVolley=true;
                CoopShot("dawn-split-"+MySeat);
            }
            if(_dawnLateVolley&&_dawnSplitHeard&&!_dawnLateOK){
                _dawnLateOK=true;Debug.Log($"DAWN_LATE_PASS seat={MySeat} open={a.Gear.open[0]} credit={a.Gear.earned} cash={a.Gear.cash} red x2 and WaveSplit");
            }
        }
        if(cmd!=0&&Time.realtimeSinceStartup>=_nextProofAction)_nextProofAction=Time.realtimeSinceStartup+.19f;
        else cmd=0;
        CoopInput(new CombatInput{keys=keys,pressed=keys&~_botKeys,point=h.p+(Z-X*.63f)*9},cmd);
        _botKeys=keys;return true;
    }
    int _lastProofStamp=-1;
    float _nextProofAction;
    bool DawnWireBot(){
        if(_dawnWireFinished)return false;
        var a=_fighters[0];var b=_fighters[1];var c=_fighters[2];
        if(a?.Gear==null||b?.Gear==null||c?.Gear==null)return true;
        int n=Token("n").code,hit=Token("d").code,rend=Token("q11").code;
        int command=0,move=0;
        if(Gear.stamp!=_lastProofStamp){
            _lastProofStamp=Gear.stamp;
            Debug.Log($"DAWN_WIRE seat={MySeat} hero={role} time={wild.elapsed:f2} cash={Gear.cash} stamp={Gear.stamp} merchant={DawnNear()} bag={DawnPackCount()} {notice}");
        }
        if(wild.elapsed>.18f){
            if(a.Gear.wish==n&&!_sawWant){
                _sawWant=true;
                if(MySeat==1){
                    DawnPage(0);_dawnFor=0;DawnBrowse(Token(n),a.Gear.wishRow,0);
                    CoopShot("dawn-request-"+MySeat);wildPage=0;
                }
                Debug.Log($"DAWN_REQUEST_PASS observed seat={MySeat}");
            }
            if(MySeat==0&&!_sawWant)command=DawnRequest(DawnOp.Want,n);
            else if(MySeat==0&&!Art("q1"))command=DawnRequest(DawnOp.Buy,Token("q1").code);
            if(MySeat==1&&_sawWant){
                if(!Gear.sold.Contains(DawnSku(0,n)))command=DawnRequest(DawnOp.Buy,n);
                else if(_harborWire&&!Art("be12"))command=DawnRequest(DawnOp.Buy,Token("be12").code,1);
                else if(wild.elapsed>1.02f&&Gear.socket[0]==n)command=DawnRequest(DawnOp.Toss,n,1);
                else if(a.Gear.stamp>=6&&a.Gear.pack[hit]>0&&!Gear.sold.Contains(DawnSku(0,rend))){
                    if(!_sawOrder){
                        _sawOrder=true;DawnPage(0);_dawnFor=0;DawnBrowse(Token(rend),0,0);
                        CoopShot("dawn-order-"+MySeat);wildPage=0;
                    }
                    command=DawnRequest(DawnOp.Store,rend);
                }else if(Gear.pack[rend]>0)command=DawnRequest(DawnOp.Toss,rend);
            }
            if(MySeat==2){
                if(!Art("hq2"))command=DawnRequest(DawnOp.Buy,Token("hq2").code);
                else if(!Gear.sold.Contains(DawnSku(0,hit)))command=DawnRequest(DawnOp.Store,hit);
                else if(a.Gem(0,'n')==1&&Gear.pack[hit]>0)command=DawnRequest(DawnOp.Toss,hit);
            }
        }
        if(wild.stones.Count>0){
            var stone=wild.stones[0];
            float age=wild.elapsed-stone.born;
            if(age>DawnArc+.18f&&!_sawGem&&stone.item==n){
                _sawGem=true;CoopShot("dawn-ground-"+MySeat);
                Debug.Log($"DAWN_STONE seat={MySeat} at={stone.at} visible={_dawnObjects.ContainsKey(stone.serial)}");
            }
            if(age>DawnArc+1f&&MySeat==0){
                V delta=stone.at-h.p;
                if(DawnNearest()==null)move=(delta.x<-.42f?1:delta.x>.42f?2:0)|(delta.z>.42f?4:delta.z<-.42f?8:0);
                else command=DawnRequest(DawnOp.Pick,stone.serial,stone.serial>>8);
            }
        }
        if(MySeat==0&&Gear.pack[n]==1)command=DawnRequest(DawnOp.Equip,n,0);
        if(MySeat==0&&Gear.pack[hit]==1&&Gear.stamp<6)command=DawnRequest(DawnOp.Equip,hit,1);
        if(_sawWant&&a.Gear.wish==0&&a.Gem(0,'n')==1&&a.Gear.pack[hit]==1&&a.Gear.stamp>=6&&a.Gear.open[0]==1&&a.Gem(0,'d')==0&&
            a.Gear.cash==10&&a.Gear.pack[rend]==1&&b.Gear.cash==(_harborWire?10:30)&&c.Gear.cash==0&&wild.stones.Count==0&&_sawGem&&c.Art("hq2")){
            if(!_sawSpare){
                _sawSpare=true;DawnPage(-1);CoopShot("dawn-trade-"+MySeat);wildPage=0;
            }
            _dawnWireFinished=true;
            Debug.Log($"DAWN_WIRE_PASS seat={MySeat} swordQty=2 locked=true drops=3 ordered=q11 cash={a.Gear.cash}/{b.Gear.cash}/{c.Gear.cash}");
        }
        if(command!=0&&Time.realtimeSinceStartup>=_nextProofAction)_nextProofAction=Time.realtimeSinceStartup+.14f;
        else command=0;
        CoopInput(new CombatInput{keys=move,point=h.p+Z*3},command);return true;
    }
}
