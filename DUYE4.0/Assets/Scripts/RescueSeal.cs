using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    static readonly Color AidLilac=Ink(0xe1c5ff),AidViolet=Ink(0xb07bfb),AidWarm=Ink(0xffdb95);
    static string RescueStatus(Party.Body p)=>p.Rescue>0?"救援中":"待救援";

    // A segment represents a down tier, never a fixed number of hits. Read the
    // authoritative fraction so a host can change all three thresholds freely.
    static float LitAidSegments(int tier,float fraction)=>(tier+1)*(1-Clamp01(fraction));

    // Pin the symbol close to a crawling silhouette. Keep nearby allies' heads
    // visible and slide apart a pair who have crawled into the same position.
    bool AidAnchor(Party.Body p,out XY center)
    {
        XY anchor=Project(p.P+Y*1.8f);
        center=anchor-XY.up*41;
        if(_party.Expedition&&(Abs(anchor.x-cx)>=cx-102||Abs(anchor.y-cy)>=cy-121))return false;
        float ceiling=center.x<364||center.x>W-350?250:139;
        float ideal=center.y;
        foreach(var living in _party.Players){
            if(!living.Active||living.Hp<=0)continue;
            XY face=Project(living.P+Y*1.73f);
            // Blend continuously as a rescuer walks past the marker. Lifting
            // by a whole nameplate at a hard threshold made the seal jump.
            float dx=Abs(center.x-face.x);
            float clearance=_party.Expedition?56:44;
            float weight=1-SmoothStep(0,1,InverseLerp(clearance,clearance+32,dx));
            if(weight<=0)continue;
            weight*=SmoothStep(0,1,InverseLerp(-46,34,face.y-ideal));
            float top=Project(living.P+Y*2.56f).y-66;
            center.y=Min(center.y,Lerp(ideal,top,weight));
        }
        // A rescue just below the title or party list needs the pointer on top.
        if(ideal<ceiling)center.y=Project(p.P).y+78;
        else center.y=Max(ceiling,center.y);
        center.x=Clamp(center.x,44,W-44);
        center.y=Clamp(center.y,42,H-48);
        return true;
    }
    void RescueHints()
    {
        Party.Body first=null;
        XY a=default;
        foreach(var p in _party.Players){
            if(!p.CanRescue||!AidAnchor(p,out var b))continue;
            if(first==null){first=p;a=b;continue;}
            if((a-b).sqrMagnitude<74*74){
                float gap=.5f*Sqrt(Max(0,74*74-(a.y-b.y)*(a.y-b.y)));
                float x=Clamp((a.x+b.x)*.5f,45+gap,W-45-gap);
                float side=a.x<=b.x?-gap:gap;
                a.x=x+side;b.x=x-side;
            }
            DrawAidSeal(p,b);
        }
        if(first!=null)DrawAidSeal(first,a);
    }

    void DrawAidSeal(Party.Body p,XY c)
    {
        float fraction=_party.RescueFraction(p);
        float remaining=LitAidSegments(p.Tier,fraction);
        var actor=p.fighter;
        float t=actor.AidAge;
        float flash=Clamp01(1-t/.21f);
        float loss=flash>0?LitAidSegments(p.Tier,actor._aidBefore):remaining;
        float sweep=Lerp(remaining,Max(remaining,loss),SmoothStep(0,1,flash));
        float pulse=Sin(PI*Clamp01(t/.18f));
        // Three separate recessed arcs. The small gold afterimage shows the
        // part removed by this hit and fades independently of the game timer.
        const float turn=2*PI/3,gap=.155f,span=turn-gap;
        Color baseInk=Ink(0x120e1d);
        XY lead=Project(p.P)-c;
        WBegin();
        WGlow(c,40,A(Color.black,.85f));
        WArc(c,31.6f,1.6f,A(baseInk,.95f),A(baseInk,0),0,2*PI,72);
        WArc(c,30.3f,30.3f,A(Ink(0x211831),.95f),A(baseInk,.98f),0,2*PI,72);
        WArc(c,30.4f,1.6f,A(Ink(0xc9b3a2),.16f),A(Ink(0xc9b3a2),.82f),0,2*PI,72);
        WArc(c,29.1f,1.6f,Ink(0x0f0d16),0,2*PI,72);
        for(int i=0;i<3;i++){
            float start=-PI*.5f+i*turn+gap*.5f;
            float full=Clamp01(remaining-i),old=Clamp01(sweep-i);
            WArc(c,27.6f,7.7f,Ink(0x302942),Ink(0x524763),start,span,24);
            if(old>full+.001f)
                WArc(c,27.6f,7.7f,A(AidWarm,.2f+.76f*flash),start+span*full,span*(old-full),24);
            if(full>0){
                float arc=Max(.055f,full*span);
                WArc(c,28.6f,1.5f,Ink(0xd79eff),A(AidViolet,0),start,arc,24);
                WArc(c,27.6f,7.7f,Ink(0x8a4bcf),Ink(0xd79eff),start,arc,24);
                WArc(c,20,1.1f,A(AidViolet,0),Ink(0x8a4bcf),start,arc,24);
                WArc(c,26.7f,1.8f,A(AidLilac,.78f),start,arc,24);
                XY edge=WDir(start+arc);
                if(full<1)WEdge(c+edge*19.8f,c+edge*27.6f,1.9f,Color.Lerp(AidLilac,AidWarm,flash));
            }
        }
        WArc(c,18.1f,1,A(AidLilac,.24f));
        WGlow(c,18,A(AidViolet,.16f+flash*.32f));
        Color mark=Color.Lerp(Ink(0xfff3d2),AidWarm,flash);
        float length=9.6f+1.7f*pulse,width=5.4f+pulse*.7f;
        WEdge(c-XY.up*length,c+XY.up*length,width,mark);
        WEdge(c-XY.right*length,c+XY.right*length,width,mark);
        XY pointer=c+lead.normalized*32;
        WStar(pointer,5.1f,6.4f,baseInk);
        WStar(pointer,3.1f,4.3f,mark);
        GL.End();
    }
}
