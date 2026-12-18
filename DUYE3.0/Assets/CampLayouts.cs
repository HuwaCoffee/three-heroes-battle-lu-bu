using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // All positions are relative to March.json. East is +x, south is +y.
    // Heading is clockwise from east in degrees. The last two values are a patrol offset.
    readonly struct GuardPost {
        public readonly V offset,forward,patrol;
        public GuardPost(int x,int y,V facing,int dx=0,int dy=0){
            offset=new V(x,y);forward=facing;patrol=new V(dx,dy);
        }
        public GuardPost(int x,int y,int degrees,int dx=0,int dy=0)
            :this(x,y,Dir(degrees*Deg2Rad),dx,dy){}
    }
    enum Yard { Ferry, Marsh, Heath, Cloister, Foundry, Quay, Square }
    sealed class CampPlan {
        public readonly Yard ground;
        public readonly GuardPost[] posts;
        public CampPlan(Yard ground,params GuardPost[] posts){
            this.ground=ground;this.posts=posts;
        }
    }
    readonly Dictionary<string,CampPlan> camps=new Dictionary<string,CampPlan>();
    const int OldChapel=22,BlackTower=23,Smithy=24,Sanctum=25;

    CampPlan BuildCamp(MarchPoint m){
        V centre=m.Pos;
        // Props and watch positions share one plan. Solid half extents are applied once
        // by PrepareGrid, including the same clearance as the ferry's two screens.
        void Prop(int x,int y,int art,int height,int w=0,int d=0)=>
            PlaceArt(centre+new V(x,y),art,height,w,d);
        void Wall(int x,int y)=>Prop(x,y,6,244,108,36);
        void Arch(int x,int y)=>Prop(x,y,8,290,116,39);
        void Rocks(int x,int y)=>Prop(x,y,13,176,78,37);
        void Cart(int x,int y)=>Prop(x,y,15,157,59,31);
        void Cargo(int x,int y)=>Prop(x,y,Stockade,293,36,107);
        void Boat(int x,int y)=>Prop(x,y,4,343,138,60);
        void Tent(int x,int y)=>Prop(x,y,3,296,104,54);
        void Lamp(int x,int y)=>Prop(x,y,17,105);
        void Flag(int x,int y)=>Prop(x,y,16,185);
        void Reeds(int x,int y,int count){
            for(int j=0;j<count;j++)
                Prop(x+(j%2==0?1:-1)*(16+j*14),y+j*19,12,80+(j*23)%66);
        }
        void Trees(int x,int y,int art){
            Prop(x,y,art,336);
            Prop(x+99,y+56,14,136);Prop(x-85,y+85,12,96);
        }

        switch(m.id){
        case "S1": // 白盐渡 — preserve the original angles and the west alley patrol.
            BuildMarket(centre);
            return new CampPlan(Yard.Ferry,
                new(-180,252,new V(-.35f,1)),new(61,160,new V(.15f,1)),
                new(360,-33,new V(.8f,1)),new(553,126,new V(.25f,1)),
                new(-415,-89,new V(-.24f,1),8,182));

        case "S2": // 潮痕哨 — a narrow causeway with a sheltered western bank.
            Boat(-434,-310);Cargo(-226,23);Rocks(272,173);Arch(361,-298);
            Trees(-695,198,9);Reeds(-473,273,8);Reeds(612,-63,9);Lamp(165,323);Lamp(-78,-334);
            return new CampPlan(Yard.Marsh,
                new(95,255,77),new(-82,371,120),new(467,142,51),
                new(-458,-54,150,0,200),new(-26,-204,-73),new(213,-95,-30));

        case "S3": // 锈门坳 — a broken gate crossed by a diagonal firing lane.
            Prop(-363,-327,BlackTower,366,132,73);Wall(-242,102);Arch(222,-131);
            Cart(481,193);Flag(94,-205);Flag(-106,181);Trees(656,-224,11);
            Prop(-593,332,14,156);Lamp(412,-263);Lamp(-468,114);
            return new CampPlan(Yard.Heath,
                new(42,263,88),new(-184,325,127),new(-489,-10,134),
                new(473,-109,10,0,151),new(52,-330,-88));

        case "S4": // 鸦旗岗 — the ridge lookout watches the flag line from the east.
            Prop(303,-289,5,361,130,64);Tent(-415,-282);
            Rocks(-121,249);Cart(270,29);Rocks(-480,91);
            for(int i=0;i<3;i++)Flag(-552+i*100,-59-i*42);
            Trees(562,306,11);Lamp(139,301);Lamp(566,-177);
            return new CampPlan(Yard.Heath,
                new(98,384,97),new(8,122,115),new(-313,276,142,-189,0),
                new(-140,-185,-120),new(506,-49,-30));

        case "S5": // 旧绞台 — broken masonry splits a wide yard into two courts.
            Arch(-81,-289);Prop(-498,-338,BlackTower,370,137,57);
            Wall(-337,7);Wall(364,-39);Cart(124,254);
            Flag(-627,141);Flag(586,-286);Lamp(-206,300);Lamp(394,161);Trees(697,221,11);
            return new CampPlan(Yard.Square,
                new(-166,185,115),new(344,278,48),new(5,-85,107),
                new(-567,-86,-162),new(204,-292,-37,175,0),new(-398,270,149));

        case "S6": // 哑钟坪 — two opposing arcades, open from east to west.
            Prop(0,-399,0,435,150,62);Arch(-334,-65);Arch(313,137);
            Trees(598,-270,10);Trees(-636,242,10);Lamp(-173,-272);Lamp(145,-271);
            Lamp(-263,304);Lamp(508,195);
            return new CampPlan(Yard.Cloister,
                new(-104,214,84,193,0),new(-455,159,160),new(68,-153,-58),
                new(512,-33,2),new(270,-276,-110));

        case "S7": // 林口哨 — a grove with a rock blind and a side entrance.
            Prop(-283,-310,OldChapel,377,136,63);Rocks(-139,117);Rocks(282,-50);
            Trees(-607,-32,10);Trees(-458,361,11);Trees(621,36,10);Trees(319,-366,11);
            Prop(487,310,14,165);Lamp(116,-316);Lamp(-326,188);
            return new CampPlan(Yard.Heath,
                new(112,242,88),new(-167,335,137),new(-386,7,158,0,-132),
                new(474,103,41),new(33,-127,-126));

        case "S8": // 鹿骨坡 — a staggered descent and a clear south-west bypass.
            Tent(-357,-359);Prop(337,-278,BlackTower,350,122,57);
            Rocks(-396,-32);Wall(-38,131);Rocks(404,245);Flag(-552,-187);
            Trees(-696,220,11);Trees(666,-34,11);Lamp(-221,269);Lamp(248,-81);
            return new CampPlan(Yard.Heath,
                new(-382,211,136,161,0),new(-83,387,109),new(260,42,31),
                new(554,118,45),new(-198,-115,155),new(52,-294,-109));

        case "S9": // 盐仓 — two long aisles, covered crossover behind the crates.
            Prop(-343,-378,Warehouse,368,122,60);Prop(289,-387,Warehouse,309,109,56);
            Cargo(-250,53);Cargo(279,-65);Prop(492,246,Wagon,152,82,32);
            Flag(63,-368);Lamp(-393,255);Lamp(116,330);Reeds(-715,-71,7);
            return new CampPlan(Yard.Quay,
                new(-71,279,89),new(102,83,79),new(-480,60,139,0,-204),
                new(498,-82,-51),new(42,-267,-80));

        case "S10": // 镜水汀 — an open crescent of reeds around the chapel steps.
            Prop(295,-320,Sanctum,369,142,66);Boat(-414,-259);
            Rocks(-196,85);Rocks(351,92);Lamp(112,-283);Lamp(-361,236);
            Reeds(605,41,10);Reeds(-641,173,8);Trees(-692,-157,9);Trees(623,-342,9);
            return new CampPlan(Yard.Marsh,
                new(-349,334,139),new(-95,275,92),new(137,-9,-83,0,172),
                new(-525,-27,-154),new(-66,-189,-112));

        case "S11": // 苇舟埠 — east approach faces a prow, west reeds flank the rear archer.
            Boat(-394,-358);Boat(493,-265);Cargo(253,77);Cart(-221,101);
            Reeds(-658,-140,11);Reeds(662,129,9);Reeds(-439,310,8);
            Lamp(-462,87);Lamp(421,202);Flag(105,-364);Prop(-623,-295,9,298);
            return new CampPlan(Yard.Quay,
                new(457,-33,-32),new(522,245,84),new(-472,-40,158),
                new(-126,-210,-116),new(7,14,84),new(-102,345,132,209,0));

        case "S12": // 沉街 — a sunken lane; turn behind the ruined forge.
            Prop(-419,-311,Smithy,319,124,59);Prop(154,-345,OldChapel,327,128,60);
            Cart(-282,126);Arch(246,124);Cargo(545,-106);
            Prop(580,221,14,141);Lamp(-486,219);Lamp(18,-226);Lamp(409,325);Trees(-668,-92,9);
            return new CampPlan(Yard.Square,
                new(-474,-21,-172),new(-20,136,104),new(365,-245,-96),
                new(519,143,25),new(-114,-119,-122,161,0));

        case "S13": // 索桥哨 — north/south crosscut with a patrol on the west flank.
            Prop(-417,-298,5,350,118,64);Wall(-292,31);Cargo(231,-97);
            Tent(498,301);Flag(-104,-275);Flag(441,-251);Lamp(-228,278);
            Lamp(125,159);Trees(-659,268,11);Prop(609,-141,14,129);
            return new CampPlan(Yard.Square,
                new(-515,221,172,0,-260),new(-288,274,144),new(41,127,94),
                new(425,-103,-40),new(11,-255,-73));

        case "S14": // 铁坊 — forge chimney and wheeled cover divide the firing lines.
            Prop(-315,-344,1,365,136,69);Prop(371,-254,Smithy,296,117,57);
            Cart(-275,20);Cargo(233,114);Rocks(-505,319);
            Lamp(-88,-262);Lamp(-384,154);Lamp(380,296);Flag(579,-96);
            return new CampPlan(Yard.Foundry,
                new(-513,-12,168),new(-169,-145,-144),new(43,284,79),
                new(433,193,17),new(498,-25,-23),new(95,-247,-59,0,163));

        case "S15": // 烛井 — candlelit nave and a second way round the shrine.
            Prop(0,-308,Sanctum,385,140,69);Arch(-365,119);Rocks(259,123);
            Trees(-577,-196,10);Trees(553,-222,10);
            for(int side=-1;side<=1;side+=2){Lamp(side*210,-231);Lamp(side*147,328);}
            return new CampPlan(Yard.Cloister,
                new(-35,158,104),new(154,-64,-25),new(-326,-116,-114),
                new(466,46,34,0,-189),new(-463,339,136));

        case "F1": // 西铸炉 — parallel cart lane and an unguarded side of the hearth.
            Prop(-30,-314,1,397,142,70);Cart(-277,97);Cargo(283,-5);
            Lamp(-242,-217);Lamp(159,260);Prop(-508,-135,14,173);Flag(486,158);
            return new CampPlan(Yard.Foundry,
                new(17,-49,94),new(-88,225,103),new(-474,24,-158,0,176),new(455,122,35));
        case "F2": // 北铸炉 — two furnaces overlook a stone windbreak.
            Prop(-338,-307,Smithy,333,135,57);Prop(283,-327,1,366,130,60);
            Wall(21,200);Rocks(423,99);Lamp(-148,-178);Lamp(210,274);
            Trees(-638,118,11);Prop(605,-126,14,121);
            return new CampPlan(Yard.Foundry,
                new(0,-118,68),new(259,11,42),new(-327,88,165,0,-192),new(-159,339,126));
        case "F3": // 南铸炉 — coastal supply yard with an exposed eastern firing lane.
            Prop(296,-294,1,378,125,63);Boat(-433,-188);
            Prop(-216,135,Wagon,152,82,32);Rocks(297,172);
            Reeds(582,65,8);Reeds(-546,247,6);Lamp(63,-247);Lamp(-331,282);
            return new CampPlan(Yard.Quay,
                new(55,34,-26),new(439,-27,-38),new(-453,80,168),new(-177,-94,151,0,-178));

        // In each keep only the first three posts are objectives. The outer patrols
        // cover approaches, leaving a way between them to reach the captain directly.
        case "L1": // 青炉堡 — an offset smelter lane, flanked by two works yards.
            Prop(-80,-974,1,557,210,78);Prop(-925,-771,Smithy,413,161,69);
            Prop(968,-770,1,422,159,71);Prop(1249,556,5,434,171,77);
            Wall(-458,-303);Cargo(404,-172);Cart(-251,212);Wall(661,392);
            Cargo(-930,171);Cart(1010,-194);Prop(-1297,751,Warehouse,396,151,81);
            Lamp(-303,-664);Lamp(266,-668);Lamp(431,332);Lamp(-616,525);
            Prop(-559,-529,Smithy,293,112,44);Flag(478,-483);Flag(-135,263);
            Flag(-472,744);Flag(329,698);Trees(-1484,-232,11);Trees(1483,2,11);
            return new CampPlan(Yard.Foundry,
                new(0,-440,89),new(211,-317,44),new(-169,-252,120),
                new(-889,617,140),new(-668,724,109),new(-542,415,100,0,208),
                new(781,-110,12),new(1196,-260,-26),new(733,-398,-65,217,0),
                new(-1145,-405,-146),new(-895,-297,168),new(802,725,47,-225,0));

        case "L2": // 悬钟黑垒 — an exposed bell stair. Leave the western high bridge clear.
            Prop(78,-892,0,594,236,78);Prop(922,-860,BlackTower,481,174,77);
            Prop(-1415,727,BlackTower,454,163,78);Tent(1198,660);
            Arch(-518,-101);Arch(538,-107);Wall(-935,367);Rocks(999,248);Wall(271,517);
            Lamp(-280,-685);Lamp(369,-617);Lamp(-285,380);Lamp(644,707);
            Flag(-682,145);Flag(739,146);Trees(-1254,-75,11);Trees(1473,-291,11);
            return new CampPlan(Yard.Square,
                new(0,-440,90),new(193,-231,58),new(-225,-307,143),
                new(-790,711,128),new(-499,643,91,241,0),new(-840,124,168),
                new(911,-86,0),new(1123,-350,-22,0,231),new(757,-403,-65),
                new(-817,-273,-147),new(-1066,12,-175),new(751,491,29));

        case "L3": // 白树修院 — cloisters surround two gardens. Long sight down the nave.
            Prop(0,-969,2,588,231,85);
            for(int side=-1;side<=1;side+=2){
                Arch(side*538,-253);Arch(side*584,272);
                Trees(side*983,29,10);Trees(side*1286,-710,10);
                Prop(side*1012,788,Sanctum,338,139,57);
                Lamp(side*280,-590);Lamp(side*284,457);Lamp(side*819,-398);
                Prop(side*671,-452,10,283);Prop(side*724,401,14,149);
                Prop(side*401,287,12,87);Prop(side*431,311,12,65);
            }
            Cart(-101,709);Rocks(-953,-524);
            return new CampPlan(Yard.Cloister,
                new(0,-440,90),new(218,-304,58),new(-215,-290,125),
                new(608,646,69),new(815,482,25),new(345,717,78,0,-222),
                new(-873,200,177),new(-1133,-168,-153),new(-843,-269,-126,0,228),
                new(975,-373,-18),new(752,-545,-51),new(-728,631,139,236,0));

        case "L4": // 裂帆船坞 — a zigzag between stranded hulls. Pass east of the customs house.
            Prop(-107,-935,4,542,212,84);Boat(-679,-531);Boat(813,389);Boat(1152,-733);
            Prop(-1129,296,Warehouse,410,154,73);Cargo(399,-268);Cart(194,183);
            Cargo(-485,151);Rocks(-846,743);Prop(1087,-31,Wagon,152,82,32);
            Lamp(-250,-593);Lamp(267,-609);Lamp(-304,424);Flag(545,655);
            Trees(-1450,-347,9);Reeds(1372,232,13);Reeds(-1497,490,11);Reeds(1019,732,8);
            return new CampPlan(Yard.Quay,
                new(0,-440,114),new(194,-259,63),new(-227,-352,153),
                new(-603,614,97),new(-369,774,129),new(-883,443,157,217,0),
                new(703,-52,26),new(956,-370,-27,217,0),new(729,-315,-47),
                new(-1217,-295,-155),new(-958,-136,-128),new(628,712,39,223,0));

        case "L5": // 灰桥市集 — a street of awnings, open to the southern underpass.
            Prop(113,-966,5,512,201,75);Prop(-976,-710,Warehouse,402,152,63);
            Prop(1003,-804,Warehouse,362,133,67);
            for(int side=-1;side<=1;side+=2){
                Prop(side*576,-472,Stall,198,64,38);
                Prop(side*644,74,Stall,198,64,38);
                Prop(side*1130,426,Stall,198,64,38);
                Lamp(side*348,-609);Flag(side*240,630);
            }
            Cargo(-315,33);Prop(342,292,Wagon,152,82,32);Cart(-926,-60);
            Lamp(-635,441);Lamp(791,303);Trees(-1352,-223,9);Trees(1438,129,9);
            Prop(394,-238,16,169);Prop(504,339,12,90);Prop(-626,163,14,119);
            return new CampPlan(Yard.Square,
                new(0,-440,92),new(220,-236,62),new(-147,-237,127),
                new(722,553,65),new(927,461,29),new(486,645,88,-230,0),
                new(-722,-192,-144),new(-1183,-362,174,0,195),new(-892,-373,-118),
                new(1024,-271,-16),new(753,-225,-43),new(-659,612,142,221,0));
        default:
            throw new System.InvalidOperationException("Missing camp layout: "+m.id);
        }
    }
}
