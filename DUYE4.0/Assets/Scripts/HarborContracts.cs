using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    // One short promise before sailing, a visible state change on return, then
    // a reason to try the item instead of immediately grinding for another one.
    sealed class PortStory {
        public readonly string place,name,quest,instruction,rule,challenge,intro,reply;
        public readonly Color tint;
        public PortStory(string place,string name,string quest,string instruction,string rule,string challenge,string intro,string reply,int color){
            this.place=place;this.name=name;this.quest=quest;this.instruction=instruction;
            this.rule=rule;this.challenge=challenge;this.intro=intro;this.reply=reply;tint=Ink(color);
        }
    }
    static PortStory[] PortInfo;
    static PortStory[] PortStories()=>new PortStory[]{
        new("铁匠铺","双面铸模","第一炉火","到普通营地击败守卫长，在光柱旁按 F 领取补给。最近的是正北的渡口哨营。",
            "每次出征首次购买专属宝石时，行商少收 10 C。换核心后仍保留宝石。",
            "用铸模折价，再领取任一工坊的补给。",
            "“哨营还存着半车煤。带回来，我就能再开一炉。”",
            "“第一炉只够打半把兵器。你在工坊补的另一半，正合手吧？”",0xffbd79),
        new("摆渡船","借潮罗盘","借一阵东风","同一局内，队伍开启任一瞭望塔，自己在任一神殿领取赐福。顺序不限。",
            "六座神殿每局两两相连。在神殿按 Tab 可借对岸的赐福，每局只借一次。",
            "同一局内借潮一次，并取得双重赐福。",
            "“潮水会拐弯。要是有人能从塔上看清它，我就敢开船。”",
            "“这回我看清了。潮水交汇处，两条来路的倒影都在。”",0x7fe4ed),
        new("药草堂","回春药瓶","两地同方","同一局内，在两座不同的教堂按 F 补给。松林、石庭、灰岩任选两处。",
            $"喝药先回 {PortSip*100:0}% 生命。{PortSipWindow:0.##} 秒内特殊技命中再回 {PortSip*100:0}%。再喝会覆盖上一次。",
            "同一局内，靠特殊技触发两次二段治疗。",
            "“松林的叶，石庭的根，灰岩的露。凑两样，我来试方子。”",
            "“你把喝药的时机写在了瓶塞上。我也刻了两个字，回手。”",0x9ae1a0),
        new("守备堡","裂旗搭扣","撕开防线","同一局内，直接命中一次露出破绽的首领，并领取精英据点或黑铁要塞的补给。",
            $"普攻命中有破绽的首领，特殊技冷却减少 {PortClaspSeconds:0.##} 秒。每处限一次，就绪时不消耗。",
            "同一局内，在两处首领战触发冷却缩减。",
            "“引他砸空，或者先斩蓝旗。趁他脚下不稳，补上一刀。”",
            "“旗倒时，往常我喊撤。现在我知道了，该喊再来一次。”",0x9bbffe),
        new("旧钟楼","踏浪铃","钟响一夜","亲手命中第一夜的首领，和队伍一起守住第一夜。倒地也能带回钟声。",
            $"精准翻滚后 {PortEchoWindow:0.##} 秒内普攻命中，大招充能 +{PortEchoPower:0}。触发间隔 {PortEchoCooldown:0.##} 秒，遵守充能限制。",
            "同一局内回响两次，至少一次在守夜或决战。",
            "“从前海上的人听这口钟辨方向。昨晚，他们什么也没听见。”",
            "“先是浪声，再是刀声。隔着这么远，我也听得出是你。”",0xd3b3ff),
        new("引航塔","归航提灯","灯照长夜","亲手命中最终首领，并赢得雾钟远征。点亮塔顶，给离港的船引路。",
            $"施放大招时原地留灯 {PortGlowWindow:0.##} 秒。离开光圈再折返，回复 {PortReturnHeal*100:0}% 生命，每盏限一次。",
            "在守夜或决战中，离开并折返灯圈，回复生命。",
            "“每条出海的船，我都记下了名字。差一盏把它们带回来的灯。”",
            "“塔上交班了。往后无论是谁走到天亮，都会有人替他留灯。”",0xffd279)
    };
    static PortStory Story(Relic k)=>PortInfo[(int)k-1];
    static string PortHeroTip(Relic k,int hero)=>k switch{
        Relic.Mold=>hero==0?"试试风暴之眼，旋转时把小怪拉到一起。":hero==1?"选密集箭雨，贴近目标让多支箭命中。":"若有飞星神锤，掷锤后再按 E 飞身拾锤。",
        Relic.Compass=>"先开 M 看潮路。前置或技能位不允许时，不能借取那张牌。",
        Relic.Flask=>hero==0?"等剑刃风暴快转好再喝，也可以在风暴中喝。":hero==1?"留好箭雨，别把药喝在漫长的冷却里。":"饮药后用天惊冲进人群，第一段命中就能回药。",
        Relic.Clasp=>"先交特殊技，再引重砸或斩蓝旗，用普攻追回冷却。",
        Relic.Bell=>"翻滚穿过来袭的攻击，听到闪避声就接普攻。满能量时先放大招。",
        Relic.Lantern=>"在准备折返的安全位置开大，出圈后等灯环变金再回来。",
        _=>""
    };
    static readonly string[] PortSigils={"剑","弓","锤"};
    static string PortClosing(int seals,int letters)=>seals>=18?"三人守灯  ·  今夜无人缺席":
        letters==PortAll?"万家灯火  ·  六封来信已齐":"带上信物完成回信要求，开启送灯航线。";
    Relic PortTask(){
        if(_port.quiet||PortOrderFocus||_port.want!=0)return Relic.None;
        var selected=_port.guide>0&&_port.guide<=6?(Relic)_port.guide:Relic.None;
        if(selected!=Relic.None&&!PortHas(_port.lights,selected))return selected;
        return PortFirst(PortAll&~_port.lights);
    }
    static readonly int[] PortCards=new int[21];
    static void PortIndexCards(){
        for(int i=0;i<PortCards.Length;i++){
            string key=i<15?PortDuos[i]:PortLegends[i-15];
            PortCards[i]=System.Array.FindIndex(catalog,r=>r.id==key);
        }
    }
    static int PortRewardIndex(int number)=>number<1||number>21?-1:PortCards[number-1];
    static int PortSchoolCard(char school){
        for(int i=0;i<PortLegends.Length;i++)if(PortLegends[i][0]==school)return PortCards[15+i];
        return -1;
    }
    static bool PortFound(PortBook book,int number)=>number<=15?(book.duos&(1<<(number-1)))!=0:
        (book.legends&(1<<(number-16)))!=0;
    static string PortRecipe(string ids){
        var slots=ids.Split('/');
        for(int i=0;i<slots.Length;i++){
            int j=System.Array.FindIndex(catalog,r=>r.id==slots[i]);
            if(j>=0)slots[i]=catalog[j].name;
        }
        return string.Join("、",slots);
    }
    static bool PortInside(string alternatives,string id){
        int at=alternatives.IndexOf(id,System.StringComparison.Ordinal);
        return at>=0&&(at==0||alternatives[at-1]=='/')&&
            (at+id.Length==alternatives.Length||alternatives[at+id.Length]=='/');
    }
    bool PortLearned(string options){
        foreach(int key in got)if(key<catalog.Length&&PortInside(options,catalog[key].id))return true;
        return false;
    }
    int PortFreeSlots=>(groups.Contains("普攻赐福")?0:1)+(groups.Contains("特殊赐福")?0:1)+(groups.Contains("大招赐福")?0:1);
    bool PortMoldQuest=>_port.guide==0&&_port.want==0&&_port.order==0&&wh!=null&&
        wh.port.held==Relic.Mold&&wh.port.Has(PortFact.Flipped)&&!wh.port.Mastered&&
        !PortHas(_port.letters[wh.port.hero],Relic.Mold);
    static int PortSlot(string group)=>group=="普攻赐福"?1:group=="特殊赐福"?2:group=="大招赐福"?4:0;
    string PortCardHint(int n){
        if(_port.quiet||_port.want==0||n>=catalog.Length||catalog[n].pool!=ElementPool)return "";
        int goal=PortRewardIndex(_port.want);
        if(goal<0)return "";
        var target=catalog[goal];
        if(Has(target.id))return "";
        if(n==goal)return "追踪目标";
        var choice=catalog[n];
        bool a=PortLearned(target.needs),b=PortLearned(target.also);
        if(!a&&PortInside(target.needs,choice.id)||!b&&PortInside(target.also,choice.id))return "目标前置";
        if(a&&b||PortSlot(choice.group)==0)return "";
        int spaces=PortFreeSlots;
        int required=(a?0:1)+(!b&&target.type=="双重"?1:0);
        return spaces>0&&spaces<=required?"会占用所需主位":"";
    }
    // Recommend an available source for a missing prerequisite. The advice
    // never changes drop weights, performs a reroll, or sends a party ping.
    bool PortSupports(string school,Reward plan,bool a,bool b){
        if(school=="")return false;
        int idx=PortSchoolCard(!a?plan.needs[0]:plan.also[0]);
        if(idx>=0&&catalog[idx].owner==school)return true;
        if(a||b||plan.type!="双重")return false;
        idx=PortSchoolCard(plan.also[0]);
        return idx>=0&&catalog[idx].owner==school;
    }
    bool PortBorrowFor(int site,Reward goal,bool a,bool b){
        if(wh.port.held!=Relic.Compass||PortPair(site)==0||wh.port.Has(PortFact.Flipped))return false;
        if(!PortSupports(WildSchool(PortPair(site)),goal,a,b))return false;
        foreach(var r in catalog){
            if(!PortFlipCard(r,site))continue;
            if((!a&&PortInside(goal.needs,r.id)||!b&&PortInside(goal.also,r.id))&&Allowed(r))return true;
        }
        return false;
    }
    bool PortNeedsBorrow(int site){
        int idx=PortRewardIndex(_port.want);
        if(idx<0||site<1||site>=32)return false;
        var goal=catalog[idx];
        bool a=PortLearned(goal.needs),b=PortLearned(goal.also);
        return !(a&&b)&&!PortSupports(WildSchool(site),goal,a,b)&&PortBorrowFor(site,goal,a,b);
    }
    int PortNextSite(){
        if(!PortSeaDay||_port.quiet||wh==null||h==null)return -1;
        if(PortOrderFocus)return PortFerrySite();
        var t=wh.port;
        Relic goal=PortMoldQuest?Relic.None:PortTask();
        int wanted=PortRewardIndex(_port.want);
        Reward plan=wanted>=0?catalog[wanted]:null;
        bool a=plan!=null&&PortLearned(plan.needs),b=plan!=null&&PortLearned(plan.also);
        if(plan!=null&&(Has(plan.id)||PortFreeSlots<(!a?1:0)+(!b&&plan.type=="双重"?1:0)))return -1;
        if(plan!=null&&plan.type=="双重"&&a&&b&&WGift(WildFirst))return -1;
        float near=float.MaxValue;int result=-1;
        for(int i=1;i<Isles.Length;i++){
            string kind=Isles[i].type;
            if(!Facility(i)&&(WildTaken(i)||WBit(wild.done,i)&&!WGift(i)))continue;
            if(IsRaid(i)&&plan==null)continue;
            float penalty=0;
            bool ok=false;
            if(plan!=null){
                if(a&&b){
                    if(plan.type=="双重"&&wild.phase==0)continue;
                    ok=i==19||IsRaid(i);
                    if(i!=19)penalty=400000;
                }else if(kind=="shrine"||i==20){
                    ok=PortSupports(WildSchool(i),plan,a,b);
                    if(!ok&&PortBorrowFor(i,plan,a,b)){ok=true;penalty=1600;}
                }else if(a&&!b&&plan.type=="传奇"&&IsRaid(i)){ok=true;penalty=400000;}
            }else switch(goal){
                case Relic.Mold:ok=kind=="camp";break;
                case Relic.Compass:ok=!t.Has(PortFact.Tower)&&kind=="tower"&&!WBit(wild.towers,i)||
                        !t.Has(PortFact.Shrine)&&kind=="shrine";break;
                case Relic.Flask:ok=kind=="church"&&(t.churches&(1<<System.Array.IndexOf(PortChurches,i)))==0;break;
                case Relic.Clasp:ok=!t.Has(PortFact.Elite)?kind=="elite"||kind=="fort":
                        !WBit(wild.done,i)&&(kind=="camp"||kind=="shrine"||kind=="forge");break;
                default:
                    if(_port.guide>=0&&t.held==Relic.Mold&&t.Has(PortFact.Flipped)&&!t.Mastered)ok=kind=="forge";
                    break;
            }
            if(!ok)continue;
            // Automatic errands can move to another eligible camp. A chosen
            // ferry destination or player pin remains under player control.
            if(!FogTimeFor(Isles[i].p,WGift(i)||Facility(i)?3:i==19||i==20?50:24))continue;
            float d=(h.p-Isles[i].p).sqrMagnitude+penalty;
            if(d<near){near=d;result=i;}
        }
        return result;
    }
    string PortPlanHint(){
        int idx=PortRewardIndex(_port.want);
        if(idx<0)return "";
        var g=catalog[idx];bool a=PortLearned(g.needs),b=PortLearned(g.also);
        if(Has(g.id))return "已获得  ·  "+g.name;
        int spaces=PortFreeSlots;
        int missing=(a?0:1)+(g.type=="双重"&&!b?1:0);
        if(missing>spaces)return g.name+"  ·  本局主位不足";
        if(a&&b){
            if(g.type=="双重"&&wild.phase<=1)return g.name+"  ·  首夜奖励优先抽双重";
            if(g.type=="双重"&&WGift(WildFirst))return g.name+"  ·  先领首夜赐福";
            return g.name+(g.type=="传奇"&&!WildTaken(19)?"  ·  巨兽巢优先抽传奇":"  ·  前置齐备，等待掉落");
        }
        if(g.type=="传奇")return g.name+"  ·  "+(a?"还需指定被动":"先取"+g.owner+"主位");
        var pair=g.owner.Split('＋');
        return g.name+"  ·  还缺"+(!a?pair[0]:"")+(!a&&!b?"、":"")+(!b&&pair.Length>1?pair[1]:"");
    }
    string PortQuestHint(){
        var t=wh.port;
        if(_port.quiet)return "";
        if(PortOrderFocus)return PortSailHint();
        if(_port.want!=0)return PortPlanHint();
        if(PortMoldQuest)return "到任一工坊领取补给";
        switch(PortTask()){
            case Relic.Mold:return "在普通营地光柱旁按 F 领补给";
            case Relic.Compass:return t.Has(PortFact.Tower)?"已瞭望，领取一次神殿赐福":t.Has(PortFact.Shrine)?"已有赐福，队伍开启任一瞭望塔":"瞭望塔与神殿赐福  0 / 2";
            case Relic.Flask:return $"到不同教堂补给  {PortCount(t.churches)} / 2";
            case Relic.Clasp:return t.Has(PortFact.Elite)?"命中露出破绽的首领":t.Has(PortFact.Opening)?"领取精英据点或要塞的补给":"命中破绽，领取精英或要塞补给";
            case Relic.Bell:return wild.phase>=2?"下次出征 · 命中并击败首夜首领":"命中并击败第一夜的首领";
            case Relic.Lantern:return "命中并击败最终首领";
            default:return "";
        }
    }
    string PortRelicHint(){
        var t=wh.port;
        float f=Max(0,t.until-wild.elapsed);
        return t.held switch{
            Relic.Mold=>t.Has(PortFact.Flipped)?t.Mastered?"试铸已完成":"去工坊领取补给":"首颗专属减 10 C",
            Relic.Compass=>t.Has(PortFact.Flipped)?"借潮已用":"神殿按 Tab 借潮  1 / 1",
            Relic.Flask=>f>0?$"特殊技命中回药  {f:0.0} 秒":"喝药后接特殊技",
            Relic.Clasp=>$"普攻击中破绽减冷却  ×{t.procs}",
            Relic.Bell=>f>0?$"普攻接回声  {f:0.0} 秒":t.ready>wild.elapsed?$"回声冷却  {t.ready-wild.elapsed:0.0} 秒":"精准翻滚后接普攻",
            Relic.Lantern=>f>0?(t.away?"回到灯圈":"先离开灯圈")+$"  {f:0.0} 秒":"开大留灯，折返回血",
            _=>""
        };
    }
}
