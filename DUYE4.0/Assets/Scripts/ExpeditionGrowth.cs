using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash
{
    const int WildStarter=-2,WildBody=-3;
    const float PickupRange=4.2f;
    const int WildFirst=32,WildSecond=33,WildEnd=34;
    bool WildModal=>Market!=null&&(_portOpen||wildPage!=0||wh!=null&&wh.source!=-1||_overlay!=Overlay.None);
    V wildPoint;
    const int ClearFieldPin=9;
    int wildClick;
    void WildClick(int cmd)=>WildClick(cmd,V.zero);
    void WildClick(int cmd,V point){wildClick=cmd;wildPoint=point;}
    int WildInput(){
        if(wild==null||wh==null||_overlay!=Overlay.None||_portOpen)return 0;
        int cmd=wildClick;wildClick=0;
        if(cmd>0)return cmd;
        if(Key(KeyCode.Escape)){
            if(wildPage!=0){PreviousPage();return 0;}
            return wh.source!=-1?3:0;
        }
        if(wh.source==-1){
            if(AtStall&&DawnNear()!=_dawnShop){_dawnShop=-1;PreviousPage();return 0;}
            if(FieldPageKey())return 0;
        }else wildPage=0;
        if(wildPage==1&&Key(KeyCode.H)){PortGuideToggle();return 0;}
        if(wildPage!=0)return 0;
        if(wh.source!=-1){
            if(Key(KeyCode.Tab)&&PortCanFlip(wh.source))return 8;
            for(int j=0;j<3;j++)if(Key(KeyCode.Alpha1+j))return (wh.port.back?14:4)+j;
            return 0;
        }
        if(!_dawnSchool&&!_dawnDrill&&Key(KeyCode.V)&&PortDeliver())return 0;
        if(Key(KeyCode.G))return 2;
        if(Key(KeyCode.X))DawnCycle();
        if(Key(KeyCode.F)){
            var s=DawnNearest();if(s!=null)return DawnRequest(DawnOp.Pick,s.serial,s.serial>>8);
            if(_dawnSchool){DawnPage(0);return 0;}
            int at=DawnNear();
            if(at>=0&&WildNearDrop()<0){
                int camp=WildNearRest();
                DawnPage(at);
                return camp>=0&&WildRest(camp)&&!WildPrayed(camp)?1:0;
            }
            return 1;
        }
        return 0;
    }
    static bool HasWildBit(uint bits,int i)=>i>=0&&i<32&&(bits&(1u<<i))!=0;
    bool WildTaken(int i)=>(wh.taken&(1UL<<i))!=0;
    bool IsRaid(int i)=>HasWildBit(wild.raids,i);
    bool WildRest(int i)=>Isles[i].type=="church"||Isles[i].type=="bell"||wild.reveal&&wild.guard==i;
    static bool Facility(int i)=>i==0||Isles[i].type=="church"||Isles[i].type=="tower"||Isles[i].type=="bell";
    static string WildSchool(int site)=>site switch{4=>"雷神",7=>"冰神",11=>"战神",18=>"守护神",20=>"火神",24=>"火神",27=>"毒神",_=>""};
    void WildStats(){
        // Recompute from the same base each time, including after network replay of Grant.
        for(int j=0;j<2;j++){
            var stat=stats[j];
            panel[stat.id]=Min(stat.cap,stat.AtLevel(role,levels[stat.id])+(wh.level-1)*(stat.id=="HP"?4:2));
        }
    }
    // Only expedition earnings use the daylight curve. Direct level grants for
    // practice and a replacement joining a party retain their exact values.
    int WildEarn(int value){
        if(wh==null||h==null||value<=0||wh.level>=15)return 0;
        int scale=100;
        if(wild!=null&&!_dawnDrill&&!_dawnSchool){
            var cfg=wild.tuning;
            if(wild.phase==0)scale=wh.level<6?cfg.firstXPPercent:
                wh.level<10?cfg.firstVeteranPercent:cfg.firstExpertPercent;
            else if(wild.phase==2&&wh.level>=12)scale=cfg.secondExpertPercent;
        }
        int credit=Min(100*(15-wh.level)-wh.xp,Max(1,(value*scale+50)/100));
        WildXP(credit);
        return credit;
    }
    static string WildGain(int earned)=>earned>0?"   经验 +"+earned:"";
    void WildXP(int value){
        if(wh==null||h==null)return;
        wh.xp+=value;int old=wh.level;
        while(wh.xp>=100&&wh.level<15){wh.xp-=100;wh.level++;}
        if(wh.level>=15)wh.xp=0;
        if(old==wh.level)return;
        WildStats();
        float capHP=LifeCap(S("HP"));
        // Credit nearby participants even if down. Levelling never replaces a rescue.
        if(h.hp>0)h.hp=Min(capHP,h.hp+Max(0,capHP-h.max));
        h.max=capHP;
        Ring(h.p,1.45f,gold,.55f);
        Play("Level",.68f);
        Tell("升至 "+wh.level+" 级"+(wh.level/3>wh.spent?"  ·  按 K 可锻体":""),2);
    }
    static string WildPrize(int i,string type,bool raid){
        if(i==WildFirst)return "首夜赐福";
        if(i==WildSecond)return "决战补给";
        if(raid)return "反攻赐福";
        return type switch{
            "camp"=>"经验与药品","elite"=>"精英战利品","fort"=>"军团印记","forge"=>"工坊补给",
            "beast"=>"巨兽赐福",_=>WildSchool(i)+"赐福"
        };
    }
    // Beside a column the character capsule may not fit where a hand can.
    // Keep the same range and the solid/ledge test even at touching distance.
    static bool WildPickupClear(V from,V to){
        if(_terrain==null)return true;
        float margin=(from-to).sqrMagnitude<=1.5f*1.5f?0:.25f;
        return !_terrain.Hit(from,to,margin,true);
    }
    bool WildCanTake(int id){
        V gift=wild.drops[id];
        return gift!=V.zero&&!WildTaken(id)&&Dist(h.p,gift)<=PickupRange&&WildPickupClear(h.p,gift);
    }
    int WildNearDrop(){
        int best=-1;float d=PickupRange;
        for(int i=1;i<=WildSecond;i++){
            V p=wild.drops[i];if(p==V.zero||WildTaken(i))continue;
            float next=Dist(h.p,p);
            if(next<=d&&WildPickupClear(h.p,p)){best=i;d=next;}
        }
        return best;
    }
    int WildNearRest(){
        for(int i=1;i<Isles.Length;i++)
            if(Facility(i)&&Dist(h.p,Isles[i].p)<=6f)return i;
        if(wild.phase==4)return wild.guard;
        return -1;
    }
    bool WildPrayed(int site)=>(wh.visited&(1UL<<site))!=0;
    string WildSupplyHint(int current){
        if((wild.phase!=0&&wild.phase!=2)||wh.pots>1||!WildPrayed(current)||wild.left<45)return "";
        float range=(wild.left-22)*2f;
        int best=-1;
        for(int j=1;j<Isles.Length;j++){
            if(!WildRest(j)||WildPrayed(j)||!FogTimeFor(Isles[j].p,2))continue;
            float d=Dist(h.p,Isles[j].p);
            if(d<range){range=d;best=j;}
        }
        return best>=0?"本处已补给  ·  "+Isles[best].name+"可补药  "+CeilToInt(range)+"m":"";
    }
    string WildPrompt(){
        if(wild==null||wh==null||h==null||h.hp<=0||wh.source!=-1)return "";
        int i=WildNearDrop();
        if(DawnNearest()!=null)return "";
        if(i>=0)return "F   领取 · "+WildPrize(i,i<32?Isles[i].type:"",IsRaid(i));
        int merchant=DawnNear();
        if(merchant>=0)return "F   "+(merchant==0?"渡口行商":merchant>=32?"守夜行商":"武器商人")+"   ·   "+Gear.cash+" C";
        i=WildNearRest();
        if(i<0)return "";
        if(Isles[i].type=="tower"&&!HasWildBit(wild.towers,i))return "F   "+Isles[i].name+" · 瞭望";
        if(WildRest(i)){
            if(!WildPrayed(i))return "F   "+Isles[i].name+" · 补给";
            return WildSupplyHint(i);
        }
        return "";
    }
    // Per-source offers survive a cancelled interaction. Changing a prerequisite only
    // replaces invalid choices, never re-rolls still eligible choices.
    void WildOffer(int source,bool reverse=false){
        if(reverse&&!PortCanFlip(source))return;
        int key=reverse?source+128:source;
        var options=new List<int>();
        if(wh.drafts.TryGetValue(key,out var before))foreach(var n in before){
            if(n<catalog.Length?Allowed(catalog[n]):CanGrow(stats[n-catalog.Length]))options.Add(n);
        }
        var rng=new System.Random(unchecked(wild.seed+role*1487+key*191+wh.offerSerial*731));
        if(source==WildBody){
            var pool=new List<int>();
            for(int i=0;i<stats.Length;i++)if(CanGrow(stats[i])&&!options.Contains(i+catalog.Length))pool.Add(i+catalog.Length);
            while(options.Count<3&&pool.Count>0){int j=rng.Next(pool.Count);options.Add(pool[j]);pool.RemoveAt(j);}
        }else{
            bool weapon=source==WildStarter||source>=0&&source<32&&Isles[source].type=="forge";
            string school=WildSchool(source);
            var candidates=new List<int>();
            for(int n=0;n<catalog.Length;n++){
                var r=catalog[n];
                if(reverse&&!PortFlipCard(r,source))continue;
                if(r.pool==(weapon?WeaponPool:ElementPool)&&Allowed(r)&&!options.Contains(n))candidates.Add(n);
            }
            int Rank(Reward r){
                if(reverse)return 0;
                if(weapon){
                    if(source!=WildStarter)return 0;
                    if(role==0)return r.group=="剑术"?0:2;
                    return r.type=="普攻"?0:1;
                }
                bool core=r.group!="无";
                if(source==19)return r.type=="传奇"?0:r.type=="双重"?1:core?3:2;
                if(source==32)return r.type=="双重"?0:r.type=="传奇"?1:core?3:2;
                if(IsRaid(source))return r.type=="被动"?0:r.type=="双重"?1:2;
                if(r.owner==school)return 0;
                if(r.owner.Contains(school)&&r.type=="双重")return 1;
                return core?2:3;
            }
            while(options.Count<3&&candidates.Count>0){
                int rank=int.MaxValue,total=0;
                foreach(int k in candidates)rank=Min(rank,Rank(catalog[k]));
                foreach(int k in candidates)if(Rank(catalog[k])==rank)total+=Max(1,catalog[k].weight);
                int pick=rng.Next(total);
                for(int i=0;i<candidates.Count;i++){
                    int k=candidates[i];var r=catalog[k];if(Rank(r)!=rank)continue;
                    pick-=Max(1,r.weight);if(pick>=0)continue;
                    options.Add(k);candidates.RemoveAt(i);break;
                }
            }
        }
        if(options.Count==0)return;
        wh.drafts[key]=options;
        wh.port.back=reverse;
        _options.Clear();_options.AddRange(options);wh.source=source;
        _dropKind=source==WildBody?AttributePool:options[0]<catalog.Length?catalog[options[0]].pool:WeaponPool;
        _rewardOpen=true;walk=V.zero;bufTime=0;Play("Choose",.45f);
    }
    void WildCancel(){
        wh.port.back=false;
        wh.source=-1;_options.Clear();_rewardOpen=false;wildClick=0;
    }
    void WildChoose(int choice){
        int source=wh.source;
        if(source==-1||choice<0||choice>=_options.Count)return;
        if(source>=0&&!WildCanTake(source)){WildCancel();return;}
        if(source==WildBody&&(wh.spent>=wh.level/3||!WildRestHere())){WildCancel();return;}
        int n=_options[choice];
        if(wh.port.back&&(!PortCanFlip(source)||n>=catalog.Length||!PortFlipCard(catalog[n],source)))return;
        if(!Grant(n))return;
        if(wh.port.back)wh.port.picked=n;
        wh.port.Claim(source,IsRaid(source),true,n<catalog.Length&&catalog[n].type=="双重");
        if(source>=0)wh.taken|=1UL<<source;
        if(source==WildBody)wh.spent++;
        wh.drafts.Remove(source);wh.drafts.Remove(source+128);wh.offerSerial++;
        WildCancel();
        Tell("获得  ·  "+RewardName(n),2);
        Ring(h.p,1.65f,jade,.54f);Play("Choose",.7f,1.2f);
    }
    bool WildRestHere(){int i=WildNearRest();return i>=0&&WildRest(i);}
    void WildInteract(){
        int i=WildNearDrop();
        if(i>=0){
            string type=i<32?Isles[i].type:"";
            if(i==WildSecond||!IsRaid(i)&&(type=="camp"||type=="elite"||type=="fort"||type=="forge")){
                wh.taken|=1UL<<i;
                wh.port.Claim(i,IsRaid(i),false,false);
                int xp=type=="camp"?24:type=="elite"?48:type=="fort"?76:40;
                int priorLevel=wh.level;
                int earned=WildEarn(xp);wh.pots=Min(wh.maxPots,wh.pots+(i==WildSecond?wh.maxPots:1));
                Heal(h.max*(i==WildSecond?1:.22f));Ring(h.p,1.8f,jade,.48f);
                Tell("已补给"+WildGain(earned),2);
                if(wh.level==priorLevel)Play("Choose");
            }else WildOffer(i);
            return;
        }
        i=WildNearRest();
        if(i<0)return;
        if(Isles[i].type=="tower"&&!HasWildBit(wild.towers,i)){
            wild.towers|=1u<<i;wild.reveal=true;
            // Scouting is a shared action. A team-mate cannot steal the one use.
            for(int seat=0;seat<TargetCount;seat++){
                var c=WildPlayer(seat);
                if(c?.wh!=null)c.wh.port.facts|=PortFact.Tower;
            }
            Tell("守夜地  ·  "+Isles[wild.guard].name,2,3f);Play("Far");Ring(h.p,4,ice,.8f);
            if(!WildRest(i))return;
        }
        if(!WildRest(i))return;
        if(!WildPrayed(i)){
            if(Isles[i].type=="church"){
                wh.maxPots=Min(6,wh.maxPots+1);
                int j=System.Array.IndexOf(PortChurches,i);
                if(j>=0)wh.port.churches|=(byte)(1<<j);
            }
            wh.visited|=1UL<<i;wh.pots=wh.maxPots;
            Heal(h.max);Ring(h.p,2.5f,jade,.65f);Play("Choose");Tell("生命与药品已补满",2);
        }

    }
    Ash WildPlayer(int i)=>_inRoom?_fighters[i]:this;
    void WildCommand(int seat,int cmd,V point){
        if(wild==null||seat<0||seat>=TargetCount)return;
        var c=Living(seat);if(c==null||c.wh==null)return;
        if((cmd&DawnFlag)!=0){c.DawnAction(cmd);return;}
        if(cmd==ClearFieldPin){
            wild.pins[seat]=V.zero;wild.ages[seat]=0;return;
        }
        if(cmd==7&&float.IsFinite(point.x)&&float.IsFinite(point.z)&&Abs(point.x)<=300&&Abs(point.z)<=240){
            wild.pins[seat]=new V(point.x,0,point.z);wild.ages[seat]=120;return;
        }
        if(c.wh.source!=-1){
            if(cmd==8){c.PortFlip();return;}
            if(cmd==3&&c.wh.source!=WildStarter)c.WildCancel();
            // If a player picked before a networked flip was acknowledged, never
            // give them a card from the side they have not seen.
            int first=c.wh.port.back?14:4;
            if(cmd>=first&&cmd<=first+2)c.WildChoose(cmd-first);
            return;
        }
        if(cmd==1)c.WildInteract();
        else if(cmd==2){
            if(c.wh.pots<=0){c.Tell("药品耗尽 · 前往教堂",1);return;}
            if(c.h.hp>=c.h.max||c.wh.drink>0)return;
            c.wh.pots--;c.wh.drink=1.6f;c.PortDrink();
            c.Ring(c.h.p,1.6f,jade,.6f);c.Play("Heal",.62f);
        }
    }
}
