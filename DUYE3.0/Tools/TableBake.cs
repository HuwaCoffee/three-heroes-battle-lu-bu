#if COUNCIL
public sealed partial class SwordBake {
    public static void BakeTable(string dir){
        Directory.CreateDirectory(dir);
        const int views=19,firstYaw=27,step=7;
        var all=new Frame[views*5];
        // One renderer per role, keeping the knight's metal palette separate from costume dyes.
        Parallel.For(0,5,new ParallelOptions{MaxDegreeOfParallelism=3},id=>{
            var b=new SwordBake{dyes=Travellers[id]};
            for(int j=0;j<views;j++){
                int yaw=firstYaw+j*step;
                all[id*views+j]=id==0?b.Draw(0,yaw,-1):b.Traveller(id,yaw,0,0);
            }
        });
        Sheet(Path.Combine(dir,"Council"),all);
        using var data=new BinaryWriter(File.Create(Path.Combine(dir,"CouncilFrames.bytes")));
        data.Write(0x314C4254);data.Write(density);
        data.Write(views);data.Write(firstYaw);data.Write(step);
        foreach(var f in all)foreach(int v in new[]{f.x,f.y,f.w,f.h,f.ax,f.ay})data.Write(checked((short)v));
    }
}
#endif
