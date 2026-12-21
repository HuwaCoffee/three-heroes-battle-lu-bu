using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Dusk {
    static readonly Rect SelectPathRegion=new Rect(51,614,184,43),PreviewRegion=new Rect(633,666,191,38);
    void SwitchPath(){_chooseEmbers=!_chooseEmbers;Sound(5);}
    void DrawPathSelector(){
        Color c=_chooseEmbers?FlameGold:StyleInk[(int)job];
        WorkshopKey(SelectPathRegion,"X    "+(_chooseEmbers?"焚影":Styles[(int)job]),false,c);
        Txt(37,661,214,30,_chooseEmbers?"切回职业流派":"切换到焚影",14,Steel,true);
        WorkshopKey(PreviewRegion,"V   试用当前流派",false,c);
    }
    void PreviewAtTable(){if(_chooseEmbers)PreviewFire();else PreviewStyle();}
    void PreviewStyle(){
        if(!_training){
            _practiceBack=page;_solo=false;SetupPractice();
        }
        ResetPath();_emberRoute=false;_practicePath=true;
        LearnNode(PathNode.Step);LearnNode(PathNode.Orbit);LearnNode(PathNode.Fork);
        LearnNode(PathNode.Echo);LearnNode(PathNode.Finisher);
        ResetPractice();
    }
    string StyleAction=>job switch{
        Job.Knight=>"剑舞与劈波", Job.Bard=>"和鸣",Job.Mage=>"碎冰",Job.Rogue=>"拔毒",_=>"猎桩起爆"
    };
    string StyleMeter=>job switch{
        Job.Knight=>"剑势", Job.Bard=>"咒音",Job.Mage=>"积霜",Job.Rogue=>"毒层",_=>"猎桩"
    };
    void StyleBar(){
        int n=job==Job.Hunter?_pegs.Count:job==Job.Knight?_force:Marks(_focusMark);
        int max=job==Job.Hunter?StakeCap:job==Job.Knight?3:MarkCap;
        string text=job switch{
            Job.Knight=>n>0?"J  重击释放剑浪":"空格接 J   ·   移动旋斩",
            Job.Bard=>n>0?"重击或 Q  令咒音共鸣":"J  留咒音，击杀传唱",
            Job.Mage=>n>=(Learned(PathNode.Finisher)?3:2)?"重击、追击或 Q  碎冰":"J  法弹叠霜   ·   三层冻结",
            Job.Rogue=>CanReturn?"再按 Q   ·   回影拔毒":n>=3?"J  重击引爆毒层":"Q  绕背叠毒",
            _=>n>0?"Q 穿桩或重击引爆":"空格布桩   ·   引敌入阵"
        };
        Color c=PathTint;
        BandUI(351,602,563,29,c,.88f);
        if(_visualKick>0)Fill(351,602,563,29,A(c,_visualKick*.53f));
        Txt(355,602,120,29,PathTitle+" "+_pathCount+"/5",15,c,true);
        Txt(476,602,42,29,StyleMeter,14,Steel,true);
        for(int j=0;j<max;j++){
            V p=new V(529+j*14,616);
            Gem(p,5,7,j<n?c:Steel);
            if(j>=n)Gem(p,4,6,Ink);else{Gem(p,2,3,Ivory);Glow(p,13,15,A(c,.35f));}
        }
        Txt(625,602,214,29,text,15,Ivory,true);
        Txt(834,602,77,29,_training?"C 换角色":"Esc 详情",14,Steel,true);
    }
    void PathSeal(V p,PathNode node,Color c){
        int n=(int)node;
        float a=visual*.29f+.35f*n;
        Glow(p,109,104,A(c,.19f));
        Oval(p,48,48,A(Ink,.83f),48);
        Seal(p,47,A(c,.43f),64);Seal(p,52,A(c,.59f),64,true);
        for(int j=0;j<4;j++){
            float b=j*PI*.5f;
            Arc(p,54,a+b,a+b+.71f,1.7f,A(c,.61f),1,18);
            Gem(p+Dir(b)*48,3.2f,5,c);
        }
        V centre=p-V.up*3;
        float tilt=(n%3-1)*.21f;
        void Sword(V origin,V d,float scale){
            V h=Turn(d);
            Facet(origin,origin+d*scale,scale*.10f,c,1);
            Line(origin-h*9,origin+h*9,2.5f,Gold);
            Line(origin,origin-d*11,3,c);Gem(origin-d*11,2.6f,3.1f,Gold);
        }
        if(node==PathNode.Orbit){
            for(int j=0;j<3;j++){
                float u=j*PI*2/3+a;
                Arc(centre,34,u,u+1.44f,3,c,1,19);Gem(centre+Dir(u)*32,3,6,Ivory);
                Arc(centre,24,-u,-u+1.07f,1.4f,Gold,1,12);
            }
            if(job==Job.Knight)Sword(centre+V.up*8,-V.up,27);
            else if(job==Job.Mage)Facet(centre+V.up*17,centre-V.up*20,10,c,1);
            else {Gem(centre,8,16,c);Gem(centre,4,9,Ink);Gem(centre,2,5,Ivory);}
        }else if(node==PathNode.Fork){
            for(int j=-1;j<=1;j++){
                V d=Dir(-PI*.5f+j*.58f);
                V root=centre+V.up*23;
                V q=root+d*(51-Abs(j)*7);
                if(job==Job.Bard){
                    Line(root,q,2,A(c,.6f));Gem(q,3,8,Ivory);
                    for(int k=-1;k<2;k+=2)Facet(q,q+d*9+Turn(d)*10*k,4,c,1);
                }else{
                    Facet(root,q+d*6,5.5f,c,1);
                    if(job==Job.Hunter||job==Job.Rogue)Arrow(q,d,Gold,9);
                }
            }
        }else if(node==PathNode.Flow){
            for(int j=-1;j<=1;j+=2){
                Line(centre+new V(-22,j*26),centre+new V(22,j*26),3,c);
                Line(centre+new V(-19,j*21),centre+new V(19,-j*21),1.8f,c);
                Tri(centre+new V(-12,j*16),centre+new V(12,j*16),centre,A(c,.73f));
            }
            Gem(centre,3,5,Ivory);
        }else if(node==PathNode.Echo){
            for(int j=-1;j<=1;j+=2)for(int k=0;k<3;k++){
                float u=(j<0?PI:0)-.77f;
                Arc(centre,18+9*k,u,u+1.54f,1.9f+k*.59f,A(c,1-k*.16f),1,18);
            }
            Gem(centre,6,15,Ivory);
        }else if(node==PathNode.Finisher){
            Sword(centre-V.up*19,V.up,48);
            for(int j=-1;j<=1;j+=2)for(int k=0;k<3;k++){
                V basePt=centre+new V(j*9,k*9-9);
                Facet(basePt,basePt+new V(j*(22-k*4),-18),4,c,1);
            }
        }else if(node==PathNode.Brand){
            for(int j=-1;j<=1;j+=2){
                float u=j>0?-PI*.5f:PI*.5f;
                Arc(centre+V.up*20*j,39,u-1.04f,u+1.04f,2.6f,c,1,26);
            }
            Gem(centre,10,16,c);Gem(centre,4,10,Ink);Gem(centre,2,6,Ivory);
        }else if(node==PathNode.Spread){
            for(int j=0;j<6;j++){
                V d=Dir(j*PI/3+.48f);
                V q=centre+d*30;
                Line(centre,q,1.8f,c);Gem(q,4,8,c);Gem(q,2,4,Ivory);
            }
            Gem(centre,8,12,Gold);
        }else if(job==Job.Knight){
            for(int j=0;j<3;j++)Arc(centre+new V(j*3-9,j*5),24+j*2,.4f,2.64f,2,c,1,22);
            Sword(centre+new V(-11,9),Dir(-1.06f),51);
        }else if(job==Job.Mage){
            for(int i=0;i<6;i++){
                V d=Dir(i*PI/3+PI*.5f+tilt);
                float r=i%3==0?38:24+n;
                Facet(centre+d*6,centre+d*r,4,c,1);
                for(int side=-1;side<=1;side+=2)Line(centre+d*17,centre+d*24+Turn(d)*side*7,1.6f,c);
            }
            Seal(centre,12,A(Ivory,.83f),6);Gem(centre,4,9,Ivory);
        }else if(job==Job.Bard){
            Arc(centre+V.up*4,25,0,PI,3.3f,c,1,24);
            for(int side=-1;side<=1;side+=2){
                V q=centre+V.right*(side*24);
                Facet(q+V.up*12,q+new V(side*5,-24),4,c,1);
                Gem(q+new V(side*5,-24),4,7,Gold);
            }
            Line(centre+new V(-25,-12),centre+new V(25,-12),2,c);
            for(int j=-2;j<=2;j++)Line(centre+new V(j*7,-12),centre+new V(j*7,26-j*j*1.2f),1.5f,c);
            Gem(centre-V.up*23,6+n*.4f,12,Ivory);
        }else if(job==Job.Rogue){
            for(int j=-1;j<=1;j+=2){
                V d=Dir(-PI*.5f+j*(.6f));
                Sword(centre-d*18,d,54);
            }
            Gem(centre+V.up*17,6,10,c);Gem(centre+V.up*17,3,5,Ivory);
        }else{
            Seal(centre,33,c,6);Seal(centre,22,A(c,.7f),6);
            for(int i=0;i<6;i++){
                V d=Dir(PI*i/3);
                Facet(centre+d*36,centre+d*12+Turn(d)*4,4,c,1);
            }
            Gem(centre,6,12,Ivory);
        }
        string label=node switch{PathNode.Step=>"身法",PathNode.Orbit=>"范围",PathNode.Fork=>"分裂",PathNode.Flow=>"回转",
            PathNode.Echo=>"回响",PathNode.Finisher=>"终结",PathNode.Brand=>"印记",_=>"扩散"};
        Txt(p.x+61,p.y-66,58,25,label,14,c,true);
        for(int i=0;i<=n;i++){
            V q=p+Dir(PI/2+(i-n*.5f)*.22f)*50;
            Gem(q,2.2f,3.2f,Gold);
        }
    }
}
