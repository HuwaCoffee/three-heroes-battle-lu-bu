using System.IO;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    readonly SwordCut[] fieldArt=new SwordCut[5];
    float sprintStride;
    void LoadFieldArt(){
        var data=Resources.Load<TextAsset>("Knight/FieldFrames");
        if(!data)throw new InvalidDataException("Missing FieldFrames.bytes");
        using var r=new BinaryReader(new MemoryStream(data.bytes));
        if(r.ReadInt32()!=0x31464644)throw new InvalidDataException("Unexpected field atlas version");
        float unit=1/r.ReadSingle();
        sprintStride=r.ReadSingle();
        for(int i=0;i<fieldArt.Length;i++){
            string id=r.ReadString();
            var tex=Resources.Load<Texture2D>("Knight/"+id);
            int stride=r.ReadInt32();
            if(!tex||stride!=(i<3?22:i==3?cuts[4].wind:28))throw new InvalidDataException("Bad field animation "+id);
            var keys=new SwordPose[stride*SwordDirections];
            for(int k=0;k<keys.Length;k++){
                int x=r.ReadInt16(),y=r.ReadInt16(),w=r.ReadInt16(),h=r.ReadInt16();
                if(w<=0||h<=0||x<0||y<0||x+w>tex.width||y+h>tex.height)
                    throw new InvalidDataException("Bad field atlas dimensions "+id);
                keys[k]=new SwordPose{
                    uv=new Rect((float)x/tex.width,(float)y/tex.height,(float)w/tex.width,(float)h/tex.height),
                    offset=new V(-r.ReadInt16(),-r.ReadInt16())*unit,size=new V(w,h)*unit,
                    grip=new V(r.ReadInt16(),r.ReadInt16())*unit
                };
            }
            fieldArt[i]=new SwordCut{sheet=tex,keys=keys,stride=stride};
        }
        if(sprintStride<=0||r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("Field frames are incomplete");
    }
    V FieldPose(int id,V p,V dir,int key,float factor,Color tint){
        var clip=fieldArt[id];
        var pose=clip.keys[Octant(dir)*clip.stride+key];
        Picture(clip.sheet,p+pose.offset*factor,pose.size.x*factor,pose.size.y*factor,pose.uv,tint);
        return p+pose.grip*factor;
    }

    // Connect the contact pose to the frame on which Combat.cs applies the hit.
    static int FordKey(Enemy e){
        if(e.watch.crash>0)return 13;
        if(e.wind>0){
            float t=1-e.wind/e.total;
            return t<.82f?1+RoundToInt(t/.82f*3):4+FloorToInt((t-.82f)/.18f*3);
        }
        if(e.charge>0)return 7;
        if(e.stun>0)return 13;
        if(e.rest>0)return 8+RoundToInt(4*Clamp01(1-e.rest/(e.type==2?.68f:.53f)));
        return e.watch.moving?14+(FloorToInt(e.watch.steps*4)&7):0;
    }
    void GuardPose(Enemy e,V p,Color tone){
        int key=e==tethered?13:FordKey(e);
        V dir=e.dir;
        if(key>=14&&e.watch.motion.sqrMagnitude>.001f)dir=e.watch.motion;
        int officer=Officer(e);
        V grip=officer<0?FieldPose(e.type,p,dir,key,e.type==2?1.06f:.95f,tone):
            PoseAt(CompanySheet(officer),p,Octant(dir),key,e.captain?1.32f:1.1f,tone);
        if(e.type==1&&e.wind>0)Glow(grip,26,26,A(Blue,1-e.wind/e.total));
    }

    void KnightPose(V p){
        if(action==KnightAction.Hook){
            float launch=Clamp01(actionTime/hookFlight);
            float pull=hookDuration>0?Clamp01((actionTime-hookFlight-HookBrace)/hookDuration):0;
            int key=RoundToInt(4*launch+7*pull);
            V hand=FieldPose(4,p,face,key,1,Color.white);
            V end=ScreenPos(hooked==null?anchor:hooked.p)-V.up*(hooked==null?3:49);
            V tip=V.Lerp(hand,end,launch);
            V dir=Unit(tip-hand,V.right),side=Turn(dir);
            Line(hand,tip,5,Ink);Line(hand,tip,2.6f,Gold);
            float distance=(tip-hand).magnitude;
            for(float t=5;t<distance;t+=13){
                V link=hand+dir*t;
                Line(link-side*3,link+side*3,3.6f,Ivory);
            }
            for(int k=-1;k<=1;k+=2){
                V prong=tip+side*(9*k)-dir*6;
                Line(tip-dir*14,prong,3.5f,Gold);Line(prong,tip+dir*3,3.5f,Ivory);
            }
            Glow(tip,22,22,A(Gold,.8f));
        }else{
            bool charging=action==KnightAction.Charge;
            float u=charging?Clamp01(actionTime/BlastFull):Clamp01(actionTime/BlastRecovery);
            int key=charging?12+RoundToInt(u*8):22+RoundToInt(u*5);
            V hand=FieldPose(4,p,face,key,1,Color.white);
            float heat=charging?u:1-u;
            Glow(hand,24+heat*48,24+heat*48,A(Red,.85f));
            Glow(hand,10+heat*21,10+heat*21,Gold);
            for(int i=0;i<6;i++){
                float t=Repeat(actionTime*2+i*.19f,1);
                Gem(hand+new V(Sin(i*7+t*5)*heat*21,-t*heat*53),2,5,A(Ivory,1-t));
            }
        }
    }
    void AimBlast(){
        V target=BlastCenter(),p=ScreenPos(target);
        float r=BlastRadius(ChargeFraction);
        DrawCharge(p,r);
        // Only draw the forward portion of the impact disc.
        float center=Angle(face),half=Acos(-Clamp(V.Distance(hero,target)/r,0,1));
        Arc(p,r,center-half,center+half,r,A(Coral,.12f));
        Arc(p,r,center-half,center+half,3,A(Gold,.77f));
        Arc(p,r-5,center-half,center-half+2*half*Clamp01(actionTime/BlastFull),6,Coral);
        Line(HeroScreen,p,2,Gold);
    }
    void FireBloom(V p,V dir,float size,float life){
        // A visible contact flash even on the first frozen impact frame.
        float r=size*(1-.48f*life*life);
        Color amber=Hex(0xff9c35);
        Glow(p,r*1.46f,r*1.13f,A(Red,.94f*life));
        Glow(p,r,r*.72f,A(amber,.86f*life));
        Circle(p,r,7*life,A(Gold,life));
        Circle(p,r*.87f,3*life,A(Ivory,life*.76f));
        for(int i=0;i<23;i++){
            float seed=Hash(i+81);
            V radial=Proj(Dir(i*2.4f));
            V root=p+radial*r*(.16f+seed*.72f);
            V tip=root+(Proj(dir)*14+radial*52-V.up*(24+94*Hash(i+11)))*life;
            V baseWidth=Turn(Unit(tip-root,V.right))*(8+seed*12)*life;
            Tri(root-baseWidth,root+baseWidth,tip,A(Coral,life*.63f));
            Tri(root-baseWidth*.54f,root+baseWidth*.54f,V.Lerp(root,tip,.74f),A(amber,life));
            Gem(tip+radial*(18+seed*42),1.5f*life,5*life,A(Gold,life));
        }
        Glow(p-V.up*26,r*.6f,r*.5f,A(Ivory,life*.89f));
    }
}
