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
    void SaveRig(BinaryWriter w,int id){
        exporting=true;dyes=Travellers[id];
        if(id==0)Draw(0,55,-1);else Traveller(id,55,0,0);
        foreach(P p in pivots)WritePoint(w,p);
        WritePoint(w,tip);
        w.Write(verts.Count);w.Write(indices.Count);
        foreach(var entry in verts.OrderBy(x=>x.Value)){
            var (point,normal,joint,swatch)=entry.Key;
            WritePoint(w,point);WritePoint(w,normal);w.Write(joint);
            w.Write(Palette[swatch]);w.Write(swatch);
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
