using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // One letter unlocks its round trip for all heroes. The same lantern can
    // be delivered at either landing, once. The choice is made on the island.
    sealed class Ferry {
        public readonly int load,near,far;
        public readonly string name,manifest,shortName,longName,shortStory,longStory;
        public Ferry(string name,int load,int near,int far,string manifest,string shortName,string longName,string shortStory,string longStory){
            this.name=name;this.load=load;this.near=near;this.far=far;
            this.manifest=manifest;this.shortName=shortName;this.longName=longName;
            this.shortStory=shortStory;this.longStory=longStory;
        }
        public int Site(bool remote)=>remote?far:near;
        public string Name(bool remote)=>remote?longName:shortName;
        public string Story(bool remote)=>remote?longStory:shortStory;
    }
    static readonly Ferry[] Ferries={
        new("炭火过桥",1,2,13,"铁匠分了一篮炉炭。教堂等着生火，断桥那边还缺一炉铆钉。","松烟","赤铆",
            "“今夜松林的孩子不用穿着靴子睡了。”","“桥接上了。第一辆过桥的车装着药。”"),
        new("借来的风",24,12,22,"潮汐表只抄好了一本。交给南边的瞭望手，或交给造船的师傅。","潮汐","破浪",
            "“退潮头一刻，十七条小艇同时靠了岸。”","“船底改浅了三寸，礁后那片海也能去了。”"),
        new("一匣新芽",3,5,7,"猎户留下最后一匣种子。西塔有好土，冰殿里能让它越冬。","春芽","雪蕊",
            "“哨兵头一天值夜，捎回了两片嫩叶。”","“第一场大雪落下，冰下钻出一朵白花。”"),
        new("未寄的家书",26,21,20,"军邮里留着一封信。可交东塔转送，也可去祭坛找那支失联的小队。","归雁","烬羽",
            "“灯下有人认出了字迹。他说，等了三年。”","“六个人，七封回信。多的一封写给你。”"),
        new("另一半钟声",4,15,9,"旧钟少了半边音。把铜舌交给中央钟楼，或去要塞让两座钟齐鸣。","余音","双鸣",
            "“才敲了三下，河两岸的窗都亮了。”","“要塞应了一声。钟楼里那人终于肯睡了。”"),
        new("远海留灯",18,14,19,"把守护神殿的灯火送去石庭，或越过石庭，替没回来的船照亮巨兽巢。","石月","长明",
            "“朝圣的路上，石阶一夜间多了许多鞋印。”","“海图外又起了帆。我们会一直在这里等。”")
    };
    // Give the player a gameplay reason to prefer one delivery today. The
    // existing location provides the service. The sail adds no combat stats.
    static readonly string[] PortShoreAdvice={
        "教堂能补药。想走西线，先在这里放下炉炭，再沿林道去猎户营。",
        "工坊能补第二项武器强化。先在南望塔看清守夜地点，再绕到断桥。",
        "南望塔能看清内环工坊和两侧道路。交灯后，在塔下按 F 瞭望。",
        "沿东线打下监工营再去东铸坊。打算补第二项武器强化时，顺路把潮汐表捎过去。",
        "西望塔能看清林地营地和要塞。交灯后再判断是否继续向北。",
        "冰神殿有冰系赐福。想组冰系双重时，先给它空出一个技能位。",
        "从监工营往北到东望塔。交灯后瞭望，查看矿区和祭坛的位置。",
        "熔岩祭坛能削弱守夜时的落火。可以在灰岩教堂补足药再去。",
        "在中央钟楼补药。如果守夜地点在河对岸，这里也适合作为会合点。",
        "打下黑铁要塞能削减首夜援军。时间不够就先守夜，第二天仍可送灯。",
        "石庭教堂可以补药，送完灯也能接着去打巨兽。帆纹只记这一次选择。",
        "打下巨兽巢能削减终战落印。先在工坊补强、去石庭补药，或守过第一夜再送。灯不会熄灭。"
    };
    static int PortSkin(int order,bool remote)=>order*2-(remote?0:1);
    static int PortFamily(int trim)=>(trim+1)/2;
    static string PortSkinName(int trim)=>trim<=0?"白帆":Ferries[PortFamily(trim)-1].Name(trim%2==0);
    bool PortOwnedSkin(int trim)=>trim>0&&(_port.banners&(1<<(trim-1)))!=0;
    bool PortOrderFocus=>_port.order>0&&_port.want==0&&_port.guide<=0;
    Ferry PortOrder=>_port.order>0?Ferries[_port.order-1]:null;
    bool PortSeaDay=>wild!=null&&(wild.phase==0||wild.phase==2);
    bool PortCargo=>wh!=null&&PortOrder!=null&&WBit(wh.port.claims,PortOrder.load);
    bool PortFarReady=>PortCargo&&WBit(wh.port.claims,PortOrder.far);
    const float PortMooring=7f;
    int _portSailing=1;
    bool _portDistant;
    void PortPlanShore(bool far){
        _portDistant=far;
        if(_port.order==0||_port.order!=_portSailing||_port.planFar==far)return;
        _port.planFar=far;
        PortSave();
    }
    void PortNoticeCargo(){
        if(wh.port.sawCargo||!PortCargo)return;
        wh.port.sawCargo=true;
        _portToast="已接灯  ·  "+PortOrder.name;
        _portToastUntil=clock+4;
    }
    void PortSailingAction(){
        if(PortInField){PortPrompt("回港后才能接取或取消航单。");return;}
        if(PortLocked){PortPrompt("取消准备后可更换航线。");return;}
        int n=_portSailing;
        if(!PortHas(_port.Letters,(Relic)n)){
            _portSelected=(Relic)n;_portTab=1;PortPrompt("先拿到"+Story((Relic)n).place+"的回信。");return;
        }
        bool cancel=_port.order==n;
        _port.order=cancel?0:n;
        if(!cancel){_port.want=0;_port.guide=0;_port.quiet=false;_port.planFar=_portDistant;}
        PortSave();PortPrompt(cancel?"已取消送灯，帆纹保留。":"已接航单  ·  "+Ferries[n-1].name);
        Play("Choose",.5f,1.1f);
    }
    void PortWearSail(int trim){
        if(PortInField){PortPrompt("回港后才能更换帆纹。");return;}
        if(PortLocked){PortPrompt("取消准备后可更换帆纹。");return;}
        if(!PortOwnedSkin(trim)){PortPrompt("向这处目的地交灯后，可换上此帆纹。");return;}
        _port.trim=!_port.patchwork&&_port.trim==trim?0:trim;
        _port.patchwork=false;
        PortSave();PortPrompt("下次出征  ·  "+PortSkinName(_port.trim));
        Play("Choose",.51f,1.18f);
    }
    int PortDestination(){
        if(!PortSeaDay||!PortCargo||h==null||h.hp<=0||wh.port.delivery!=0)return -1;
        var route=PortOrder;
        if(Dist(h.p,Isles[route.near].p)<=PortMooring)return 0;
        if(PortFarReady&&Dist(h.p,Isles[route.far].p)<=PortMooring)return 1;
        return -1;
    }
    string PortSailHint(){
        var route=PortOrder;
        if(!PortCargo)return "去"+Isles[route.load].name+"领奖接灯";
        if(PortDestination()>=0)return "按 V 交灯，另一条路留待下次";
        if(_port.planFar&&PortFarReady){
            int left=CeilToInt(Dist(h.p,Isles[route.far].p));
            return $"已领赏  ·  靠近{Isles[route.far].name}按 V 交灯  {left}m";
        }
        if(_port.planFar&&!PortFarReady&&route.far==19&&wh.level<5)
            return "巨兽巢强敌  ·  可先补强，次日再送";
        return "近 "+Isles[route.near].name+"   /   远 "+Isles[route.far].name+(PortFarReady?"":"领赏");
    }
    int PortFerrySite(){
        var route=PortOrder;
        if(!PortCargo)return route.load;
        int goal=_port.planFar?route.far:route.near;
        if(PortDestination()>=0)return -1;
        return goal;
    }
    bool PortDeliver(){
        // V is deliberately separate from F. Running through a rest site or
        // refilling medicine must never spend a light meant for the far shore.
        if(!PortSeaDay||wh==null||WildModal||_rescuePractice||_port.order==0||!wh.port.sailed||wh.port.reported)return false;
        int land=PortDestination();
        if(land<0)return false;
        int trim=PortSkin(_port.order,land!=0);
        bool fresh=!PortOwnedSkin(trim);
        wh.port.delivery=trim;
        wh.port.newSail=_port.Land(trim);
        _portSailing=_port.order;_portDistant=land!=0;
        _port.order=0;PortSave();
        _portToast=wh.port.newSail?"百家帆缝好了  ·  天亮那班船":
            fresh?"获得"+PortSkinName(trim)+"  ·  百家帆  "+PortWoven+" / 6":"灯已送达  ·  "+PortSkinName(trim);
        _portToastUntil=clock+5;
        PortRing(h.p,3,gold,.72f,true);
        Play("Choose",.59f,1.24f);return true;
    }
}
