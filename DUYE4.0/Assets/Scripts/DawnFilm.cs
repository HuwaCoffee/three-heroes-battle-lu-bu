using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// Optional native, fixed-step capture for the review reel. Runs exclusively in the
// headless audit scene. No filesystem work, scripted camera or overlays during play.
public partial class Ash
{
    sealed class DawnSceneTake {
        internal string key,section,title,caption;
        internal int start,end;
        internal float speed,scale;
        internal Action<int> script;
    }
    DawnSceneTake _filmTake;
    int _filmFrame;
    Action<string,float,float,float> _filmCue;
    void DawnFilmCaption(){
        var shot=_filmTake;
        var item=Token(shot.key);var tone=DawnTint(item);
        bool yard=_dawnSchool;
        if(yard){WEnemyBars(out _);DrawNumbers();}
        Fade(0,0,W,116,A(wBlack,.91f),A(wBlack,0),true);
        Fade(0,H-226,W,226,A(wBlack,0),A(wBlack,.97f),true);
        WOneLine("渡夜    /    4.2.3     ·     烬夜行商",53,23,480,41,22,wWarm,1,true);
        WOneLine(shot.section, W-692,23,640,41,22,creamDawn,2,true);
        Box(57,79,W-114,1,A(wWarm,.37f));WStar(new Vector2(57,79),4,4,wWarm);
        WStar(new Vector2(W-57,79),4,4,wWarm);
        float y=H-139;
        RelicItem(item,51,y+4,92);
        Box(163,y+12,3,79,A(tone,.83f));
        WOneLine(shot.title,191,y-1,W-504,58,38,creamDawn,1,true);
        WOneLine(shot.caption,193,y+56,W-324,49,25,wSilver,1);
        string note=(yard?"试招场":"三人演练")+"   /   "+(shot.speed>=.999f?"原速":shot.speed.ToString("0.##")+" ×");
        WOneLine(note,W-350,y+7,292,42,20,tone,2,true);
        float phase=Clamp01((_filmFrame-shot.start+1f)/(shot.end-shot.start));
        Box(0,H-4,W,4,A(tone,.16f));Box(0,H-4,W*phase,4,A(tone,.88f));
    }
    IEnumerator DawnFilm(){
        bool boards=Array.IndexOf(Environment.GetCommandLineArgs(),"-dawnBoards")>=0;
        const int Q=CombatInput.LeftMouse,E=CombatInput.Skill,R=CombatInput.Ultra,D=CombatInput.Roll;
        const int fps=30;
        UnityEngine.Random.InitState(3029);role=0;Menu();
        var takes=new List<DawnSceneTake>();int length=0;
        int buttons=0,previous=0;V point=V.zero;
        void Take(int span,string id,string section,string title,string caption,float speed,float scale,Action<int> tick){
            takes.Add(new DawnSceneTake{start=length,end=length+span,key=id,section=section,title=title,caption=caption,speed=speed,scale=scale,script=tick});
            length+=span;
        }
        void Practice(string kit,bool close=false){
            if(_inRoom)CoopLeave("",true);
            var lead=Token(kit.Split(' ')[0]);
            if(!_dawnSchool)DawnStudy(lead.hero);
            if(role!=lead.hero)DawnPreset(lead.hero,0);
            _dawnCrowd=close;_dawnSentry=false;
            Array.Clear(Gear.socket,0,16);
            for(int i=0;i<4;i++)Gear.cores[i]=DB.basic[role,i];
            int row=0;
            foreach(var token in kit.Split(' ')){
                var a=Token(token);
                if(a.Core){row=a.slot;Gear.cores[row]=a.code;}
                else Gear.socket[Gear.Spare(row)]=a.code;
            }
            DawnStudyReset();fx.Clear();nums.Clear();
            for(int j=0;j<16;j++)if(Gear.socket[j]>0&&!Gear.lit[j])throw new Exception("Unlit showcase "+kit);
            focus=h.p+Z*(close?.8f:2.62f);noticeT=0;lastHit=0;previous=0;
        }
        void PartyStart(){
            Menu();role=0;CoopOpen();_link=CoopLink.JourneyHost();
            var m=_party=new Party(this);m.SetExpedition(true);
            for(int i=0;i<3;i++)m.Occupy(i,true);
            m.Begin();wild.seed=FindLot("q1","n","q11");
            CoopPose(.02f);previous=0;
        }
        void Command(int seat,DawnOp op,string id,int extra=0){
            var c=_fighters[seat];WildCommand(seat,c.DawnRequest(op,Token(id).code,extra),V.zero);
        }
        void Grade(bool condition,string label){
            if(!condition)throw new InvalidOperationException("film "+label);
            Debug.Log("DAWN_TAKE_OK "+label);
        }
        // A cold open, followed by the actual three-seat purchase, toss, pickup and fit.
        Take(110,"q11","主宰    /    普攻","三道剑气，一刀两次命中","装上撕裂，剑气变红。回锋让同一刀在返程时再次穿过敌群。",.46f,.77f,t=>{
            if(t==0)Practice("q1 n n q11 q13");
            if(t==3)buttons=Q;
        });
        Take(66,"q0","出发    /    渡口","落地有 100 C，先看再买","每人一笔钱。按 F 逛行商，也可以直接出发，把钱留到下一站。",1,.82f,t=>{
            if(t==0)PartyStart();
            if(t==48)Grade(Gear.cash==100&&DawnNear()==0&&wh.source==-1,"no forced picker");
        });
        Take(158,"","","","",1,1,t=>{
            if(t==0){DawnPage(0);DawnBrowse(Token("q1"),0,0);}
            if(t==58){UIClick(cx-720+1236,cy-425+759);int cmd=WildInput();if(cmd!=0)WildCommand(0,cmd,wildPoint);Grade(Art("q1")&&Gear.cash==10,"shop purchase");}
            if(t==84){_dawnRow=1;DawnBrowse(Token("n"),1,0);}
        });
        string scroll="";
        Take(100,"n","配合    /    投放","一枚宝石，可以换一个主人","队友放下弹道宝石、撕裂和一卷招式。靠近后按 X 切换，按 F 拾取。",1,.76f,t=>{
            if(t==0){
                wildPage=0;Command(1,DawnOp.Store,"n");Command(1,DawnOp.Store,"q11");
                scroll=Array.Find(Wares(0,_fighters[2].role),a=>a.Core).id;
                Command(2,DawnOp.Store,scroll);
            }
            if(t==9)Command(1,DawnOp.Toss,"n");
            if(t==26)Command(2,DawnOp.Toss,scroll);
            if(t==42)Command(1,DawnOp.Toss,"q11");
            if(t==70)Grade(wild.stones.Count==3&&DawnReachable(wild.stones[0]),"all physical drops valid");
        });
        Take(58,"","","","",1,.85f,t=>{
            if(t==0){
                var s=wild.stones[0];_dawnPinned=s.serial;
                Grade(DawnNearest()?.item==Token("n").code,"selected drop");
            }
            if(t==30){
                var s=DawnNearest();
                WildCommand(0,DawnRequest(DawnOp.Pick,s.serial,s.serial>>8),V.zero);
            }
        });
        Take(90,"","","","",1,.94f,t=>{
            if(t==0){_dawnRow=0;DawnPage(-1);Grade(Gear.pack[Token("n").code]==1,"bag acquired");}
            if(t==43)Command(0,DawnOp.Equip,"n");
            if(t==77)Grade(Gear.open[0]==1&&Gem(0,'n')==1&&Gear.cash==10,"protected slot limit");
        });
        Take(79,"n","配合    /    装上","同一把刀，打出两道剑气","第一孔已开。下一孔需要主宰自购一枚 35 C 的刻印凿。",1,.89f,t=>{
            if(t==0)wildPage=0;
            point=h.p+Z*9-X*2;
            if(t==9||t==38)buttons=Q;
            if(t==21)Grade(shots.Count==2,"team split");
        });
        const string left="主宰    /    普攻";
        Take(73,"q1",left,"剑气","近身能同时命中刀刃和剑气。拉开距离，一道青色剑气向前贯穿。",.57f,.79f,t=>{
            if(t==0)Practice("q1");
            if(t==7||t==43)buttons=Q;
        });
        Take(114,"q11",left,"剑气  ＋  数量两颗  ＋  撕裂  ＋  回锋","三道扇形剑气分别命中。红色伤口持续 3 秒，再次命中会刷新时间。",.51f,.83f,t=>{
            if(t==0)Practice("q1 n n q11 q13");
            if(t==6)buttons=Q;
            if(t==83)Grade(mob[0].dawnWound>wild.elapsed&&mob[1].dawnWound>wild.elapsed&&mob[2].dawnWound>wild.elapsed,"three active wounds");
        });
        Take(81,"q14",left,"并锋  ＋  推锋","把扇面收成一束，集中打中间的敌人。同一刀只推一次。",.59f,.78f,t=>{
            if(t==0)Practice("q1 n n q14 q12");
            if(t==8||t==49)buttons=Q;
        });
        Take(105,"q0",left,"斩击","点按挥刀，按住可连续斩击。移动后仍只斩向前方。",.78f,.74f,t=>{
            if(t==0)Practice("q0",true);
            if(t==6||t==60)buttons=Q;
            if(t>=29&&t<47)buttons=2;
            if(t==81)Grade(uses[0]==2&&_dawn.stride==0,"two plain slashes");
        });
        Take(90,"q2",left,"拔刀斩  ＋  活鞘  ＋  寸劲","蓄力时挪半步，用刀尖最外侧命中，伤害提高 35%。",.56f,.75f,t=>{
            if(t==0)Practice("q2 q21 q23",true);
            if(t==7)buttons=Q;
            if(t>=7&&t<31)buttons|=2;
        });
        Take(106,"q4",left,"一刀入魂  ＋  震地  ＋  裂地","前两刀定方向，第三刀原地跳劈。后方吃到冲击，前方延伸地裂。",.64f,.77f,t=>{
            if(t==0)Practice("q4 q41 q42 q43 q44",true);
            if(t==6||t==32||t==58)buttons=Q;
            if(t==92)Grade(uses[0]==3&&swordStep==0,"jump landed");
        });
        const string skill="主宰    /    技能";
        Take(144,"e1",skill,"剑刃风暴  ＋  风暴之眼  ＋  席卷八方","半径逐渐扩大，把敌人卷到身边再弹开。数量宝石放在这里不会生效。",1,.91f,t=>{
            if(t==0)Practice("e1 e11 e12 e14",true);
            if(t==6)buttons=E;
        });
        Take(100,"e2",skill,"架刀反斩  ＋  借力  ＋  递步","迎面格挡，在前 0.2 秒接住飞弹，踏前两米反斩。",.53f,.75f,t=>{
            if(t==0){Practice("e2 e21 e22 e23 e24",true);_dawnSentry=true;_dawnNextShot=.14f;}
            if(t==35)buttons=E;
            if(t==83)Grade(_dawn.ward>0&&hits[1]>0,"parry retaliated");
        });
        Take(93,"e3",skill,"断潮剑痕  ＋  回拢","第一下绊住横穿剑痕的敌人，再按 E 聚到中间一起斩。",.74f,.76f,t=>{
            if(t==0)Practice("e3 e31 e32 e33 e34");
            if(t==8||t==57)buttons=E;
            point=h.p+Z*7;
            if(t==84)Grade(hits[1]>=4&&_dawn.mark<=0,"recast mark");
        });

        const string ultimateLabel="主宰    /    大招";
        Take(99,"r1",ultimateLabel,"无敌斩  ＋  锁魂  ＋  归鞘","盯住同一个敌人连续闪斩。最后一刀结束，回到出招处。",1,.84f,t=>{
            if(t==0)Practice("r1 r11 r12 r13",true);
            if(t==5)buttons=R;
            if(t==92)Grade(slashes==15&&Dist(h.p,DawnYard)<.1f,"all flashes return");
        });
        Take(99,"r2",ultimateLabel,"一线开天  ＋  刀心  ＋  追裂","蓄力时能转向。斩出后，地面沿着原来的方向再裂一次。",.68f,.96f,t=>{
            if(t==0)Practice("r2 r21 r22 r23");
            if(t==5)buttons=R;
            point=h.p+Z*8+X*Lerp(-3,0,Clamp01((t-7)/31f));
        });
        Take(95,"r3",ultimateLabel,"守心剑阵  ＋  随身阵  ＋  剑墙","把剑阵带到队友身边。阵中减伤，外面飞进来的普通敌弹被挡住。",1,.91f,t=>{
            if(t==0){Practice("r3 r31 r32 r33 r34");_dawnSentry=true;_dawnNextShot=.48f;}
            if(t==6)buttons=R;
            if(t>=12&&t<40)buttons=2;
            if(t>=49&&t<71)buttons=1;
        });
        Take(76,"d0","主宰    /    冲刺","翻滚","沿输入方向闪避，短暂无敌。穿过目标不会造成伤害。",.47f,.76f,t=>{
            if(t==0)Practice("d0",true);
            if(t==15)buttons=D|4;
        });
        Take(92,"d2","主宰    /    冲刺","折返步  ＋  安身  ＋  归势","再按空格回到刀鞘。返程不续无敌，换来短时护盾和更快的第一刀。",.64f,.84f,t=>{
            if(t==0)Practice("d2 d21 d22 d23 d24",true);
            if(t==9)buttons=D|2|4;
            if(t==57)buttons=D;
            if(t==62)buttons=Q;
        });
        Take(90,"d3","主宰    /    冲刺","迎锋步  ＋  还击  ＋  分水","正面迎着飞弹冲过去，闪掉这一下，落脚时反手扫回去。",.51f,.79f,t=>{
            if(t==0){Practice("d3 d31 d32 d33 d34",true);_dawnSentry=true;_dawnNextShot=.17f;}
            if(t==28)buttons=D|4;
            if(t==75)Grade(hits[3]>0,"counterdash hits");
        });
        Take(98,"bq1","卓尔游侠    /    普攻","穿云箭  ＋  双弦  ＋  透骨","并排放出两箭，穿过前排，后面的敌人受伤更重。",.52f,.79f,t=>{
            if(t==0){
                Practice("bq1 bq11 bq12 bq13");mob[1].p=h.p+Z*3.75f;mob[2].p=h.p+Z*5.9f;
            }
            if(t>=5&&t<=32)buttons=Q;
            if(t==86)Grade(hits[0]>=4,"two parallel arrows reach at least two dummies");
        });
        Take(105,"bq3","卓尔游侠    /    普攻","折光箭  ＋  三重射击  ＋  远跳","把一支箭变成扇形的三支，在不同敌人间继续弹射。",.61f,.85f,t=>{
            if(t==0)Practice("bq3 bq31 bq32 bq33");
            if(t>=5&&t<=24||t>=66&&t<=84)buttons=Q;
        });
        Take(96,"bq2","卓尔游侠    /    普攻","爆裂箭  ＋  引信  ＋  正中","蓄满弓，正中敌人的箭头造成额外伤害，爆炸把旁边的敌人推开。",.72f,.79f,t=>{
            if(t==0)Practice("bq2 bq21 bq22 bq23 a");
            if(t>4&&t<44)buttons=Q;
        });
        Take(107,"be1","卓尔游侠    /    技能","箭雨  ＋  密集  ＋  穿透","按住 E，松手扫过扇面。装上密集后，后续的箭也能命中同一人。",.64f,.8f,t=>{
            if(t==0){Practice("be1 be11 be12 be13 n");mob[3].p=h.p+Z*3.5f;}
            if(t>3&&t<34)buttons=E;
            if(t==94)Grade(_rainIndex==13&&hits[1]>=5,"thirteen-arrow fan");
        });
        Take(100,"br1","卓尔游侠    /    大招","冰川  ＋  寒潮","冰台把身边的敌人隔开。站稳后，瞄准远处的目标再射一箭。",.88f,.83f,t=>{
            if(t==0)Practice("br1 br11 br12",true);
            if(t==4)buttons=R;
            if(t>37&&t<67)buttons=Q;
            if(t==92)Grade(high&&uses[0]>0,"fire from the ice");
        });
        Take(112,"br2","卓尔游侠    /    大招","鹰眼  ＋  稳手  ＋  追猎","满能后开启鹰眼。边走边拉弓，普攻更快，射程更远。",.84f,.84f,t=>{
            if(t==0)Practice("br2 br21 br22");
            if(t==4)buttons=R;
            if(t>=9&&t<29||t>=43&&t<61||t>=76&&t<95)buttons=Q|(t>=43&&t<61?1:2);
            point=mob[0].p;
            if(t==104)Grade(_dawn.focus>0&&uses[0]>=2,"eagle moving shots");
        });
        Take(89,"bd1","卓尔游侠    /    冲刺","掠风  ＋  轻身  ＋  回风","空格横移，接下来的第一箭蓄得更快。轻身让拉弓时也能全速移动。",.68f,.82f,t=>{
            if(t==0)Practice("bd1 bd11 bd12 bq1 n");
            if(t==6)buttons=D|1;
            if(t>=21&&t<43)buttons=Q|2;
            point=mob[0].p;
            if(t==32)Grade(_drawQuick,"swift release after dash");
        });
        Take(113,"bd2","卓尔游侠    /    冲刺与技能","踏霜  ＋  双印，再接连珠","冲刺起点和终点各留一个霜圈，回身用连珠对准一条线。",.77f,.85f,t=>{
            if(t==0)Practice("bd2 bd21 bd22 be2 be21 be22 be23 n");
            if(t==8)buttons=D|2;
            if(t>=31&&t<=50)buttons=E;
            point=mob[0].p;
        });
        Take(84,"hq1","破晓辰星    /    普攻","重锤  ＋  震地","一锤把前排推远。震地再补一段伤害，拖慢他们的脚步。",.55f,.74f,t=>{
            if(t==0)Practice("hq1 hq12 a",true);
            if(t==9||t==53)buttons=Q;
            if(t==44)Grade(hits[0]>0&&QuakeSpeed(mob[1])<1,"basic quake slows");
        });
        Take(92,"hq2","破晓辰星    /    普攻","蓄力猛击  ＋  碎石  ＋  破门","满蓄后松开重锤，震地追加伤害，对精英和首领的一锤更重。",.78f,.77f,t=>{
            if(t==0)Practice("hq2 hq21 hq22 hq23",true);
            if(t>6&&t<44)buttons=Q;
        });
        Take(90,"hq3","破晓辰星    /    普攻","双重锤击  ＋  回响","第一锤不击退，隔 0.2 秒紧跟第二锤，第二下更容易暴击。",.5f,.73f,t=>{
            if(t==0)Practice("hq3 hq31 hq32",true);
            if(t==8||t==60)buttons=Q;
            if(t==71)Grade(hits[0]>=4,"second hammer beat");
        });
        Take(115,"he1","破晓辰星    /    技能","天惊  ＋  引力坍缩  ＋  金辉余烬","旋转时卷入敌人，落锤时把他们推开。路上的余烬还能持续灼烧。",.68f,.83f,t=>{
            if(t==0)Practice("he1 he11 he12 he13",true);
            if(t==5)buttons=E;
            if(t==98)Grade(embers.Count>0&&hits[1]>0,"sun wheel and fire trail");
        });
        Take(119,"he2","破晓辰星    /    技能","飞星神锤  ＋  金辉飞迹  ＋  引力锚","先把锤子丢出去，吸住敌人，再按 E 飞身砸地。",.67f,.9f,t=>{
            if(t==0)Practice("he2 he21 he22 he23");
            if(t==6||t==65)buttons=E;
            point=DawnYard+Z*7.8f;
            if(t==108)Grade(hammerState==0&&Dist(h.p,DawnYard)>6,"hammer recast");
        });
        Take(107,"hr1","破晓辰星    /    大招","天光  ＋  普照  ＋  余震","先治疗阵中存活的队友和自己，再落地砸向敌群，震开身边的小怪。",.71f,.88f,t=>{
            if(t==0){Practice("hr1 hr11 hr12");h.hp=h.max*.45f;}
            if(t==6)buttons=R;
            // Place the landing ring so the caster is inside from pulse one.
            point=DawnYard+Z*5.3f;
            if(t==102)Grade(h.hp>h.max*.68f&&hits[2]>0,"all three healing pulses and landing hit");
        });
        Take(97,"hr2","破晓辰星    /    大招","震岳  ＋  山崩","留下三圈冲击，人可以先走，最后一圈威力最大。",.6f,.9f,t=>{
            if(t==0)Practice("hr2 hr21 hr22",true);
            if(t==7)buttons=R;
            if(t>=18&&t<63)buttons=2;
        });
        Take(80,"hd1","破晓辰星    /    冲刺","铁肩  ＋  破城  ＋  护肩","穿过人群，撞开沿途的敌人。撞到人之后获得短时护盾。",.5f,.8f,t=>{
            if(t==0)Practice("hd1 hd11 hd12",true);
            if(t==11)buttons=D|4;
            if(t==51)Grade(hits[3]>0&&_dawn.ward>0,"shoulder impact + shield");
        });
        Take(78,"hd2","破晓辰星    /    冲刺","援护  ＋  清场","冲向队友，落点附近的队员和自己获得护盾。清场还能推开身边的小怪。",.54f,.8f,t=>{
            if(t==0)Practice("hd2 hd21 hd22 a",true);
            if(t==9)buttons=D|4;
            if(t==52)Grade(_dawn.ward>0,"guard at landing");
        });
        Take(149,"","配装方案","起步、成形、满配","",1,.89f,t=>{
            if(t==0){
                Practice("q1 n n q11 q13");DawnPreset(0,0);DawnPage(0);DawnTab(4);
                _dawnStyleIndex=0;_dawnStage=0;
            }
            if(t==44||t==85){_dawnStage++;Play("MarketTick",.53f);}
            if(t==116){DawnSavePlan(Gear);Grade(_dawnSavedPlan!=null,"shopping list");}
        });
        Take(129,"q11","免费试装    /    12 套预设","主菜单按 F3，直接试招","按 V 逐颗试装，Z 换行。按 1 / 2 / 3 换人，Y 换流派，F 自由配装。",.84f,.79f,t=>{
            if(t==0){Practice("q1 n n q11 q13");DawnPreset(0,0);fx.Clear();nums.Clear();noticeT=0;}
            if(t==18||t==52)buttons=Q;
        });

        Take(510,"","试招场    /    原速","按 V 逐颗试装，比较同一刀","",1,1,t=>{
            if(t==0){DawnPreset(0,0);previous=0;}
            if(t==0||t==78||t==156||t==234||t==372)DawnCompareNext();
            if(t==18||t==96||t==174||t==252||t==390)buttons=Q;
            if(t==505)Grade(_sampleKit==null&&SampleDamage>0&&Art("q11")&&Art("q13"),"restore the original build after comparison");
        });

        var prev=cam.targetTexture;var prevTex=RenderTexture.active;
        int w=Screen.width,ht=Screen.height;
        var target=RenderTexture.GetTemporary(w,ht,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,Max(1,QualitySettings.antiAliasing));
        var tex=new Texture2D(w,ht,TextureFormat.RGB24,false);
        cam.targetTexture=target;
        using var audioLog=new StreamWriter(Path.Combine(_auditRoot,"cues.tsv"));
        using var track=new StreamWriter(Path.Combine(_auditRoot,"scenes.tsv"));
        _filmCue=(name,pitch,gain,pan)=>audioLog.WriteLine(FormattableString.Invariant($"{_filmFrame}\t{name}\t{pitch:F4}\t{gain:F4}\t{pan:F4}"));
        try{
            for(int i=0;i<takes.Count;i++){
                var take=_filmTake=takes[i];
                track.WriteLine(FormattableString.Invariant($"{i}\t{take.start}\t{take.end}\t{take.section}\t{take.title}\t{take.speed}"));
                Debug.Log($"DAWN_CAPTURE {i} {take.start}-{take.end} {take.title}");
                for(_filmFrame=take.start;_filmFrame<take.end;_filmFrame++){
                    int n=_filmFrame-take.start;
                    _stallAuditTime=_filmFrame/30f;point=V.zero;buttons=0;take.script(n);
                    if(point==V.zero)point=h.p+Z*9;
                    clean=take.key!="";zoom=take.scale;
                    var input=new CombatInput{keys=buttons,pressed=buttons&~previous,point=point};
                    previous=buttons;
                    float delta=take.speed/fps;clock+=delta;
                    if(_inRoom){
                        for(int j=0;j<2;j++){
                            _party.Input(0,input,0,_party.Wave,_party.Cycle);
                            _party.Step();input.pressed=0;
                        }
                        CoopPose(delta);
                    }else{
                        ApplyCombat(input);
                        if(hold>0){hold-=delta;delta*=.12f;}
                        for(float t=delta;t>.000001f;t-=1/120f)Sim(Min(t,1/120f));
                        WildView(delta);h.rig.Pose(h,timer,high?highAge:-1);
                        foreach(var e in mob)if(e.wait<=0)e.rig.Pose(e,timer);
                        DrawFX(delta);
                    }
                    if(!boards||n%12==5){
                        cam.Render();RenderTexture.active=target;
                        tex.ReadPixels(new Rect(0,0,w,ht),0,0);tex.Apply();
                        File.WriteAllBytes(Path.Combine(_auditRoot,$"f{_filmFrame:D5}.jpg"),tex.EncodeToJPG(95));
                    }
                    if(!boards&&_filmFrame%19==18)yield return null;
                }
                yield return null;
            }
            Debug.Log("DAWN_FILM_PASS frames="+length);
        }finally{
            _stallAuditTime=-1;_filmCue=null;_filmTake=null;
            cam.targetTexture=prev;RenderTexture.active=prevTex;RenderTexture.ReleaseTemporary(target);Destroy(tex);
        }
    }
}
