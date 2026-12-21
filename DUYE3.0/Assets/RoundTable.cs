using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    HallStage hallStage;
    float lastCameraTime=-1;
    static readonly Rect commit=new Rect(880,604,348,59),previousSeat=new Rect(265,601,66,60),nextSeat=new Rect(535,601,66,60);
    static Rect SeatDot(int i)=>new Rect(343+36*i,612,36,38);
    float arriveAt,turnAt,turnFrom,turnTo,turnLength;
    float startZoom;
    float FocusBlend=>startZoom*(1-Smooth(TurnProgress/.48f))+Smooth((TurnProgress-.44f)/.56f);
    void AimHall(){
        if(lastCameraTime==visual)return;
        hallStage.Aim(Orbit,FocusBlend);
        lastCameraTime=visual;
    }
    float TurnProgress=>Smooth((visual-turnAt)/turnLength);
    float Orbit=>Lerp(turnFrom,turnTo,TurnProgress);
    void EnterTable(){
        hallStage??=new HallStage();
        lastCameraTime=-1;
        startZoom=0;arriveAt=turnAt=visual;turnLength=.76f;
        turnTo=(int)job;turnFrom=turnTo-.36f;
        Open(Page.Table);Sound(2);
    }
    void SelectJob(int index){
        int n=roles.Length;
        int to=(index+n)%n;
        if(to==(int)job)return;
        float current=Orbit;
        // Follow the short arc, including the last-to-first step. Retarget mid-turn without a jump.
        float delta=Repeat(to-current+n*.5f,n)-n*.5f;
        startZoom=FocusBlend;turnFrom=current;turnTo=current+delta;turnAt=visual;
        turnLength=.49f+.22f*Abs(delta);
        job=(Job)to;Sound(5);
    }

    struct Seat {
        public V foot;
        public float depth;
        public Rect bounds;
    }
    Seat SeatFor(int index){
        AimHall();
        var anchor=HallStage.Anchor(index);
        V foot=hallStage.ScreenPoint(anchor);
        V head=hallStage.ScreenPoint(anchor+Vector3.up*133);
        float height=foot.y-head.y;
        return new Seat{foot=foot,depth=Vector3.Dot(anchor,hallStage.radial)/HallStage.Radius,
            bounds=new Rect((head.x+foot.x)*.5f-height*.37f,head.y,height*.74f,height*1.09f)};
    }
    Rect JobButton(int i)=>SeatFor(i).bounds;
    int SeatAt(V mouse){
        float nearest=-2;int id=-1;
        for(int i=0;i<roles.Length;i++){
            Seat seat=SeatFor(i);
            if(seat.depth>nearest&&seat.bounds.Contains(mouse)){nearest=seat.depth;id=i;}
        }
        return id;
    }
    void RenderHall(){
        AimHall();hallStage.Draw(visual,(int)job,SeatAt(MousePoint()));
    }
    void RoundScene(){
        Fill(0,0,1280,720,Black);
        Picture(hallStage.target,new V(HallStage.Center-450,0),900,720,new Rect(0,0,1,1),Color.white);
        int hot=SeatAt(MousePoint());
        for(int i=0;i<roles.Length;i++){
            Seat seat=SeatFor(i);
            bool chosen=i==(int)job;
            V foot=seat.foot;
            if(i==(int)Job.Mage){
                var caster=hallStage.figures[i];
                V light=hallStage.ScreenPoint(caster.ToolTip);
                Glow(light,28,28,A(Blue,.43f+.16f*Sin(visual*4)));
                if(chosen&&caster.Light>.08f&&FocusBlend>.7f){
                    float w=caster.Light*Smooth((FocusBlend-.7f)/.3f);
                    V mote=hallStage.ScreenPoint(caster.FreeHand+Vector3.up*(13+6*w));
                    Glow(mote,47,47,A(Blue,w*.89f));Gem(mote,6*w,10*w,A(Ivory,w));
                    for(int j=0;j<3;j++){
                        float a=visual*3+2.094f*j;
                        Arc(mote,21*w,a,a+1.1f,2,A(Blue,w),.67f,9);
                    }
                }
            }
            if(hot==i&&!chosen){
                V tag=foot+V.up*20;
                Fill(tag.x-55,tag.y-15,110,30,A(Black,.82f));
                Txt(tag.x-52,tag.y-15,104,30,roles[i],16,Ivory,true);
            }
        }
        Fade(0,559,895,109,A(Black,0),A(Black,.81f));
        Fade(0,668,895,52,A(Black,.81f),A(Black,.97f));
        Ash(50);
        for(int i=0;i<37;i++)Fill(740+i*4,0,4.15f,720,A(Black,Smooth(i/35f)));
    }
    void TableUI(){
        int i=(int)job;
        float x=880;
        Txt(x,46,155,31,"圆 桌 选 角",17,Gold);
        Color ink=_chooseEmbers?FlameGold:StyleInk[i];
        Gem(new V(x+210,62),3,5,ink);
        Txt(x+224,46,122,31,_chooseEmbers?"焚影":Styles[i],17,ink);
        Txt(x-3,87,246,71,RoleName,46,Ivory,false,true);
        Txt(x+233,109,115,42,weaponNames[i],19,Gold,true);
        Txt(x,161,352,32,_chooseEmbers?"空格穿敌留火，收集火环与折返强化":NativeHint,16,Steel);
        Rule(x,209,348);
        string passive=i switch{0=>"护命",1=>"轻步",2=>"回魔",3=>"背刺",_=>"寻宝"};
        string note=job==Job.Hunter?string.Format(passives[i],RoundToInt(travellers.findUpgrade*100)):passives[i];
        Talent(228,"被动",passive,note);
        Talent(322,"Q",SkillName,job==Job.Knight&&legacyPulse?"以自身为圆心释放震波":_chooseEmbers?techniques[i]:StyleTechniques[i]);
        if(_chooseEmbers)Talent(416,"R",ArtName,ultimates[i]);
        else{
            Talent(416,"R",ArtName,"");
            Txt(x+210,418,138,27,"三项强化后觉醒",14,ink,true);
            Txt(x,451,349,22,ultimates[i],15,Steel);
            Txt(x,475,349,22,MasterText,15,ink);
        }
        Rule(x,511,348);
        Rect plan=tablePlan;
        bool hot=plan.Contains(MousePoint());
        Txt(x,plan.y+1,232,28,(quick?"短途":"远征")+"    /    "+beachNames[beach],16,Ivory);
        Txt(x,plan.y+28,232,27,Quarry[hunt],15,Steel);
        Txt(x+229,plan.y,111,plan.height,"F  行程设置",16,hot?Ivory:Gold,true);
        Chevron(new V(1222,plan.center.y),1,5,hot?Ivory:Gold);
        MainButton(commit,"确认出征");
        WorkshopKey(BenchTable,"G   宝石试炼",false,StoneTone(Stone.Anchor));
        for(int side=-1;side<=1;side+=2){
            Rect r=side<0?previousSeat:nextSeat;
            bool lit=r.Contains(MousePoint());
            if(lit)Glow(r.center,38,28,A(Gold,.34f));
            Chevron(r.center,side,10,lit?Ivory:Gold);
        }
        for(int j=0;j<roles.Length;j++){
            Rect r=SeatDot(j);
            bool lit=r.Contains(MousePoint());
            Gem(r.center,j==i?7:5,j==i?10:6,lit?Ivory:j==i?Gold:Steel);
            if(j!=i)Gem(r.center,3,4,Black);
        }
        Txt(218,656,430,34,"A / D   切换     ·     点击角色选择",16,Ivory,true);
        DrawPathSelector();
    }
    void Talent(float y,string key,string name,string detail){
        Fill(880,y+3,51,27,A(Gold,.12f));
        Txt(880,y+2,51,28,key,16,Gold,true);
        Txt(946,y-2,260,35,name,21,Ivory,false,true);
        Txt(880,y+34,349,46,detail,16,Steel);
    }
}
