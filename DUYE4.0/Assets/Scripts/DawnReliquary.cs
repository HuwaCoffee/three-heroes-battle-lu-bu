using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    // The same muted, engraved frame and lighting are used for goods, the
    // merchant's receipt, slots, the player's pouch and the smithing preview.
    static readonly Color RelicInk=Ink(0x0b0c0f),RelicDeep=Ink(0x141517),RelicText=Ink(0xede5d3),
        RelicAsh=Ink(0xb6b2a8),RelicSteel=Ink(0x807c70),RelicLine=Ink(0x72634e),RelicBrass=Ink(0xd4b784),
        RelicFire=Ink(0xf2bb7b),RelicRed=Ink(0xe49a83),RelicLight=Ink(0xffe3ad),RelicBlue=Ink(0xb9d7df);
    static readonly Color[] RelicRank={Ink(0xa89d88),Ink(0xd5d2c8),Ink(0x97c4df),Ink(0xffb361)};
    static Color GemColor(int grade)=>RelicRank[Clamp(grade,0,3)];
    static readonly string[] RelicTier={"","雾白","寒月","烬金"};
    static readonly string[] GemPictures={"art24","art28","art29","art26","","art30"};
    static Texture2D _relics;
    static string ItemCat(DawnItem a)=>a==null?"":a.Tool?"锻具":a.Core?DawnLines[a.slot]+"核心":a.Universal?"通用宝石":Token(a.parent).name+"专属";
    static Color RelicTint(DawnItem a)=>a==null?RelicAsh:a.Universal?GemColor(a.rank):a.Tool?RelicBrass:a.Core?RelicText:Ink(0xe4b4a2);
    void RelicSprite(int i,float x,float y,float w,float ht,float opacity=1,bool shadow=false){
        if(!_relics)_relics=Resources.Load<Texture2D>("DawnRelics");
        if(!_relics)return;
        float u=(418*(i%3)+3)/1254f;
        float start=i<3?1:i<6?419:831,end=i<3?416:i<6?829:1253;
        float v=1-end/1254f,dh=(end-start)/1254f;
        if(shadow)RectTex(x+2,y+Max(2,w*.047f),w,ht,A(Color.black,.88f*opacity),_relics,u,v,412/1254f,dh);
        RectTex(x,y,w,ht,A(Color.white,opacity),_relics,u,v,412/1254f,dh);
    }
    void RelicGlyph(int icon,float x,float y,float size,float opacity=1){
        if(icon>187){RelicSprite(icon-185,x,y,size,size,opacity,true);return;}
        int rank=(icon-170)%3,what=(icon-170)/3;
        RelicSprite(rank,x,y,size,size,opacity,true);
        var p=new XY(x+.5f*size,y+.48f*size);
        WBegin();WGlow(p,.34f*size,A(Color.black,opacity*.76f),22);GL.End();
        if(what==4){
            Inscription(20,p.x-size*.335f,p.y-size*.235f,size*.67f,size*.47f,opacity);
        }else ForgePicture(GemPictures[what],p.x-size*.266f,p.y-size*.266f,size*.532f,size*.532f,opacity);
    }
    void RelicItem(DawnItem a,float x,float y,float size,float alpha=1,bool paper=false){
        if(a==null)return;
        if(a.Tool||a.Universal){DawnIcon(a.icon,x,y,size,alpha);return;}
        if(a.Core){
            if(paper){
                RelicSprite(5,x-size*.05f,y-size*.05f,size*1.1f,size*1.1f,alpha,true);
                float f=size*.38f;var p=new XY(x+size*.74f,y+size*.758f);
                WBegin();WArc(p,f*.57f,f*.57f,A(Ink(0x241912),alpha),0,PI*2,18);
                WArc(p,f*.58f,Max(1,.01f*size),A(RelicBrass,alpha),0,PI*2,18);GL.End();
                MoveIllustration(a.id,p.x-f*.5f,p.y-f*.5f,f,f,alpha);
            }else MoveIllustration(a.id,x,y,size,size,alpha);
            return;
        }
        RelicSprite(6,x,y,size,size,alpha,true);
        CharmIllustration(a,x+.17f*size,y+.181f*size,size*.665f,alpha);
    }
    void RuneLine(float x,float y,float length,Color tone,float opacity=.85f){
        float center=x+length*.5f;
        Fade(x,y,length*.5f,1,A(tone,0),A(tone,opacity));
        Fade(center,y,length*.5f,1,A(tone,opacity),A(tone,0));
        WBegin();WStar(new XY(center,y+.5f),4,4,A(tone,opacity));GL.End();
    }
    void Etch(float x,float y,float w,float ht,Color edge,float alpha=.88f,bool selected=false){
        Fade(x,y,w,ht,A(selected?Ink(0x42382c):Ink(0x181a1c),alpha),A(RelicInk,alpha),true);
        Frame(x,y,w,ht,A(edge,selected?.95f:.48f),1);
        WBegin();
        for(int j=0;j<4;j++){
            var p=new XY(x+((j&1)==0?2:w-2),y+(j<2?2:ht-2));
            XY side=XY.right*((j&1)==0?1:-1),down=XY.up*(j<2?1:-1);
            var c=A(edge,selected?1:.72f);
            WEdge(p,p+side*Min(40,w*.26f),1.9f,c,0);
            WEdge(p,p+down*Min(28,ht*.32f),1.9f,c,0);
            WStar(p+side*3+down*3,1.42f,1.42f,c);
        }
        GL.End();
    }
    bool RuneButton(string label,float x,float y,float w,float ht,bool focus=false,bool allowed=true,int size=19){
        bool hot=allowed&&Hot(x,y,w,ht);
        if(hot||focus){
            Fade(x,y,w,ht,A(RelicInk,.61f),A(focus?Ink(0x61503a):Ink(0x494236),.92f),true);
            Fade(x,y+ht*.56f,w,ht*.44f,A(RelicInk,0),A(RelicInk,.58f),true);
            Box(x+5,y,w-10,1,A(hot?RelicLight:RelicBrass,.69f));
            RuneLine(x,y+ht-1,w,hot?RelicLight:RelicBrass);
            WBegin();WStar(new XY(x+3,y+ht/2),2.6f,5,RelicBrass);WStar(new XY(x+w-3,y+ht/2),2.6f,5,RelicBrass);GL.End();
        }else{
            Box(x,y,w,ht,A(RelicInk,.54f));Box(x+5,y+ht-1,w-10,1,A(RelicSteel,allowed?.56f:.19f));
        }
        ForgeText(label,x+9,y-1,w-18,ht,size,!allowed?RelicSteel:hot?RelicLight:focus?RelicLight:RelicText,0,.55f);
        return Tap(hot);
    }
    void EmberFlecks(XY p,float w,float ht,float progress,Color hue,int count=12){
        for(int i=0;i<count;i++){
            float f=Repeat(progress*(.27f+.098f*(i%4))+i*.273f,1);
            XY v=p+new XY(w*(Repeat(i*.441f,.98f)-.48f)+Sin(f*5+i*73)*6,-ht*f);
            Color a=A(hue,Sin(f*PI)*(.32f+.16f*(i%4)));
            WGlow(v,4.5f,A(a,a.a*.35f),8);
            WEdge(v,v+new XY(.2f,i%3+1.75f),1.6f,a,.28f);
        }
    }

    static Texture2D _relicVows;
    void VowIcon(int n,float x,float y,float size,float alpha=1){
        if(!_relicVows)_relicVows=Resources.Load<Texture2D>("DawnVows");
        if(!_relicVows||n<0||n>11)return;
        int col=n%4,row=n/4;
        float top=row==0?1:row==1?346:col==3?681:697;
        float bottom=row==0?343:row==1?(col==3?679:696):1066;
        float u=(col*362+2)/1448f,v=1-bottom/1086f;
        float w=358/1448f,ht=(bottom-top)/1086f;
        float height=(bottom-top)/358*size;y+=(size-height)*.5f;
        RectTex(x+1,y+2,size,height,A(Color.black,alpha*.72f),_relicVows,u,v,w,ht);
        RectTex(x,y,size,height,A(Color.white,alpha),_relicVows,u,v,w,ht);
    }

}
