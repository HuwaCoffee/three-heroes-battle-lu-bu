using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Deterministic combat checks in the same F3 yard the player can enter.
// Only -mistbellAudit -dawnMechanics runs this. A 100 ATK, no-crit dummy
// fixture makes ratios observable. Live seeded runs use untouched player stats.
public partial class Ash
{
    IEnumerator DawnMechanics(){
        UnityEngine.Random.InitState(3386);role=0;Menu();DawnStudy();
        const int Q=CombatInput.LeftMouse,E=CombatInput.Skill,R=CombatInput.Ultra,D=CombatInput.Roll;
        const float dt=1f/120;
        var heard=new List<string>();
        _traceEffect=(name,pitch,gain,pan)=>heard.Add(name);
        int count=0, trials=0, errors=0;
        void Check(bool ok,string label){
            if(!ok){errors++;Debug.LogError("DAWN_MECHANIC_FAIL "+label+"  hero="+role+" gear="+string.Join(",",Gear.active)+"  damage="+string.Join("/",amount)+" hits="+string.Join("/",hits)+" key="+h.act+" time="+timer.ToString("F2")+" charges="+spirit+" cd="+cd[1]+"/"+cd[3]+" cues="+string.Join(",",heard));return;}
            WildAssert(ok,"mechanic "+label);count++;
        }
        void Near(float actual,float expected,string label,float tolerance=.001f)=>Check(Abs(actual-expected)<=tolerance,label+" ("+actual.ToString("0.###")+" / "+expected.ToString("0.###")+")");
        void Rig(string load,float distance=2.1f){
            trials++;
            var first=Token(load.Split(' ')[0]);
            if(role!=first.hero)DawnPreset(first.hero,3);
            Array.Clear(Gear.socket,0,Gear.socket.Length);
            for(int i=0;i<4;i++)Gear.cores[i]=DB.basic[role,i];
            int row=0;
            foreach(var id in load.Split(' ')){
                var a=Token(id);
                if(a.Core){row=a.slot;Gear.cores[row]=a.code;}
                else Gear.socket[Gear.Spare(row)]=a.code;
            }
            _dawnSentry=_dawnCrowd=false;DawnStudyReset();
            panel["CR"]=panel["AS"]=panel["ALL"]=panel["CD"]=panel["DV"]=panel["DR"]=0;
            panel["ER"]=panel["ATK"]=100;spirit=0;
            _queuedTwinManual=mouseAim=auto=false;
            for(int j=0;j<mob.Count;j++)mob[j].p=h.p+(j==0?Z*distance:X*(9+j*.8f)+Z*(j-1));
            h.d=Z;clock+=1;lastHit=0;heard.Clear();Step(1);h.iframe=0;
        }
        void Step(int frames,int keys=0,V point=default,bool press=true){
            if(point==V.zero)point=h.p+Z*10;
            for(int t=0;t<frames;t++){
                ApplyCombat(new CombatInput{keys=keys,pressed=t==0&&press?keys:0,point=point});
                Sim(dt);clock+=dt;
            }
        }
        void Press(int keys=Q,int duration=60,V point=default){Step(1,keys,point);Step(duration-1,0,point);}
        float Loss(int index=0)=>mob[index].max-mob[index].hp;
        void Shot(V at){jobs.Add(new Job{kind=3,elCaster=mob[0],p=at+Y*.86f,d=V.zero,delay=4.7f});}
        void ShotBlock(V at){jobs.Add(new Job{kind=4,elCaster=mob[0],p=at,delay=4.7f,r=1});}

        Rig("q1",7);
        var beforeFx=UnityEngine.Random.state;
        float expectedNext=UnityEngine.Random.value;
        UnityEngine.Random.state=beforeFx;
        Ring(h.p,1,DawnRed,.16f);LineFx(h.p,h.p+Z,.21f,ice,.26f);
        Rocks(h.p,.64f,7);Popup(h.p,"test",gold,true);
        Hit(mob[0],10,0,h.p,0,critical:true);
        Check(UnityEngine.Random.value==expectedNext,"particles, numbers and contact cues consume no combat rolls");
        Rig("q1",7);
        Press(Q,43);Check(shots.Count==1&&heard.Contains("WaveCut")&&!heard.Contains("WaveSplit"),"one ordinary arc, distinct launch sound");
        Step(95);Near(Loss(),50,"unmodified ranged arc");
        Near(spirit,3,"ranged contact grants energy once");
        Rig("q1",1.95f);Press();
        Near(Loss(),150,"blade + arc at point-blank range");
        Near(spirit,3,"one award for point-blank contact");
        Rig("q1 n",12.8f);Press(Q,43);
        Check(shots.Count==2&&shots.Exists(b=>V.Dot(b.d,Z)>.9999f),"one extra preserves a straight shot at maximum range");
        float wing=shots.Count>0?shots[0].wing:0;
        Step(115);Near(Loss(),50,"two arcs still hit the center dummy beyond the old gap");
        Press(Q,43);
        Check(shots.Count==2&&wing*shots[0].wing<0&&shots.Exists(b=>V.Dot(b.d,Z)>.9999f),"alternate wing with each cut and keep center");
        Step(115);Near(Loss(),100,"same center target on the reverse cut");
        Rig("q1 n n q11 q13",7.8f);
        mob[1].p=h.p+Z*8.05f-X*2.2f;mob[2].p=h.p+Z*8.05f+X*2.2f;
        Press(Q,52);
        Check(shots.Count==3&&heard.Contains("WaveSplit")&&heard.Contains("BloodEdge"),"three red arcs and split + edge cues");
        Step(42);
        Check(Loss()==50&&Loss(1)==50&&Loss(2)==50&&mob[0].dawnWound>wild.elapsed,"fan covers three targets, three wounds");
        Step(130);
        Check(heard.Contains("WaveBack")&&heard.Contains("WaveRend")&&heard.Contains("RendTick"),"return, wound, tick each audible");
        Step(413);
        Near(Loss(),105,"out 50 + return 25 + three rend ticks, refresh does not stack");
        Near(spirit,3,"three outward and three returning contacts grant one charge");
        Check(shots.Count==0&&mob[1].state.rendEnd==0&&mob[1].dawnWound<=wild.elapsed,"all wound indicators expire");
        Rig("q1 q14",7);
        Check(!Gear.lit[0],"converge waits for side blades");
        Rig("q1 q14 n n q13",7);Press(Q,36);
        Check(Gear.lit[0]&&shots.Count==3&&heard.Contains("WaveGather")&&V.Dot(shots[0].d,shots[2].d)>.9999f,"three parallel arcs");
        Step(200);
        Near(Loss(),50+25+13+25+13+6,"falloff restarts for return");
        Rig("q1 n n n q12",4.7f);
        Check(Gear.lit[2]&&Gem(0,'n')==3,"third equal universal contributes");
        Rig("q1 n_3 n_3 n_3 n_3",7);Press(Q,36);
        Check(Gear.lit[3]&&Gem(0,'n')==12&&shots.Count==13,"four gold gems fire thirteen arcs");
        Check(shots.TrueForAll(b=>WaveHeight(b.wing)>.24f),"wide fan clears ground");
        Step(18);WildShot("fan-13");
        Rig("q1 q14 n_3 n_3 n_3",7);Press(Q,36);
        Check(shots.Count==10&&shots.TrueForAll(b=>WaveHeight(b.wing)>.24f&&V.Dot(h.d,b.d)>.999f),"ten gathered arcs stay above ground");
        Step(18);WildShot("focus-10");
        Rig("q1 d d_2 d_3 d",7);
        Near(DawnDamage(0),1.82f,"four mixed grades stack in one row");
        Rig("q1 q12",4.7f);
        V original=mob[0].p;mob[3].p=h.p+Z*8;V heavy=mob[3].p;
        var chief=DawnTargetDummy(4,0,11.5f);V anchor=chief.p;
        Press(Q,170);
        Near(Dist(original,mob[0].p),1.5f,"normal pushed 1.5",.015f);
        Near(Dist(heavy,mob[3].p),.75f,"elite pushed half",.015f);
        Near(Dist(anchor,chief.p),0,"boss anchor holds");
        Check(chief.hp<chief.max&&heard.Contains("GalePush"),"boss is damaged and there is push feedback");
        Rig("q1 x g d",6);mob[1].p=mob[0].p+X*2;Press(Q,136);
        Near(Loss(),56,"damage up applies to wave");
        Near(Loss(1),14,"single splash");
        Near(spirit,3.75f,"wave energy amplified");
        Rig("q1 v l a s",7);
        Step(1,Q);Near(h.duration,.45f/1.15f,"attack speed shortens attack clock");
        Step(19);Check(shots.Count==1,"projectile is physically in flight");
        Near(shots[0].speed,23.4f,"speed scales velocity");
        Near(shots[0].left+Dist(h.p,shots[0].p),18,"range measured along arc travel",.01f);
        Step(180);Rig("q1");Step(139,Q);int usesNow=uses[0];
        Step(145,2);
        Check(usesNow>=3&&uses[0]==usesNow&&h.p.x>DawnYard.x+1,"hold launches repeatedly, release moves without an extra swing");
        yield return null;

        Rig("q2 q21 q22 q23 h",3.9f);
        Step(30,Q|2);
        Check(h.act==1&&h.phase<h.release&&Dist(h.p,DawnYard)>.28f&&Dist(h.p,DawnYard)<1.1f,"draw can strafe at half speed");
        float mitigation=1;DawnDefence(ref mitigation);Near(mitigation,.85f,"wind-up damage reduction");
        Step(1,D|4);float saved=_dawn.holdCharge;
        Check(saved>.3f&&saved<.65f&&_dawn.holdUntil>1.4f,"dash saves draw progress");
        Step(37);Step(1,Q);Check(h.phase>=h.release*saved-.001f&&_dawn.holdUntil<=0,"resume draw once");
        Rig("q2 q23 q24",3.88f);
        mob[1].p=h.p+Z*2;
        Shot(h.p+Z*3);Shot(h.p-Z*4);ShotBlock(h.p);
        // Aim straight and cancel stationary enemy bolt movement for the contact-frame fixture.
        Press(Q,76);Near(Loss(),405,"draw outer edge");Near(Loss(1),300,"draw inner edge");Near(spirit,6,"draw energy per attack");
        Check(jobs.Exists(j=>j.kind==4)&&jobs.Exists(j=>j.kind==3&&j.p.z<h.p.z)&&!jobs.Exists(j=>j.kind==3&&j.p.z>h.p.z),"front projectile removed, rear and ground attacks remain");
        Rig("q0 d0");
        Check(basicForm==forms[0]&&DawnAutoBlade&&!Has("J01")&&!Has("J02"),"stock sword uses original form only");
        Near(1/basicForm.rate,.45f,"ordinary interval");
        mob[1].p=h.p-Z*1.75f;mob[2].p=h.p+X*1.6f;
        Press(Q,96);Near(Loss(),100,"ordinary tap once in front");Near(Loss(1),0,"first cut misses rear");
        Near(Loss(2),0,"ordinary cut misses side");Near(spirit,3,"ordinary energy once");
        Check(shots.Count==0&&!heard.Contains("WaveSpin"),"no wave or spin on landing");
        Rig("q0");Step(123,Q);Step(90);
        Near(Loss(),300,"held attacks at the original pace and release stops repeat");
        Rig("q0",8);Step(120,4);
        Check(Dist(h.p,DawnYard)>3&&_dawn.stride==0&&!heard.Contains("StrideReady"),"walking cannot charge archived sweep");
        mob[0].p=h.p+Z*1.85f;mob[1].p=h.p-Z*1.65f;
        Press(Q,65);Near(Loss(),100,"uncharged slash after running");Near(Loss(1),0,"no rear hit after running");
        Rig("d0",1.6f);Step(1,D|4);
        Near(cd[3],1.05f,"classic roll cooldown",.012f);Near(h.iframe,.325f,"classic roll iframes",.012f);
        Step(46);Near(Loss(),0,"no roll collision damage");
        Check(!heard.Contains("EdgeArc")&&Dist(h.p,DawnYard)>3&&h.iframe<=0,"crossed target without slash or extended iframes");
        Rig("d0 l");Step(1,D|4);Near(h.iframe,.325f,"extended distance keeps iframes",.012f);Step(46);
        Near(Loss(),0,"extended roll remains harmless");
        // Archived fixture verifies old journal decoding. Never offered by a live shop.
        Rig("q3 q31 q32 q33 q34");
        mob[1].p=h.p-Z*1.87f;mob[2].p=h.p-X*1.72f;
        float hp=h.hp=h.max-15;
        Press(Q,31);
        Near(Loss(1),165,"spin hits behind");Near(h.hp-hp,4.95f,"leech uses one best loss",.04f);
        Near(_dawn.stride,1.5f,"stride reward caps at 1.5");
        Step(100);Near(_dawn.stride,1.5f,"turning does not generate stride");
        Step(47,2);Near(_dawn.stride,2,"walking recharges short stride");Check(heard.Contains("StrideReady"),"stride completion chimes");
        Rig("q4 q41 q42 q43 q44",1.2f);
        mob[1].p=h.p-Z*2;mob[2].p=h.p+Z*4.35f;mob[3].p=h.p+Z*2.3f;
        swordStep=2;original=h.p;
        Step(1,Q);Step(4,2);Check(h.jump&&strikeIndex==0,"third cut leaps");
        Hurt(10,h.p-X);Near(Dist(h.p,original),0,"stable jump takes damage without displacement");
        Step(52,0,h.p+Z*10);
        Near(Loss(),348,"close frontal leap bonus");Near(Loss(1),120,"half shock behind");
        Near(Loss(2),144,"forward fissure outside blade");Near(spirit,6,"jump energy once");Near(Loss(3),240,"front target hit once");
        Near(Dist(h.p,original),0,"jump lands on takeoff spot");
        yield return null;

        Rig("e1 n");
        Check(!Gear.lit[4]&&Gear.socket[4]==Token("n").code,"quantity gem stays inserted but unlit in storm");
        Step(1,E);Step(20);Step(1,D);spirit=100;Step(1,R);Step(490);
        Check(hits[1]==20&&uses[2]==0&&zone==null&&h.dash<=0&&Dist(h.p,DawnYard)<.03f,"20 storm pulses, no second vortex or interrupted dodge");
        Rig("e1 t c e12 e14");
        Step(1,E);Near(zone.life,5,"storm duration");Near(cd[1],6.8f,"storm cooldown");
        Check(DawnBlockBolt(h.p+Z*3.3f,h.p+Z*2.89f)&&!DawnBlockBolt(h.p+Z*2.7f,h.p+Z*2.9f),"storm cuts inward, not outward");
        Step(580);Check(zone!=null&&zone.radius>5.35f,"storm expands toward end");
        Step(25);Near(hits[1],25,"extended duration changes pulse count");
        Rig("e1 e11 e13 h",3.9f);
        Step(1,E);Step(312,2);
        Check(Dist(h.p,DawnYard)<.01f&&Dist(h.p,mob[0].p)<2.2f,"fortified storm roots caster and draws enemies");
        float testDamage=100;Mitigate(ref testDamage);Near(testDamage,26,"70% armor and 15% guard multiply");
        Step(190);Check(Dist(h.p,mob[0].p)>2.7f,"vortex throws outward on expiration");
        Rig("e2 e21 e22 e24");
        Step(1,E);Step(18);
        mob[1].p=h.p-Z*2;
        Check(!DawnContact(mob[1],mob[1].p,false)&&_dawn.cast==1,"rear hit cannot parry");
        Check(DawnContact(mob[0],mob[0].p,false)&&_dawn.ward>0,"timed parry blocks and shields");
        Near(Loss(),390,"early parry bonus");Check(heard.Contains("PerfectCatch"),"perfect riposte chimes");Near(_dawn.ward,h.max*.08f,"personal parry shield");
        Check(!DawnContact(mob[0],mob[0].p,false)&&hits[1]==1,"single parry consumption");
        Rig("e2 e21 e22");
        Step(1,E);Step(39);
        mob[1].p=h.p+X*2+Z*.2f;
        Check(DawnContact(mob[1],mob[1].p,false),"side contact in widened parry");
        Near(Loss(1),260,"outside perfect window");
        Rig("e2 e23",3.42f);Step(1,E);Step(30);
        Check(DawnContact(mob[0],mob[0].p,false),"advance after parry");
        Near(Dist(h.p,DawnYard),2,"advance is 2m",.02f);
        Rig("e2");Press(E,145);Near(Loss(),70,"empty parry fallback hit");
        Rig("e3 e31 e32 e33 e34",4);
        mob[2].p=h.p+Z*6.1f;V mark=mob[0].p;
        Press(E,28,mark);
        Near(Loss(),80,"first mark touch");Near(DawnSlowFactor(mob[0]),.6f,"first touch snare");
        for(int j=0;j<4;j++)Check(DawnBlockBolt(mark+Z,mark)==(j<3),"mark bolt budget "+j);
        Step(90);Near(Loss(),80,"standing on a mark does not repeat");
        Press(E,9,mark);Near(Loss(),260,"manual detonation");Near(Loss(2),180,"detonation pulls before damage");
        Check(heard.Contains("MarkSnap"),"distinct mark release");
        Rig("e3 e33",4);Press(E,393,mob[0].p);Near(Loss(),206,"automatic detonation at 70%");
        yield return null;

        Rig("r1 r11 r12 r13");spirit=100;Press(R,136);
        Check(h.act==6&&h.iframe>0&&slashes>=7,"omni mid-slash invulnerability");
        Step(180);Near(Loss(),1560,"15 locked cuts, unique target bonus once");
        Check(heard.Contains("SoulLock")&&heard.FindAll(x=>x=="ShardBreak").Count==1,"one break sound and initial lock");
        Near(Dist(h.p,DawnYard),0,"return to casting position",.04f);
        Rig("r2 r21 r22 r23 s",6);spirit=100;
        mob[1].p=h.p+Z*6+X*1.15f;mob[2].p=h.p+Z*6+X*1.62f;
        Shot(h.p+Z*4);Shot(h.p+X*2.5f+Z*4);
        Step(1,R);Near(_dawn.castMax,.9f/1.15f,"accelerated line charge");Step(110);
        Near(Loss(),1330,"center line bonus");Near(Loss(1),950,"edge of beam");Near(Loss(2),0,"outside beam");
        Check(jobs.Count==1&&_dawn.fissure>0,"clears only affected line");
        Step(111);Near(Loss(),1663,"aftershock at 25% power");Check(heard.Contains("SkyCut")&&heard.Contains("StoneRift"),"two impacts have different cues");
        Rig("r3 r31 r32 r33 r34");spirit=100;
        Press(R,15);Step(60,2);Check(_dawn.field>0&&Dist(h.p,_dawn.fieldAt)<.09f&&Dist(h.p,DawnYard)>1,"ward follows footwork");
        Check(DawnBlockBolt(_dawn.fieldAt+Z*5.3f,_dawn.fieldAt+Z*4.8f),"ward cuts inbound projectiles");
        testDamage=100;Mitigate(ref testDamage);Near(testDamage,70,"ward reduces damage 30%");
        Check(steadyUntil>timer&&Dist(DawnYard,mob[0].p)>5,"ward grants poise and pushes on cast");
        Rig("d1 d11 d13 d14");Shot(h.p+Z*2.25f);
        Press(D|4,48);Near(Loss(),83,"pass-through follow-up slash");
        Check(jobs.Count==0&&DawnSlowFactor(mob[0])<.67f,"dash cuts bolt and slows target");
        Rig("d2 d21 d22 d23 d24",1.7f);
        Press(D|4,45);
        Check(DawnSlowFactor(mob[0])<.7f&&Dist(h.p,DawnYard)>3,"return origin slows");
        Shot(h.p-Z*1.5f);Step(1,D);Check(jobs.Count==0&&_dawn.ward>0&&h.iframe<=0&&_dawn.quick>0,"return clears projectile, grants shield and no invulnerability");
        Near(Dist(h.p,DawnYard),0,"return point");Near(cd[3],2,"cooldown starts on return",.02f);
        Step(1,Q);Near(h.phase/h.release,.30f,"first attack gets 30% start");
        Rig("d3 d31 d32 d33 d34");
        cd[1]=5;Step(1,D|4);Step(9);EnemyHit(0,20,mob[0].p,mob[0],true);
        Shot(DawnYard+Z*2.4f);Step(35);
        Near(Loss(),203,"successful dodge turns to sender once");Check(jobs.Count==0&&cd[1]<4,"counter clears arrow, shaves cooldown");
        Rig("d3");Press(D|4,51);Near(Loss(),0,"dodge without contact has no free hit");
        yield return null;


        // Archer. Draw, release and let actual projectiles reach the dummies.
        void Loose(int key=Q,int wind=57,int through=135){
            Step(wind,key);Step(through);
        }
        Rig("bq1 n n",6);Loose();
        Near(Loss(),193,"pierce extra arrows use native + half + quarter");
        Near(spirit,2,"three arrows return energy once");Check(heard.Contains("ArrowFan"),"arrow quantity layer");
        Rig("bq1 bq11 bq12 bq13 n",4);
        mob[1].p=DawnYard+Z*8.6f;Loose();
        Near(Loss(),220,"double string keeps both full arrows");
        Near(Loss(1),342,"far and pierce scale same arrow");
        Rig("bq2 bq21 bq22 bq23",5.5f);
        mob[1].p=mob[0].p+X*1.71f;original=mob[1].p;
        Step(1,Q);Near(h.duration,.8f,"quick fuse draw");
        Step(103,Q,default,false);Step(109);
        Near(Loss(),252,"direct explosion bonus");Near(Loss(1),180,"other explosion contact");
        Near(Dist(original,mob[1].p),2,"blast knocks back",.015f);
        Rig("bq3 bq32 bq33",5.1f);
        mob[1].p=h.p-X*7+Z*5;mob[2].p=h.p-X*7+Z*1;mob[3].p=h.p-X*7-Z*3;
        Loose(Q,57,200);
        Near(Loss(),110,"bounce first");Near(Loss(1),105,"bounce extension and 95% retention");
        Near(Loss(2),99,"second bounce");Near(Loss(3),94,"third bounce");
        Check(heard.Contains("ArrowSkip"),"bounce cue");
        Rig("be1 be11 be12 be13 n",3.5f);
        mob[1].p=h.p+Z*6;
        Loose(E,80,173);
        Check(_rainIndex==13&&Loss()>220&&Loss(1)>0&&hits[1]>=5&&uses[1]==1,"13 fan arrows, repeated hits and piercing");
        Near(spirit,12,"rain energy only once even with dense hit");
        Rig("be2 be21 be22 be23 n",4.7f);mob[1].p=h.p+Z*7;
        Loose(E);
        Near(_rainInterval,.06f,"barrage interval");Near(Loss(),600,"seven arrows, last is doubled");Near(Loss(1),225,"only first / last penetrate");
        Rig("br1 br11 br12 t",4);
        spirit=100;Press(R,5);
        Near(highDuration,10,"ice podium duration");Near(DawnSlowFactor(mob[0]),.6f,"ice perimeter slow");
        original=mob[0].p;Step(1260);
        Check(!high&&Dist(original,mob[0].p)>.75f,"thaw pushes");
        Rig("br2 br21 br22 t",6);spirit=100;Press(R,2);
        Near(_dawn.focus,8.75f,"eagle duration",.02f);
        Near(BowRange(1),18.2f,"eagle range");Near(DawnCritical(0),18,"eagle critical");
        Step(16,Q|2);Check(bowSpeed>1.44f&&Dist(DawnYard,h.p)>.38f,"moving draw accelerated");
        Step(130);Near(spirit,0,"no energy earned while eagle is up");
        Rig("bd1 bd11 bd12",8);Press(D|4,51);Step(15,Q|2);
        Check(_drawQuick&&Dist(h.p,DawnYard+Z*4)>.38f,"swift draw keeps full movement");
        Near(BowRange(1),17.5f,"swift arrow range");Step(95);Step(2,Q);Check(!_drawQuick,"quick draw only once");
        Rig("bd2 bd21 bd22",1.4f);
        Press(D|4,41);mob[1].p=h.p+Z;
        Near(DawnSlowFactor(mob[0]),.35f,"frost at launch");Near(DawnSlowFactor(mob[1]),.35f,"frost at landing");
        Step(358);Near(DawnSlowFactor(mob[0]),1,"frost expires");
        yield return null;

        Rig("hq1 hq12",2.2f);
        Press(Q,82);Near(Loss(),160,"quake after basic hammer");Near(QuakeSpeed(mob[0]),.65f,"quake slows");
        Rig("hq2 hq21 hq22 hq23",2.6f);
        mob[3].p=h.p+Z*3.9f;Step(75,Q);
        original=h.p;Hurt(10,h.p-X);Near(Dist(original,h.p),0,"braced heavy wind-up");
        Step(35,Q,default,false);Step(58);
        Check(heard.FindAll(x=>x=="ForgeReady").Count==1,"full hammer rings once per hold");
        Near(Loss(),400,"charged attack + full quake");Near(spirit,6,"charged hammer energy once");Near(Loss(3),512,"charged breaker affects elite");
        Step(72,Q);Check(h.act==2,"hold begun during backswing starts next wind-up");
        Rig("hq3 hq32",2);
        cd[1]=6;mob[1].p=h.p+Z*2+X;Press(Q,73);
        Near(Loss(),130,"two equal hammer beats");Near(cd[1],6-73*dt-.3f,"refund once for multi-target second swing",.02f);
        Rig("he1 he11 he12 he13",2.1f);Press(E,130);
        Check(embers.Count>0&&Loss()>0,"spinning hammer leaves working embers");
        Near(SkillSize,1.4f,"larger hammer radius");Near(SkillScale,1.35f,"stronger skill");
        Step(790);Check(embers.Count==0,"embers end");
        Rig("hq1 hq12 he2",5);
        Press(E,93,mob[0].p);
        Near(Loss(),280,"outbound and landing without inheriting basic quake");
        Check(h.unarmed&&hammerState==2,"loses hammer at landing");
        Step(445);Near(Loss(),400,"return flight adds a hit");
        Check(!h.unarmed&&hammerState==0,"hammer comes home");
        Rig("he2 he21 he22 he23 t",5.4f);
        Press(E,80,mob[0].p);Check(embers.Count>0&&returnAt-timer>3,"longer hover leaves embers");
        Press(E,58,mob[0].p);Check(!h.unarmed&&Dist(DawnYard,h.p)>4&&Loss()>630,"follow flight slams at hammer");
        Rig("hr1 hr11 hr12",2.7f);
        spirit=100;h.hp=h.max*.45f;hp=h.hp;original=mob[0].p;
        Press(R,205,mob[0].p);
        Near((h.hp-hp)/h.max,.24f,"three healing pulses, 8% each");
        Check(heard.FindAll(x=>x=="BalmPulse").Count==3,"one sound for each effective heal");
        Check(Loss()>=300&&Dist(original,mob[0].p)>2.45f,"healing leap with landing push");
        Rig("hr1 hr11 hr12",7.8f);
        spirit=100;h.hp=h.max*.45f;hp=h.hp;Press(R,205,mob[0].p);
        Near((h.hp-hp)/h.max,.16f,"distant leap enters healing ring after the first pulse");
        Check(heard.FindAll(x=>x=="BalmPulse").Count==2,"missed pulse is silent");
        Rig("hr1",3f);
        spirit=100;Press(R,205,mob[0].p);
        Check(!heard.Contains("BalmPulse"),"no false heal on full health");
        Rig("hr2 hr21 hr22",2);
        spirit=100;Step(1,R);Step(167,2);
        Near(Loss(),785,"three quakes, amplified final wave");Near(DawnSlowFactor(mob[0]),.55f,"quake snare");
        Check(Dist(DawnYard,h.p)>4&&Dist(DawnYard,_dawn.epicenter)<.02f,"move freely while quakes persist");
        Rig("hd1 hd11 hd12",1.5f);mob[3].p=h.p+Z*3;
        Press(D|4,62);Near(Loss(),60,"shoulder once");Near(Loss(3),120,"double charge vs elite");Near(_dawn.ward,h.max*.08f,"multi-target guard");
        float soak=1;
        Check(DawnAbsorb(ref soak)&&!heard.Contains("WardShatter"),"partial absorption keeps ward intact");
        soak=h.max;
        Check(!DawnAbsorb(ref soak)&&heard.Contains("WardShatter")&&_dawn.ward<=0,"breaking hit plays shield fracture");
        Rig("hd2 hd21 hd22",4.7f);original=mob[0].p;
        Press(D|4,68);Near(_dawn.ward,h.max*.06f,"solo aid does not grant ally bonus");
        Check(Dist(original,mob[0].p)>1.8f,"guard clears landing area");
        Step(249);Near(_dawn.ward,0,"temporary shield expires");
        Check(!heard.Contains("WardShatter"),"expiration is distinct from breaking");
        yield return null;

        // Exercise actual projectiles, fields, temporal caps and same-family
        // conflicts. Rental tools and ledger transfers are checked separately.
        Rig("q1 n_3 n_3 n_2 q11",7.5f);
        Check(Gem(0,'n')==8&&Gear.lit[0]&&Gear.lit[1]&&Gear.lit[2]&&Gear.lit[3],"mixed tiers add for every fitted gem");
        Press(Q,43);
        Check(shots.Count==9&&heard.Contains("WaveSplit")&&heard.Contains("BloodEdge"),"nine real blood arcs with correct cues");
        if(shots.Count==9){
            int left=0,right=0,centered=0;
            foreach(var s in shots){if(s.wing<0)left++;else if(s.wing>0)right++;else centered++;}
            Check(left==4&&right==4&&centered==1,"extreme grade fan keeps center and symmetric wings");
        }
        Step(184);Check(shots.Count==0&&Loss()>50,"arcs clear after bleed");
        Rig("q1 q14 n_2 d_3 a_3",7);Press(Q,43);
        Check(shots.Count==3&&Gear.lit[0]&&heard.Contains("WaveGather"),"higher tier unlocks parallel blades");
        Step(145);Near(Loss(),68+34+17,"ember damage with moon projectile and same-target falloff");
        Rig("q1 d_2 d_3 d a_2",7);
        Near(DawnDamage(0),1.70f,"exact mixed damage contributions");
        Near(SizeD(0),1.32f,"moon area scalar");
        Press(Q,51);Step(130);Near(Loss(),85,"mixed tier damage at distance");
        Rig("q1 l_2 l_3 n_2",7);Near(ReachD(0),1.82f,"mixed reach scalar");
        Rig("e1 n_3 c_2 c_3 t_3",2);
        Check(!Gear.lit[4]&&Gear.lit[5]&&Gear.lit[6]&&Gear.lit[7],"gold quantity stays grey on storm");
        Step(1,E);Near(cd[1],4,"E cap halves nominal cooldown");Near(zone.life,6.4f,"gold duration extends actual storm");
        Step(800);Near(hits[1],32,"long storm has 32 strikes");
        Rig("d0 c_3 c_2 l_3");Near(DashD(),.8f,"dash cooldown floor");Near(ReachD(3),1.5f,"dash range without invulnerability extension");
        Rig("bq1 n_3 n_2",7.5f);Step(57,Q);Step(1);
        for(int t=0;t<25&&shots.Count==0;t++)Step(1);
        Check(shots.Count==6&&heard.Contains("ArrowFan"),"six independent arrows from +3 and +2");
        Step(235);Check(shots.Count==0&&Loss()>=110,"arrows leave the screen after full salvo");
        Rig("be2 n_3 n_3 n_3 n_3",8);
        Check(ArrowCount==18,"eighteen rapid arrows with four top tiers");
        Rig("he2 t_2 l_3 c_2",7);
        Near(ReachD(1),1.50f,"hammer cast range");Near(TimeD(1),1.40f,"hammer return window");
        Near(CoolD(10),7.9f,"cooldown before cap");
        yield return null;
        _traceEffect=null;Menu();
        if(errors>0)throw new InvalidOperationException("Failed "+errors+" combat checks");
        Debug.Log($"DAWN_MECHANICS_PASS {count} assertions {trials} fixtures");
    }
}
