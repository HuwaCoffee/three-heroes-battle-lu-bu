using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    Site _firstCamp;
    int _missCount,_lastSouls,_lastSlots,_newRelic=-1;
    PathNode? _newNode;
    bool _usesMouse,_pursuitHit,_lessonDone,_underThreat,_inCombat;
    string _rewardText;
    float _rewardLeft,_showStats,_flashLeft;
    string _flashText;
    string AttackKey=>_usesMouse?"左键":"J";
    string EvadeKey=>_usesMouse?"右键":"空格";
    [SerializeField,Tooltip("首日取印、连招与金菱指引，领取第一张强化后收起。")]
    private bool firstCampHints=true;
    bool Teaching=>firstCampHints&&!_training&&!night&&day==1&&_pathCount==0&&Second<=0;
    bool ShowStats=>!_inCombat||_showStats>0;
    readonly System.Collections.Generic.List<V> _firstRoute=new System.Collections.Generic.List<V>();
    void FirstObjective(){
        _firstCamp=null;_newNode=null;_newRelic=-1;
        _rewardLeft=_flashLeft=_missCount=0;_rewardText=_flashText=null;_showStats=2;
        _pursuitHit=_lessonDone=_underThreat=_inCombat=false;
        _lastSouls=souls;_lastSlots=order.Count;
        float best=float.MaxValue;
        foreach(var s in sites){
            if(s.type>Keep||s.done||Outside(s.Goal))continue;
            if(!Directions(hero,s.Goal,onBridge,_firstRoute))continue;
            float length=PathLength(hero,_firstRoute);
            if(s.ford&&beach==0){_firstCamp=s;break;}
            if(length<best){best=length;_firstCamp=s;}
        }
    }
    void GuideCombat(float dt){
        _underThreat=_inCombat=false;
        foreach(var e in mobs){
            if(e.hp<=0||(!e.boss&&!e.alert)||e.returning)continue;
            if((e.p-hero).sqrMagnitude>1050*1050)continue;
            _inCombat=true;
            if(e.wind>0||e.charge>0)_underThreat=true;
        }
        if(!_underThreat)foreach(var s in shots)if(!s.ally&&(s.p-hero).sqrMagnitude<265*265){_underThreat=true;break;}
        if(souls!=_lastSouls||order.Count!=_lastSlots){
            _lastSouls=souls;_lastSlots=order.Count;_showStats=2;
        }
        if(!_underThreat&&!mapOpen&&!Outside(hero)){
            _showStats-=dt;
            _linkNotice-=dt;
            if(_watchLine.Count==0)_rewardLeft-=dt;
            _flashLeft-=dt;
        }
    }
    void GuideContact(int a,bool linked){
        _missCount=0;
        if(a==3)_pursuitHit=true;
        if(a==2&&(linked||job!=Job.Knight))_lessonDone=true;
    }
    string FirstHint(){
        if(!Teaching||Outside(hero)||onBridge||_watchLine.Count>0||Nearby()!=null||NearBeacon()>=0)return null;
        if(_inCombat){
            if(job==Job.Knight&&!_lessonDone){
                if(_missCount>=2)return "靠近后按住 "+AttackKey;
                if(_pursuitHit&&(attack==3||comboWindow>0&&combo==2))
                    return "按住 "+AttackKey+" 接重击";
                return EvadeKey+" 穿敌    →    按住 "+AttackKey+" 追击";
            }
            if(job!=Job.Knight&&NativePath&&!_lessonDone)return _usesMouse?NativeHint.Replace("J","左键"):NativeHint;
            return null;
        }
        if(marker!=null||_firstCamp!=Target())return null;
        if(beach==0&&!_collected[0]&&!Outside(Beacons[0])&&(hero-Beacons[0]).sqrMagnitude<1500*1500){
            return "靠近青菱，按 F 取印";
        }
        Site s=_firstCamp;
        if(s==null||s.done||Outside(s.p))return null;
        if(s.ready)return "前往"+s.name+"领取强化";
        if(s.active&&s.hasCore)return "金菱守卫 × "+s.left;
        return "前往"+s.name+(s.hasCore?"    ·    击败 "+s.left+" 名金菱守卫":"    ·    击败守军，领取强化");
    }
    void FirstPointer(){
        if(!Teaching||marker!=null||Outside(hero)||_inCombat||_firstCamp==null||onBridge||mapOpen)return;
        if(beach==0&&!_collected[0]&&NearBeacon()<0&&!Outside(Beacons[0])&&(hero-Beacons[0]).sqrMagnitude<1500*1500){
            V d=ScreenPos(Beacons[0])-HeroScreen;
            Arrow(HeroScreen+d.normalized*Min(135,d.magnitude),d,Mint,13);
        }
    }
    void RewardNotice(string result){
        _rewardText=result;_rewardLeft=2.4f;
    }
    void FlashBenefit(string label){
        if(_flashLeft>1.05f)_flashText+=" + "+label;else _flashText=label;
        _flashLeft=1.24f;
    }
    void NodeUsed(PathNode node){
        if(_newNode!=node)return;
        _newNode=null;FlashBenefit(NodeName(node));
    }
    void RelicUsed(int id){
        if(_newRelic!=id||!Has(id))return;
        _newRelic=-1;FlashBenefit(nameOf[id]);
    }
    void GuideBand(){
        if(_underThreat||_watchLine.Count>0||night&&mobs.Count>0&&mobs[0].wind>0&&mobs[0].move==4)return;
        if(!night&&(Nearby()!=null||NearBeacon()>=0||CanRingBell||onBridge))return;
        string line=_inCombat?FirstHint():_rewardLeft>0?_rewardText:tipTime>0?tip:FirstHint();
        if(!_inCombat&&line!=null&&line.StartsWith("金菱守卫"))return;
        if(string.IsNullOrEmpty(line))return;
        float y=night?34:75;
        float w=Clamp(line.Length*18+44,204,556);
        BandUI(640-w/2,y,w,34,Gold,.83f);
        Txt(650-w/2,y,w-20,34,line,17,Gold,true);
    }
    void FlashBenefitUI(){
        if(_flashLeft<=0||_underThreat||_training||_inCombat||notice>0)return;
        BandUI(25,548,225,34,PathTint);
        V p=new V(46,565);
        Glow(p,25,18,A(PathTint,.45f));Gem(p,6,9,Gold);
        Gem(p,3,5,Ink);Seal(p,11+6*(1-Clamp01(_flashLeft)),A(Gold,Clamp01(_flashLeft)),20);
        Txt(66,548,175,34,_flashText+"  ·  生效",15,Ivory);
    }
}
