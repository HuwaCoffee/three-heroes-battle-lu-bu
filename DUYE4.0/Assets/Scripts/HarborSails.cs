using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // The coastline is cached in the shipping build. Overlay the curved canvas
    // in the existing transient batches, without changing collisions or baking
    // a different island for each collection. All ornament is client-local.
    void PortSailsView(){
        if(_port==null||wh==null||h==null)return;
        V pier=Isles[0].p;
        float d2=(h.p-pier).sqrMagnitude;
        if(d2<38*38){
            if(_port.trim>0||_port.patchwork){
                PortCanvasView(pier,-1,_port.trim);
                PortCanvasView(pier, 1,_port.trim);
            }
            for(int i=0;i<6;i++){
                if((_port.lights&(1<<i))==0)continue;
                V anchor=pier+X*(i%2==0?-6.29f:6.29f)+Z*(2-i/2)*3;
                float bob=.05f*Sin(clock*1.65f+i);
                V p=anchor+Y*(i<=1?3.25f:2.05f)+Y*bob;
                Color tone=Story((Relic)(i+1)).tint;
                dark.Beam(anchor+Y,p+Y*.53f,.07f,Ink(0x473124));
                PortLightModel(p,tone,.44f,true);
                if((_port.Letters&(1<<i))!=0)for(int k=0;k<4;k++){
                    float u=Repeat(clock*.28f+.29f*k+.12f*i,1);
                    glow.Disc(p+Y*(.55f+1.9f*u)+Dir(i+k+u)*.53f,.115f,A(tone,Sin(PI*u)));
                }
            }
        }
        if(!PortSeaDay||h.hp<=0)return;
        bool cargo=PortCargo;
        int trim=_port.trim;
        if(cargo){
            var f=PortOrder;
            for(int i=0;i<2;i++){
                V place=Isles[f.Site(i==1)].p;
                if((place-h.p).sqrMagnitude>28*28||i==1&&!PortFarReady)continue;
                Color c=i==0?wGlow:wWarm;
                glow.Halo(place+Y*.078f,PortMooring,.058f,A(c,.51f));
                for(int j=0;j<8;j++){
                    V at=place+Y*.13f+Dir(j*PI/4)*PortMooring;
                    glow.Beam(at,at+Y*(.69f+.2f*Sin(j+clock*3)),.084f,A(c,.91f),.1f);
                }
            }
        }
        if(!cargo&&trim==0&&!_port.patchwork||wh.source!=-1||h.act==6)return;
        // Leave enemy tells completely unobstructed.
        foreach(var enemy in mob)if(enemy.hp>0&&(enemy.p-h.p).sqrMagnitude<15*15)return;
        V back=h.d.sqrMagnitude<.01f?-Z:-h.d.normalized;
        V aim=h.p+back*1.65f+V.Cross(Y,back)*.89f;
        if((_portSkiff-h.p).sqrMagnitude>4.8f*4.8f)_portSkiff=aim;
        _portSkiff=V.Lerp(_portSkiff,aim,1-Exp(-8*Min(.08f,Time.unscaledDeltaTime)));
        V pos=_portSkiff+Y*(1.07f+.15f*Sin(clock*2.4f));
        Color tint=cargo?Story((Relic)_port.order).tint:_port.patchwork?wWarm:Story((Relic)PortFamily(trim)).tint;
        V fore=X*.75f+Z*.25f*Sin(clock*.87f),mast=Y*.97f;
        V prow=pos+fore+Y*.24f,stern=pos-fore+Y*.27f;
        dark.Quad(stern,prow,pos+fore*.49f-Y*.18f,pos-fore*.6f-Y*.18f,Ink(0x714a2c),Ink(0x9e6544));
        glow.Beam(stern,prow,.048f,tint);
        dark.Beam(pos,pos+mast*1.5f,.063f,Ink(0x654125));
        if(_port.patchwork){
            // Three panels on each half, left to right, match the woven cloth.
            for(int i=0;i<6;i++){
                bool left=i<3;
                V top=left?pos-X*.078f+Y*1.19f:pos+mast*1.47f;
                V first=left?pos-fore*.66f+Y*.38f:pos+Y*.4f;
                V last=left?pos-X*.078f+Y*.39f:pos+fore*.74f+Y*.37f;
                int piece=PortCloth(i+1);
                dark.Quad(top,V.Lerp(first,last,(i%3)/3f),V.Lerp(first,last,(i%3+1)/3f),top,
                    PortThread(piece),PortCanvas(piece));
            }
        }else{
            Color cloth=trim==0?wWarm:PortThread(trim);
            dark.Quad(pos+mast*1.47f,pos+fore*.74f+Y*.37f,pos+Y*.4f,pos+mast*1.47f,cloth,tint);
            dark.Quad(pos-X*.078f+Y*1.19f,pos-X*.078f+Y*.39f,pos-fore*.66f+Y*.38f,pos-X*.078f+Y*1.19f,tint,wSilver);
        }
        glow.Disc(pos+Y*.52f,.89f,A(tint,.26f));
        if(cargo)PortLightModel(pos+Y*.60f-Z*.13f,tint,.24f,false);
        glow.Disc(pos+mast*1.54f,.15f,tint);
        for(int j=0;j<6;j++){
            float u=Repeat(.71f*clock+j*.184f,1);
            glow.Disc(pos+back*u*1.26f-Y*.24f+Dir(PI*j/3)*.21f,.093f,A(tint,.7f*Sin(PI*u)));
        }
    }
    V _portSkiff;
    void PortLightModel(V p,Color tint,float r,bool tassel){
        glow.Disc(p,2.55f*r,A(tint,.22f));glow.Disc(p,1.29f*r,A(tint,.34f));
        for(int j=0;j<6;j++){
            V edge=Dir(j*PI/3)*r*.74f;
            V next=Dir((j+1)*PI/3)*r*.74f;
            V top=p+Y*(r*1.05f),low=p-Y*(r*1.05f);
            dark.Quad(top,p+edge,low,p+next,A(Color.Lerp(tint,wBlack,.41f),.9f),A(tint,.78f));
            glow.Beam(top,p+edge,.027f,A(tint,.61f));glow.Beam(low,p+edge,.027f,A(tint,.61f));
        }
        glow.Disc(p,r*.61f,wWhite);
        if(tassel)glow.Beam(p-Y*r,p-Y*(r*1.97f)+X*(Sin(clock*2+p.z)*.081f),.057f,gold,.42f);
    }
    void PortCanvasView(V pier,int hand,int trim){
        V origin=pier+X*(hand*10.71f)-Z*(hand<0?5.76f:6.52f);
        V axis=Dir(hand*.254f),right=V.Cross(Y,axis);
        float scale=hand<0?1:.92f;
        V Sail(float u,float v,float depth=.244f){
            V profile=SailShape(u,v,depth);
            return origin+scale*(right*profile.x+Y*profile.y+axis*profile.z);
        }
        bool woven=_port.patchwork;
        Color baseTint=woven?wPanel:PortCanvas(trim);
        Color goldThread=woven?wWarm:PortThread(trim);
        int divisions=woven?12:14;
        for(int i=1;i<=divisions;i++){
            int piece=woven?PortCloth(1+(i-1)/2):trim;
            Color dye=woven?PortCanvas(piece):baseTint;
            float u=(1+(i-1)*14f/divisions)/16f,x=(1+i*14f/divisions)/16f;
            for(int j=1;j<11;j++){
                float v=j/12f,y=(j+1)/12f;
                var c=Color.Lerp(dye,wBlack,.04f*(i%2)+.21f*Sin(v*PI)+.07f*(hand+1));
                var rim=i==1||i==divisions||j==1||j==10;
                if(rim)c=Color.Lerp(c,wBlack,.45f);
                dark.Quad(Sail(u,v),Sail(x,v),Sail(x,y),Sail(u,y),A(c,.88f),A(c,.94f));
                if(woven&&i%2==0){
                    dark.Beam(Sail(x,v,.301f),Sail(x,y,.301f),.042f,PortThread(piece));
                    if(j==10)dark.Beam(Sail(x,y-.02f,.301f),Sail(u-14f/(16*divisions),y-.02f,.301f),.081f,PortThread(piece));
                }
            }
        }
        // The lower part of the curved sail folds behind its own silhouette
        // in the overhead camera. Keep the full badge on the upper canvas.
        V Polar(float angle,float r)=>Sail(.5f+Cos(angle)*r*.91f,.698f+Sin(angle)*r*.62f,.33f);
        V mid=Polar(0,0);
        int rays=woven?6:PortRays(trim);
        for(int i=0;i<rays;i++){
            float a=PI*.5f+2*PI*i/rays;
            V tip=Polar(a,.263f);
            dark.Quad(mid,Polar(a-.34f,.127f),tip,Polar(a+.34f,.127f),goldThread,Color.Lerp(goldThread,baseTint,.15f));
        }
        for(int i=0;i<42;i++){
            float a=i*2*PI/42,b=(i+1)*2*PI/42;
            dark.Beam(Polar(a,.297f),Polar(b,.297f),.046f,goldThread);
            if(woven||PortGold(trim))glow.Beam(Polar(a,.328f),Polar(b,.328f),.041f,A(goldThread,.65f));
        }
        dark.Disc(mid+Y*.04f,.27f,baseTint);
        glow.Disc(mid+Y*.08f,.155f,goldThread);
    }
    static V SailShape(float u,float v,float front)=>new((u-.5f)*(6.7f-v*.46f),
        2.48f+6.05f*v+Sin(PI*u)*.38f*(1-v),.1f-Sin(PI*v)*(1.21f+.46f*Sin(PI*u))-.047f*Cos(PI*16*u)-front);
}
