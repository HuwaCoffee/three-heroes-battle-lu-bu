using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // Secondary hits go through Damage (armour, exposure, wards, rewards), never WeaponHit.
    // A cast owns its links, even while the player edits the next cast in the workshop.
    sealed class Imprint {
        public Pattern layout;
        public int count,left;
        public float radius,power,age;
        public V at;
        public Enemy focus;
        public bool paid;
        public Stone stone=>layout.stone;
        public bool Linked(Support s)=>layout.Has(s,count);
    }
    struct Echo {
        public Imprint source;
        public V point;
        public Enemy target;
        public float amount,delay;
    }
    struct Seeker {
        public Imprint source;
        public Enemy target;
        public V start,position;
        public float time,duration,side;
    }
    readonly List<Imprint> _imprints=new List<Imprint>(4);
    readonly List<Echo> _echoes=new List<Echo>(8);
    readonly List<Seeker> _seekers=new List<Seeker>(6);
    float _gemWait,_gemCycle,_stoneHarm,_linkNotice,_gemFlash;
    int _stoneCasts;
    void ClearImprints(){
        _imprints.Clear();_echoes.Clear();_seekers.Clear();
    }
    void ResetStones(){
        _gemWait=_gemCycle=_gemFlash=0;ClearImprints();
    }

    Enemy StoneTarget(V point,float radius,Enemy skip=null,Enemy previous=null){
        float best=radius*radius;
        Enemy found=null;
        foreach(var e in mobs){
            if(e.hp<=0||e==skip||e==previous)continue;
            float sq=(e.p-point).sqrMagnitude;
            if(sq>best||!Visible(point,e.p))continue;
            best=sq;found=e;
        }
        return found;
    }
    // One contact per group of projectiles or melee sweep, shared with the tide effects.
    void StoneContact(int move,Enemy victim){
        for(int i=_imprints.Count-1;i>=0;i--){
            var stamp=_imprints[i];
            if(stamp.stone!=Stone.Anchor||victim.hp<=0)continue;
            if((victim.p-stamp.at).sqrMagnitude>stamp.radius*stamp.radius||!Visible(stamp.at,victim.p))continue;
            StrikeStone(stamp,victim,stamp.at,gemLinks.anchorCharge*stamp.power);
            if(--stamp.left==0)_imprints.RemoveAt(i);
        }
        // Place the new anchor after checking old ones: the planting blow cannot consume a charge.
        if(move>=2)TriggerStone(Binding.Finisher,victim.p,victim);
    }
    void TriggerStone(Binding source,V at,Enemy preferred=null){
        if(!StoneAwake)return;
        if(_pattern.off||onBridge||_gemWait>0||_pattern.binding!=source||!OpenAt(at))return;
        // A killing swing can still seed an area. Don't spend the cooldown in an empty room.
        Enemy target=preferred!=null&&preferred.hp>0?preferred:StoneTarget(at,gemLinks.seek);
        if(target==null)return;
        int count=LinkCount;
        var stamp=new Imprint{layout=_pattern,count=count,at=target.p,focus=target,
            left=3,power=GemPower(_pattern,count),radius=GemRadius(_pattern,count)};
        if(stamp.stone==Stone.Blades&&StoneTarget(hero,stamp.radius)==null)return;
        _gemWait=_gemCycle=GemCooldown(_pattern,count);
        _gemFlash=.48f;_stoneCasts++;
        _imprints.Add(stamp);
        Color tint=WorldStone(stamp.stone);
        if(stamp.Linked(Support.Draw)){
            foreach(var e in mobs){
                if(e.hp<=0||e==target||e.boss||e.captain||e.armour>0||e.wind>0||e.charge>0)continue;
                V delta=stamp.at-e.p;
                if(delta.sqrMagnitude>gemLinks.draw*gemLinks.draw||!Visible(stamp.at,e.p))continue;
                V from=e.p;
                e.p=Slide(from,V.ClampMagnitude(delta*.65f,145));
                e.push=V.zero;
                ArcFlash(from,e.p,tint,.22f);
            }
            Effect(stamp.at,V.zero,tint,.27f,gemLinks.draw,13);
        }
        Effect(hero,V.zero,tint,.30f,31,12);Sound(7);
        if(stamp.stone==Stone.Anchor){
            StrikeStone(stamp,target,stamp.at,gemLinks.anchorStrike*stamp.power);
        }else if(stamp.stone==Stone.Meteor){
            Ring(stamp.at,tint,stamp.radius,.22f);
        }
    }
    bool StoneHit(Enemy e,float amount){
        if(e==null||e.hp<=0)return false;
        float before=e.hp+e.armour;
        Damage(e,amount,face,0);
        _stoneHarm+=Max(0,before-Max(0,e.hp)-e.armour);
        return true;
    }
    void StrikeStone(Imprint stamp,Enemy e,V at,float amount,bool echo=false){
        Color tint=WorldStone(stamp.stone);
        bool area=stamp.stone==Stone.Meteor;
        if(area){
            float nearest=float.MaxValue;
            Enemy first=null;
            foreach(var other in mobs){
                float reach=stamp.radius+other.r,sq=(other.p-at).sqrMagnitude;
                if(other.hp<=0||sq>reach*reach||!Visible(at,other.p))continue;
                StoneHit(other,amount);
                if(sq<nearest){nearest=sq;first=other;}
            }
            Effect(at,V.zero,tint,echo?.31f:.47f,stamp.radius,14);
            Ring(at,tint,stamp.radius,.33f);Burst(at,tint,echo?7:14,195);
            if(!echo){Sound(9);shake=Max(shake,3.5f);}
            if(first==null)return;
            e=first;
        }else{
            if(e==null||!Visible(at,e.p)||!StoneHit(e,amount))return;
            if(stamp.stone==Stone.Anchor){
                ArcFlash(at,e.p,tint,.23f);
                Effect(e.p,V.zero,tint,echo?.18f:.32f,0,11);
            }else Effect(e.p,V.zero,tint,.25f,46,12);
        }
        if(echo)return;
        if(stamp.Linked(Support.Echo))
            _echoes.Add(new Echo{source=stamp,target=e,point=area?at:e.p,amount=amount*gemLinks.echoPower,delay=gemLinks.echoDelay});
        if(stamp.paid)return;
        stamp.paid=true;
        FeedStone(e.p);
        StyleBond(e);
        if(stamp.Linked(Support.Drain)){
            Heal(gemLinks.heal);GainEnergy(gemLinks.energy);
            ArcFlash(e.p,hero,Mint,.24f);Ring(hero,Mint,55,.23f);
        }
        if(!stamp.Linked(Support.Chain))return;
        // Both jumps are secondary. Never jump back to the source or repeat a victim.
        var last=e;
        for(int j=0;j<2;j++){
            var next=StoneTarget(last.p,gemLinks.jump,last,e);
            if(next==null)break;
            ArcFlash(last.p,next.p,tint,.32f);
            StoneHit(next,amount*gemLinks.chainPower);
            Effect(next.p,V.zero,tint,.24f,26,12);
            last=next;
        }
    }
    void LaunchSeeker(Imprint stamp){
        var target=stamp.Linked(Support.Track)?stamp.focus:null;
        if(target==null||target.hp<=0||(target.p-hero).sqrMagnitude>stamp.radius*stamp.radius||!Visible(hero,target.p))
            target=StoneTarget(hero,stamp.radius);
        if(target==null)return;
        float side=stamp.left==2?-1:1;
        _seekers.Add(new Seeker{source=stamp,target=target,position=hero,start=hero,
            side=side,time=0,duration=.12f+V.Distance(hero,target.p)/1600});
    }
    void StepStones(float dt){
        _gemWait=Max(0,_gemWait-dt);_gemFlash-=dt;_linkNotice-=dt;
        if(onBridge){ClearImprints();return;}
        for(int i=_echoes.Count-1;i>=0;i--){
            var hit=_echoes[i];hit.delay-=dt;
            if(hit.delay>0){_echoes[i]=hit;continue;}
            _echoes.RemoveAt(i);
            StrikeStone(hit.source,hit.target,hit.point,hit.amount,true);
        }
        for(int i=_seekers.Count-1;i>=0;i--){
            var bolt=_seekers[i];var victim=bolt.target;
            if(victim.hp<=0||!Visible(bolt.position,victim.p)){_seekers.RemoveAt(i);continue;}
            bolt.time+=dt;
            if(bolt.time>=bolt.duration){
                _seekers.RemoveAt(i);
                StrikeStone(bolt.source,victim,bolt.position,gemLinks.blade*bolt.source.power);
                continue;
            }
            bolt.position=V.Lerp(bolt.start,victim.p,bolt.time/bolt.duration);
            _seekers[i]=bolt;
        }
        for(int i=_imprints.Count-1;i>=0;i--){
            var stamp=_imprints[i];stamp.age+=dt;
            if(stamp.Linked(Support.Track)&&stamp.focus!=null){
                if(stamp.focus.hp>0&&Visible(stamp.at,stamp.focus.p))stamp.at=stamp.focus.p;
                else stamp.focus=null;
            }
            switch(stamp.stone){
                case Stone.Anchor:
                    if(stamp.age>=gemLinks.anchorLife)_imprints.RemoveAt(i);
                    break;
                case Stone.Meteor:
                    if(stamp.age<gemLinks.fallDelay)break;
                    _imprints.RemoveAt(i);
                    StrikeStone(stamp,null,stamp.at,gemLinks.meteor*stamp.power);
                    break;
                case Stone.Blades:
                    while(stamp.left>0&&stamp.age>=.12f+(3-stamp.left)*gemLinks.bladeGap){
                        LaunchSeeker(stamp);stamp.left--;
                    }
                    if(stamp.left==0)_imprints.RemoveAt(i);
                    break;
            }
        }
    }
}
