using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using V=UnityEngine.Vector2;
using P=UnityEngine.Vector3;
using M=UnityEngine.Matrix4x4;
using Q=UnityEngine.Quaternion;
using static UnityEngine.Mathf;

public partial class Dusk {
    // This camera has its own depth buffer and no scene layers. Only the command buffer's
    // fixed scenery and the five rigged figures can appear in the round-table shot.
    sealed class HallStage {
        public const float Radius=246;
        const float Focal=970,Pitch=.376f;
        const int Width=900,Height=720;
        public const float Center=398;
        public readonly Camera camera;
        public readonly RenderTexture target;
        readonly CommandBuffer commands;
        readonly Mesh room,lights;
        readonly Material hall;
        public readonly Guest[] figures=new Guest[5];
        public P radial,right,up,forward,eye;
        public int selected;
        public static P Radial(float a)=>new P(Sin(a),0,-Cos(a));
        public static P Anchor(int i)=>Radial(i*PI*.4f)*Radius;
        static P ReadPoint(BinaryReader r)=>new P(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
        public HallStage(){
            var shader=Resources.Load<Shader>("Chamber");
            var data=Resources.Load<TextAsset>("CouncilRig");
            var plate=Resources.Load<Texture2D>("RoundHall");
            if(!shader||!shader.isSupported||!data||!plate)throw new InvalidDataException("Missing round table resources");
            hall=new Material(shader){mainTexture=plate};
            room=HallGeometry.Build(out lights);
            using(var r=new BinaryReader(new MemoryStream(data.bytes))){
                if(r.ReadInt32()!=0x31474952||r.ReadInt32()!=figures.Length)throw new InvalidDataException("Invalid rig header");
                for(int i=0;i<figures.Length;i++)figures[i]=new Guest(i,r,hall);
                if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("Rig size mismatch");
            }
            var go=new GameObject("Council · orbit"){hideFlags=HideFlags.HideAndDontSave};
            camera=go.AddComponent<Camera>();camera.enabled=false;
            camera.nearClipPlane=15;camera.farClipPlane=2400;camera.cullingMask=0;
            camera.allowHDR=false;camera.allowMSAA=true;camera.useOcclusionCulling=false;
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Hex(0x151d2d);
            target=new RenderTexture(1350,1080,24,RenderTextureFormat.ARGB32){antiAliasing=2,filterMode=FilterMode.Bilinear};
            target.Create();camera.targetTexture=target;camera.aspect=Width/(float)Height;
            camera.fieldOfView=2*Atan(Height*.5f/Focal)*Rad2Deg;
            commands=new CommandBuffer{name="Council meshes"};
            camera.AddCommandBuffer(CameraEvent.AfterEverything,commands);
            commands.DrawMesh(room,M.identity,hall,0,0);
            foreach(var g in figures)commands.DrawMesh(g.body,g.root,g.skin,0,2);
            foreach(var g in figures)commands.DrawMesh(g.body,g.root,g.skin,0,0);
            commands.DrawMesh(lights,M.identity,hall,0,1);
        }
        public void Aim(float orbit,float close,float inspect){
            radial=Radial(orbit*PI*.4f);
            right=new P(-radial.z,0,radial.x);
            float slope=Lerp(Pitch+.071f*(1-close),.183f,inspect),flat=Sqrt(1-slope*slope);
            up=P.up*flat-radial*slope;
            forward=-radial*flat-P.up*slope;
            eye=P.up*Lerp(Lerp(26,4,close),22,inspect)-forward*Lerp(Lerp(947,812,close),601,inspect);
            camera.transform.SetPositionAndRotation(eye,Q.LookRotation(forward,up));
        }
        public V ScreenPoint(P p){
            P d=p-eye;
            return new V(Center,Height*.5f)+new V(P.Dot(d,right),-P.Dot(d,up))*(Focal/P.Dot(d,forward));
        }
        public void Draw(float t,int chosen,int hover,float turn){
            selected=chosen;
            hall.SetVector("_Radial",radial);hall.SetFloat("_Clock",t);
            hall.SetVector("_Focus",Anchor(chosen));hall.SetVector("_Hot",hover>=0?Anchor(hover):new P(5000,0,0));
            foreach(var g in figures)g.Animate(t,chosen==g.id,hover==g.id,g.id==chosen?turn:0);
            camera.Render();
        }
        public void Release(){
            camera.RemoveCommandBuffer(CameraEvent.AfterEverything,commands);
            commands.Release();camera.targetTexture=null;
            target.Release();Destroy(target);Destroy(camera.gameObject);Destroy(room);Destroy(lights);Destroy(hall);
            foreach(var g in figures){Destroy(g.skin);Destroy(g.body);}
        }
        public sealed class Guest {
            public readonly Mesh body;
            public readonly Material skin;
            public readonly int id;
            public readonly M root;
            public readonly P[] pivot=new P[9];
            public readonly M[] pose=new M[9];
            readonly P tip;
            public P ToolTip=>root.MultiplyPoint3x4(pose[7].MultiplyPoint3x4(tip));
            public P FreeHand=>root.MultiplyPoint3x4(pose[6].MultiplyPoint3x4(pivot[8]));
            public float Light {get;private set;}
            public Guest(int index,BinaryReader r,Material material){
                id=index;
                root=M.TRS(Anchor(id),Q.Euler(0,-72*id-28,0),P.one);
                skin=new Material(material);
                for(int j=0;j<pivot.Length;j++)pivot[j]=ReadPoint(r);
                tip=ReadPoint(r);
                int count=r.ReadInt32(),n=r.ReadInt32();
                if(count<100||count>160000||n<3||n>720000||n%3!=0)throw new InvalidDataException("Invalid character mesh");
                var verts=new P[count];var normals=new P[count];var colors=new Color32[count];var tags=new V[count];
                for(int j=0;j<count;j++){
                    verts[j]=ReadPoint(r);normals[j]=ReadPoint(r);
                    int joint=r.ReadByte(),rgb=r.ReadInt32(),kind=r.ReadByte();
                    if(joint>=pivot.Length)throw new InvalidDataException("Unknown rig bone");
                    tags[j]=new V(joint,kind);colors[j]=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
                }
                int[] triangles=new int[n];
                for(int j=0;j<n;j++){
                    triangles[j]=r.ReadInt32();
                    if((uint)triangles[j]>=count)throw new InvalidDataException("Invalid triangle");
                }
                body=new Mesh{name=roles[id],indexFormat=count>65535?IndexFormat.UInt32:IndexFormat.UInt16,vertices=verts,normals=normals,colors32=colors,uv=tags,triangles=triangles};
                body.UploadMeshData(true);
            }
            static M About(P p,Q q)=>M.TRS(p-q*p,q,P.one);
            void Joint(int joint,int parent,float pitch,float yaw,float roll){
                pose[joint]=pose[parent]*About(pivot[joint],Q.Euler(pitch,yaw,roll));
            }
            static float Beat(float t,float center,float width)=>1-Smooth(Abs(t-center)/width);
            // Solve the two sleeves against the brow or an imaginary orb. Preserve both
            // lengths, bending the elbow outwards and down to avoid the breastplate.
            void ReachLeft(P goal,float weight){
                P a=pivot[5],elbow=pivot[6],hand=pivot[8];
                float arm=P.Distance(a,elbow),forearm=P.Distance(elbow,hand);
                P end=P.Lerp(hand,goal,weight);
                float d=Clamp(P.Distance(a,end),Abs(arm-forearm)+.01f,arm+forearm-.01f);
                P dir=(end-a).normalized;
                float x=(arm*arm-forearm*forearm+d*d)/(2*d);
                P bend=P.ProjectOnPlane(new P(1,-.72f,.24f),dir).normalized;
                P mid=a+dir*x+bend*Sqrt(Max(0,arm*arm-x*x));
                Q upper=Q.FromToRotation(elbow-a,mid-a);
                Q lower=Q.FromToRotation(hand-elbow,a+dir*d-mid);
                pose[5]=pose[1]*About(a,upper);
                pose[6]=pose[1]*M.TRS(mid-lower*elbow,lower,P.one);
            }
            // All rotations use the baked shoulder, elbow, wrist and neck. Neither boot
            // inherits the upper body's breathing, and each held item follows its grip.
            public void Animate(float now,bool active,bool hot,float yaw=0){
                float t=Repeat(now*(id==1?.276f:id==3?.235f:.203f)+id*.137f,1);
                float breath=Sin(t*PI*4),look=Sin(t*PI*2),gesture=Beat(t,.45f,.34f);
                float turn=Beat(t,.58f,.22f),level=.85f+.15f*breath;
                pose[0]=M.identity;
                Joint(1,0,-1.4f*breath,2.7f*look,0);
                Joint(2,1,2*breath,7*look,0);
                Joint(3,1,2*breath,0,0);Joint(4,3,2*look,0,0);
                Joint(5,1,-2*breath,0,0);Joint(6,5,2*look,0,0);
                Joint(8,1,3*breath,5*look,0);
                switch((Job)id){
                    case Job.Knight: // Raise the sword, inspect the edge, lower it.
                        Joint(1,0,-2*breath,look*3+9*gesture,0);
                        Joint(2,1,-7*gesture,look*9-9*gesture,0);
                        Joint(3,1,10*gesture,-6*gesture,1);
                        Joint(4,3,16*gesture,0,-8*gesture);
                        Joint(5,1,-7*gesture,0,0);Joint(6,5,5*gesture,0,0);
                        Joint(7,4,-1*gesture+3*look,40+5*gesture+8*turn,11+15*turn);
                        Joint(8,1,4*breath,4*look,0);
                        break;
                    case Job.Bard: // The instrument is supported by the left hand and chest.
                        float stroke=Sin(18*PI*t)*gesture;
                        Joint(2,1,-8*gesture+2*breath,6*look,7*look);
                        Joint(3,1,2*stroke,0,0);
                        Joint(4,3,16*stroke,0,-8*stroke);
                        pose[5]=pose[6]=pose[7]=pose[1];
                        break;
                    case Job.Mage: // Gather light with the free hand, lift the staff.
                        Joint(2,1,12*turn,-13*gesture,-3*look);
                        Joint(3,1,12*gesture,0,4*look);
                        Joint(4,3,7*gesture,0,0);Joint(7,4,-16*gesture,4*look,21+5*look);
                        ReachLeft(pivot[5]+new P(10,7,-32),.23f+.77f*gesture);
                        Light=gesture;
                        break;
                    case Job.Rogue: // Crouch and glance aside while reversing the blade.
                        float check=Beat(t,.42f,.18f);
                        Joint(1,0,-7*gesture-breath,11*look,2*look);
                        Joint(2,1,5*gesture,28*check-15*turn,0);
                        Joint(3,1,13*gesture,-18*check,0);Joint(4,3,14*turn,9*look,0);
                        Joint(5,1,-13*gesture,0,0);Joint(6,5,10*gesture,0,0);
                        Joint(7,4,31*check-16*turn,0,121*turn);
                        break;
                    default: // Shade the visor and scan the horizon, blade held low.
                        Joint(2,1,5*gesture,23*look,0);
                        ReachLeft(pivot[2]+new P(7+look*6,18,-19),gesture);
                        Joint(3,1,-6*gesture,0,0);Joint(4,3,2*breath,0,0);
                        Joint(7,4,-18*gesture-19,9*look-9,0);
                        break;
                }
                if(yaw!=0){
                    M spin=M.Rotate(Q.AngleAxis(yaw,P.up));
                    for(int j=0;j<pose.Length;j++)pose[j]=spin*pose[j];
                }
                skin.SetMatrixArray("_Pose",pose);skin.SetFloat("_Lit",active?1:hot?.8f:.49f);
                skin.SetFloat("_Clock",now);
                skin.SetFloat("_Charge",id==2?gesture*level:0);
            }
        }
    }
}
