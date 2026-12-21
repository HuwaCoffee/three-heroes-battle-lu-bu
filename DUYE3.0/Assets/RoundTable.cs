using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    Texture2D _nocturne;
    [SerializeField,Tooltip("按住 Shift 靠近查看模型，A / D 旋转。")]
    private bool inspectGuest=true;
    float _inspectAmount,_guestAngle;
    bool CloseLook=>inspectGuest&&Inspecting;
    HallStage hallStage;
    float lastCameraTime=-1;
    static readonly Rect commit=new Rect(805,582,415,68),previousSeat=new Rect(179,556,62,57),nextSeat=new Rect(556,556,62,57);
    Rect SeatDot(int i)=>new Rect(263+56*i,563,47,47);
    float arriveAt,turnAt,turnFrom,turnTo,turnLength;
    float startZoom;
    float FocusBlend=>startZoom*(1-Smooth(TurnProgress/.48f))+Smooth((TurnProgress-.44f)/.56f);
    void AimHall(){
        if(lastCameraTime==visual)return;
        float dt=Clamp(visual-lastCameraTime,0,.066f);
        if(!testing){
            _inspectAmount=MoveTowards(_inspectAmount,CloseLook?1:0,dt*3.7f);
            if(CloseLook){
                float turn=(Input.GetKey(KeyCode.D)||Input.GetKey(KeyCode.RightArrow)?1:0)-
                           (Input.GetKey(KeyCode.A)||Input.GetKey(KeyCode.LeftArrow)?1:0);
                _guestAngle=Repeat(_guestAngle+turn*112*dt+180,360)-180;
            }else if(_inspectAmount<=0)_guestAngle=0;
        }
        hallStage.Aim(Orbit,FocusBlend,Smooth(_inspectAmount));
        lastCameraTime=visual;
    }
    float TurnProgress=>Smooth((visual-turnAt)/turnLength);
    float Orbit=>Lerp(turnFrom,turnTo,TurnProgress);
    void EnterTable(){
        _inspectAmount=_guestAngle=0;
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
        _inspectAmount=_guestAngle=0;job=(Job)to;Sound(5);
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
        V head=hallStage.ScreenPoint(anchor+Vector3.up*146);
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
        AimHall();hallStage.Draw(visual,(int)job,SeatAt(MousePoint()),_guestAngle*Smooth(_inspectAmount));
    }
    static Rect PortraitCrop(int seat,bool bust){
        float size=bust?.48f:.986f;
        float faceX=seat switch{0=>.505f,1=>.526f,2=>.477f,3=>.505f,_=>.54f};
        return new Rect((seat%3+(bust?faceX-.24f:.007f))/3f,(seat/3+(bust?.028f:.007f))*.5f,size/3f,size*.5f);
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
        Fade(0,510,895,158,A(Black,0),A(Black,.81f));
        Fade(0,668,895,52,A(Black,.81f),A(Black,.97f));
        Ash(50);
        for(int i=0;i<31;i++)Fill(714+i*3,0,3.15f,720,A(Black,Smooth(i/29f)));
        Fill(804,0,94,720,Black);
    }
    static readonly string[] _roleLessons={"穿身旋斩，重击放出剑浪","攻击留下咒音，重击引发共鸣","法弹叠霜，重击碎冰","绕背叠毒，回影收割","冲刺布桩，引敌踩入陷阱"};
    static readonly string[] _roleActs={"拉回轻敌，或钩住落点飞身靠近","加速攻击，让附近的咒音共鸣","布下法阵，引爆冰霜","闪到敌后，再按一次返回","穿过猎桩引爆，击中敌人使其易伤"};
    static readonly string[] _roleFinals={"向前轰击，长按蓄力","聚集敌人，再按一次引爆","召唤元素伙伴","跃起避敌，投下飞刃","连续布下四次猎阵"};
    void TableUI(){
        int i=(int)job;
        float x=805;
        Color c=_chooseEmbers?FlameGold:StyleInk[i];
        Txt(x,64,396,30,_chooseEmbers?"焚 影":Styles[i],19,c);
        Txt(x-3,101,420,77,RoleName,54,Ivory,false,true);
        Txt(x,182,419,40,_chooseEmbers?"穿敌留火，折返引爆":_roleLessons[i],21,Gold);
        Rule(x,243,415);
        for(int j=0;j<3;j++){
            float y=265+j*65;
            string key=j==0?"被动":j==1?"Q":"R";
            Color t=j==0?Gold:j==1?Blue:Coral;
            Txt(x,y,49,45,key,17,t,true);
            string detail=j==0?(i==4?string.Format(passives[i],RoundToInt(travellers.findUpgrade*100)):passives[i]):
                j==1?(_chooseEmbers?techniques[i]:i==0&&legacyPulse?"近身释放震波":_roleActs[i]):_roleFinals[i];
            Txt(x+62,y,367,45,detail,18,Ivory);
        }
        Rule(x,477,415);
        Rect plan=tablePlan;
        Txt(plan.x,plan.y,285,plan.height,(quick?"短途":"远征")+"   ·   "+beachNames[beach],17,Steel);
        Txt(plan.xMax-130,plan.y,130,plan.height,"F   行程  ›",17,plan.Contains(MousePoint())?Ivory:Gold,true);
        MainButton(commit,"确认出征");
        WorkshopKey(BenchTable,"G    配宝石",false,Mint);
        for(int side=-1;side<=1;side+=2){
            Rect r=side<0?previousSeat:nextSeat;
            bool hot=r.Contains(MousePoint());
            if(hot)Glow(r.center,35,29,A(Gold,.3f));
            Chevron(r.center-V.up*7,side,9,hot?Ivory:Gold);
            Txt(r.x-1,r.y+37,r.width,23,side<0?"A":"D",14,Steel,true);
        }
        for(int j=0;j<roles.Length;j++){
            Rect r=SeatDot(j);bool current=i==j,hot=r.Contains(MousePoint());
            Color tint=current?Gold:hot?Ivory:Hex(0x625749);
            Fill(r.x-1,r.y-1,r.width+2,r.height+2,tint);
            if(_nocturne)Picture(_nocturne,r.position,r.width,r.height,PortraitCrop(j,true),
                current||hot?Color.white:new Color(.63f,.59f,.58f));
            if(current){Gem(new V(r.center.x,r.y-3),6,8,Ink);Gem(new V(r.center.x,r.y-3),3.6f,5.4f,Gold);}
        }
        if(inspectGuest){
            BandUI(548,29,217,40,Gold,.71f);
            Txt(548,29,217,40,CloseLook?"A  /  D    旋转模型":"按住 Shift    近看模型",16,CloseLook?Gold:Ivory,true);
        }
        DrawPathSelector();
    }
}
