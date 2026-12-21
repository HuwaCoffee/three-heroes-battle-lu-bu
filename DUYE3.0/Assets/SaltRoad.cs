using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    [System.Serializable]
    sealed class SaltRoadTuning {
        [Header("白盐渡 — 潮痕哨   /   远征首日")]
        [Min(1),Tooltip("护送队轻兵生命值。")] public float scoutHealth=49;
        [Min(1),Tooltip("路障枪卫的生命值，另有可打破的金色护甲。")] public float eliteHealth=146;
        [Min(1),Tooltip("枪卫护甲值，打空可打断冲锋和蓄力。")] public float shell=45;
        [Min(1),Tooltip("潮痕哨步兵生命，射手乘 0.82，枪兵乘 1.33。")] public float outpostHealth=122;
        [Header("命中停顿   /   秒")]
        [Range(0,.06f)] public float lightStop=.015f;
        [Range(0,.09f)] public float heavyStop=.043f;
        [Range(0,.06f)] public float dashStop=.018f;
        [Header("潮印   /   全职业")]
        [Min(1),Tooltip("每次转移重新量距，受实体掩体阻挡。")] public float jumpRange=395;
        [Min(0)] public float lightning=26,impact=32,ember=42;
    }
    [SerializeField,Header("白盐渡与潮痕哨")] private SaltRoadTuning saltRoad=new SaltRoadTuning();
    static readonly V[] Beacons={new V(-9780,12765),new V(-11370,10134),new V(-13412,7555)};
    static readonly string[] BankNames={"白盐南岸","盐车岔口","潮痕前滩"};
    static readonly V RoadCentre=new V(-12800,8467);
    static readonly V RoadForward=new V(-.565f,-.825f).normalized;
    static V AlongRoad(float ahead,float across)=>RoadCentre+RoadForward*ahead+Turn(RoadForward)*across;

    void LaySaltRoad(){
        // A worn shortcut between the old paved bend and the shore. Keep decorative
        // trees out of the playable lane without changing the coastline or heights.
        V corner=AlongRoad(-780,0),end=AlongRoad(2290,0);
        for(int y=G(6200);y<=G(10650);y++)
        for(int x=G(-14600);x<=G(-10900);x++){
            int index=Index(x,y);
            ref Tile tile=ref terrain[index];
            if(!tile.floor)continue;
            V p=Cell(index);
            float d=Min(Segment(p,Beacons[1],corner,out _),Segment(p,corner,end,out _));
            tile.distance=Min(tile.distance,d);
            tile.paving=Max(tile.paving,.67f*(1-Smooth((d-63)/189)));
        }
        // Collision belongs to the props themselves. Keep both ends of each screen open.
        void Prop(int x,int y,int art,float size,float w=0,float h=0)=>PlaceArt(new V(x,y),art,size,w,h);
        Prop(-11392,9856,6,274,110,38);
        Prop(-11648,10176,15,165,59,31);
        Prop(-11456,9955,17,107);
        Prop(-11840,9450,16,176);
        Prop(-11712,9560,13,184,80,38);
        Prop(-12224,9664,6,246,105,36);
        Prop(-12264,9741,17,98);
        Prop(-12544,8448,Stockade,298,42,113);
        Prop(-13056,8576,Wagon,161,84,34);
        Prop(-12476,8541,16,175);
        Prop(-12918,8672,17,102);
        Prop(-13260,8702,21,205,63,37);
        Prop(-12672,8020,13,194,76,38);
        Prop(-13440,7890,6,254,106,36);
        Prop(-13760,7488,4,318,127,56);
        Prop(-13712,7611,17,100);
        Prop(-13568,6848,Stockade,282,39,103);
        Prop(-14144,7040,6,253,107,38);
        Prop(-14192,7153,16,172);
        Prop(-14028,7111,17,103);
        Prop(-14528,6528,13,187,78,40);
        Prop(-13824,6400,Wagon,155,79,32);
    }
    void PostSaltRoad(){
        // These watches neither activate a camp nor gate its chest. Survivors persist overnight.
        var caravan=new Watch();var gate=new Watch();
        void Post(Watch team,int type,float ahead,float across,float patrol=0,bool elite=false){
            V spot=AlongRoad(ahead,across);
            var g=Spawn(type,spot);
            g.home=spot;g.roadGuard=true;g.roadElite=elite;g.reward=elite?28:9;
            g.hp=g.max=(elite?saltRoad.eliteHealth:saltRoad.scoutHealth*(type==2?1.6f:1))*(quick?.54f:1);
            if(elite){g.armour=g.armourMax=saltRoad.shell*(quick?.54f:1);g.r=28;g.speed=120;}
            PostGuard(g,team,-RoadForward,RoadForward*patrol);
        }
        Post(caravan,0,-390,72,90);
        Post(caravan,0,-130,-60);
        Post(caravan,2,140,-100);
        Post(caravan,1,415,25);
        Post(gate,0,1480,82);
        Post(gate,2,1720,-82,0,true);
        Post(gate,1,1940,95,-78);
    }
    // Yellow armour absorbs its own value only. Excess damage reaches health on the same hit.
    bool HitShell(Enemy g,ref float damage){
        if(g.armour<=0)return false;
        float lost=Min(damage,g.armour);
        g.armour-=lost;damage-=lost;
        Burst(g.p,Gold,5,134);
        if(g.armour>0){FloatNumber(g.p,lost,false);return true;}
        g.wind=g.charge=g.rest=0;g.stun=.84f;g.cd=1.04f;g.fracture=Max(g.fracture,2.2f);
        Strike(g.p,StrikeLight.Glass,96,Gold);
        Ring(g.p,Gold,96,.23f);Burst(g.p,Gold,16,248);BladeCue(BellCue.Shatter);
        Effect(g.p,V.up*-26,Gold,.65f,18,2,"破甲");
        Proc("破甲  ·  失衡，受到伤害提高 25%");
        return false;
    }
    // Provide a suggested path only inside this corridor. A player pin and storm escape take priority.
    string _roadHint;
    bool RoadHint(Site nearby,out V goal){
        goal=hero;_roadHint=null;
        if(day!=1||night||beach!=0||marker!=null||Outside(hero)||Second>0||nearby!=null&&nearby.active)return false;
        if(Min(Segment(hero,points["P"].Pos,market,out _),Segment(hero,market,points["S2"].Pos,out _))>1150)return false;
        var ford=sites.Find(s=>s.ford);var end=sites.Find(s=>s.key=="S2");
        float progress=V.Dot(hero-RoadCentre,RoadForward);
        if(end.done)return false;
        if(!_collected[0]&&(hero-Beacons[0]).sqrMagnitude>212*212&&hero.y>=Beacons[0].y-190){
            goal=Beacons[0];_roadHint="潮印 · 南岸";
        }else if(!ford.done&&progress< -2500){
            goal=ford.p;_roadHint="白盐渡";
        }else if(!_collected[1]&&progress< -1740){
            goal=Beacons[1];_roadHint="潮印 · 盐车岔口";
        }else if(!_collected[2]&&progress<1280){
            goal=Beacons[2];_roadHint="潮印 · 前滩";
        }else{
            goal=end.p;_roadHint="潮痕哨";
        }
        if(Outside(goal)){_roadHint=null;return false;}
        return true;
    }
}
