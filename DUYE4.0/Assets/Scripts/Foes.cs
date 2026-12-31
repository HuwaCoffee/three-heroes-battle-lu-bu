using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    sealed class EnemyStats
    {
        public int hp,damage;
        public float slow,fast,range,radius,wind,rest,duo,trio;
        public EnemyStats(int life,int hit,float min,float max,float reach,float area,float duration,float cooldown,float two,float three){
            hp=life;damage=hit;slow=min;fast=max;range=reach;radius=area;wind=duration;rest=cooldown;duo=two;trio=three;
        }
        public int Life(int count)=>RoundToInt(hp*(count>=3?trio:count==2?duo:1));
    }
    static readonly EnemyStats[] enemies={
        null,
        new(89,11,2.04f,2.82f,1.84f,2.22f,1.15f,1.05f,1.1f,1.2f),
        new(105,14,1.89f,1.89f,8.9f,.61f,1.45f,1.89f,1.1f,1.2f),
        new(470,23,1.85f,1.85f,2.97f,3.1f,1.68f,1.05f,1.6f,2.2f),
        new(3650,32,2.52f,2.52f,4,4.24f,1.69f,.86f,1.9f,2.8f)
    };
    int TargetCount=>_inRoom?3:1;
    Ash Living(int index){
        var c=_inRoom?_fighters[index]:this;
        return c!=null&&c.h!=null&&c.h.hp>0?c:null;
    }
    bool OnIce(V at){
        for(int i=0;i<TargetCount;i++)if(Living(i)?.InsideHigh(at)==true)return true;
        return false;
    }
    void EnemyHit(int id,float damage,V origin,Unit caster=null,bool bolt=false){
        var c=Living(id);if(c==null)return;
        if(_inRoom)_party.Activate(id);
        // A lone fighter has neither aggro sharing nor a partner to revive them.
        if(wild!=null&&wild.players==1)damage*=wild.tuning.soloDamagePercent*.01f;
        if(c._elementsActive&&caster!=null)damage=c.ElemWeaken(caster,damage);
        if(!c.DawnContact(caster,origin,bolt))c.Hurt(damage,origin);
    }
    void SwingAtParty(Unit foe,float radius,int damage){
        if(_forgeActive)ForgeBuddyHit(foe.p,radius,damage,foe);
        for(int i=0;i<TargetCount;i++){
            var c=Living(i);if(c==null||OnIce(c.h.p))continue;
            V off=c.h.p-foe.p;
            if((wild==null||!WildBlocked(foe.p,c.h.p))&&off.magnitude<radius&&(off.sqrMagnitude<.0001f||V.Dot(foe.d,off.normalized)>.04f))
                EnemyHit(i,damage,foe.p,foe);
        }
        Arc(foe.p+Y,foe.d,radius,danger,.18f);
    }
    static float ImpactRadius(Unit e)=>e.move==2?2.25f:enemies[e.kind].radius;
    static float ImpactTime(Unit e)=>e.move==1?.62f:.49f;
}
