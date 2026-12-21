#if COUNCIL_RIG
// Capture the same triangles used by the 8-view baker, before camera projection.
// Joint ids: boots, trunk, head, right arm and forearm, left arm and forearm, gear, mantle.
public sealed partial class SwordBake {
    readonly P[] pivots=new P[9];
    byte part;
    bool exporting;
    readonly Dictionary<(P,P,byte,byte),int> verts=new Dictionary<(P,P,byte,byte),int>();
    readonly List<int> indices=new List<int>();
    void Part(int id,P position){part=(byte)id;pivots[id]=position;}
    void Record(P a,P na,P b,P nb,P c,P nc,byte m){
        if(Cross(b-a,c-a).LengthSquared()<.0000001f)return;
        void Add(P p,P normal){
            var key=(p,N(normal),part,m);
            if(!verts.TryGetValue(key,out int index)){index=verts.Count;verts.Add(key,index);}
            indices.Add(index);
        }
        Add(a,na);Add(b,nb);Add(c,nc);
    }
    static void WritePoint(BinaryWriter file,P p){file.Write(-p.Y);file.Write(p.Z);file.Write(-p.X);}
    // Multi-direction depth integration in the bind pose. The visibility value is baked into
    // the dye, so there is no screen-space occlusion pass for any of the five runtime guests.
    float[] Visibility(){
        const int directions=32,grid=576;
        int count=verts.Count;
        P[] verts3=new P[count],norms=new P[count],uvz=new P[count];
        foreach(var pair in verts){verts3[pair.Value]=pair.Key.Item1-Z*72;norms[pair.Value]=pair.Key.Item2;}
        float[] z=new float[grid*grid],sum=new float[count],light=new float[count];
        for(int j=0;j<directions;j++){
            P dir=Dir(137.508f*j,Asin(1-(2*j+1f)/directions)/deg);
            P x=Normal(dir,Z),y=Normal(x,dir);
            Array.Fill(z,float.NegativeInfinity);
            for(int i=0;i<count;i++){
                P p=verts3[i];uvz[i]=new P(grid/2+P.Dot(p,x)*1.72f,grid/2+P.Dot(p,y)*1.72f,P.Dot(p,dir));
            }
            for(int i=0;i<indices.Count;i+=3){
                P a=uvz[indices[i]],b=uvz[indices[i+1]],c=uvz[indices[i+2]];
                int left=(int)Min(a.X,Min(b.X,c.X)),top=(int)Min(a.Y,Min(b.Y,c.Y));
                int right=(int)Max(a.X,Max(b.X,c.X)),bottom=(int)Max(a.Y,Max(b.Y,c.Y));
                b-=a;c-=a;
                float area=b.X*c.Y-b.Y*c.X;
                if(Abs(area)<.0001f)continue;
                for(int v=MaxInt(0,top);v<=bottom&&v<grid;v++)for(int u=MaxInt(0,left);u<=right&&u<grid;u++){
                    float h=u+.5f-a.X,k=v+.5f-a.Y;
                    float m=(c.Y*h-c.X*k)/area,n=(b.X*k-b.Y*h)/area;
                    if(m>=0&&n>=0&&m+n<=1)z[u+v*grid]=Max(z[u+v*grid],a.Z+b.Z*m+c.Z*n);
                }
            }
            for(int i=0;i<count;i++){
                P p=uvz[i];int u=(int)p.X,v=(int)p.Y;
                if(u<0||v<0||u>=grid||v>=grid)continue;
                float weight=Max(.025f,P.Dot(norms[i],dir))*(.83f+dir.Z*.31f);
                float gap=z[u+v*grid]-p.Z;
                float shadow=gap>1.15f?(.29f+.71f*Exp(-gap*.035f)):0;
                sum[i]+=weight;light[i]+=weight*(1-shadow);
            }
        }
        for(int i=0;i<count;i++)light[i]=.39f+.65f*Sat(light[i]/Max(sum[i],.0001f));
        return light;
    }
    static int MaxInt(int a,int b)=>a>b?a:b;
    void SaveRig(BinaryWriter w,int id){
        exporting=true;dyes=Travellers[id];
        if(id==0)Draw(0,55,-1);else Traveller(id,55,0,0);
        foreach(P p in pivots)WritePoint(w,p);
        WritePoint(w,tip);
        w.Write(verts.Count);w.Write(indices.Count);
        float[] cavity=Visibility();
        foreach(var entry in verts.OrderBy(x=>x.Value)){
            var (point,normal,joint,swatch)=entry.Key;
            WritePoint(w,point);WritePoint(w,normal);w.Write(joint);
            P rgb=Col(Tint(swatch))*(swatch==Edge||swatch==Azure?1:cavity[entry.Value]);
            w.Write((Byte(rgb.X)<<16)|(Byte(rgb.Y)<<8)|Byte(rgb.Z));w.Write(swatch);
        }
        foreach(int i in indices)w.Write(i);
        Console.WriteLine("Role "+id+" vertices "+verts.Count+" triangles "+indices.Count/3);
    }
    public static void BakeRig(string path){
        using var w=new BinaryWriter(File.Create(path));w.Write(0x31474952);w.Write(5);
        for(int id=0;id<5;id++)new SwordBake().SaveRig(w,id);
    }
}
#endif
