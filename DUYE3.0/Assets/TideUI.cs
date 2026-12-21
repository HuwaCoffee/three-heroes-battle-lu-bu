using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    static readonly string[] TideSteps={"起手","命中","终式"};
    static readonly string[] CrestNames={"裂潮剑气","三重奏","三重法弹","影针","双月刃"};
    static readonly string[] CrestInfo={
        "挥剑发出贯穿剑气\n第三击和冲刺斩改为三道",
        "每次拨弦向前送出三道音波\n穿透前方敌阵，同目标只受一次",
        "法弹变为扇形三发，同一敌人只中一发\n初次从无色转为火，Z 仍可换元素",
        "每次挥刀向前追加一支贯穿飞针\n可以隔着前排追击射手",
        "攻击时放出两道交错的贯穿刀光\n调整方向以覆盖左右两侧"
    };
    static readonly string[] TideNames={"","踏火","潮眼","跳雷","爆盐","贯流","递火","星散","借势"};
    static readonly string[] TideDetails={
        "","空格穿敌，留下火径与旋转火环\n穿越伤害 +25%，攻下营地继续强化","首个命中点牵引附近轻敌\n向中心聚拢并造成伤害",
        "首次命中后，闪电再跳两名敌人\n每跳重选目标，遇墙中断","首次命中在目标脚下引爆\n伤害目标并击退周围敌人","每次攻击追加一束远程穿刺\n直线贯穿，适合狭窄通道",
        "击杀后将火种传给附近一名敌人\n火种击杀不再传递","第三击和冲刺追击向八方发射碎光\n同一敌人最多被一枚碎光击中","每次攻击首次命中，Q 冷却减 0.42 秒\n额外获得 4 点大招能量"
    };
    string TideName(int stage,int id)=>stage==0&&id==1&&!_emberRoute?"掠阵":stage==0&&id==0?CrestNames[(int)job]:TideNames[stage*3+id];
    string TideInfo(int stage,int id)=>stage==0&&id==1&&!_emberRoute?"空格穿敌，沿途造成伤害\n命中时缩短 Q 冷却 0.44 秒":stage==0&&id==0?CrestInfo[(int)job]:TideDetails[stage*3+id];
    string TideList(){
        string result="";
        for(int i=0;i<_tier;i++)result+=(i==0?"":"    /    ")+TideName(i,_tides[i]);
        return result;
    }
    void TideSummary(bool help){
        if(_tier==0){
            if(help)Center(640,540,"南岸至潮痕哨    ·    靠近青色潮印按 F 选择强化",16,Mint);
            return;
        }
        float left=640-(96+_tier*152)*.5f;
        Txt(left,528,92,29,"潮印 "+_tier+"/3",15,Mint,true);
        for(int i=0;i<_tier;i++){
            var rect=new Rect(left+96+i*152,528,145,29);
            bool hover=rect.Contains(MousePoint());
            Fill(rect.x,rect.y,rect.width,rect.height,A(Mint,hover?.28f:.1f));
            Txt(rect.x,rect.y,rect.width,rect.height,TideName(i,_tides[i]),16,hover?Ivory:Mint,true);
            if(!hover)continue;
            Fill(246,449,788,77,Ink);
            Txt(256,449,768,77,TideInfo(i,_tides[i]),17,Ivory,true);
        }
    }
    void TideSeal(V p,int id,Color c){
        Glow(p,98,94,A(c,.2f));
        Seal(p,54,A(c,.77f),64);
        Seal(p,63,A(c,.31f),64,true);
        for(int k=0;k<4;k++)Gem(p+Dir(k*PI*.5f)*54,3,5,c);
        if(id==3||id==6){
            V last=p+new V(-31,22);
            for(int k=0;k<3;k++){
                V next=p+new V(-11+20*k,k==1?11:-18);
                Line(last,next,3,c);Gem(last,5,8,Ivory);last=next;
            }
            Gem(last,5,8,c);
        }else if(id==0||id==5){
            int count=id==5?1:3;
            for(int k=0;k<count;k++){
                V d=Dir(-PI*.5f+(k-(count-1)*.5f)*.57f);
                V q=p+V.up*24;
                Tri(q,q+d*48+Turn(d)*5,q+d*63,c);
                Line(q+d*26,q+d*55,2,Ivory);
                Gem(q+d*58,4,6,Ivory);
            }
        }else{
            int n=id==7?8:id==2?3:id==8?5:6;
            for(int k=0;k<n;k++){
                V d=Dir(PI*2*k/n-PI*.5f);
                V a=p+d*12;
                Tri(a,p+d*37+Turn(d)*(id==2?17:1),a+Turn(d)*(id==1?12:7),c);
                if(id==4||id==8)Gem(p+d*38,2,4,Ivory);
            }
            Gem(p,7,12,c);Gem(p,3,6,Ivory);
        }
    }
    void TidePanel(){
        Center(640,48,BankNames[_pendingBank]+"   /   "+RoleName+"    ·    "+(_tier+1)+" / 3",17,Mint);
        Center(640,102,"潮 印    ·    "+TideSteps[_tier],38,Ivory,true);
        Rule(451,140,378);
        for(int i=0;i<3;i++){
            Rect r=Card(i);bool hot=r.Contains(MousePoint());
            float x=r.center.x;bool flame=_emberRoute&&_tier==0&&i==1;
            Color c=flame?FlameGold:Accent(i);
            Panel(r,hot?Ivory:A(c,.56f),.95f);
            Fade(r.x,r.y,r.width,220,A(c,hot?.29f:.13f),A(c,0));
            Fill(r.x,r.y,r.width,hot?4:2,hot?Ivory:c);
            Center(x,197,"0"+(i+1),17,c);
            if(flame)FireSigil(new V(x,282),PathNode.Orbit,56,c,visual*.72f);
            else TideSeal(new V(x,282),_tier*3+i,c);
            Center(x,379,TideName(_tier,i),29,Ivory,true);
            Txt(r.x+12,400,r.width-24,76,TideInfo(_tier,i),16,Steel,true);
            Fill(r.x+32,482,r.width-64,1,A(c,.3f));
            Center(x,501,flame?"焚影起手   ·   按 2 选取":hot?"点击选取":"按 "+(i+1)+" 选取",15,c);
        }
        Center(640,555,_tier==0&&!_emberRoute?PathTitle+"   ·   "+NativeHint:_tier==0?"本局保留    ·    不占圣物栏位":"已装备    "+TideList(),17,PathTint);
        Center(640,590,SlotsFor(_tier+order.Count+1)>LinkCount?"本次选取会开启第 "+(LinkCount+1)+" 个宝石辅助孔":"G  可在战斗中暂停并镶嵌宝石",15,Gold);
        Center(640,626,"1、2、3  或点击选择     ·     Esc 暂不领取     ·     计时已暂停",17,Gold);
    }
    void DrawBeacons(){
        for(int i=0;i<Beacons.Length;i++){
            if(_collected[i])continue;
            V p=ScreenPos(Beacons[i]);
            if(p.x< -80||p.x>1360||p.y< -60||p.y>860)continue;
            float t=visual*1.7f;
            Glow(p,90,55,A(Mint,.48f));Circle(p,52,2,Mint);
            for(int k=0;k<3;k++)Arc(p,63,t+k*2.094f,t+k*2.094f+1.3f,3,A(Mint,.68f));
            Fade(p.x-9,p.y-112,18,112,A(Mint,0),A(Mint,.49f));
            V seal=p-V.up*(52+5*Sin(t*2));
            Glow(seal,45,52,A(Mint,.65f));
            Gem(seal,15,22,Ink);Gem(seal,13,20,Mint);Gem(seal,8,14,Ink);Gem(seal,4,8,Ivory);
        }
    }
    void TidePrompt(){
        int i=NearBeacon();
        if(i<0)return;
        BandUI(444,557,392,41,Mint);
        Center(640,577,"F    "+BankNames[i]+"   ·   选取潮印  "+(_tier+1)+" / 3",18,Mint);
    }
    void DrawCrest(Shot s,V p){
        p-=V.up*18;
        Color c=s.affinity==1?Gold:job==Job.Knight?Mint:RoleColor;
        V d=s.v.normalized;
        Glow(p,41,34,A(c,.45f));
        if(s.affinity==1||job==Job.Rogue){
            Line(p-Proj(d)*60,p,5,A(c,.61f));Line(p-Proj(d)*33,p,2,Ivory);
            Gem(p,4,6,c);
        }else{
            float a=Angle(d);
            Arc(p-Proj(d)*44,44,a-.76f,a+.76f,9,A(c,.78f));
            Arc(p-Proj(d)*44,49,a-.66f,a+.66f,2,Ivory);
        }
    }
    void TideArc(Fx f,float life){
        V a=ScreenPos(f.p)-V.up*35,b=ScreenPos(f.arcEnd)-V.up*35;
        V normal=Turn(Unit(b-a,V.right)),last=a;
        for(int i=1;i<=8;i++){
            V next=V.Lerp(a,b,i/8f);
            if(i<8)next+=normal*(Sin(i*8.2f+life*4)*Min(11,(b-a).magnitude*.07f));
            Line(last,next,8*life,A(f.color,.47f*life));Line(last,next,2.8f,A(Ivory,life));
            last=next;
        }
        Glow(b,38,38,A(f.color,life));
    }
}
