using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    static Color StoneTone(Stone stone)=>stone switch{
        Stone.Anchor=>Hex(0x83cbff),Stone.Meteor=>Hex(0xffab67),_=>Hex(0x7fe9cf)
    };
    static Color SupportTone(Support gem)=>gem switch{
        Support.Chain=>Hex(0x86ceff),Support.Echo=>Hex(0xc3a9ff),Support.Focus=>Hex(0xffb777),
        Support.Draw=>Hex(0x78e2d2),Support.Drain=>Hex(0xf68b97),Support.Track=>Hex(0xe6db9c),_=>Steel
    };
    // Cut distinct silhouettes and facet planes. Highlights drift independently of gameplay.
    void CutStone(V p,Stone stone,float r){
        Color c=StoneTone(stone);
        Color deep=stone switch{Stone.Anchor=>Hex(0x1d389d),Stone.Meteor=>Hex(0xb12822),_=>Hex(0x096963)};
        int n=stone==Stone.Anchor?6:stone==Stone.Meteor?8:5;
        V PointAt(int i,float size){
            float a=2*PI*i/n-PI*.5f;
            float x=stone==Stone.Anchor?.73f:stone==Stone.Meteor?.91f:.82f;
            return p+new V(Cos(a)*x,Sin(a))*r*size;
        }
        Glow(p,r*1.8f,r*1.9f,A(c,.38f));
        for(int i=0;i<n;i++){
            V a=PointAt(i,1),b=PointAt(i+1,1),m=PointAt(i,.67f),q=PointAt(i+1,.67f);
            float wave=.5f+.5f*Sin(i*2.27f+visual*.96f);
            Tri(p,a,b,deep);
            Tri(a,m,q,Color.Lerp(deep,c,.31f+.68f*wave));
            Tri(a,b,q,Color.Lerp(c,Ivory,(i==0||i==n-1)?.6f:.12f*wave));
            Tri(p+new V(-r*.15f,-r*.20f),m,q,Color.Lerp(deep,c,i%2==0?.37f:.14f));
            Line(a,b,r*.025f+.5f,A(Ivory,.87f));
            Line(m,q,.85f,A(c,.65f));
        }
        Color lit=Hex(0xfff9e8);
        float w=Max(.9f,r*.065f);
        if(stone==Stone.Anchor){
            V a=p+new V(.09f,-.55f)*r,b=p+new V(-.29f,.08f)*r;
            V d=p+new V(.3f,-.10f)*r,e=p+new V(-.10f,.57f)*r;
            Tri(a,b,p+V.right*r*.06f,lit);Tri(e,d,p-V.right*r*.06f,lit);Line(b,d,w,lit);
        }else if(stone==Stone.Meteor){
            Gem(p,r*.125f,r*.51f,lit);Gem(p,r*.45f,r*.125f,lit);
            Arc(p,r*.31f,0,PI*2,w,lit,1,24);
        }else{
            for(int j=0;j<3;j++){
                V d=Dir(j*PI*2/3-PI*.5f);
                Tri(p+d*.5f*r,p+Turn(d)*r*.23f,p-Turn(d)*r*.06f,lit);
            }
            Gem(p,r*.08f,r*.13f,lit);
        }
        V glint=PointAt(n-1,.84f);
        float spark=r*(.1f+.08f*Sin(visual*2.4f));
        Gem(glint,spark,.9f,Ivory);Gem(glint,1,spark*1.3f,Ivory);
    }
    void SupportIcon(V p,Support gem,float r,Color c){
        Glow(p,r*1.75f,r*1.75f,A(c,.23f));
        Oval(p,r,r,A(Black,.8f),6);Seal(p,r,c,6);
        float w=r*.094f;
        switch(gem){
            case Support.Chain:
                V tail=p-new V(.57f,-.27f)*r;
                for(int i=0;i<3;i++){
                    V next=p+new V(-.2f+i*.39f,i==1?.2f:-.28f)*r;
                    Line(tail,next,w,c);Gem(tail,w*1.4f,w*1.85f,c);tail=next;
                }
                Gem(tail,w*1.4f,w*1.85f,c);break;
            case Support.Echo:
                for(int j=0;j<3;j++)Arc(p-V.right*r*.48f,r*(.36f+.34f*j),-.76f,.76f,w,c,1,15);
                break;
            case Support.Focus:
                for(int j=0;j<4;j++){
                    V d=Dir(j*PI*.5f);
                    Tri(p+d*r*.17f,p+d*r*.63f+Turn(d)*r*.18f,p+d*r*.63f-Turn(d)*r*.18f,c);
                }
                break;
            case Support.Draw:
                for(int j=0;j<3;j++){
                    float a=j*2*PI/3;
                    V d=Dir(a);
                    Arc(p+d*r*.23f,r*.34f,a-1.27f,a+1.86f,w,c,1,17);
                    Gem(p+d*r*.54f,w*1.5f,w*1.9f,c);
                }
                break;
            case Support.Drain:
                Oval(p+V.up*r*.16f,r*.33f,r*.33f,c);
                Tri(p-V.up*r*.63f,p-V.right*r*.32f+V.up*r*.12f,p+V.right*r*.32f+V.up*r*.12f,c);
                Gem(p+V.up*r*.18f,r*.08f,r*.18f,Ink);break;
            case Support.Track:
                Seal(p,r*.44f,c,26);
                for(int j=0;j<4;j++){V d=Dir(PI*.5f*j);Line(p+d*.3f*r,p+d*.66f*r,w,c);}
                break;
            default:Gem(p,r*.18f,r*.26f,c);break;
        }
    }
    void LinkWheel(Color c){
        int count=LinkCount;
        V m=Wheel;
        // Celestial dial, with the three usable links running above the engraving.
        for(int i=0;i<2;i++){
            float r=108+i*11;
            Seal(m,r,A(c,i==0?.24f:.12f),84,i==0);
            for(int j=0;j<4;j++){
                float start=PI*.5f*j+visual*(i==0?.15f:-.13f);
                Arc(m,r,start,start+.39f,1.8f,A(c,.51f),1,15);
                Gem(m+Dir(start)*r,2.4f,4.2f,c);
            }
        }
        for(int i=0;i<48;i++){
            V d=Dir(i*PI/24);Line(m+d*93,m+d*(i%4==0?102:97),i%4==0?2:1,A(Gold,.51f));
        }
        for(int i=0;i<3;i++){
            V p=SupportPoint(i),d=(p-m).normalized;
            bool lit=i<count&&_draft[i]!=Support.Empty&&!_draft.off;
            Color tone=lit?SupportTone(_draft[i]):Steel;
            Line(m,p,9,Ink);Line(m,p,3,A(tone,lit?.77f:.21f));
            if(lit){
                V bead=V.Lerp(m+d*74,p-d*35,Repeat(visual*.65f+i*.21f,1));
                Glow(bead,18,18,A(tone,.86f));Gem(bead,3,4,Ivory);
            }
            bool selected=i==_socket,hot=(p-MousePoint()).sqrMagnitude<40*40;
            Oval(p,37,37,Ink,36);
            if(selected||hot)Glow(p,61,61,A(selected?Gold:Ivory,.32f));
            Seal(p,36,hot?Ivory:selected?Gold:A(tone,.59f),40,i>=count);
            if(selected){
                for(int j=0;j<4;j++){
                    float a=j*PI/2;
                    Arc(p,42,a-.43f,a+.43f,2.5f,Gold,1,16);
                    Gem(p+Dir(a)*41,2.5f,4,Ivory);
                }
            }
            SupportIcon(p,_draft[i],25,tone);
            string name=_draft[i]==Support.Empty?"空孔":SupportNames[(int)_draft[i]];
            string label=(i+1)+"  "+name+(i>=count?" · 预装":"");
            Rect r=new Rect(p.x-64,p.y+43,128,25);
            Fill(r.x,r.y,r.width,r.height,A(Ink,.82f));
            Txt(r.x,r.y,r.width,r.height,label,15,selected?Gold:tone,true);
        }
        Oval(m,78,78,Black,48);Seal(m,77,A(Gold,.59f),60);
        Seal(m,71,A(c,.64f),12);
        CutStone(m-V.up*Sin(visual*2.1f)*3,_draft.stone,62);
        if(_draft.off)Oval(m,76,76,A(Black,.67f),48);
    }
    void GemStatus(){
        Rect r=BenchHUD;
        bool hot=r.Contains(MousePoint());
        Color c=_pattern.off?Steel:StoneTone(_pattern.stone);
        BandUI(r.x,r.y,r.width,r.height,hot?Ivory:c,.92f);
        if(hot||_gemFlash>0)Fill(r.x,r.y,r.width,r.height,A(c,hot?.17f:_gemFlash*.55f));
        CutStone(new V(r.x+27,r.center.y),_pattern.stone,19);
        string cd=_pattern.off?"已关":!StoneAwake?"未醒":_gemWait>0?_gemWait.ToString("0.0")+"s":"就绪";
        Txt(r.x+54,r.y+3,143,25,"G   "+GemTitle(_pattern)+"   "+cd,16,c);
        for(int i=0;i<3;i++){
            V p=new V(r.x+196+i*15,r.y+17);
            Gem(p,4.6f,6.5f,i<LinkCount?SupportTone(_pattern[i]):Steel);
            if(i>=LinkCount||_pattern[i]==Support.Empty)Gem(p,3,4.5f,Ink);
        }
        string trigger=_pattern.binding==Binding.Finisher?"J 重击":_pattern.binding==Binding.Step?"空格":"Q 技能";
        string status=Resonant(_pattern)&&!_pattern.off?"  ·  共鸣":"";
        Txt(r.x+53,r.y+28,184,25,hot?"点击或按 G  调整宝石":!StoneAwake?"取潮印或攻下营地唤醒":_training?trigger+"    ·    G 镶嵌":trigger+status+"     "+(night?"":"M 地图    ")+"Esc 暂停",14,Ivory);
        Fill(r.x+1,r.yMax-3,(r.width-2)*(_pattern.off?0:1-Clamp01(_gemWait/Max(.01f,_gemCycle))),2,c);
        if(_linkNotice>0&&!_training){
            BandUI(r.x,590,r.width,36,Gold);
            var item=_pattern[LinkCount-1];
            string label=item==Support.Empty||_pattern.off?"G 镶嵌":SupportNames[(int)item]+" 生效";
            Txt(r.x,590,r.width,36,"第 "+LinkCount+" 孔开启   ·   "+label,16,Gold,true);
        }
    }

    void StoneGround(){
        foreach(var stamp in _imprints){
            if(stamp.stone==Stone.Blades)continue;
            float radius=stamp.radius;
            V p=ScreenPos(stamp.at);
            Color c=WorldStone(stamp.stone);
            bool anchor=stamp.stone==Stone.Anchor;
            float t=Clamp01(stamp.age/(anchor?gemLinks.anchorLife:gemLinks.fallDelay));
            Glow(p,radius,radius*Y,A(c,anchor?.18f:.17f+.32f*t));
            Circle(p,radius,2,A(c,.79f));
            Arc(p,radius*.94f,-PI*.5f,PI*(1.5f-2*t),4,A(c,.79f));
            int n=anchor?6:9;
            for(int j=0;j<n;j++){
                float a=PI*2*j/n+stamp.age*(anchor?.55f:1.6f);
                V d=Dir(a);
                V q=p+Proj(d)*radius;
                Tri(q+Proj(Turn(d))*7,q-Proj(Turn(d))*7,q-Proj(d)*17,A(c,.92f));
                Arc(p,radius*.81f,a-.17f,a+.17f,1.8f,A(c,.59f),Y,9);
            }
            if(!anchor)Circle(p,radius*(1-t),4,Gold);
        }
    }
    static void MoonBlade(V pos,V d,float r,Color c){
        V side=Turn(d);
        Glow(pos,r*1.7f,r*1.7f,A(c,.5f));
        Tri(pos+d*r,pos-d*r+side*r*.35f,pos-d*.28f*r,A(c,.98f));
        Tri(pos+d*r,pos-d*.29f*r,pos-d*r-side*r*.21f,Ivory);
        Line(pos+d*r*.88f,pos-d*.66f*r,1.7f,c);
    }
    void StoneAir(){
        foreach(var stamp in _imprints){
            Color c=WorldStone(stamp.stone);
            if(stamp.stone==Stone.Blades){
                V root=HeroScreen-V.up*69;
                for(int i=0;i<stamp.left;i++){
                    float a=stamp.age*3.1f+i*2.094f;
                    MoonBlade(root+Proj(Dir(a))*77,Dir(a+1.3f),24,c);
                }
                continue;
            }
            V p=ScreenPos(stamp.at);
            if(stamp.stone==Stone.Anchor){
                V q=p-V.up*(114+5*Sin(stamp.age*6));
                Line(p,q,4,A(c,.32f));Line(p,q,1.3f,A(Ivory,.73f));
                Glow(q,65,57,A(c,.61f));CutStone(q,Stone.Anchor,20);
                for(int j=0;j<stamp.left;j++)Gem(q+new V((j-1)*12,-31),3,5,Ivory);
            }else {
                float t=Clamp01(stamp.age/gemLinks.fallDelay);
                V slant=new V(.35f,-1);
                V q=p+slant*(480*(1-t*t));
                Glow(q,96,99,A(c,.79f));
                for(int j=0;j<9;j++){
                    V k=q+Turn(slant)*((j-4)*6);
                    Tri(k+V.right*6,k-V.right*6,k+slant*(90+72*Hash(j+12)),A(j%2==0?Coral:Gold,.72f));
                }
                CutStone(q,Stone.Meteor,30);Glow(q,34,41,A(Ivory,.75f));
            }
        }
        foreach(var s in _seekers){
            float t=Clamp01(s.time/s.duration);
            V goal=ScreenPos(s.target.p)-V.up*41;
            V origin=ScreenPos(s.start)-V.up*71;
            Color c=WorldStone(Stone.Blades);
            V tip=V.zero,last=V.zero;
            for(int j=0;j<=8;j++){
                float u=Max(0,t-(8-j)*.056f);
                last=tip;
                tip=V.Lerp(origin,goal,u)+new V(s.side*33,-92)*Sin(PI*u);
                if(j>0){Line(last,tip,j*1.6f,A(c,j*.069f));Line(last,tip,2,A(Ivory,j*.12f));}
            }
            MoonBlade(tip,Unit(tip-last,V.right),31,c);
        }
    }
    void StoneImpact(Fx f,V p,float lifeFraction){
        float t=1-lifeFraction;
        Color c=A(f.color,lifeFraction);
        if(f.kind==11){
            V start=p-V.up*29,tail=start;
            for(int j=1;j<=11;j++){
                V q=start+new V((Hash(j+FloorToInt(t*4)*11)-.51f)*53,-j*32);
                Line(tail,q,19*lifeFraction,A(c,.28f*lifeFraction));Line(tail,q,7*lifeFraction,c);
                Line(tail,q,2.4f,A(Ivory,lifeFraction));
                tail=q;
            }
            Glow(start,119,114,c);Gem(start,8*lifeFraction,61*lifeFraction,Ivory);
            Circle(p,80*Smooth(t),4,c);
        }else if(f.kind==12){
            V q=p-V.up*36;
            Glow(q,f.size*2,f.size*2,c);
            for(int j=0;j<6;j++){
                V d=Dir(j*PI/3+t);
                Tri(q+d*f.size*(1+t),q+Turn(d)*7,q-Turn(d)*7,c);
            }
        }else if(f.kind==13){
            for(int j=0;j<6;j++){
                float a=j*PI/3+2*t;
                Arc(p,f.size*(1-t*.78f),a,a+.62f,7*lifeFraction,c);
            }
        }else{
            float r=f.size*(1-lifeFraction*lifeFraction);
            Glow(p,f.size*1.7f,f.size*1.2f,A(NativePath?PathTint:Coral,lifeFraction*.67f));
            Glow(p-V.up*26,r*1.18f,r*.87f,A(NativePath?PathTint:Gold,lifeFraction*.70f));
            Circle(p,r,14*lifeFraction,c);Circle(p,r*.89f,3,A(Ivory,lifeFraction));
            for(int j=0;j<9;j++){
                V d=Dir(j*PI*2/9+t*.6f);
                V q=p+Proj(d)*r*1.12f-V.up*(43*Sin(t*PI));
                Line(q,q-Proj(d)*43*lifeFraction,2,c);Gem(q,4*lifeFraction,7*lifeFraction,Gold);
            }
            for(int j=0;j<16;j++){
                V d=Dir(j*PI/8);
                V q=p+Proj(d)*r*(.41f+.50f*Hash(j+13));
                V toe=Proj(Turn(d))*17*lifeFraction;
                V peak=q+(Proj(d)*37-V.up*(43+135*Hash(4+j)))*Sin(PI*Sqrt(t));
                Tri(q-toe,q+toe,peak,c);
                Tri(q-toe*.44f,q+toe*.44f,V.Lerp(q,peak,.72f),A(Gold,lifeFraction));
                Line(q,peak,2,A(Ivory,lifeFraction));
            }
        }
    }
}
