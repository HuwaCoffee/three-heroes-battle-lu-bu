using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
using System.Collections.Generic;

public partial class Dusk {
    class Landmark { public V p,solid;public int art;public float size;public bool final; }
    readonly List<Landmark> structures=new List<Landmark>();
    void PlaceArt(V p,int art,float size,float w=0,float d=0,bool hall=false){
        structures.Add(new Landmark{p=p,art=art,size=size,solid=new V(w,d),final=hall});
    }
    void BuildPlaces(){
        foreach(var m in province.points){
            V p=m.Pos;
            void Add(int x,int y,int art,int size,int w=0,int d=0)=>PlaceArt(p+new V(x,y),art,size,w,d);
            void Wall(int x,int y)=>Add(x,y,6,336,146,48);
            void Arch(int x,int y)=>Add(x,y,8,375,150,49);
            void Lamp(int x,int y)=>Add(x,y,17,117);
            switch(m.id[0]){
            case 'S':
                if(m.id=="S1"){BuildMarket(p);break;}
                int k=int.Parse(m.id.Substring(1))%3;
                Add(-407,-262,3,363,118,62);Add(-20,-367,3,286,93,40);
                Add(-582,65,15,164,66,28);Add(94,-252,16,201);Lamp(-223,-182);
                if(k==0){Wall(300,190);Add(524,-276,5,365,85,57);}
                else if(k==1){Add(476,-190,15,175,64,38);Add(565,311,9,292);Lamp(300,181);}
                else{Arch(416,270);Wall(-298,242);Add(370,-352,11,294);}
                break;
            case 'L':
                Add(m.id=="L2"?78:0,m.id=="L2"?-818:-934,m.id switch{"L1"=>1,"L2"=>0,"L3"=>2,"L4"=>4,_=>5},m.id=="L2"?578:604,241,80);
                Add(-820,-850,5,452,130,66);Add(732,-865,8,521,162,61);
                Add(-220,-558,16,251);Lamp(250,-584);Lamp(-324,-572);
                Add(-1412,788,5,550,136,80);Add(1307,784,5,512,121,68);
                Add(-844,883,16,232);Add(951,852,16,232);
                switch(m.id){
                case "L1":
                    Wall(-585,22);Wall(590,436);Wall(615,-235);Add(-958,405,1,426,142,57);
                    Add(1070,-31,1,390,122,66);break;
                case "L2":
                    Wall(-563,91);Wall(654,80);Arch(-995,135);
                    Add(995,262,13,368,131,71);Add(-750,758,15,229,77,53);break;
                case "L3":
                    for(int i=-1;i<=1;i+=2){
                        Arch(i*591,462);Arch(i*591,-202);
                        Add(i*989,26,10,442);Add(i*291,1012,7,196,64,38);
                    }break;
                case "L4":
                    Add(456,267,4,409,151,66);Add(-590,-145,4,408,154,78);
                    Add(-1052,358,15,206,75,41);Wall(922,-202);break;
                default:
                    for(int i=-1;i<=1;i+=2)for(int j=-1;j<2;j++)Add(i*560,93+j*490,3,317,112,65);
                    break;
                }
                break;
            case 'H':case 'F':case 'A':
                int mode=m.id[0]=='H'?2:m.id[0]=='F'?1:7;
                Add(0,-218,mode,mode==7?344:476,119,62);
                Lamp(-192,-52);Lamp(190,-52);Add(276,-239,mode==1?15:11,221);break;
            case 'P':
                Add(-586,128,9,463);Add(465,258,11,407);Add(-420,-286,16,237);
                Lamp(246,-319);Add(-660,370,15,194);
                for(int j=0;j<18;j++)Add((j%2==0?1:-1)*(333+j*22),-223+j*38,12,110+j*3);
                break;
            case 'N':
                if(m.id=="N1"){
                    for(int j=-1;j<2;j++){if(j==0)Arch(-270,-268);else Wall(-270+j*329,-268);Add(-360+j*468,-778,3,274);}
                    Wall(716,32);Wall(-973,454);Add(-1330,-335,5,456,137,55);
                    Add(1414,-344,5,473,138,55);Add(1126,512,15,234,82,44);
                    Add(972,-459,16,274);Add(-767,241,16,203);
                }else{
                    for(int i=-1;i<=1;i+=2){
                        Arch(i*819,-58);Arch(i*819,623);
                        Add(i*542,-796,11,342);Add(i*1310,189,2,457,121,63);
                    }
                    Wall(0,-417);Add(0,-1128,2,660,181,69);
                }
                Lamp(-443,325);Lamp(473,325);break;
            }
        }
        for(int i=-1;i<=1;i+=2){
            PlaceArt(new V(i*738,-87),8,549,138,83,true);
            PlaceArt(new V(i*736,249),6,366,141,73,true);
            PlaceArt(new V(i*1465,-640),5,486,107,72,true);
            PlaceArt(new V(i*380,-677),17,170,0,0,true);
            PlaceArt(new V(i*1420,562),16,248,0,0,true);
        }
        PlaceArt(new V(0,-1112),0,674,204,80,true);
        for(int k=1;k<spansAt.Length;k++)for(int side=-1;side<=1;side+=2){
            var approach=spansAt[k]+V.right*(side*1540);
            PlaceArt(approach+V.up*180,17,128);
            PlaceArt(approach-V.up*180,16,182);
        }
        // Roots on the shallow banks and flagstones at both ends of the aqueduct.
        for(int i=-1;i<=1;i+=2){
            PlaceArt(Ford+new V(i*805,-250),9,475);
            PlaceArt(Ford+new V(i*644,343),9,357);
            for(int j=0;j<20;j++)PlaceArt(Ford+new V(i*(388+Hash(j*71)*458),244+j*18),12,68+Hash(j+14)*76);
        }
    }
    Vector2[] Posts(Site s){
        if(s.type==Keep){
            // The first three positions form a single, clearly marked objective group.
            float side=s.key=="L3"||s.key=="L5"?-1:1;
            return new[]{new V(0,-440),new V(220,-260),new V(-202,-259),
                new V(-830*side,660),new V(-574*side,775),new V(-700*side,485),
                new V(880*side,56),new V(1049*side,-322),new V(723*side,-343),
                new V(-1113*side,-440),new V(-884*side,-332),new V(877*side,765)};
        }
        if(s.type==Forge)return new[]{new V(8,20),new V(-299,45),new V(282,90),new V(2,313)};
        int shape=int.Parse(s.key.Substring(1))%3;
        if(shape==0)return new[]{new V(-483,253),new V(-240,70),new V(289,-113),new V(563,-24),new V(55,-125)};
        if(shape==1)return new[]{new V(-180,252),new V(61,160),new V(360,-33),new V(553,126),new V(-415,-89)};
        return new[]{new V(-391,-70),new V(-505,205),new V(207,-156),new V(489,-110),new V(220,222),new V(-84,145)};
    }
    void Garrison(Site s){
        var posts=Posts(s);s.left=s.type==Keep?3:posts.Length;
        int pool=s.type==Keep?160:s.type==Forge?60:70;
        for(int i=0;i<posts.Length;i++){
            bool core=s.type!=Keep||i<3,elite=i==0&&(s.type==Keep||s.type==Forge);
            int k=elite?2:(i+s.theme+4)%3;
            V start=Stand(s.p+posts[i]);
            var e=Spawn(k,start,s);
            e.home=start;e.captain=elite;e.objective=core;
            if(s.key=="S1")PostGuard(e,i);
            e.reward=s.type==Keep?(i==0?50:i<3?25:i<9?7:6):pool/posts.Length+(i<pool%posts.Length?1:0);
            e.hp=e.max=(elite?(s.type==Keep?6380:1220):s.type==Keep?(core?1140:524):s.type==Forge?355:452)*(k==1?.86f:1);
            if(quick)e.hp=e.max*=.24f;
            if(elite){e.r=33;e.speed=146;}
        }
    }
    void NightWatch(){
        foreach(int side in new[]{-1,1})for(int i=0;i<2;i++){
            V p=Stand(focus+new V(side*(1380+i*148),i==0?560:334));
            Enemy g=Spawn(i,p);g.home=p;g.reward=8;g.hp=g.max=day==1?320:490;
        }
    }
}
