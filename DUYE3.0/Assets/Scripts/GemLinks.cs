using UnityEngine;
using static UnityEngine.Mathf;

// The saved pattern only specifies preferences. Each expedition supplies its own sockets.
public partial class Dusk {
    enum Stone { Anchor, Meteor, Blades }
    enum Binding { Finisher, Step, Technique }
    enum Support { Empty=-1, Chain, Echo, Focus, Draw, Drain, Track }

    [System.Serializable]
    sealed class GemTuning {
        [Header("誓石  /  伤害随本局伤害系数成长")]
        [Tooltip("主石独立冷却，单位秒。更换宝石不会清空冷却。"),Min(.5f)] public float interval=3;
        [Min(1)] public float anchorStrike=21,anchorCharge=13,meteor=56,blade=18;
        [Header("作用范围  /  世界单位")]
        [Min(1)] public float anchorRadius=230,meteorRadius=177,bladeReach=455;
        [Min(1)] public float seek=360,jump=310,draw=250;
        [Header("结算时机  /  秒")]
        [Min(.1f)] public float anchorLife=3,fallDelay=.60f,bladeGap=.28f;
        [Header("触发与辅助")]
        [Range(1,3)] public float techniquePower=2;
        [Range(1,2)] public float pairPower=1.25f;
        [Range(1,2)] public float focusPower=1.4f;
        [Range(.3f,1)] public float focusRange=.7f;
        [Range(.05f,1)] public float chainPower=.65f,echoPower=.5f;
        [Min(0)] public float echoCost=.65f;
        [Min(.05f)] public float echoDelay=.36f;
        [Range(0,15)] public int heal=4,energy=5;
        [Tooltip("第二、三孔所需潮印与已装备圣物总数。")]
        [Range(1,9)] public int second=1,third=4;
    }
    [SerializeField,Header("宝石构筑 / Gem Links")] private GemTuning gemLinks=new GemTuning();

    struct Pattern {
        public Stone stone;
        public Binding binding;
        public Support first,second,third;
        public bool off;
        public Support this[int index] {
            get=>index==0?first:index==1?second:third;
            set {if(index==0)first=value;else if(index==1)second=value;else third=value;}
        }
        public int SocketOf(Support gem){
            for(int i=0;i<3;i++)if(this[i]==gem)return i;
            return -1;
        }
        public bool Has(Support gem,int sockets){
            int slot=SocketOf(gem);
            return slot>=0&&slot<sockets;
        }
        public int NextEmpty(){
            int i=SocketOf(Support.Empty);
            return i<0?0:i;
        }
        public bool Matches(Pattern other)=>stone==other.stone&&binding==other.binding&&off==other.off&&
            first==other.first&&second==other.second&&third==other.third;
        // Selecting the same socket again takes the support out. Swaps leave no copies.
        public void Set(int slot,Support gem){
            int old=SocketOf(gem);
            if(old==slot)this[slot]=Support.Empty;
            else {
                if(old>=0)this[old]=this[slot];
                this[slot]=gem;
            }
            off=false;
        }
    }
    static Pattern Recipe(Stone stone){
        return stone switch {
            Stone.Anchor=>new Pattern{stone=stone,binding=Binding.Finisher,first=Support.Chain,second=Support.Track,third=Support.Echo},
            Stone.Meteor=>new Pattern{stone=stone,binding=Binding.Technique,first=Support.Draw,second=Support.Focus,third=Support.Echo},
            _=>new Pattern{stone=stone,binding=Binding.Step,first=Support.Track,second=Support.Drain,third=Support.Focus}
        };
    }
    static Pattern OpeningPattern(Job role){
        // All opening builds can be tried simply by holding attack.
        Pattern p=Recipe(role switch {Job.Mage or Job.Bard=>Stone.Meteor,Job.Hunter or Job.Rogue=>Stone.Blades,_=>Stone.Anchor});
        // Default bard notes stay directional unless the player explicitly links a pull.
        if(role==Job.Bard){p.first=Support.Focus;p.second=Support.Track;}
        p.binding=Binding.Finisher;
        return p;
    }
    readonly Pattern?[] _remembered=new Pattern?[roles.Length];
    Pattern _pattern;
    int LinkCount=>_training?3:SlotsFor(_tier+order.Count);
    int SlotsFor(int progress)=>progress<LinkGoal(1)?1:progress<LinkGoal(2)?2:3;
    int LinkGoal(int index)=>index==1?gemLinks.second:Max(gemLinks.second+1,gemLinks.third);
    bool Resonant(Pattern p)=>_training?_previewPair:HasPair((int)p.binding);
    float GemCooldown(Pattern p,int count)=>gemLinks.interval+(p.Has(Support.Echo,count)?gemLinks.echoCost:0);
    float GemRadius(Pattern p,int count){
        float radius=p.stone switch{Stone.Anchor=>gemLinks.anchorRadius,Stone.Meteor=>gemLinks.meteorRadius,_=>gemLinks.bladeReach};
        return radius*(p.Has(Support.Focus,count)?gemLinks.focusRange:1);
    }
    float GemPower(Pattern p,int count)=>(p.Has(Support.Focus,count)?gemLinks.focusPower:1)
        *(p.binding==Binding.Technique?gemLinks.techniquePower:1)*(Resonant(p)?gemLinks.pairPower:1);
    float StoneDamage(Stone stone)=>stone switch{Stone.Anchor=>gemLinks.anchorStrike,Stone.Meteor=>gemLinks.meteor,_=>gemLinks.blade};
    // Raw single-target ceiling for one cast. Enemy defences and multi-target jumps are excluded.
    float SoloDamage(Pattern p,int count){
        if(p.off)return 0;
        float raw=p.stone switch {Stone.Anchor=>gemLinks.anchorStrike+3*gemLinks.anchorCharge,
            Stone.Meteor=>gemLinks.meteor,_=>3*gemLinks.blade};
        return raw*GemPower(p,count)*Power*(p.Has(Support.Echo,count)?1+gemLinks.echoPower:1);
    }
    static string Percent(float value)=>RoundToInt(value*100)+"%";
    static readonly string[] StoneNames={"引雷锚","坠星焰","月影刃"};
    static readonly string[] SupportNames={"连锁","回响","集中","牵引","汲取","逐影"};
    static readonly string[] RecipeNames={"雷潮连锁","聚星焚阵","逐月游猎"};
    string GemTitle(Pattern p)=>StoneNames[(int)p.stone];
    string BindingTitle(Pattern p)=>p.binding==Binding.Technique?"Q · "+SkillName:p.binding==Binding.Step?"空格 · 落地":"J · 重击 / 追击";
    string LinkState(Pattern p){
        string line="";
        for(int i=0;i<LinkCount;i++)if(p[i]!=Support.Empty)line+=(line.Length==0?"":" · ")+SupportNames[(int)p[i]];
        return p.off?"已停用":GemTitle(p)+(line.Length>0?"  /  "+line:"");
    }
    bool StoneAwake=>_training||OnPath||_tier>0||order.Count>0;
    void BeginGems(){
        _training=_previewPair=false;
        _pattern=_remembered[(int)job]??OpeningPattern(job);
        _stoneCasts=0;_stoneHarm=0;
        _linkNotice=0;
    }
    void OnNewSocket(int before){
        if(LinkCount<=before)return;
        _linkNotice=5;
        Sound(5);
    }
}
