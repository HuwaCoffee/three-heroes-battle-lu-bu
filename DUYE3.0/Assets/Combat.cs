using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
using System.Collections.Generic;

public partial class Dusk
{
    void MoveHero(float dt,V mv,V aim,bool skill){
        dashLanded=false;
        if(dashBuf>0&&dashCd<=0&&dash<=0){
            dashBuf=0;attack=-1;dashDir=Unit(mv,aim);face=dashDir;depthFacing=DepthOf(dashDir);
            cast=recoil=0;ghostTimer=0;lastSword=-1;
            dash=.156f;dashCd=DashDelay;dashLink=.405f;inv=Max(inv,.245f);serial++;
            Sound(2);if(Has(6)){Area(hero,147,42);Ring(hero,Mint,147,.32f);}
        }
        if(skill&&skillCd<=0){
            cast=.255f;recoil=0;OnPulse();
            skillBuf=0;skillCd=day==3&&vow==2?3:6;inv=Max(inv,.22f);shake=6;Sound(3);
            Ring(hero,Gold,SkillRadius,.36f);Burst(hero,Gold,34,530);
            Area(hero,SkillRadius,Has(13)?79:51);
            if(Has(12)&&mobs.Exists(e=>(e.p-hero).magnitude<SkillRadius+e.r))Chain(hero);
            if(Has(16))for(int i=0;i<12;i++)Fire(hero,Dir(i*PI/6),true,21);
            if(Has(17)){dashCd=0;Heal(10);}
        }
        walking=false;
        if(dash>0){
            if(ghostTimer<=0){
                Effect(hero,dashDir,Mint,.155f,1-dash/.156f,3);
                ghostTimer=.027f;
            }
            Travel(dashDir*Min(dt,dash)*1250);dash-=dt;
            dashLanded=dash<=0;
            if(dashLanded&&Joined(1)){
                Area(hero,148,33);Ring(hero,Blue,148,.24f);Proc("流火");
            }
            if(Has(7))foreach(var e in mobs)if(e.hp>0&&e.mark!=serial&&(hero-e.p).magnitude<e.r+36&&CanHit(e)){
                Damage(e,30,dashDir);e.mark=serial;
            }
        }else{
            if(attack<0&&atkBuf>0){
                attack=dashLink>0?3:comboWindow>0?combo:0;
                face=aim;attackTime=atkBuf=dashLink=0;pursued=false;serial++;
                Sound(attack>=2?1:0);
            }
            if(attack>=0){
                int a=attack;
                float prev=attackTime;attackTime+=dt*Speed(a);
                float u=Clamp01((attackTime-starts[a])/sweeps[a]);
                float b=Clamp01((prev-starts[a])/sweeps[a]);
                if(attackTime<starts[a]+sweeps[a]){
                    if(!mobs.Exists(e=>e.hp>0&&(hero-e.p).magnitude<e.r+58&&CanHit(e)&&V.Dot(e.p-hero,face)>0))
                        Travel(face*dt*(a==3?390:121));
                }
                if(u>b){
                    if(b==0){
                        if(a>=2&&Has(0))Fire(hero,face,true,39);
                        if(a==3&&Has(9))for(int i=-2;i<=2;i++)Fire(hero,Dir(Angle(face)+i*.32f),true,22);
                    }
                    float center=ArcAt(a,(u+b)*.5f);
                    foreach(var e in mobs){
                        if(e.hp<=0||e.mark==serial)continue;
                        V d=e.p-hero;
                        if(d.magnitude>Range(a)+e.r||!CanHit(e))continue;
                        float delta=Abs(DeltaAngle(center*Rad2Deg,Angle(d)*Rad2Deg))*Deg2Rad;
                        if(delta>spans[a]*(u-b)+Atan2(e.r+13,d.magnitude)&&d.magnitude>e.r+14)continue;
                        e.mark=serial;
                        OnBlade(e,a);
                        float power=powers[a]*(a==2&&Has(4)?1.85f:a==3&&HasPair(1)?1.35f:1);
                        if(a==2&&Master(0))power*=1.4f;
                        Damage(e,power,face,a>=2?380:182);
                        if(testing)checkHits[a]++;
                        bladeHits++;hitStop=Max(hitStop,a>=2?.057f:.031f);shake=Max(shake,a>=2?7:3);
                        Burst(e.p,Color.white,a>=2?15:8,330);
                        Effect(e.p,V.zero,Gold,.112f,a>=2?55:35,4);Sound(4);
                        if(a==2&&Has(1)){Area(e.p,130,29);Ring(e.p,Mint,130,.25f);}
                        if(Has(3)&&bladeHits%4==0)Chain(e.p);
                        if(Has(10)&&a==3)Heal(4);
                        if(Has(14)&&e.boss)Heal(1);
                        if(Has(15))skillCd-=.6f;
                    }
                }
                if(attackTime>=ends[a]){
                    FinishSword(a);
                    combo=a==3?(Has(11)?2:0):(a+1)%3;comboWindow=.37f;attack=-1;
                }
            }
            float walkSpeed=attack<0?1:attackTime>=starts[attack]+sweeps[attack]?.86f:.36f;
            V origin=hero;
            Travel(mv*(dt*274*walkSpeed));
            if(mv.sqrMagnitude>0&&attack<0)face=mv;
            Locomotion(hero-origin,mv);
        }
        if((attack>=0||dash>0||cast>0)&&Abs(face.x)>.07f)heading=face.x<0?-1:1;

    }
    void Heal(float n){
        if(health>=life)return;
        FloatNumber(hero,CeilToInt(Min(life-health,n)),true);
        health=Min(life,health+n);
    }
    void FloatNumber(V at,float value,bool recovery){
        int amount=RoundToInt(value);
        V origin=at+new V(recovery?-44:24,recovery?-57:-32);
        for(int i=fx.Count-1;i>=0;i--){
            Fx f=fx[i];
            if(f.kind!=2||f.total-f.life>.16f||recovery!=(f.color==Mint)||(f.p-origin).sqrMagnitude>48*48)continue;
            if(int.TryParse(f.text,out int prev)){
                f.text=(recovery?"+":"")+(prev+amount);
                if(!recovery){f.size=22;f.color=Gold;}
                return;
            }
        }
        Effect(origin,new V(recovery?-21:26,-119),recovery?Mint:value>=40?Gold:Ivory,.46f,
               recovery||value<40?16:22,2,(recovery?"+":"")+amount);
    }
    void Damage(Enemy e,float n,V dir,float force=126){
        n*=Power*(e.fracture>0?1.25f:1);
        if(e.type==6)n*=e.ward>0?.42f:e.stun>0?1.5f:1;
        if(e.type==5&&e.hp>=e.max*.5f&&e.hp-n<e.max*.5f){
            e.seq=0;e.wind=e.rest=e.charge=e.cd=0;
            Tip("末钟回响  ·  靠近敲钟人");
        }
        if(e.watch!=null)Engage(e,true);
        else if(!e.boss){e.alert=true;e.lostSight=0;e.site?.RaiseAlarm();}
        e.hp-=n;e.flash=.103f;e.push+=dir*(e.boss?force*.1f:force);
        if(!e.boss&&e.wind<=0&&e.charge<=0)e.stun=e.watch==null?.09f:Max(e.stun,.09f);
        FloatNumber(e.p,n,false);
        Burst(e.p,Mint,5,190);
    }
    void Area(V center,float r,float amount){
        foreach(var e in mobs)if(e.hp>0&&(e.p-center).magnitude<=r+e.r&&!onBridge&&Visible(center,e.p))Damage(e,amount,Unit(e.p-center,face),260);
    }
    void Chain(V center){
        int n=0;
        foreach(var e in mobs)if(e.hp>0&&(e.p-center).magnitude<395&&!onBridge&&Visible(center,e.p)){
            Effect(e.p,V.zero,Mint,.19f,0,5);Damage(e,35,face);
            if(++n>=4)break;
        }
    }
    void Hurt(float n,V dir){
        if(inv>0||health<=0){
            if(testing&&dash>0)checkEvades++;
            return;
        }
        recoil=.18f;cast=0;inv=.7f;health-=n;bruise=.26f;shake=9;hitStop=.057f;
        Travel(dir*19);
        Burst(hero,Red,15,233);Sound(3);
    }
    bool Mobilise(Enemy e,float dist,float dt){
        float leash=e.captain?2200:e.site!=null&&e.site.type==Keep?1500:1100;
        if(e.returning){
            var goal=Next(e.p,e.home,e.path);
            e.p=Slide(e.p,V.ClampMagnitude(goal-e.p,dt*257));
            if((e.p-e.home).sqrMagnitude<30*30){e.returning=false;e.alert=false;e.p=e.home;e.path.Clear();}
            return false;
        }
        if(!e.alert){
            if(dist>(e.type==1?535:460)||!CanHit(e))return false;
            e.alert=true;
            e.site?.RaiseAlarm();
            e.cd=.31f;
        }
        if(dist>780||!CanHit(e))e.lostSight+=dt;else e.lostSight=0;
        if((e.p-e.home).sqrMagnitude>leash*leash||e.lostSight>3){
            e.alert=false;e.returning=true;e.lostSight=e.wind=e.charge=0;e.path.Clear();
            return false;
        }
        return true;
    }
    bool HasAttackSlot(bool caster){
        int count=0;
        foreach(var e in mobs)if(e.hp>0&&(e.wind>0||e.charge>0)&&(e.type==1)==caster)count++;
        return count<(caster?2:3);
    }
    void Follow(Enemy e,V goal,float speed,float dt){
        V waypoint=Next(e.p,goal,e.path);
        e.p=Slide(e.p,V.ClampMagnitude(waypoint-e.p,speed*dt));
    }
    // Relocate through real streets between patterns. The lord remains hittable in transit.
    bool Reposition(Enemy e,float dt){
        if(e.type==7)return false;
        e.shiftTimer-=dt;
        if(e.shiftTimer<=0&&e.contact<=0){
            e.contact=4.8f;e.shiftTimer=day==1?13:11;
            float flank=e.p.x<focus.x?1:-1;
            e.home=Stand(focus+(day==1?new V(flank*1180,flank>0?278:-470):
                day==2?new V(flank*472,e.p.y<focus.y?394:-746):
                new V(flank*1080,e.p.y<focus.y?540:-405)));
            e.path.Clear();Ring(e.home,Gold,144,.6f);
        }
        if(e.contact<=0)return false;
        e.contact-=dt;
        if((e.p-e.home).sqrMagnitude<104*104){e.contact=0;e.cd=0;return false;}
        e.dir=Unit(e.home-e.p,e.dir);
        e.facing=e.dir.x<0?-1:1;
        Follow(e,e.home,day==1?487:375,dt);
        return true;
    }
    int Rays(Enemy e)=>e.type==7?(e.hp<e.max*.5f?24:18):e.boss?(day==1?9:day==2?13:16):1;
    void EnemyAI(Enemy e,float dt){
        e.fracture-=dt;
        if(e.type==6&&e.ward<=0){
            e.wardDelay-=dt;
            if(e.wardDelay<=0){e.ward=6;Ring(e.p,Blue,138,.27f);}
        }
        e.age+=dt;e.flash-=dt;e.stun-=dt;e.rest-=dt;e.cd-=dt;
        if(e.charge<=0&&e.wind<=0)e.p=Slide(e.p,e.push*dt);
        e.push*=Exp(-12*dt);
        V d=hero-e.p;float dist=d.magnitude;
        if(!e.boss){
            bool engaged=e.watch!=null?WatchDuty(e,dist,dt):Mobilise(e,dist,dt);
            if(!engaged)return;
        }
        if(e.charge>0){
            if(e.watch!=null){LancerRush(e,dt);return;}
            V prev=e.p;e.p=Slide(e.p,e.dir*Min(dt,e.charge)*(e.length/.23f));
            if((prev-e.p).sqrMagnitude<1&&e.charge>.025f){e.charge=0;e.stun=.75f;}e.charge-=dt;
            if((e.p-hero).magnitude<e.width+10&&CanHit(e))Hurt(e.boss?19:14,e.dir);

            if(e.charge<=0){
                e.rest=.68f;
                if(day==1&&e.boss&&e.hp<e.max*.5f&&e.stun<=0&&e.move==2){
                    e.move=6;e.wind=e.total=.68f;e.dir=Unit(hero-e.p,e.dir);e.facing=e.dir.x<0?-1:1;
                }
            }
            return;
        }
        if(e.wind>0){
            e.wind-=dt;
            if(e.wind<=0){
                e.rest=e.boss?.6f:.53f;e.cd=e.rest+(e.boss?.15f:.62f);
                Sound(1);
                switch(e.move){
                    case 5:QueenShift(e);break;
                    case 4:
                        Ring(e.p,Coral,430,.33f);
                        if(dist>135&&dist<430&&CanHit(e))Hurt(26,Unit(d,V.down));
                        break;
                    case 0:
                        Effect(e.p,e.dir,Red,.19f,e.reach,6);
                        if(dist<e.reach+10&&CanHit(e)&&V.Dot(Unit(d,e.dir),e.dir)>Cos(1.26f))Hurt(e.boss?17:11,e.dir);
                        break;
                    case 1:
                        int rays=Rays(e);
                        for(int i=0;i<rays;i++)Fire(e.p,Dir(Angle(e.dir)+i*2*PI/rays),false,e.boss?12:9);
                        break;
                    case 6:case 2:e.charge=.23f;break;
                    case 3:
                        Ring(e.p,Red,e.reach,.28f);
                        if(dist<e.reach+10&&CanHit(e))Hurt(21,Unit(d,V.down));
                        if(day>=2)for(int i=0;i<8;i++)Fire(e.p,Dir(i*PI*.25f),false,11);
                        break;
                }
            }
            return;
        }
        if(e.rest>0||e.stun>0||e.age<.3f)return;
        if(e.boss&&!Final&&(e.p-focus).sqrMagnitude>2200*2200){
            e.home=focus;e.contact=4;e.shiftTimer=7;
            Follow(e,focus,394,dt);return;
        }
        if(e.boss&&Reposition(e,dt))return;
        if(!CanHit(e)||e.boss&&dist>780){
            Follow(e,hero,e.boss?354:e.speed,dt);return;
        }
        e.dir=Unit(d,e.dir);
        if(Abs(e.dir.x)>.09f)e.facing=e.dir.x<0?-1:1;
        int move=e.type;
        if(e.watch!=null&&WatchFootwork(e,dist,dt))return;
        if(e.boss){
            int phase=e.seq%4;
            if(day==1)move=phase==0||phase==2?2:phase==1?0:3;
            else if(day==2)move=phase%2==0?1:phase==1?3:2;
            else if(e.type==6)move=phase switch{0=>2,1=>3,2=>0,_=>e.hp<e.max*.5f?2:0};
            else if(e.type==7)move=phase switch{0=>1,1=>3,2=>5,_=>1};
            else if(e.hp<e.max*.5f)move=phase switch{0=>4,1=>3,2=>1,_=>2};
            else move=phase switch{0=>2,1=>0,2=>1,_=>3};
        }
        float want=move==5?540:move==4?420:move==1?372:move==2?e.length-16:e.reach*.84f;
        var screen=ScreenPos(e.p);
        if(e.cd<=0&&dist<want&&screen.x>14&&screen.x<1266&&screen.y>42&&screen.y<686
           &&(e.boss||HasAttackSlot(e.type==1))&&(e.watch==null||WatchOpening(e))){
            if(e.watch!=null){e.site.watch.nextStart=runTime+AttackGap;e.watch.pinned=0;}
            e.move=move;e.seq++;
            e.total=e.wind=(move==5?.86f:move==4?1.15f:move==3?.92f:move==2?.75f:move==1?.78f:.58f)*(e.type==4?.86f:e.type>=5?.83f:1);
            if(e.boss)Sound(6);
        }else{
            if(dist>want*.75f)e.p=Slide(e.p,e.dir*(dt*e.speed));
            else if(e.type==1&&dist<162)e.p=Slide(e.p,-e.dir*(dt*e.speed));
            foreach(var other in mobs)if(other!=e&&(other.p-e.p).sqrMagnitude<120*120){
                V sep=e.p-other.p;
                if(sep.magnitude<e.r+other.r+10)e.p=Slide(e.p,sep.normalized*(dt*87));
            }

        }
    }
    void Fire(V p,V dir,bool ally,float damage){
        if(ally&&onBridge)return;
        shots.Add(new Shot{p=p,v=dir*(ally?585:278),ally=ally,r=ally?26:11,life=ally?.88f:2.5f,damage=damage,
            struck=ally?new HashSet<Enemy>():null});
    }
    void Projectiles(float dt){
        for(int i=shots.Count-1;i>=0;i--){
            var s=shots[i];s.life-=dt;s.p+=s.v*dt;
            if(!OpenAt(s.p)){shots.RemoveAt(i);continue;}
            if(s.ally){
                foreach(var e in mobs)if(e.hp>0&&(s.p-e.p).magnitude<e.r+s.r&&Visible(s.p,e.p)&&s.struck.Add(e))Damage(e,s.damage,s.v.normalized);
            }else if(!onBridge&&(hero-s.p).magnitude<s.r+14&&Visible(s.p,hero)){
                Hurt(s.damage,s.v.normalized);s.life=0;
            }
            if(s.life<=0)shots.RemoveAt(i);
        }
    }
    void Effect(V p,V v,Color c,float t,float size,int kind=0,string text=null){
        fx.Add(new Fx{p=p,v=v,color=c,life=t,total=t,size=size,kind=kind,text=text});
    }
    void Ring(V p,Color c,float size,float t)=>Effect(p,V.zero,c,t,size,1);
    void Burst(V p,Color c,int count,float speed){
        for(int i=0;i<count;i++)Effect(p,Random.insideUnitCircle*speed,c,Random.Range(.11f,.34f),Random.Range(2f,6));
    }
}
