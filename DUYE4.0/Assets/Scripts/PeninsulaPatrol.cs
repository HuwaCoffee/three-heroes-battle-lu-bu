using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // Site zero is the non-combat landing, with no completion or bounty.
    // A road group borrows that identity, never a camp's reward or leader.
    V PassPost41()=>wild.phase==0?new V(-48,0,-89):new V(-85,0,-26);
    void PassPatrol41(){
        V home=PassPost41();float closest=WildDistance(home,out _);
        if(wild.active[0]!=0){
            if(closest>38)for(int j=mob.Count-1;j>=0;j--){
                Unit e=mob[j];if(e.wildSite==0&&e.hp>0)WildRemove(e);
            }
            return;
        }
        if(wild.left<120||closest>29||mob.Count>=20)return;
        wild.active[0]=1;
        if(wild.phase==0){
            WildSpawn(0,1,home-X*1.2f,RoundToInt(enemies[1].hp));
            WildSpawn(0,1,home+X*1.1f+Z*.73f,RoundToInt(enemies[1].hp));
        }else WildSpawn(0,3,home,RoundToInt(enemies[3].hp*1.5f));
    }
    bool RoadGuard41(Unit u,float dt){
        if(u.wait>0)return false;
        V home=PassPost41();
        float d=WildDistance(u.p,out var player);
        if(player!=null&&d<(u.cycle==0?7.6f:12)&&Dist(player.h.p,home)<14&&
           Dist(u.p,home)<13&&!WildBlocked(u.p,player.h.p)){
            u.cycle=1;return false;
        }
        if(u.act!=0&&d<12)return false;
        u.act=0;u.cycle=0;u.v=V.zero;
        V axis=wild.phase==0?X:Z;
        V goal=u.post41+axis*Sin(wild.elapsed*.56f)*3.7f;
        V dir=WildApproach(u.p,goal);
        if(dir.sqrMagnitude>.01f)u.d=PlanarTurn(u.d,dir,dt*5);
        u.Walk(dt,dir*Min(1.7f,Dist(goal,u.p)*3));u.p=WildBound(u.p);
        return true;
    }
}
