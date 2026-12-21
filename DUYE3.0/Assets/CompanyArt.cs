using System.IO;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    // The baker writes officers, then three animation sheets per traveller and one for companions.
    const int FirstTraveller=9,Companions=21;
    static int Costume(Job role)=>FirstTraveller+((int)role-1)*3;
    readonly SwordCut[] company=new SwordCut[Companions+1];
    readonly string[] companyNames=new string[Companions+1];
    void LoadCompany(){
        var data=Resources.Load<TextAsset>("Company/CompanyFrames");
        if(!data)throw new InvalidDataException("Missing CompanyFrames.bytes");
        using var r=new BinaryReader(new MemoryStream(data.bytes));
        if(r.ReadInt32()!=0x31435244)throw new InvalidDataException("Unexpected company atlas version");
        float scale=1/r.ReadSingle();
        for(int i=0;i<company.Length;i++){
            companyNames[i]=r.ReadString();
            int stride=r.ReadInt32();
            int expected=i<FirstTraveller?22:i==Companions?18:((i-FirstTraveller)%3) switch{0=>46,1=>56,_=>22};
            if(stride!=expected)throw new InvalidDataException("Bad pose count "+companyNames[i]);
            var keys=new SwordPose[stride*SwordDirections];
            for(int j=0;j<keys.Length;j++){
                int x=r.ReadInt16(),y=r.ReadInt16(),w=r.ReadInt16(),h=r.ReadInt16();
                keys[j]=new SwordPose{
                    uv=new Rect(x,y,w,h),size=new V(w,h)*scale,
                    offset=new V(-r.ReadInt16(),-r.ReadInt16())*scale,
                    tip=new V(r.ReadInt16(),r.ReadInt16())*scale,
                    grip=new V(r.ReadInt16(),r.ReadInt16())*scale
                };
            }
            company[i]=new SwordCut{keys=keys,stride=stride};
        }
        if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("Trailing company frames");
    }
    // Resolve pixel coordinates once, only for combatants that actually appear.
    SwordCut CompanySheet(int id){
        SwordCut clip=company[id];
        if(clip.sheet)return clip;
        var tex=Resources.Load<Texture2D>("Company/"+companyNames[id]);
        if(!tex)throw new InvalidDataException("Missing "+companyNames[id]);
        float w=tex.width,h=tex.height;
        for(int i=0;i<clip.keys.Length;i++){
            var r=clip.keys[i].uv;
            if(r.x<0||r.y<0||r.width<=0||r.height<=0||r.xMax>w||r.yMax>h)
                throw new InvalidDataException("Invalid sheet dimensions "+companyNames[id]);
            clip.keys[i].uv=new Rect(r.x/w,r.y/h,r.width/w,r.height/h);
        }
        clip.sheet=tex;
        return clip;
    }
    V PoseAt(SwordCut clip,V p,int view,int key,float size,Color tint){
        var f=clip.keys[view*clip.stride+key];
        Picture(clip.sheet,p+f.offset*size,f.size.x*size,f.size.y*size,f.uv,tint);
        return p+f.grip*size;
    }
    static int Officer(Enemy e){
        if(e.roadElite)return e.type;
        if(e.site==null)return -1;
        if(e.site.type==Forge&&e.captain)return 3;
        if(e.site.type!=Keep||!e.objective)return -1;
        if(!e.captain)return e.type;
        return e.site.key switch{
            "L1"=>4,"L2"=>5,"L3"=>6,"L4"=>7,"L5"=>8,
            _=>throw new InvalidDataException("Missing lord "+e.site.key)
        };
    }
    static float EnemyHeight(Enemy e)=>e.boss?(e.type>=5?189:164):e.captain?139:Officer(e)>=0?113:e.type==2?103:87;
    void TravellerPose(V p){
        int id=Costume(job),view=Octant(face);
        if(dash>0||dashLanded&&atkBuf>0){DashPose(p,dashDir,DashProgress,Color.white);return;}
        if(action!=KnightAction.Free){
            bool art=action==KnightAction.Ultimate;
            float t=Clamp01(actionTime/roleDuration);
            if(!art&&job==Job.Hunter){DashPose(p,face,t,Color.white);return;}
            if(art&&job==Job.Rogue){
                p-=V.up*(Sin(PI*t)*91);
                Line(p,ScreenPos(artPoint),1,A(Mint,.55f));
            }
            if(art&&job==Job.Bard)t=Repeat(actionTime*2,1);
            int index=art?10+RoundToInt(11*t):RoundToInt(9*t);
            V hand=PoseAt(CompanySheet(id+2),p,view,index,1,Color.white);
            Glow(hand,30,30,A(RoleColor,.7f));
            return;
        }
        if(attack>=0){
            int a=attack;
            float t=attackTime-starts[a];
            float sample=t<0?3*attackTime/starts[a]:t<sweeps[a]?3+6*t/sweeps[a]:
                9+4*Clamp01((t-sweeps[a])/(ends[a]-starts[a]-sweeps[a]));
            int key=RoundToInt(sample);
            var clip=CompanySheet(id+1);
            int first=view*clip.stride+14*a;
            if(job==Job.Rogue||job==Job.Hunter){
                for(int i=Min(key,9);i>Max(3,key-4);i--){
                    var x=clip.keys[first+i];var y=clip.keys[first+i-1];
                    float f=(i-key+4)*.25f;
                    Quad(p+x.tip,p+y.tip,p+V.Lerp(y.grip,y.tip,.35f),p+V.Lerp(x.grip,x.tip,.35f),A(RoleColor,.46f*f));
                    Line(p+x.tip,p+y.tip,3,A(Ivory,.86f*f));
                }
            }
            PoseAt(clip,p,view,a*14+key,1,Color.white);
            if(job==Job.Mage||job==Job.Bard)Glow(p+clip.keys[first+key].tip,29,29,A(RoleColor,.7f));
            return;
        }
        int k=0;
        if(recoil>0)k=41+RoundToInt(4*Clamp01(1-recoil/.18f));
        else if(walking){k=(Sprinting?17:1)+(RoundToInt(gait*2)&15);view=Octant(strideFacing);}
        PoseAt(CompanySheet(id),p,view,k,1,Color.white);
    }
    void RoleGround(){
        if(CanReturn){
            V p=ScreenPos(shadowOrigin);
            Circle(p,34,2,RoleColor);Arc(p,40,0,2*PI*shadowWindow/1.65f,3,Ivory);
            PoseAt(CompanySheet(Costume(job)),p,Octant(face),0,1,A(RoleColor,.35f));
        }
        if(job==Job.Bard&&attack>=0&&attackTime<starts[attack]){
            float a=Angle(face),span=SongHalfAngle(attack);
            Arc(HeroScreen,Range(attack),a-span,a+span,3,A(fullCircle?Gold:RoleColor,.72f));
        }
        if(Concert||inspired>0){
            V at=HeroScreen;
            float r=Concert?315:57;
            Circle(at,r,2,A(Gold,.68f));
            for(int i=0;i<3;i++){
                float t=Repeat(elapsed*1.1f+i/3f,1);
                Circle(at,r*(Concert?1-t:t),4,A(RoleColor,Sin(t*PI)*.79f));
                float angle=i*2*PI/3+elapsed*2;
                Arc(at,r-8,angle,angle+.9f,4,Gold);
            }
        }
        if(job==Job.Rogue&&action==KnightAction.Ultimate)Circle(ScreenPos(artPoint),90,2,RoleColor);
        if(fieldTime>0&&glass)Rune(ScreenPos(fieldAt));
        else if(fieldTime>0){
            V at=ScreenPos(fieldAt);Color c=ElementColor(fieldKind);
            Oval(at,118,118*Y,A(c,.13f),42);
            Circle(at,118,3,c);Circle(at,107,1.4f,c);
            for(int i=0;i<6;i++){
                float a=elapsed+i*PI/3;
                V point=at+Proj(Dir(a))*107;
                Line(point,at+Proj(Dir(a+PI*2/3))*107,2,A(c,.66f));
                Gem(point,5,9,Ivory);
            }
        }
        if(summonTime>0){
            V p=ScreenPos(summonAt);
            if(summonKind==2){
                Color c=ElementColor(2);
                Oval(p,110,110*Y,A(c,.34f),42);Circle(p,110,3,c);
                for(int i=1;i<=16;i++){
                    V b=p+Proj(Dir(i*2.4f))*Hash(i)*93;
                    float t=Repeat(elapsed*.7f+Hash(i*9),1);
                    Oval(b-V.up*(t*42),6,6,A(c,1-t));
                }
            }else{
                Oval(p,28,9,A(Black,.59f));
                Glow(p-V.up*28,62,62,A(ElementColor(summonKind),.49f));
                PoseAt(CompanySheet(Companions),p,1,summonKind*8+(FloorToInt(elapsed*12)&7),1,Color.white);
                if(summonKind==0){
                    Box(p.x-24,p.y+9,48,4,Black);Box(p.x-24,p.y+9,48*summonHp/55,4,Blue);
                }
            }
        }
        foreach(var t in snares){
            V p=ScreenPos(t.at);
            bool armed=t.life<=24.8f;
            Circle(p,52,2,armed?Gold:Steel);
            Arc(p,48,0,2*PI*t.life/25,2,Coral);
            PoseAt(CompanySheet(Companions),p,0,armed?17:16,1,Color.white);
        }
    }
}
