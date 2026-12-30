using System;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // A voyage is created for each seat, including mid-game replacements. Only
    // its host-authored facts are sent through the expedition snapshot.
    [Flags] enum PortFact : ushort {
        Camp=1,Tower=2,Shrine=4,Elite=8,Opening=16,First=32,Victory=64,Forge=128,
        Flipped=256,NightUse=512,Double=1024,FirstStrike=2048,FinalStrike=4096
    }
    sealed class PortVoyage {
        // UI may already have changed the selected hero while the previous
        // voyage is being torn down. A seal always belongs to the departing hero.
        public int hero;
        public Relic held;
        public PortFact facts;
        public byte churches;
        public int procs;
        // Actual amount after caps, or the exact card taken from a reverse offer.
        // E.g. healing at 99/100 records one point and not a full proc's tooltip.
        public float impact;
        public int picked=-1;
        public bool back,away;
        public float until,ready;
        public V light;
        public ulong claspSites;     // host only
        // Local UI and ledger bookkeeping, never replayed by a snapshot.
        public int newLights,newLetters,readRewards,duos,legends,newDuos,newLegends;
        public bool reported,sailed;
        public uint claims; // personal pickups, including before a counterattack
        public int delivery;
        public bool sawCargo,newSail;
        public bool Has(PortFact mark)=>(facts&mark)==mark;
        public int Lights=>
            (Has(PortFact.Camp)?PortBit(Relic.Mold):0)|
            (Has(PortFact.Tower|PortFact.Shrine)?PortBit(Relic.Compass):0)|
            (PortCount(churches)>=2?PortBit(Relic.Flask):0)|
            (Has(PortFact.Elite|PortFact.Opening)?PortBit(Relic.Clasp):0)|
            (Has(PortFact.First)?PortBit(Relic.Bell):0)|
            (Has(PortFact.Victory)?PortBit(Relic.Lantern):0);
        public bool Mastered=>held switch{
            Relic.Mold=>Has(PortFact.Flipped|PortFact.Forge),
            Relic.Compass=>Has(PortFact.Flipped|PortFact.Double),
            Relic.Flask or Relic.Clasp=>procs>=2,
            Relic.Bell=>procs>=2&&Has(PortFact.NightUse),
            Relic.Lantern=>Has(PortFact.NightUse),
            _=>false
        };
        public void ClearWindow(){until=0;away=false;}
        public void Trigger(int phase){
            procs=Min(65535,procs+1);
            if((phase&1)!=0)facts|=PortFact.NightUse;
        }
        public void Claim(int site,bool raid,bool card,bool dual){
            if(card&&dual)facts|=PortFact.Double;
            if(card&&back){
                facts|=PortFact.Flipped;
                procs=1;
            }
            if(site<=0||site>=Isles.Length)return;
            claims|=1u<<site;
            if(raid)return;
            switch(Isles[site].type){
                case "camp":facts|=PortFact.Camp;break;
                case "elite":case "fort":facts|=PortFact.Elite;break;
                case "shrine":if(card)facts|=PortFact.Shrine;break;
                case "forge":if(card)facts|=PortFact.Forge;break;
            }
        }
        public void Complete(int id){
            ClearWindow();
            if(id==WildFirst&&Has(PortFact.FirstStrike))facts|=PortFact.First;
            if(id==WildEnd&&Has(PortFact.FinalStrike))facts|=PortFact.Victory;
        }
    }

    // Pair the six temples once, using a separate deterministic stream so that
    // inspecting the compass cannot change the base offer, guard, or enemy RNG.
    static readonly int[] PortShrines={4,7,11,18,24,27};
    static readonly int[] PortChurches={2,14,23};
    static readonly int[] PortTowers={5,12,21};
    static readonly int[] PortForges={10,13,22};
    static int[] PortPairs(int seed){
        var array=(int[])PortShrines.Clone();
        var rng=new System.Random(unchecked(seed*199+589));
        for(int n=array.Length-1;n>0;n--){
            int i=rng.Next(n+1);
            (array[i],array[n])=(array[n],array[i]);
        }
        var partner=new int[32];
        for(int n=0;n<array.Length;n++)partner[array[n]]=array[n^1];
        return partner;
    }
    int PortPair(int source)=>wild?.pairs!=null&&source>0&&source<32?wild.pairs[source]:0;
    bool PortFlipCard(Reward r,int source){
        if(source==WildStarter)return r.pool==WeaponPool&&r.type==(role==0?"剑刃风暴":role==1?"箭雨":"天惊");
        int pair=PortPair(source);
        return pair>0&&r.pool==ElementPool&&r.owner==WildSchool(pair);
    }
    bool PortCanFlip(int source){
        if(wh==null||wild==null||wh.port.Has(PortFact.Flipped))return false;
        if(source==WildStarter)return wh.port.held==Relic.Mold;
        if(wh.port.held!=Relic.Compass||PortPair(source)<=0||IsRaid(source))return false;
        foreach(var r in catalog)if(PortFlipCard(r,source)&&Allowed(r))return true;
        return false;
    }
    void PortFlip(){
        int source=wh.source;
        if(!PortCanFlip(source))return;
        if(source>=0&&!WildCanTake(source))return;
        WildOffer(source,!wh.port.back);
    }
    void PortDrink(){
        if(wh.port.held==Relic.Flask){
            Heal(h.max*PortSip);
            wh.port.until=wild.elapsed+PortSipWindow;
        }else Heal(h.max*.45f);
    }
    void PortDodge(){
        if(wild==null||wh==null||wh.port.held!=Relic.Bell||wh.port.ready>wild.elapsed)return;
        // The mist's periodic damage is not an incoming attack.
        if(Dist(h.p,wild.phase==5?WildFinal:Isles[wild.guard].p)>wild.radius+.5f)return;
        wh.port.until=wild.elapsed+PortEchoWindow;
        PortRing(h.p,1.46f,violet,.32f);
    }
    void PortReturnLight(){
        if(wild==null||wh==null||wh.port.held!=Relic.Lantern)return;
        var t=wh.port;
        t.light=h.p;t.away=false;t.until=wild.elapsed+PortGlowWindow;
        PortRing(h.p,PortReturnRadius,gold,.48f);
    }
    void PortTick(){
        var t=wh.port;
        if(t.until<=0)return;
        if(h.hp<=0||t.until<=wild.elapsed){t.ClearWindow();return;}
        if(t.held!=Relic.Lantern||h.act==6)return;
        float distance=(h.p-t.light).sqrMagnitude;
        if(!t.away){
            if(distance>=PortLeaveRadius*PortLeaveRadius)t.away=true;
            return;
        }
        if(distance>PortReturnRadius*PortReturnRadius||h.hp>=h.max||WildBlocked(h.p,t.light))return;
        PortHeal(h.max*PortReturnHeal);
        PortEffect("归灯  ·  取回灯火",gold);
        Play("Heal",.6f,1.14f);
    }
    // The shared FX batch randomises particle spin. A cosmetic delivery or
    // signal must not change a future guard roll, raid target or critical hit.
    void PortRing(V center,float radius,Color tint,float life,bool delivery=false){
        var state=UnityEngine.Random.state;
        try{
            if(delivery){
                Add(4,center+Y*.095f,life,radius,tint);
                Spray(center+Y,tint,25,3.5f);
            }else Ring(center,radius,tint,life);
        }finally{UnityEngine.Random.state=state;}
    }
    void PortHeal(float amount){
        float before=h.hp;
        Heal(amount);
        wh.port.impact+=Max(0,h.hp-before);
    }
    void PortEffect(string text,Color color){
        var t=wh.port;t.ClearWindow();t.Trigger(wild.phase);
        PortRing(h.p,1.78f,color,.39f);Tell(text,2,1.35f);
    }
    // Direct is shared by sword, bow and hammer. Echoes, poison ticks, rescue
    // damage and passive follow-ups deliberately cannot spend a window.
    void PortStrike(Unit e,int slot){
        if(wh==null||h.hp<=0)return;
        var t=wh.port;
        if(e.wildLead){
            if(e.wildSite==WildFirst)t.facts|=PortFact.FirstStrike;
            if(e.wildSite==WildEnd)t.facts|=PortFact.FinalStrike;
            if(e.wildOpening>0)t.facts|=PortFact.Opening;
        }
        switch(t.held){
            case Relic.Flask:
                if(slot!=1||t.until<=wild.elapsed||h.hp>=h.max)return;
                PortHeal(h.max*PortSip);PortEffect("回春  ·  药力生效",jade);Play("Heal",.55f,1.22f);break;
            case Relic.Clasp:
                if(slot!=0||!e.wildLead||e.wildOpening<=0||cd[1]<=0||e.wildSite<1||e.wildSite>WildEnd)return;
                ulong bit=1UL<<e.wildSite;
                if((t.claspSites&bit)!=0)return;
                t.claspSites|=bit;
                float savedTime=Min(PortClaspSeconds,cd[1]);
                t.impact+=savedTime;
                cd[1]=Max(0,cd[1]-PortClaspSeconds);
                PortEffect($"裂旗  ·  特殊技冷却 −{savedTime:0.#} 秒",ice);break;
            case Relic.Bell:
                if(slot!=0||t.until<=wild.elapsed||spirit>=100||high||h.act==6||timer<lockUntil)return;
                float previous=spirit;
                Gain(PortEchoPower);t.impact+=spirit-previous;t.ready=wild.elapsed+PortEchoCooldown;
                PortEffect("回声  ·  大招充能",violet);break;
        }
    }
    void PortLanternView(){
        if(wh==null||wh.port.held!=Relic.Lantern||wh.port.until<=wild.elapsed||h.hp<=0)return;
        var t=wh.port;V p=t.light; // Batch.Quad adds terrain elevation.
        Color c=t.away?gold:wSilver;
        float life=Clamp01((t.until-wild.elapsed)/PortGlowWindow);
        glow.Halo(p+Y*.08f,PortReturnRadius,.039f,A(c,.38f));
        glow.Halo(p+Y*.10f,PortReturnRadius,.067f,A(c,.86f),PI*.5f,PI*2*life);
        V top=p+Y*(1.06f+.12f*Sin(clock*3));
        glow.Beam(p+Y*.09f,top,.082f,A(c,.42f));
        glow.Disc(top,.29f,A(c,.65f));
        for(int j=0;j<4;j++){
            V q=top+Dir(clock*1.44f+j*PI*.5f)*.24f;
            glow.Beam(top+Y*.36f,q,.035f,c);glow.Beam(top-Y*.36f,q,.035f,c);
        }
    }
}
