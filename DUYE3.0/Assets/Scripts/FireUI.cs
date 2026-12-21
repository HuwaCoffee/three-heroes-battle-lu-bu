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
    void FireHUD(){
        if(!Burning)return;
        bool back=BackReady;
        Color c=back||_rewardFlash>0?FlameCore:FlameGold;
        BandUI(524,602,232,29,c,.85f);
        Txt(529,602,58,29,"焚影",15,c,true);
        int n=0;
        foreach(var ring in _rings){
            if(!ring.Main)continue;
            V q=new V(600+(n++)*23,616);
            Seal(q,8,A(FlameOrange,.52f),16);
            Arc(q,9,-PI*.5f,PI*(2*Clamp01(ring.time/ring.total)-.5f),2.7f,c,1,18);
            Gem(q,2,4,FlameCore);
        }
        for(;n<3;n++)Seal(new V(600+n*23,616),7,A(Steel,.42f),14);
        string text=back?EvadeKey+" 折返":_coal>0?"重击清弹":Learned(PathNode.Finisher)&&RingCount>0?"重击收环":_comingBack?"折返中":EvadeKey+" 踏火";
        Txt(665,602,86,29,text,15,back?FlameCore:Ivory,true);
        if(back)Fill(665,629,86*Clamp01(_backWindow/firePath.window),2,FlameCore);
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
        if(hot<0&&!Inspecting)hint=MasterArt?"R 觉醒  ·  "+MasterText:NativePath?NativeHint:"冲刺穿敌留下火环";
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
        Txt(r.x+101,r.y,230,r.height,"V    角色试招",22,hot?Ivory:FlameCore,false,true);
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
