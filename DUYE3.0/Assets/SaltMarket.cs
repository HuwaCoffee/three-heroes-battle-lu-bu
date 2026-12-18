using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    const int Wagon=18,Stockade=19,Warehouse=20,Stall=21;
    Texture2D saltMarket;
    V market;
    // Tight pixel bounds in the unscaled atlas. The four objects have different footprints.
    static readonly Rect[] marketArt={
        new Rect(34,169,585,346),new Rect(762,6,392,611),
        new Rect(11,620,609,614),new Rect(638,743,605,438)
    };
    void BuildMarket(V p){
        market=p;
        void Add(int x,int y,int art,float h,int w=0,int d=0)=>PlaceArt(p+new V(x,y),art,h,w,d);
        // Centre lane remains open, with a short way around each end of the two screens.
        Add(-245,-43,Wagon,152,82,32);
        Add(224,45,Stockade,293,36,107);
        Add(-407,-262,Warehouse,348,118,62);
        Add(-20,-367,3,296,93,40);
        Add(-582,65,15,187,66,28);
        Add(476,-190,Stall,198,64,38);
        Add(-744,-300,9,378);Add(738,-321,9,384);
        Add(664,301,9,316);Add(-686,394,9,283);
        Add(-348,388,16,176);Add(365,365,16,165);
        Add(-100,-235,17,113);Add(-343,408,17,101);Add(380,380,17,97);
        Add(665,-77,17,115);Add(-619,115,17,104);
        for(int i=0;i<26;i++){
            int bank=(i%2==0?1:-1);
            Add(bank*(602+(int)(Hash(i+572)*209)),365+i*10,12,52+Hash(i)*64);
        }
    }
    void MarketFloor(){
        if(Final||Abs(cam.x-market.x)>1950||Abs(cam.y-market.y)>2370)return;
        // Fine salt spills cluster at the hubs and at the open end of the loading bay.
        for(int j=0;j<128;j++){
            V anchor=j<62?new V(-265,51):new V(237,181);
            float u=Hash(j*13+539),r=Hash(j*7+2);
            V pt=ScreenPos(market+anchor+new V((u-.5f)*208,(r-.35f)*72));
            float z=.75f+Hash(j+861)*2.7f;
            Gem(pt+V.up*1.2f,z,z*.64f,A(Black,.14f));
            Gem(pt,z,z*.64f,A(Ivory,.41f));
        }
    }
    void MarketModel(Landmark l,V p,Color tint){
        Rect rect=marketArt[l.art-Wagon];
        float h=l.size,w=h*rect.width/rect.height;
        float baseY=l.art==Stockade?98:l.art==Wagon?54:l.art==Warehouse?70:43;
        V bottom=p+V.up*baseY;
        float FadeNear(V at){
            // Fade only when a silhouette overlaps the obstacle from the far side.
            float dx=Abs(at.x-bottom.x)-w*.5f;
            float dy=bottom.y-at.y;
            return 1-Smooth((30-dx)/42)*Smooth((dy-8)/46)*Smooth((h+65-dy)/58);
        }
        float opacity=FadeNear(HeroScreen);
        foreach(var e in crowd)if(e.p.y<=l.p.y)opacity=Min(opacity,FadeNear(ScreenPos(e.p)));
        opacity=Lerp(.26f,1,opacity);
        Picture(saltMarket,bottom-new V(w*.5f,h),w,h,
            new Rect(rect.x/1254,rect.y/1254,rect.width/1254,rect.height/1254),A(tint,opacity));
        if(l.art==Wagon||l.art==Stall){
            float flicker=.26f+.055f*Sin(visual*6+l.p.x);
            V wick=bottom+new V(w*(l.art==Wagon?.175f:-.451f),-h*(l.art==Wagon?.72f:.54f));
            Glow(wick,46,54,A(Hex(0xffad38),opacity*flicker));
            if(l.art==Stall)Glow(wick+V.right*w*.901f,44,51,A(Hex(0xffaf44),opacity*flicker));
        }
    }
}
