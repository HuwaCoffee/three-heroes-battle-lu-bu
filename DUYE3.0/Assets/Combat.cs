using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
using System.Collections.Generic;

public partial class Dusk
{
    void MoveHero(float dt,V mv,V aim,bool skill){
        dashLanded=false;
        walking=false;
        bool returning=dashBuf>0&&CanCancelRole&&UseBack();
        if(dashBuf>0&&(returning||dashCd<=0)&&dash<=0&&CanCancelRole){
            // Evading from neutral preserves a Q or R tapped on the same frame.
            if(action==KnightAction.Free)FinishAction();else CancelKnight();
            dashBuf=0;attack=-1;comboWindow=0;dashDir=returning?Unit(_recall-hero,-face):Unit(mv,aim);
            face=dashDir;depthFacing=DepthOf(dashDir);
            cast=recoil=0;ghostTimer=0;lastSword=-1;
            RelicUsed(6);RelicUsed(8);
            StartFireDash(returning);
            _styleDash=NativePath&&!onBridge;
            dash=returning?_backTravel:.156f;
            dashCd=returning?Max(.56f,dashCd):DashDelay;
            dashLink=dash+(_hotDash?.31f:.249f);inv=Max(inv,dash+(returning?.048f:.089f));serial++;
            if(!_hotDash)Sound(2);
            if(Has(6)){Area(hero,147,42);Ring(hero,Mint,147,.32f);}
        }
        if(dash<=0&&KnightStep(dt,mv,aim,skill))return;
        if(dash>0){
            if(ghostTimer<=0){
                Effect(hero,dashDir,_hotDash?FlameGold:Mint,.155f,DashProgress,3);
                ghostTimer=.027f;
            }
            V start=hero;
            if(_comingBack)hero=V.MoveTowards(hero,_recall,Min(dt,dash)*firePath.returnSpeed);
            else Travel(dashDir*Min(dt,dash)*1250);
            if(_hotDash)TraceFire(start,hero);
            dash-=dt;
            dashLanded=dash<=0;
            if(dashLanded){ClassStep(_tripStart);FinishFireDash();}
            if(dashLanded)TriggerStone(Binding.Step,hero);
            if(dashLanded&&Joined(1)){
                Area(hero,148,33);Ring(hero,Blue,148,.24f);Proc("流火");
            }
            if(Has(7))foreach(var e in mobs)if(e.hp>0&&e.mark!=serial&&(hero-e.p).magnitude<e.r+36&&CanHit(e)){
                RelicUsed(7);Damage(e,30,dashDir);e.mark=serial;
            }
        }else{
            if(attack<0&&atkBuf>0){
                attack=dashLink>0?3:comboWindow>0?combo:0;
                if(job==Job.Bard)StartVerse(attack);
                linkedHeavy=attack==2&&lastSword==3;
                face=aim;attackTime=atkBuf=dashLink=0;pursued=bladeConnected=false;serial++;
                if(job==Job.Knight)BladeCue(BellCue.Swing);else Sound(attack>=2?1:0);
            }
            if(attack>=0){
                int a=attack;
                float prev=attackTime;attackTime+=dt*Speed(a);
                float u=Clamp01((attackTime-starts[a])/sweeps[a]);
                float b=Clamp01((prev-starts[a])/sweeps[a]);
                if(job!=Job.Mage&&job!=Job.Bard&&attackTime<starts[a]+sweeps[a]){
                    if(!mobs.Exists(e=>e.hp>0&&(hero-e.p).magnitude<e.r+58&&CanHit(e)&&V.Dot(e.p-hero,face)>0))
                        Travel(face*dt*(a==3?390:121));
                }
                if(u>b){
                    if(b==0){
                        if(!onBridge){
                            RelicUsed(2);if(a!=3)RelicUsed(5);if(a>=2)RelicUsed(0);if(a==3)RelicUsed(9);
                        }
                        OpenTideStrike(a);
                        ClassSwing(a);
                        if(job==Job.Mage&&!onBridge)CastBolt(a);
                        if(job==Job.Bard)Effect(hero,face,inspired>0||fullCircle?Gold:RoleColor,.29f,Range(a),9,halfAngle:SongHalfAngle(a));
                        if(a>=2&&Has(0))Fire(hero,face,true,39);
                        if(a==3&&Has(9))for(int i=-2;i<=2;i++)Fire(hero,Dir(Angle(face)+i*.32f),true,22);
                    }
                    float from=ArcAt(a,b),to=ArcAt(a,u);
                    float center=(from+to)*.5f,half=Abs(to-from)*.5f;
                    if(job!=Job.Mage)foreach(var e in mobs){
                        if(e.hp<=0||e.mark==serial)continue;
                        V d=e.p-hero;
                        if(d.magnitude>Range(a)+e.r||!CanHit(e))continue;
                        float delta=Abs(DeltaAngle(center*Rad2Deg,Angle(d)*Rad2Deg))*Deg2Rad;
                        if(job==Job.Bard?!SongHits(d,a):delta>half+Atan2(e.r+13,d.magnitude)&&d.magnitude>e.r+14)continue;
                        e.mark=serial;
                        WeaponHit(e,a,job==Job.Bard?Unit(d,face):face,!bladeConnected,linkedHeavy);
                        TideContact(_swingTide,e);
                        bladeConnected=true;
                    }
                }
                if(attackTime>=ends[a]){
                    if(job==Job.Knight&&!bladeConnected&&_inCombat)_missCount++;
                    FinishSword(a);
                    combo=a==3?(bladeConnected?2:0):(a+1)%3;comboWindow=.37f;attack=-1;
                }
            }
            float walkSpeed=attack<0?1:attackTime>=starts[attack]+sweeps[attack]?.86f:.36f;
            if(_whirl>0&&attack==3)walkSpeed=1.06f;
            V origin=hero;
            UpdateRun(dt,mv);
            Travel(mv*(dt*TravelSpeed*walkSpeed));
            Locomotion(hero-origin,mv);
            if(!walking)runHeld=runBlend=0;
        }
        if((attack>=0||dash>0||cast>0)&&Abs(face.x)>.07f)heading=face.x<0?-1:1;

    }
    // Ranged impacts share the same relic and combo rules as a melee contact.
    void WeaponHit(Enemy e,int a,V toward,bool first,bool linked){
        if(first){
            if(job==Job.Bard&&a!=2){
                bardHits+=a==3?2:1;
                if(BardReady)Proc("第三击  ·  周身回响");
            }
            GuideContact(a,linked);
            GainEnergy(a>=2?10:6);
            if(a==3)Proc("冲刺命中  ·  "+AttackKey+" 接重击");
            if(linked&&Has(11))dashCd=Max(0,dashCd-.35f);
        }
        bool protectedBefore=e.armour>0||e.ward>0;
        OnBlade(e,a);
        float power=powers[a]*(a==2&&Has(4)?1.85f:a==3&&HasPair(1)?1.35f:1);
        if(a==2&&Master(0))power*=1.4f;
        if(job==Job.Bard)power*=inspired>0?1.2f:1;
        if(job==Job.Rogue){
            power*=.86f;
            if(Behind(e,hero)){power*=1.3f;Backstab(e);}
        }
        Damage(e,power,toward,job==Job.Mage?65:a>=2?380:182);
        ClassWeapon(e,a,toward,first);
        if(first)FireFinish(e,a);
        if(testing)checkHits[a]++;
        bladeHits++;
        if(a==2){RelicUsed(1);RelicUsed(4);}
        if(bladeHits%4==0&&!onBridge)RelicUsed(3);
        if(a==3)RelicUsed(10);
        if(linked&&first)RelicUsed(11);
        if(e.boss)RelicUsed(14);
        RelicUsed(15);
        if(first&&job!=Job.Mage){
            float stop=a==2?saltRoad.heavyStop:a==3?saltRoad.dashStop:saltRoad.lightStop;
            hitStop=Max(hitStop,stop);shake=Max(shake,a==2?6:2);
        }
        if(a==2&&!e.boss){
            e.weightTime=.19f;e.weightDir=Unit(toward,face);
        }
        Burst(e.p,a==2?Gold:Color.white,a>=2?15:8,330);
        if(glass)Strike(e.p,StrikeLight.Cut,a==2?73:a==3?59:39,Burning?HotAmber:RoleColor,a==2?1:.84f,toward);
        else Effect(e.p,V.zero,a==2?Gold:Ivory,a==2?.145f:.088f,a==2?58:30,4);
        if(first){
            if(job!=Job.Knight)Sound(4);
            else if(!protectedBefore||e.armour>0||e.ward>0)BladeCue(a==2?BellCue.Weight:BellCue.Cut);
        }
        if(a==2&&Has(1)){Area(e.p,130,29);Ring(e.p,Mint,130,.25f);}
        if(Has(3)&&bladeHits%4==0)Chain(e.p,e);
        if(Has(10)&&a==3)Heal(4);
        if(Has(14)&&e.boss)Heal(1);
        if(Has(15))skillCd-=.6f;
    }
    void Heal(float n){
        if(health>=life)return;
        FloatNumber(hero,CeilToInt(Min(life-health,n)),true);
        health=Min(life,health+n);
    }
    void FloatNumber(V at,float value,bool recovery){
        int amount=RoundToInt(value);
        float side=recovery?-1:at.x<hero.x?-1:1;
        V origin=at+new V(side*(recovery?44:39),recovery?-57:-49);
        for(int i=fx.Count-1;i>=0;i--){
            Fx f=fx[i];
            if(f.kind!=2||f.total-f.life>.16f||recovery!=(f.color==Mint)||(f.p-origin).sqrMagnitude>48*48)continue;
            if(int.TryParse(f.text,out int prev)){
                f.text=(recovery?"+":"")+(prev+amount);
                if(!recovery){f.size=22;f.color=Gold;}
                return;
            }
        }
        Effect(origin,new V(side*32,-119),recovery?Mint:value>=40?Gold:Ivory,.46f,
               recovery||value<40?16:22,2,(recovery?"+":"")+amount);
    }
    void Damage(Enemy e,float n,V dir,float force=126,bool fire=false){
        float beforeTrial=_training?e.hp+e.armour:0;
        n*=Power*(e.fracture>0?1.25f:1)*(e.exposed>0?1.25f:1);
        if(e.type==6)n*=e.ward>0?.42f:e.stun>0?1.5f:1;
        if(e.type==5&&e.hp>=e.max*.5f&&e.hp-n<e.max*.5f){
            e.seq=0;e.wind=e.rest=e.charge=e.cd=0;
            Tip("末钟回响  ·  靠近敲钟人");
        }
        if(!e.boss)Engage(e,true);
        if(HitShell(e,ref n)){e.flash=.07f;if(_training)RecordPracticeHit(beforeTrial-e.hp-e.armour);return;}
        e.hp-=n;e.flash=.103f;e.push+=dir*(e.boss?force*.1f:force);
        if(_training)RecordPracticeHit(beforeTrial-Max(0,e.hp)-e.armour);
        if(!fire&&!e.boss&&e.wind<=0&&e.charge<=0)e.stun=e.watch==null?.09f:Max(e.stun,.09f);
        if(n>0)FloatNumber(e.p,n,false);
        Burst(e.p,fire?PathTint:Mint,fire?3:5,190);
    }
    bool Area(V center,float r,float amount){
        if(onBridge)return false;
        bool hit=false;
        foreach(var e in mobs)if(e.hp>0&&(e.p-center).magnitude<=r+e.r&&Visible(center,e.p)){
            Damage(e,amount,Unit(e.p-center,face),260);
            hit=true;
        }
        return hit;
    }
    void Chain(V center,Enemy origin=null){
        if(onBridge)return;
        if(origin!=null&&origin.hp>0){
            Effect(center,V.zero,Mint,.19f,0,5);
            Damage(origin,35,face);
        }
        JumpArc(center,origin,origin==null?4:3,35,Mint);
    }
    void Hurt(float n,V dir){
        if(inv>0||health<=0){
            if(health>0)PerfectFire();
            if(testing&&dash>0)checkEvades++;
            return;
        }
        CancelKnight();
        bool saved=!night&&lastStand&&n>=health;
        if(saved){
            lastStand=false;health=1;
            Ring(hero,Gold,173,.44f);Burst(hero,Gold,28,305);
            Tip("护命已触发  ·  立刻按 E 饮用圣瓶");
        }else health-=n;
        recoil=.18f;cast=0;inv=saved?.75f:.7f;bruise=.26f;shake=9;hitStop=.057f;
        Travel(dir*19);
        Burst(hero,Red,15,233);Sound(3);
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
        e.weightTime=Max(0,e.weightTime-dt);
        e.fracture-=dt;e.weaken-=dt;
        if(job!=Job.Knight){
            if(RoleControl(e,dt))return;
            if(summonTime>0&&summonKind==2&&(e.p-summonAt).sqrMagnitude<110*110&&Visible(summonAt,e.p))dt*=.47f;
        }
        if(e.type==6&&e.ward<=0){
            e.wardDelay-=dt;
            if(e.wardDelay<=0){e.ward=6;Ring(e.p,Blue,138,.27f);}
        }
        e.age+=dt;e.flash-=dt;e.stun-=dt;e.rest-=dt;e.cd-=dt;
        if(e.charge<=0&&e.wind<=0)e.p=Slide(e.p,e.push*dt);
        e.push*=Exp(-12*dt);
        V d=hero-e.p;float dist=d.magnitude;
        if(e==tethered)return;
        if(!e.boss&&!WatchDuty(e,dist,dt))return;
        if(e.charge>0){
            if(e.watch!=null){LancerRush(e,dt);return;}
            V prev=e.p;e.p=Slide(e.p,e.dir*Min(dt,e.charge)*(e.length/.23f));
            if((prev-e.p).sqrMagnitude<1&&e.charge>.025f){e.charge=0;e.stun=.75f;}e.charge-=dt;
            if((e.p-hero).magnitude<e.width+10&&CanHit(e))Hurt(Outgoing(e,e.boss?19:14),e.dir);

            if(e.charge<=0){
                e.rest=.68f;
                if(day==1&&e.boss&&e.hp<e.max*.5f&&e.stun<=0&&e.move==2){
                    e.move=6;e.wind=e.total=.68f;WindSound(e);e.dir=Unit(hero-e.p,e.dir);e.facing=e.dir.x<0?-1:1;
                }
            }
            return;
        }
        if(e.wind>0){
            e.wind-=dt;
            if(e.wind<=0){
                e.rest=e.boss?.6f:.53f;e.cd=e.rest+(e.boss?.15f:.62f);
                if(e.move==1)ArrowSound();else if(e.move!=4)Sound(1);
                switch(e.move){
                    case 5:QueenShift(e);break;
                    case 4:
                        EndOuter(false);
                        Ring(e.p,Coral,RingReach,.33f);
                        if(RingHurts(dist)&&CanHit(e))Hurt(Outgoing(e,26),Unit(d,V.down));
                        break;
                    case 0:
                        Effect(e.p,e.dir,Red,.19f,e.reach,6);
                        if(dist<e.reach+10&&CanHit(e)&&V.Dot(Unit(d,e.dir),e.dir)>Cos(1.26f))Hurt(Outgoing(e,e.boss?17:11),e.dir);
                        break;
                    case 1:
                        int rays=Rays(e);
                        for(int i=0;i<rays;i++)Fire(e.p,RayAxis(e,i),false,Outgoing(e,e.boss?12:9));
                        break;
                    case 6:case 2:e.charge=.23f;break;
                    case 3:
                        Ring(e.p,Red,e.reach,.28f);
                        if(dist<e.reach+10&&CanHit(e))Hurt(Outgoing(e,21),Unit(d,V.down));
                        if(day>=2)for(int i=0;i<8;i++)Fire(e.p,Dir(i*PI*.25f),false,Outgoing(e,11));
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
           &&(e.boss||WatchOpening(e))){
            if(e.watch!=null){e.watch.team.nextStart=runTime+AttackGap;e.watch.pinned=0;}
            e.move=move;e.seq++;
            e.total=e.wind=(move==5?.86f:move==4?1.15f:move==3?.92f:move==2?.75f:move==1?.78f:.58f)*(e.type==4?.86f:e.type>=5?.83f:1);
            WindSound(e);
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
        shots.Add(new Shot{p=p,v=dir*(ally?585:ArrowSpeed),ally=ally,r=ally?26:11,life=ally?.88f:ArrowTime,damage=damage,
            struck=ally?new HashSet<Enemy>():null});
    }
    void Projectiles(float dt){
        for(int i=shots.Count-1;i>=0;i--){
            var s=shots[i];
            if(s.life<=0){shots.RemoveAt(i);continue;}
            V start=s.p;
            s.p+=s.v*(!s.ally||s.weapon>=0||s.tideWave?Min(s.life,dt):dt);s.life-=dt;
            if(!Visible(start,s.p)){shots.RemoveAt(i);continue;}
            if(s.tideWave){
                if(!onBridge)ResolveCrest(s,start);
            }else if(s.weapon>=0||s.ally&&s.affinity==1){
                // At 1080 units/s a long frame can cross a target. Resolve the nearest contact first.
                V dir=s.v.normalized;
                float length=(s.p-start).magnitude,best=float.MaxValue;
                Enemy victim=null;
                foreach(var target in mobs){
                    V delta=target.p-start;
                    if(target.hp<=0||delta.sqrMagnitude>160*160)continue;
                    float along=Clamp(V.Dot(delta,dir),0,length);
                    if(along>=best||(delta-dir*along).magnitude>target.r+s.r||!Visible(start+dir*along,target.p))continue;
                    best=along;victim=target;
                }
                if(victim!=null){
                    Enemy e=victim;
                    if(s.weapon>=0){
                        if(s.tide==null||s.tide.bolts.Add(e)){
                            if(s.tide==null||s.tide.bolts.Count==1)WeaponHit(e,s.weapon,dir,true,s.linked);
                            else Damage(e,powers[s.weapon]*.8f,dir,65);
                            IgniteField(e,s.affinity);
                            TideContact(s.tide,e);
                        }
                    }
                    else Damage(e,s.damage,dir,0);
                    if(s.weapon==3&&s.swing==serial){
                        bladeConnected=true;
                        if(attack<0&&comboWindow>0)combo=2;
                    }
                    Burst(e.p,ElementColor(s.affinity),9,180);s.life=0;
                }
            }else if(s.ally){
                foreach(var e in mobs)if(e.hp>0&&(s.p-e.p).magnitude<e.r+s.r&&Visible(s.p,e.p)&&s.struck.Add(e))Damage(e,s.damage,s.v.normalized);
            }else if(!onBridge&&(hero-s.p).magnitude<s.r+14&&Visible(s.p,hero)){
                Hurt(s.damage,s.v.normalized);s.life=0;
            }
            if(s.life<=0)shots.RemoveAt(i);
        }
    }
    void Effect(V p,V v,Color c,float t,float size,int kind=0,string text=null,float halfAngle=0){
        fx.Add(new Fx{p=p,v=v,color=c,life=t,total=t,size=size,kind=kind,text=text,halfAngle=halfAngle});
    }
    void Ring(V p,Color c,float size,float t)=>Effect(p,V.zero,c,t,size,1);
    void Burst(V p,Color c,int count,float speed){
        for(int i=0;i<count;i++)Effect(p,Random.insideUnitCircle*speed,c,Random.Range(.11f,.34f),Random.Range(2f,6));
    }
}
