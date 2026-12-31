using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    sealed class DawnFight {
        public float stride,holdCharge,holdUntil,quick,castAge,castMax,mark,field,focus,repeat,frost,fissure,returnAt;
        public float ward,wardLeft,cueAfter,echo,returnSound;
        public int cast,block,beat,dashSerial;
        public bool dashing,spin,dodged,arrow,markConnected,wound,hammerReady;
        public V anchor,markAt,markDir,fieldAt,crack,crackDir,raider,dashStart,dashLast,frostA,frostB,epicenter;
        public Unit focusEnemy,foe;
        public readonly int[] splash={-1,-1,-1,-1};
        public readonly HashSet<Unit> swept=new(),marked=new(),omni=new();
        public bool Casting=>cast!=0;
    }
    DawnFight _dawn=new();
    static readonly Color DawnRed=Ink(0xff354d),DawnBlue=Ink(0x4ce8ec),DawnGold=Ink(0xffb959);
    static V DawnFlat(V a){a.y=0;return a;}
    static float DawnSegment(V p,V a,V b){
        V span=b-a;float s=span.sqrMagnitude;
        return Dist(p,s<.0001f?a:a+span*Clamp01(V.Dot(p-a,span)/s));
    }
    static bool DawnCone(V p,V dir,float radius,float degrees){
        return p.sqrMagnitude<=radius*radius&&(p.sqrMagnitude<.00001f||V.Dot(p.normalized,dir)>=Cos(degrees*Deg2Rad*.5f)-.00001f);
    }
    static bool DawnStrip(V off,V dir,float length,float halfWidth){
        float along=V.Dot(off,dir);
        return along>=0&&along<=length&&Abs(V.Dot(off,V.Cross(Y,dir)))<=halfWidth;
    }
    void DawnClearBolts(System.Func<V,bool> clear){
        var missiles=WorldDawn.jobs;int n=0;
        for(int k=missiles.Count-1;k>=0;k--){
            var j=missiles[k];
            if(j.kind!=3||!clear(DawnFlat(j.p)))continue;
            missiles.RemoveAt(k);Spray(j.p,ice,7,2);n++;
        }
        if(n>0)DawnDeflect(h.p);
    }
    void DawnDeflect(V at){
        if(timer<_dawn.cueAfter)return;
        PlayFrom("SteelCatch",at,.44f,1.23f);_dawn.cueAfter=timer+.13f;
    }
    bool DawnBlockBolt(V from,V to){
        if(Gear==null)return false;
        var a=_dawn;
        if(a.field>0&&Art("r33")){
            float r=5*SizeD(2);
            if(Dist(from,a.fieldAt)>=r&&Dist(to,a.fieldAt)<r)return true;
        }
        if(a.mark>0&&Art("e34")&&a.block>0&&DawnOnMark(to)){a.block--;return true;}
        if(zone!=null&&Art("e14")&&Dist(to,h.p)<=zone.radius&&Dist(to,h.p)>zone.radius-.72f&&Dist(from,h.p)>Dist(to,h.p))return true;
        return false;
    }
    bool DawnStops(V from,V to){
        if(Market==null)return false;
        for(int j=0;j<TargetCount;j++){
            var c=Living(j);if(c==null||!c.DawnBlockBolt(DawnFlat(from),DawnFlat(to)))continue;
            Spray(to,ice,8,3);c.DawnDeflect(to);return true;
        }
        return false;
    }
    void DawnSlow(Unit e,float percent,float seconds=1.5f,bool affectBoss=false){
        if(!Live(e)||e.kind==4&&!affectBoss)return;
        var s=e.state;
        if(s.dragEnd<=timer||percent>=s.drag){s.drag=percent;s.dragEnd=timer+seconds;}
    }
    float DawnSlowFactor(Unit e){
        if(Gear==null)return 1;
        var s=e.state;float value=timer<s.dragEnd?s.drag:0;
        if(e.kind==4)return 1-value*.004f;
        if(high&&Art("br11")&&Dist(summit,e.p)<=HighRadius+2)value=Max(value,40);
        if(_dawn.returnAt>0&&Art("d21")&&Dist(_dawn.dashStart,e.p)<=2)value=Max(value,35);
        if(_dawn.frost>0&&(Dist(_dawn.frostA,e.p)<=2*SizeD(3)||Art("bd21")&&Dist(_dawn.frostB,e.p)<=2*SizeD(3)))
            value=Max(value,Art("bd22")?65:45);
        return 1-value*.01f;
    }
    void DawnWard(float percent,float seconds){
        if(h.hp<=0)return;
        float value=h.max*percent*.01f;
        if(value>=_dawn.ward||_dawn.wardLeft<=0){_dawn.ward=value;_dawn.wardLeft=seconds;}
        Ring(h.p,1.08f,ice,.42f);Play("StarGuard",.39f,1.16f);
    }
    void DawnDefence(ref float factor,bool apply=true){
        if(Gear==null)return;
        var state=_dawn;
        int line=state.cast==2?2:state.cast==1||zone!=null||!apply&&zones.Exists(z=>z.type=="JS2")||role==2&&h.act==5||Drawing&&h.act==5?1:
            role==0&&h.act==1&&(h.jump||Art("q2"))&&strikeIndex==0||role==2&&h.act==2||Drawing&&h.act==1?0:-1;
        if(line>=0)factor*=1-.15f*Gem(line,'h');
        if(apply&&(h.act==1&&h.jump&&strikeIndex==0&&Art("q42")||h.act==2&&Art("hq22")))steadyUntil=timer+.02f;
        for(int j=0;j<TargetCount;j++){
            var c=WorldDawn.Living(j);
            if(c==null||c._dawn.field<=0||Dist(h.p,c._dawn.fieldAt)>5*c.SizeD(2))continue;
            if(apply&&c.Art("r32"))steadyUntil=timer+.02f;
            factor*=.7f;break;
        }
    }
    bool DawnAbsorb(ref float hit){
        if(Gear==null||_dawn.ward<=0||_dawn.wardLeft<=0)return false;
        float cut=Min(hit,_dawn.ward);_dawn.ward-=cut;hit-=cut;
        if(cut>0&&_dawn.ward<=0){
            Ring(h.p,.95f,ice,.23f);Spray(h.p+Y*.92f,ice,10,3.1f);
            PlayFrom("WardShatter",h.p,.65f,1f);
        }
        if(hit>0)return false;
        h.iframe=.36f;Popup(h.p+Y,"护盾",ice,false);return true;
    }
    bool DawnContact(Unit caster,V origin,bool bolt){
        if(Gear==null||h.hp<=0||caster==null&&!bolt)return false;
        V offset=DawnFlat((bolt?origin:caster.p)-h.p);
        if(h.dodgeCueArmed&&h.iframe>0&&h.dash>-.09f&&Abs(h.iframe-h.dash-.09f)<.001f&&Art("d3")){
            _dawn.dodged=true;_dawn.foe=caster;_dawn.raider=h.p+offset;_dawn.arrow=bolt;
        }
        if(_dawn.cast!=1||h.iframe>0||!DawnCone(offset,h.d,100,Art("e22")?180:120))return false;
        DawnParry(true);return true;
    }
    void DawnFirst(Unit e,int line,int damage,Volley volley){
        int copies=Gem(line,'x');if(copies==0||damage<=0)return;
        if(volley!=null){
            if(volley.splashed)return;volley.splashed=true;
        }else{
            int serial=line==3?_dawn.dashSerial:uses[line];
            if(_dawn.splash[line]==serial)return;
            _dawn.splash[line]=serial;
        }
        Ring(e.p,2.5f,DawnGold,.25f);PlayFrom("EdgeArc",e.p,.35f,1.15f);
        foreach(var other in Nearby(e.p,2.5f))if(other!=e&&!WildBlocked(e.p,other.p))Echo(other,RoundToInt(damage*.25f*copies));
    }
    void DawnCharge(float n,int row){
        if(_dawn.focus>0)return;
        Charge(n*(1+.25f*Gem(row,'g')));
    }
    float DawnDamage(int i)=>1+.01f*GemPoints(i,'d');
    float DawnCritical(int i)=>8*Gem(i,'k')+(i==0&&_dawn.focus>0&&Art("br22")?18:0);
    float DawnStride=>Art("q32")?2:3;
    bool DawnAutoBlade=>Has("J01")||Art("q0")||Art("q1");
    bool DawnRecast(int action){
        if(Gear==null)return false;
        if(_dawn.Casting)return true;
        if(h.act==6||h.act==3||h.dash>0||zone!=null||h.act==1&&h.jump&&strikeIndex==0)return false;
        if(action==5&&_dawn.mark>0){DawnFinishMark(1);return true;}
        if(action==7&&_dawn.returnAt>0){
            V origin=h.p,end=DawnReach(origin,_dawn.dashStart);h.p=end;
            if(Art("d23"))DawnClearBolts(p=>DawnSegment(p,origin,end)<.92f);
            if(Art("d22"))_dawn.quick=1;
            if(Art("d24"))DawnWard(8,1.5f);
            LineFx(origin+Y,end+Y,.54f,ice,.32f);Spray(end,ice,13,3);Play("WaveBack",.77f,.83f);
            _dawn.returnAt=0;h.act=0;h.jump=false;h.v=V.zero;bufTime=0;cd[3]=cap[3]=DashD();
            return true;
        }
        return false;
    }
    void DawnStartDash(){
        if(Gear==null)return;
        var s=_dawn;
        if(Art("q22")&&h.act==1&&strikeIndex==0&&h.phase<h.release){
            s.holdCharge=h.phase/h.release;s.holdUntil=1.5f;
        }
        s.dashSerial++;s.dashing=true;s.dodged=false;s.arrow=false;s.swept.Clear();s.foe=null;
        s.dashStart=s.dashLast=h.p;cap[3]=DashD();
        if(Art("d2"))s.returnAt=Gear.Row(3).life*TimeD(3);
        if(Art("d1"))Play("EdgeArc",.49f,1.13f);
        else if(Art("hd1"))Play("GalePush",.43f,.79f);
        else if(Art("d3"))Play("SteelDraw",.37f,1.21f);
        else if(Art("bd1"))Play("PinShot",.31f,1.26f);
    }
    void DawnDashStep(){
        var s=_dawn;
        if(s.dashing){
            bool impact=Art("d1")||Art("hd1");
            if(impact){
                float radius=Gear.Row(3).radius*.5f*SizeD(3);
                if(Art("d13"))DawnClearBolts(p=>DawnSegment(p,s.dashLast,h.p)<=radius+.25f);
                foreach(var e in mob){
                    if(!Live(e)||DawnSegment(e.p,s.dashLast,h.p)>radius+.34f*e.size||WildBlocked(h.p,e.p)||!s.swept.Add(e))continue;
                    float ratio=Gear.Row(3).power;
                    if(Art("hd11")&&e.kind>=3)ratio*=2;
                    Direct(e,3,ratio,0);
                    LineFx(e.p+Y*.6f-X,e.p+Y*.92f+X,.2f,DawnGold,.27f);
                    if(Art("d11"))DawnSlow(e,35);
                    if(Art("d12")||Art("hd1")){
                        V right=V.Cross(Y,h.d);
                        ReleasePull(e,e.p-right*(V.Dot(e.p-h.p,right)<0?-1:1),2.15f);
                    }
                }
            }
            s.dashLast=h.p;
            if(h.dash<=0){
                s.dashing=false;
                if(Art("d14"))foreach(var e in s.swept)if(Live(e)&&V.Dot(h.d,e.p-h.p)<0&&V.Dot(h.d,e.p-s.dashStart)>0)Direct(e,3,27.5f,0);
                if(Art("hd12")&&s.swept.Count>=2)DawnWard(8,2);
                if(Art("bd1"))s.quick=1.5f*TimeD(3);
                if(Art("bd2")){
                    s.frost=2.5f*TimeD(3);s.frostA=s.dashStart;s.frostB=h.p;
                    Play("FrostStep",.53f,1.05f);
                }
                if(Art("hd2")){
                    float radius=3*SizeD(3);
                    bool team=allies.Exists(a=>a.hp>0&&Dist(a.p,h.p)<=radius);
                    for(int i=0;i<TargetCount;i++){
                        var c=WorldDawn.Living(i);if(c!=null&&Dist(c.h.p,h.p)<=radius)c.DawnWard(team&&Art("hd21")?10:6,2*TimeD(3));
                    }
                    if(Art("hd22"))foreach(var e in Nearby(h.p,radius))ReleasePull(e,h.p,2);
                    Ring(h.p,radius,ice,.36f);Play("JadeAura",.6f,1.15f);
                }
            }
        }
        if(s.dodged&&!s.dashing){
            s.dodged=false;var attacker=s.foe;
            V aim=(Live(attacker)?attacker.p:s.raider)-h.p,dir=aim.sqrMagnitude<.0001f?-h.d:aim.normalized;
            bool arc=Art("d32"),landed=false;
            h.d=dir;
            float length=4*SizeD(3);
            bool In(V p)=>arc?DawnCone(p-h.p,dir,length,132):DawnStrip(p-h.p,dir,length,.73f*SizeD(3));
            if(Art("d33")&&s.arrow)DawnClearBolts(In);
            foreach(var e in Nearby(h.p,length+.4f))if(In(e.p)&&!WildBlocked(h.p,e.p)){
                Direct(e,3,135*(Art("d31")&&attacker==e?1.5f:1),0);landed=true;
            }
            if(arc)Arc(h.p+Y*.7f,dir,length,gold,.31f);
            LineFx(h.p+Y*.85f,h.p+Y*.85f+dir*length,arc?.2f:.47f,ice,.33f);
            if(landed&&Art("d34"))cd[1]=Max(0,cd[1]-.8f);
            Play("SteelCatch",.54f,1.18f);
        }
    }
}
