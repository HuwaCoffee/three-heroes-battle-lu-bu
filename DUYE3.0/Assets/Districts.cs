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
        LaySaltRoad();
        foreach(var m in province.points){
            V p=m.Pos;
            void Add(int x,int y,int art,int size,int w=0,int d=0)=>PlaceArt(p+new V(x,y),art,size,w,d);
            void Wall(int x,int y)=>Add(x,y,6,336,146,48);
            void Arch(int x,int y)=>Add(x,y,8,375,150,49);
            void Lamp(int x,int y)=>Add(x,y,17,117);
            switch(m.id[0]){
            case 'S':case 'L':case 'F':
                camps.Add(m.id,BuildCamp(m));
                break;
            case 'H':case 'A':
                bool chapel=m.id[0]=='H';
                Add(0,-218,chapel?2:7,chapel?476:344,119,62);
                Lamp(-192,-52);Lamp(190,-52);Add(276,-239,11,221);break;
            case 'P':
                Add(-586,128,9,463);Add(465,258,11,407);Add(-420,-286,16,237);
                Lamp(246,-319);Add(-660,370,15,194);
                for(int j=0;j<18;j++)Add((j%2==0?1:-1)*(333+j*22),-223+j*38,12,110+j*3);
                break;
            case 'N':
                if(m.id=="N1"){
                    for(int j=-1;j<2;j++){if(j==0)Arch(-270,-268);else Wall(-270+j*329,-268);Add(-360+j*468,-778,j==0?BlackTower:3,j==0?441:274);}
                    Wall(716,32);Wall(-973,454);Add(-1330,-335,5,456,137,55);
                    Add(1414,-344,5,473,138,55);Add(1126,512,15,234,82,44);
                    Add(972,-459,16,274);Add(-767,241,16,203);
                    Add(295,-317,16,235);Add(-1189,551,16,216);
                    Add(1061,765,14,168);Add(-815,872,11,314);
                    Lamp(-1005,-370);Lamp(752,-279);
                }else{
                    for(int i=-1;i<=1;i+=2){
                        Arch(i*819,-58);Arch(i*819,623);
                        Add(i*542,-796,10,385);Add(i*1310,189,OldChapel,457,121,63);
                        Add(i*1054,826,11,369);Add(i*526,743,12,148);
                        Lamp(i*615,21);Lamp(i*620,686);
                    }
                    Wall(0,-417);Add(0,-1128,Sanctum,660,181,69);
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
            PlaceArt(new V(i*986,-468),17,135,0,0,true);
            PlaceArt(new V(i*585,681),17,106,0,0,true);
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
    void Garrison(Site s){
        var posts=camps[s.key].posts;
        s.watch=new Watch();
        s.left=0;
        int pool=s.type==Keep?160:s.type==Forge?60:70;
        for(int i=0;i<posts.Length;i++){
            // Ford posts 1 and 3 are the southern lancer and the eastern shooter (zero based).
            bool core=s.ford?(i==1||i==3):s.type!=Keep||i<3;
            if(core)s.left++;
            bool elite=i==0&&(s.type==Keep||s.type==Forge);
            int k=elite?2:(i+s.theme+4)%3;
            V start=Stand(s.p+posts[i].offset);
            var e=Spawn(k,start,s);
            e.home=start;e.captain=elite;e.objective=core;
            PostGuard(e,s.watch,posts[i].forward,posts[i].patrol);
            e.reward=s.type==Keep?(i==0?50:i<3?25:i<9?7:6):pool/posts.Length+(i<pool%posts.Length?1:0);
            e.hp=e.max=(elite?(s.type==Keep?6380:1220):s.type==Keep?(core?1140:524):s.type==Forge?355:452)*(k==1?.86f:1);
            if(s.ford)e.hp=e.max=k==1?135:k==2?190:155;
            if(s.key=="S2")e.hp=e.max=(k==2?1.33f:k==1?.82f:1)*saltRoad.outpostHealth;
            if(quick)e.hp=e.max*=.24f;
            if(elite){e.r=33;e.speed=146;}
        }
    }
    void NightWatch(){
        // The two approaches are separate posts, with no loot or overnight persistence.
        for(int side=-1;side<=1;side+=2){
            var pair=new Watch();
            for(int i=0;i<2;i++){
                V p=Stand(focus+new V(side*(1380+i*148),i==0?560:334));
                Enemy g=Spawn(i,p);g.home=p;g.reward=8;g.hp=g.max=day==1?320:490;
                PostGuard(g,pair,new V(side*(i==0?.35f:1),1),V.zero);
            }
        }
    }
}
