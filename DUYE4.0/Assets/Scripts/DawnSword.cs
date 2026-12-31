using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    float DawnSwordPower=>Gear!=null&&(Art("q2")||h.jump&&Art("q4"))?Gear.Row(0).power:swing.power;
    void DawnWindup(){
        if(Gear==null)return;
        if(Art("q22")&&_dawn.holdUntil>0){
            h.phase=Min(h.release-.001f,h.release*_dawn.holdCharge);_dawn.holdUntil=0;
        }
        if(_dawn.quick>0&&Art("d22")){
            h.phase=Lerp(h.phase,h.release,.3f);_dawn.quick=0;
        }
        if(Art("q2")||h.jump)Play("SteelDraw",.49f,h.jump?.88f:.76f);
    }
    void DawnSwordImpact(Volley v,float radius){
        if(_dawn.spin){
            Ring(h.p,radius,DawnBlue,.29f);Ring(h.p,radius*.86f,gold,.23f);Play("WaveSpin",.65f);
            _dawn.stride=Art("q33")?Min(1.5f,.5f*v.dealt.Count):0;
            if(Art("q34"))DawnClearBolts(p=>Dist(h.p,p)<=radius);
            _dawn.spin=false;
        }
        if(Art("q24"))DawnClearBolts(p=>DawnCone(p-h.p,h.d,radius,120));
        if(h.jump&&(Art("q41")||Art("q43"))){
            if(Art("q41"))Ring(h.p,radius,DawnGold,.35f);
            if(Art("q43")){
                LineFx(h.p+Y*.15f,h.p+Y*.15f+h.d*5,.38f,DawnGold,.37f);
                for(int i=1;i<=5;i++)Rocks(h.p+h.d*i,.37f,3);
            }
            Play("StoneRift",.69f);
            foreach(var e in Nearby(h.p,Max(5.2f,radius))){
                if(v.dealt.ContainsKey(e)||WildBlocked(h.p,e.p))continue;
                bool fissure=Art("q43")&&DawnStrip(e.p-h.p,h.d,5,.76f);
                if(fissure||Art("q41")&&Dist(h.p,e.p)<=radius){
                    Direct(e,0,DawnSwordPower*(fissure?.6f:.5f),0,volley:v);Connect(v);
                }
            }
        }
        if(!Art("q1"))return;
        int extra=Gem(0,'n');
        for(int i=extra;i>=0;i--){
            float sign=i==0?0:(i%2==0?1:-1)*((i+1)/2);
            // Adding one projectile must never open a blind spot on the reticle.
            // The original stays on aim. The companion follows the current cut.
            if(extra==1&&i==1)sign=h.reverse?-1:1;
            V at=h.p;
            if(Art("q14"))at=DawnReach(h.p,h.p+V.Cross(Y,h.d)*(.29f*sign));
            V dir=Turn(h.d,Art("q14")?0:sign*15);
            shots.Add(new Bolt{volley=v,origin=at,p=at,d=dir,left=P("J02",1)*ReachD(0),speed=P("J02",3)*VelocityD(0),factor=swing.power,wing=sign});
        }
        Play(extra==0?"WaveCut":Art("q14")?"WaveGather":"WaveSplit",.63f,Art("q11")?.92f:1.04f);
        if(Art("q11"))Play("BloodEdge",.36f,1.12f);
    }
    bool DawnWave(Bolt b,float dt){
        V last=b.p;
        float step=Min(b.left,dt*b.speed);V wanted=last+b.d*step;
        b.p=DawnReach(last,wanted);b.left-=step;
        bool wall=Dist(wanted,b.p)>.018f||WildBlocked(last,b.p);
        float width=.5f*P("J02",2)*SizeD(0);
        var v=b.volley;
        if(!b.back)foreach(var ally in allies)if(ally.hp<=0&&DawnSegment(ally.p,last,b.p)<=width+.39f*ally.size&&v.aided.Add(ally))
            RescueHit(ally,b.origin,Aid.swordWave);
        var strikes=b.back?v.returnHits:v.counts;
        foreach(var e in mob){
            if(!Live(e)||DawnSegment(e.p,last,b.p)>width+.39f*e.size||WildBlocked(last,e.p)||!b.touched.Add(e))continue;
            strikes.TryGetValue(e,out int hitsSoFar);strikes[e]=hitsSoFar+1;
            float scale=(b.back?.5f:1)*(hitsSoFar==0?1:hitsSoFar==1?.5f:hitsSoFar==2?.25f:.125f);
            float factor=(Gear.Row(0).wave/100f)*scale;
            // Carry the blade's actual roll into its wave. A distant target rolls crit only once per contact.
            if(v.dealt.TryGetValue(e,out int basis)){
                Echo(e,FloorToInt(basis*factor+.5f));
            }else{
                float chance=S("CR")+DawnCritical(0);
                bool crit=chance>=100||UnityEngine.Random.value<chance*.01f;
                int damage=Power(b.factor*factor*DawnDamage(0),P("F01")+P("I01"),crit?Min(500,S("CM")+P("W04"))*.01f:1);
                uses[3]++;Hit(e,damage,3,b.p,0,critical:crit,volley:v);
                DawnFirst(e,0,damage,v);
            }
            Connect(v);
            if(!Live(e))continue;
            if(Art("q12")&&!b.back&&hitsSoFar==0&&e.kind!=4){
                ReleasePull(e,e.p-b.d,1.5f);PlayFrom("GalePush",e.p,.38f,1.19f);
                LineFx(e.p+Y*.45f,e.p+Y*.67f+b.d*1.48f,.205f,ice,.22f);
            }
            if(Art("q11")){
                var st=e.state;
                if(st.rendEnd<=timer)st.rendNext=timer+1;
                st.rendEnd=timer+3;e.dawnWound=Market.elapsed+3;
                if(!v.ripped){v.ripped=true;PlayFrom("WaveRend",e.p,.58f,1.02f);}
                if(hitsSoFar==0)Spray(e.p+Y*.95f,DawnRed,8,2.6f);
            }
        }
        if(b.left>.0001f&&!wall)return false;
        if(!b.back&&Art("q13")&&Dist(b.origin,b.p)>.06f){
            b.back=true;b.d=-b.d;b.left=Dist(b.origin,b.p);b.touched.Clear();
            Ring(b.p,.6f,Art("q11")?DawnRed:ice,.2f);
            if(!v.turned){v.turned=true;PlayFrom("WaveBack",b.p,.69f,1.1f);}
            return false;
        }
        return true;
    }
    void DawnBeginCast(int kind,float life){
        var s=_dawn;s.cast=kind;s.castAge=0;s.castMax=life;
        h.jump=false;h.reverse=false;h.Start(1,life+.22f);h.release=life/h.duration;
        strikeIndex=1;walkAt=chainAt=1;_bladeAirPending=false;bufTime=0;
        Play(kind==1?"JadeFree":"JadeAura",.64f,kind==1?.97f:.85f);
    }
    bool DawnBladeAction(float dt){
        var s=_dawn;
        if(!s.Casting)return false;
        s.castAge+=dt;
        if(s.cast==2){
            if(auto)Face(false,h.p);
            else if((mouseWorld-h.p).sqrMagnitude>.04f)h.d=PlanarTurn(h.d,mouseWorld-h.p,dt*16);
        }
        h.v=V.zero;h.Walk(dt,V.zero);bufTime=0;
        if(s.castAge+.00001f>=s.castMax){
            if(s.cast==1)DawnParry(false);
            else{DawnCastEnd();DawnGreatLine(h.p,h.d,false);}
        }
        return true;
    }
    void DawnCastEnd(){
        _dawn.cast=0;h.phase=h.release;strikeIndex=1;walkAt=h.release+.06f;
    }
    void DawnParry(bool success){
        DawnCastEnd();
        bool early=success&&Art("e21")&&_dawn.castAge<=.2f;
        if(success){
            h.iframe=.21f;
            if(Art("e23")){
                float distance=2;
                foreach(var bossUnit in mob)if(Live(bossUnit)&&bossUnit.kind==4){
                    V gap=bossUnit.p-h.p;
                    if(DawnStrip(gap,h.d,3.1f,.95f*bossUnit.size))
                        distance=Min(distance,Max(0,V.Dot(gap,h.d)-.79f*bossUnit.size));
                }
                V step=DawnReach(h.p,h.p+h.d*distance);
                LineFx(h.p+Y*.6f,step+Y*.6f,.29f,ice,.22f);h.p=step;
            }
            if(Art("e24"))for(int j=0;j<TargetCount;j++){
                var c=WorldDawn.Living(j);if(c==null)continue;
                V o=c.h.p-h.p;if(o.sqrMagnitude<=16&&V.Dot(h.d,o)<=.001f)c.DawnWard(8,2);
            }
            Impact(h.p+h.d*1.24f,early?gold:ice,.092f);Play(early?"PerfectCatch":"SteelCatch",.85f);
            Popup(h.p+Y*2.14f,early?"借力反斩":"反斩",early?gold:ice,true);
        }else Play("WaveCut",.42f);
        float force=success?260:70;
        if(early)force*=1.5f;
        float reach=4*SizeD(1);bool hit=false;
        Arc(h.p+Y*.8f,h.d,reach,success?gold:ice,.34f);
        LineFx(h.p+Y*.65f,h.p+Y*1.3f+h.d*reach,.3f,success?gold:ice,.27f);
        foreach(var e in Nearby(h.p,reach))if(DawnCone(e.p-h.p,h.d,reach,Art("e22")?180:120)&&!WildBlocked(h.p,e.p)){
            Direct(e,1,force,100);hit=true;
        }
        if(hit)DawnCharge(10,1);
    }
    bool DawnSpecial(){
        if(Gear==null||role!=0||Art("e1"))return false;
        Face(!auto,mouseWorld);bufTime=0;h.act=0;h.jump=false;uses[1]++;
        if(Has("G02")){guardUntil=timer+P("G02",2);Shield(P("G02"));}
        cap[1]=cd[1]=CoolD(Gear.Row(1).cd);
        if(Art("e2"))DawnBeginCast(1,.8f*TimeD(1));
        else{
            var s=_dawn;float limit=7*ReachD(1);
            float distance=auto||Dist(h.p,mouseWorld)<.01f?Min(4,limit):Clamp(Dist(h.p,mouseWorld),1,limit);
            s.markAt=DawnReach(h.p,h.p+h.d*distance);s.markDir=V.Cross(Y,h.d).normalized;
            s.mark=3*TimeD(1);s.marked.Clear();s.block=3;s.markConnected=false;
            Play("StoneRift",.68f,1.15f);Ring(s.markAt,.91f,ice,.26f);
        }
        return true;
    }
    bool DawnOnMark(V p){
        float r=SizeD(1);
        V off=p-_dawn.markAt;
        return Abs(V.Dot(off,_dawn.markDir))<=3*r&&Abs(V.Dot(off,V.Cross(Y,_dawn.markDir)))<=.92f*r;
    }
    void DawnMarkHits(bool release,float scale=1){
        var s=_dawn;
        foreach(var e in mob)if(Live(e)&&DawnOnMark(e.p)&&!WildBlocked(s.markAt,e.p)&&(release||s.marked.Add(e))){
            Direct(e,1,release?180*scale:80,release?100:50);
            if(!s.markConnected){DawnCharge(10,1);s.markConnected=true;}
            if(!release&&Art("e31"))DawnSlow(e,40,1.5f,true);
        }
    }
    void DawnFinishMark(float scale){
        var s=_dawn;s.mark=0;
        if(Art("e32"))foreach(var e in Nearby(s.markAt,4.5f*SizeD(1)))if(e.kind!=4)e.p=DawnReach(e.p,V.MoveTowards(e.p,s.markAt,e.kind==3?1.25f:2.5f));
        DawnMarkHits(true,scale);
        var across=s.markDir*3*SizeD(1);
        LineFx(s.markAt-across+Y*.37f,s.markAt+across+Y*1.24f,.68f,DawnBlue,.4f);
        Spray(s.markAt,DawnBlue,18,5);PlayFrom("MarkSnap",s.markAt,.78f,.97f);
    }
    Unit DawnTarget(){
        float r=ultimate.radius*ReachD(2);
        if(Art("r14")){
            var rescue=ClosestRescue(r);if(rescue!=null)return rescue;
        }
        Unit foe=_dawn.focusEnemy;
        if(Art("r11")&&Live(foe)&&foe.kind!=0&&Dist(foe.p,h.p)<=r&&!WildBlocked(h.p,foe.p))return foe;
        return Closest(h.p,r)??ClosestRescue(r);
    }
    void DawnGreatLine(V pos,V dir,bool after){
        float length=16*ReachD(2),width=1.5f*SizeD(2);
        V end=DawnReach(pos,pos+dir*length),side=V.Cross(Y,dir)*width;
        length=Dist(end,pos);
        if(Art("r22")&&!after)DawnClearBolts(p=>DawnStrip(p-pos,dir,length,width));
        var tint=after?DawnGold:ice;
        for(int j=-1;j<=1;j++)LineFx(pos+side*j+Y*.16f,end+side*j+Y*.23f,j==0?.74f:.15f,tint,.48f);
        for(int j=1;j<length;j+=2)Rocks(pos+dir*j,.54f,3);
        foreach(var e in mob)if(Live(e)&&DawnStrip(e.p-pos,dir,length,width)&&!WildBlocked(pos,e.p)){
            float mult=Art("r21")&&Abs(V.Dot(e.p-pos,side.normalized))<=width/3?1.4f:1;
            Direct(e,2,950*mult*(after?.25f:1),0);
        }
        if(!after&&Art("r23")){_dawn.crack=pos;_dawn.crackDir=dir;_dawn.fissure=.8f;}
        Impact(pos+dir*Min(3,length),tint,after?.06f:.17f);Play(after?"StoneRift":"SkyCut",.84f);
    }
    bool DawnUltimate(){
        if(Gear==null)return false;
        var s=_dawn;
        if(role==0&&Art("r1")){
            s.anchor=h.p;s.focusEnemy=null;s.omni.Clear();s.focusEnemy=DawnTarget();return false;
        }
        if(role==1&&Art("br1")||role==2&&Art("hr1"))return false;
        if(zone!=null||s.Casting||s.field>0||s.focus>0||s.repeat>0)return true;
        if(role==2)ReturnHammer();
        if(role==1){_rainVolley=null;waitingArrowPhase=-1;}
        h.act=0;h.jump=false;bufTime=0;spirit=0;uses[2]++;BlessUltimate();
        if(Art("r2")){
            Face(!auto,mouseWorld);DawnBeginCast(2,.9f/SpeedD(2));
        }else if(Art("r3")){
            s.fieldAt=h.p;s.field=5*TimeD(2);Ring(h.p,5*SizeD(2),DawnBlue,.63f);Play("JadeAura",.85f,.9f);
            if(Art("r34"))foreach(var e in Nearby(h.p,5*SizeD(2)))ReleasePull(e,h.p,5*SizeD(2)-Dist(h.p,e.p)+.4f);
        }else if(Art("br2")){
            s.focus=7*TimeD(2);Ring(h.p,1.7f,ice,.42f);Play("JadeAura",.84f,1.34f);
        }else{
            s.repeat=1.65f;s.beat=0;s.epicenter=h.p;Play("HammerBurst",.64f,.82f);
        }
        return true;
    }
    void DawnStep(float dt){
        if(Gear==null)return;
        var a=_dawn;
        if(a.wardLeft>0&&(a.wardLeft-=dt)<=0)a.ward=0;
        if(a.quick>0)a.quick-=dt;
        if(a.holdUntil>0)a.holdUntil-=dt;
        if(a.returnAt>0&&!a.dashing){
            if((a.returnAt-=dt)<=0)cd[3]=cap[3]=DashD();
            else cd[3]=Max(.01f,a.returnAt);
        }
        if(a.focus>0)a.focus-=dt;
        if(a.frost>0)a.frost-=dt;
        if(a.mark>0){
            DawnMarkHits(false);
            if((a.mark-=dt)<=0&&Art("e33"))DawnFinishMark(.7f);
        }
        if(a.field>0){if(Art("r31"))a.fieldAt=h.p;a.field-=dt;}
        if(a.fissure>0&&(a.fissure-=dt)<=0)DawnGreatLine(a.crack,a.crackDir,true);
        if(a.repeat>0){
            a.repeat-=dt;
            while(a.beat<3&&1.65f-a.repeat>=a.beat*.55f){
                a.beat++;
                float r=6*SizeD(2);Ring(a.epicenter,r,DawnGold,.52f);Rocks(a.epicenter,2.6f,12);
                Play("StoneEcho",.74f,1.06f-.09f*a.beat);
                foreach(var e in Nearby(a.epicenter,r))if(!WildBlocked(a.epicenter,e.p)){
                    Direct(e,2,215*(a.beat==3&&Art("hr21")?1.65f:1),0);
                    if(Art("hr22"))DawnSlow(e,45);
                }
            }
        }
        DawnDashStep();
    }
}
