using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Dusk {
    // Small illuminated seals share the same curved strokes on the reward and status screens.
    void FireSigil(V p,PathNode e,float r,Color tint,float angle){
        Glow(p,r*1.84f,r*1.84f,A(FlameOrange,.19f));
        Seal(p,r,A(tint,.52f),60);Seal(p,r*.92f,A(tint,.29f),48,true);
        for(int i=0;i<4;i++)Gem(p+Dir(i*PI*.5f)*r,r*.055f,r*.085f,tint);
        float w=r*.078f;
        void Crescent(V o,float radius,float a,float b,Color c){
            V last=o+Dir(a)*radius;
            for(int i=1;i<=23;i++){
                float u=i/23f;
                V q=o+Dir(Lerp(a,b,u))*radius;
                Line(last,q,w*(.31f+1.33f*u),A(c,.48f+u*.52f));last=q;
            }
            Gem(last,w*.72f,w,FlameCore);
        }
        void Spark(V q,float height){
            Tri(q-V.right*height*.45f,q+V.right*height*.45f,q+new V(.15f,-1)*height,tint);
            Tri(q-V.right*height*.45f,q+V.right*height*.45f,q+V.up*height*.43f,tint);
            Gem(q,w*.61f,height*.42f,FlameCore);
        }
        if(e==PathNode.Step||e==PathNode.Flow){
            for(int i=0;i<2;i++){
                float a=i*PI+(e==PathNode.Flow?angle:.12f);
                Crescent(p,r*.57f,a-1.84f,a+.43f,tint);
                V d=Dir(a+.43f);
                Arrow(p+d*r*.57f+Turn(d)*w,Turn(d),FlameCore,w*2.4f);
            }
            Spark(p,r*.31f);
        }else if(e==PathNode.Orbit||e==PathNode.Echo){
            for(int i=0;i<3;i++){
                float a=angle+i*PI*2/3;
                V origin=p+Dir(a)*r*.35f;
                Crescent(origin,r*.33f,a-3.77f,a+1.51f,tint);
            }
            Gem(p,w*1.3f,w*2.3f,FlameCore);
        }else if(e==PathNode.Finisher){
            for(int i=0;i<9;i++){
                V d=Dir(angle+i*PI*2/9);
                Tri(p+d*r*.33f+Turn(d)*w,p+d*r*.33f-Turn(d)*w,p+d*r*.76f,tint);
            }
            Oval(p,r*.31f,r*.31f,FlameCore);
        }else if(e==PathNode.Fork){
            for(int i=-1;i<=1;i++){
                V d=Dir(-PI*.5f+i*.9f);
                V q=p+V.up*r*.38f;
                Tri(q-d*w,q+d*r*.57f+Turn(d)*w,q+d*r*1.03f,tint);
                Gem(q+d*r*.97f,w*.82f,w*1.32f,FlameCore);
            }
        }else{
            Spark(p+V.up*r*.23f,r*.91f);
            for(int i=-1;i<2;i+=2)Spark(p+new V(i*.4f,.29f)*r,r*.44f);
        }
    }
    void PathChoice(){
        Center(640,48,_rewardSite+"     /     "+RoleName+"    "+(_pathCount+1)+" / "+PathLimit,17,PathTint);
        Center(640,101,PathTitle,39,Ivory,true);
        Rule(450,139,380);
        int focusCard=-1;
        for(int i=0;i<3;i++){
            PathNode e=_pathCards[i];int id=cards[i];
            Rect r=Card(i);float x=r.center.x;
            bool hot=r.Contains(MousePoint());
            if(hot)focusCard=i;
            Color c=hot?Ivory:PathTint,family=id<0?Gold:Accent(id/6);
            Panel(r,A(c,hot?1:.51f),.958f);
            Fade(r.x,r.y,r.width,225,A(c,hot?.215f:.109f),A(c,0));
            Fill(r.x,r.y,r.width,hot?4:2,c);
            Txt(r.x+22,179,52,30,"0"+(i+1),17,c);
            if(_emberRoute)FireSigil(new V(x,248),e,46,c,visual*.69f+i*.5f);
            else PathSeal(new V(x,248),e,c);
            Center(x,326,NodeName(e),29,Ivory,true);
            Txt(r.x+11,346,r.width-22,57,NodeRule(e),17,Ivory,true);
            Fill(r.x+25,412,r.width-50,1,A(family,.36f));
            Center(x,441,(id<0?"补给":groups[id/6])+"   /   "+CardName(id),18,family);
            Txt(r.x+12,460,r.width-24,45,CardInfo(id),15,Steel,true);
        }
        string h=focusCard>=0&&cards[focusCard]>=0?PreviewGift(cards[focusCard]):"上方强化与下方圣物一起获得";
        if(!_emberRoute&&_pathCount==2)h="第三项强化  ·  R 觉醒    /    "+MasterText;
        Center(640,558,h,16,Gold);
        Center(640,595,_pathCount==0?(_emberRoute?"空格穿过敌群，留下燃烧的路径与持续 "+FireDuration.ToString("0.##")+" 秒的旋转火环":NativeHint):PathList(),17,PathTint);
        Center(640,642,"按 1、2、3 或点击选取    ·    "+(_emberRoute?"本局保留":"首日三项    /    首夜再选    /    次日补齐")+"    ·    计时已暂停",16,Steel);
    }
    void FireHUD(){
        if(!Burning)return;
        bool back=BackReady;
        Color c=back||_rewardFlash>0?FlameCore:FlameGold;
        BandUI(370,602,531,29,c,.83f);
        Txt(380,602,79,29,"焚影 "+_pathCount+"/"+PathLimit,14,c,true);
        int n=0;
        foreach(var ring in _rings){
            if(!ring.Main)continue;
            V q=new V(477+(n++)*23,616);
            Seal(q,8,A(FlameOrange,.52f),16);
            Arc(q,9,-PI*.5f,PI*(2*Clamp01(ring.time/ring.total)-.5f),2.7f,c,1,18);
            Gem(q,2,4,FlameCore);
        }
        for(;n<3;n++)Seal(new V(477+n*23,616),7,A(Steel,.42f),14);
        string text=back?"再按空格  ·  折返":_coal>0?"火种在手   ·   追击或重击清弹":
            _rewardFlash>0?"穿环   ·   冲刺冷却缩短":Learned(PathNode.Finisher)&&RingCount>0?"J  重击收束火环":_comingBack?"回燃  ·  折返中":
            Learned(PathNode.Step)?"空格穿敌   ·   再按折返":"空格踏火   ·   按住 J 接追击";
        Txt(544,602,274,29,text,15,back?FlameCore:Ivory,true);
        Txt(815,602,78,29,_training?"4  焚影":"Esc 构筑",14,Steel,true);
        if(back)Fill(544,629,274*Clamp01(_backWindow/firePath.window),2,FlameCore);
    }
    void BuildSummary(){
        int hot=-1;
        float gap=121,x=640-(_pathCount+1)*gap*.5f;
        for(int j=0;j<=_pathCount;j++){
            var r=new Rect(x+j*gap,451,gap-6,33);
            bool hover=r.Contains(MousePoint());
            Fill(r.x,r.y,r.width,r.height,A(PathTint,hover?.36f:.12f));
            if(hover)hot=j;
            Txt(r.x,r.y,r.width,r.height,j==0?PathTitle:NodeName(_pathBuild[j-1]),16,hover?Ivory:PathTint,true);
        }
        string hint=hot>0?NodeRule(_pathBuild[hot-1]).Replace("\n","，"):hot==0?"空格穿敌留下火径与火环，完美闪避获得火种，追击或重击清除正面弹幕":
            "火环持续 "+FireDuration.ToString("0.##")+" 秒    ·    宝石命中环中敌人引燃并续时    ·    悬停查看强化";
        if(NativePath&&hot<=0)hint=hot==0?Cues[(int)job]:MasterArt?"R 觉醒   ·   "+MasterText+"  /  "+TemperBenefit:PathBond+"    ·    "+TemperBenefit+"    ·    悬停查看强化";
        Txt(246,490,788,30,hint,15,Ivory,true);
    }
    bool RouteTabs=>_pathCount>0&&CanGrow&&Second<=0&&!Outside(hero);
    Rect PathPin(int index){
        float w=652f/(EmberNames.Length-_pathCount);
        return new Rect(65+w*index,662,w-4,42);
    }
    void LocateNode(V point){
        if(!RouteTabs)return;
        int j=0;
        for(int i=0;i<EmberNames.Length;i++){
            PathNode e=(PathNode)i;
            if(Learned(e)||!PathPin(j++).Contains(point))continue;
            Site candidate=NodeSource(e,true);
            if(candidate==null){
                _routeWarning=NodeSource(e,false)==null?"附近没有可领的「"+NodeName(e)+"」":"时间紧迫，难以在收圈前取回「"+NodeName(e)+"」";
                _routeWarningEnd=visual+2;Sound(2);return;
            }
            marker=candidate;navRefresh=0;Guide(0);_routeWarningEnd=0;Sound(5);
        }
    }
    string _routeWarning;
    float _routeWarningEnd;
    Site PathPins(V pointer,out PathNode? hoveredNode){
        hoveredNode=null;
        if(!RouteTabs)return null;
        int index=0;Site hovered=null;
        for(int i=0;i<EmberNames.Length;i++){
            PathNode e=(PathNode)i;
            if(Learned(e))continue;
            Rect r=PathPin(index++);
            Site source=NodeSource(e,false);
            bool hot=r.Contains(pointer);
            if(hot){hovered=source;hoveredNode=e;}
            Color edge=source==null?Steel:hot?Ivory:PathTint;
            Panel(r,A(edge,source==null?.27f:.78f),.95f);
            if(hot)Fill(r.x,r.y,r.width,r.height,A(edge,.16f));
            Txt(r.x+4,r.y,r.width-8,r.height,NodeName(e),15,source==null?A(Steel,.51f):edge,true);
        }
        return hovered;
    }
    static readonly Rect FireHome=new Rect(849,592,356,77);
    void FireHomeTile(){
        Rect r=FireHome;
        bool hot=r.Contains(MousePoint());
        BandUI(r.x,r.y,r.width,r.height,hot?Ivory:FlameGold,.83f);
        FireSigil(new V(r.x+47,r.center.y),PathNode.Orbit,27,FlameGold,visual*.94f);
        Txt(r.x+91,r.y+7,242,34,"五职演武    /    "+Styles[(int)job],20,hot?Ivory:FlameCore,false,true);
        Txt(r.x+91,r.y+41,245,26,"V   直接试招     ·     C   切换职业",15,Steel);
    }
    void PreviewFire(){
        if(!_training){
            _practiceBack=page;_solo=false;
            SetupPractice();
        }
        ResetPath();
        _emberRoute=true;
        LearnNode(PathNode.Step);LearnNode(PathNode.Orbit);LearnNode(PathNode.Echo);
        LearnNode(PathNode.Flow);LearnNode(PathNode.Finisher);
        ResetPractice();
    }
}
