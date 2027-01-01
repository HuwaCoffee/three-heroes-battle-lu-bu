using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // Use the camp's existing identity. These escorts never own a second drop,
    // award individual XP or consume the last slots needed by a flank/standard.
    void WildVanguard(int id,V centre,bool large){
        if(mob.Count>=21)return;
        WildDistance(centre,out var player);
        V toward=player==null?-Z:(player.h.p-centre).normalized;
        if(toward.sqrMagnitude<.25f)toward=-Z;
        V across=V.Cross(Y,toward);
        int target=wild.tuning.vanguardCount+(large?1:0)+(wild.phase==2?2:0);
        int placed=0;
        for(int slot=0;slot<24&&placed<target&&mob.Count<21;slot++){
            // Two offset ranks. Open sides of a narrow approach serve as fallback.
            int row=slot/3;
            float lateral=(slot%3-1)*1.52f+(row%2==0?-.32f:.36f);
            V axis=row<4?toward:row<6?across:-across;
            var test=centre+axis*(6.6f-1.32f*(row%4))+V.Cross(Y,axis)*lateral;
            var point=WildBound(test);
            if((point-test).sqrMagnitude>.16f||WildDistance(point,out _)<3.4f||OnIce(point))continue;
            if(WildBlocked(centre,point)||Abs(Floor41(point)-Floor41(centre))>1.35f)continue;
            bool clear=true;
            for(int j=0;j<mob.Count;j++)
                if((mob[j].p-point).sqrMagnitude<1.12f){clear=false;break;}
            if(!clear)continue;
            var g=WildSpawn(id,1,point,Max(1,RoundToInt(enemies[1].hp*(wild.phase==2?.84f:.65f))));
            if(g==null)break;
            g.vanguard=true;
            g.speed*=1.15f;
            g.cool=.87f+placed*.14f;
            placed++;
        }
    }
    static bool CanSweep(Unit u)=>u.kind>0&&u.kind<=2&&!u.wildLead&&!u.wildBanner&&u.wildSite>=0&&u.wildSite<WildFirst;
    // A direct finisher carries through the nearest group once. Secondary and
    // damage-over-time kills cannot start a second wave.
    void WildCarryThrough(Unit fallenUnit,int damage){
        float reach=wild.tuning.sweepRadius;
        int count=0;
        for(int i=0;i<mob.Count&&count<3;i++){
            Unit next=mob[i];
            if(!Live(next)||next.wildSite!=fallenUnit.wildSite||!CanSweep(next))continue;
            var delta=next.p-fallenUnit.p;
            if(delta.sqrMagnitude>reach*reach||WildBlocked(fallenUnit.p,next.p)||
                Abs(Floor41(next.p)-Floor41(fallenUnit.p))>1.1f)continue;
            int power=Max(1,RoundToInt(damage*(wild.tuning.sweepDamagePercent*.01f)));
            Hit(next,power,3,fallenUnit.p,0);
            if(next.hp>0){
                next.stun=Max(next.stun,.15f);
                next.v+=delta.normalized*2.8f;
                next.act=0;
            }
            LineFx(fallenUnit.p+Y*.61f,next.p+Y*.59f,.065f,gold,.115f);
            count++;
        }
        if(count>0){
            Ring(fallenUnit.p,1.38f,gold,.19f);
            PlayFrom("Harvest",fallenUnit.p,.48f,.93f+.05f*count);
        }
    }
    int OpeningBonus(Unit e)=>e.wildSite>=WildFirst?wild.tuning.nightCounterPercent:wild.tuning.openingDamagePercent;
    void WildNightCounter(Unit attacker){
        if(wild==null||attacker==null||!attacker.wildLead||attacker.wildSite<WildFirst||
            wild.ward>0||attacker.wildOpening>0||attacker.hp<=0)return;
        attacker.wildOpening=WildOpeningDuration(attacker);
        Ring(attacker.p,attacker.size*1.44f,gold,.51f);
        PlayFrom("GuardBreak",attacker.p,.55f,.88f);
    }
}
