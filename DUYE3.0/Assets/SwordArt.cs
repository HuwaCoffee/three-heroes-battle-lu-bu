using System.IO;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk
{
    // World-space heading is clockwise from east, as in Dir(). No mirroring:
    // left and right cuts keep the sword in the same hand at every view angle.
    const int SwordDirections=8;
    struct SwordPose {
        public Rect uv;
        public V offset,size,tip,grip;
    }
    sealed class SwordCut {
        public Texture2D sheet;
        public SwordPose[] keys;
        public int wind,sweep,returning,stride;
        public int Last=>wind+sweep+returning;
    }
    readonly SwordCut[] cuts=new SwordCut[5];
    int lastSword=-1,lastDirection=-1;
    static int Octant(V direction)=>RoundToInt(Angle(direction)*(4/PI))&7;

    void LoadSword(){
        var index=Resources.Load<TextAsset>("Knight/SwordFrames");
        if(!index)throw new InvalidDataException("Missing sword frame index");
        using var reader=new BinaryReader(new MemoryStream(index.bytes));
        if(reader.ReadInt32()!=0x31535744)throw new InvalidDataException("Sword frame version");
        float scale=1/reader.ReadSingle();
        for(int i=0;i<cuts.Length;i++){
            var clip=new SwordCut{
                sheet=Resources.Load<Texture2D>("Knight/Sword"+i),
                wind=reader.ReadInt32(),sweep=reader.ReadInt32(),returning=reader.ReadInt32(),stride=reader.ReadInt32()
            };
            if(!clip.sheet||clip.wind<=0||clip.sweep<=0||clip.returning<=0||
               clip.stride<=clip.Last||clip.stride>256)
                throw new InvalidDataException("Invalid sword sheet "+i);
            int width=clip.sheet.width,height=clip.sheet.height;
            clip.keys=new SwordPose[clip.stride*SwordDirections];
            for(int j=0;j<clip.keys.Length;j++){
                int x=reader.ReadInt16(),y=reader.ReadInt16(),w=reader.ReadInt16(),h=reader.ReadInt16();
                if(w<=0||h<=0||x<0||y<0||x+w>width||y+h>height)
                    throw new InvalidDataException("Unexpected sword sheet size "+i);
                clip.keys[j]=new SwordPose{
                    uv=new Rect((float)x/width,(float)y/height,(float)w/width,(float)h/height),
                    offset=new V(-reader.ReadInt16(),-reader.ReadInt16())*scale,
                    size=new V(w,h)*scale,
                    tip=new V(reader.ReadInt16(),reader.ReadInt16())*scale,
                    grip=new V(reader.ReadInt16(),reader.ReadInt16())*scale
                };
            }
            cuts[i]=clip;
        }
        if(reader.BaseStream.Position!=reader.BaseStream.Length)throw new InvalidDataException("Trailing sword keys");
    }
    // Use the combat clock. Hit-stop holds this sample. Faster weapons advance both
    // animation and damage at the same rate, with no independent animation timer.
    float SwordSample(int a,float time) {
        var c=cuts[a];
        if(time<starts[a])return c.wind*Clamp01(time/starts[a]);
        float dt=time-starts[a];
        if(dt<sweeps[a])return c.wind+c.sweep*dt/sweeps[a];
        return c.wind+c.sweep+c.returning*Clamp01((dt-sweeps[a])/(ends[a]-starts[a]-sweeps[a]));
    }
    void FinishSword(int a){
        lastSword=a;
        lastDirection=Octant(face);
    }
    void DrawSwordPose(V p,int a,int direction,int key){
        var clip=cuts[a];
        var f=clip.keys[direction*clip.stride+key];
        Picture(clip.sheet,p+f.offset,f.size.x,f.size.y,f.uv,Color.white);
    }
    void SwordGuard(V p) {
        // If the player moved since the swing, never snap back to its old direction.
        if(lastSword>=0&&lastDirection>=0&&comboWindow>0){
            var clip=cuts[lastSword];
            int relax=clip.stride-1-clip.Last;
            float u=Clamp01((.19f-comboWindow)/.18f);
            DrawSwordPose(p,lastSword,lastDirection,clip.Last+RoundToInt(relax*u));
        }else DrawSwordPose(p,0,Octant(face),0);
    }
    void SwordAttack(V p,int a) {
        var clip=cuts[a];
        int direction=Octant(face);
        float sample=SwordSample(a,attackTime);
        int key=Clamp(RoundToInt(sample),0,clip.Last);
        float u=Clamp01((attackTime-starts[a])/sweeps[a]);
        float fade=1-Clamp01((attackTime-starts[a]-sweeps[a])/(ends[a]-starts[a]-sweeps[a]));
        if(u>0&&fade>0){
            Color tint=a==2?Gold:a==3?Mint:Ivory;
            int row=direction*clip.stride;
            int head=Min(key,clip.wind+clip.sweep);
            // Ribbon follows the *baked* blade, including foreshortening. Draw behind
            // the silhouette so the hands and leading foot stay visible.
            int tail=Max(clip.wind,head-CeilToInt(clip.sweep*.48f));
            for(int j=head;j>tail;j--){
                SwordPose s=clip.keys[row+j],e=clip.keys[row+j-1];
                float opacity=(j-tail)/(float)(head-tail)*fade*fade*FriendlyAlpha(p,Range(a));
                V x=p+s.tip,y=p+e.tip;
                Quad(x,y,p+V.Lerp(e.grip,e.tip,.48f),p+V.Lerp(s.grip,s.tip,.48f),A(tint,opacity*.28f));
                Line(x,y,a==2?3.4f:2.2f,A(Ivory,.88f*opacity));
            }
            // Only this translucent outer arc expands with the range relic.
            float radius=Range(a),span=.54f;
            V hub=p-V.up*35;
            if(glass){
                float headAngle=ArcAt(a,u),sweepAngle=headAngle-ArcAt(a,Max(0,u-span));
                GlassPass(1);
                Curl(hub,radius*.985f,headAngle,sweepAngle,0,0,a>=2?33:21,attackTime,
                     Burning?HotAmber:a==3?Mint:Gold,fade*FriendlyAlpha(hub,radius)*strikeLight*(a>=2?.97f:.69f),0);
                GlassPass(-1);
            }else for(int i=0;i<18;i++){
                float q=i/18f,prev=u-span*q;
                if(prev<=0)break;
                float from=ArcAt(a,prev),to=ArcAt(a,Max(0,prev-span/18));
                float opacity=(1-q)*fade*fade*FriendlyAlpha(hub,radius);
                Arc(hub,radius,from,to,(a>=2?24:15)*(1-q),A(tint,.16f*opacity),Y,2);
                Arc(hub,radius,from,to,3*(1-q),A(tint,.43f*opacity),Y,2);
            }
        }
        DrawSwordPose(p,a,direction,key);
    }
}
