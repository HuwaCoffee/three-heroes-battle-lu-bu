using System.IO;
using UnityEngine;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // Appended to the full combat snapshot. Movement, hp and owned choices are sent
    // by Party. Never ask clients to roll their own rewards or resolve a kill.
    void WildWrite(BinaryWriter writer){
        var w=wild;
        void Point(V pt){writer.Write((short)Mathf.RoundToInt(pt.x*64));writer.Write((short)Mathf.RoundToInt(pt.z*64));}
        writer.Write((byte)w.phase);writer.Write((byte)w.guard);writer.Write(w.left);writer.Write(w.elapsed);
        writer.Write(w.ward);writer.Write(w.radius);w.mist.Write(writer);writer.Write(w.reveal);writer.Write(w.done);writer.Write(w.raids);writer.Write(w.towers);
        for(int i=0;i<3;i++){Point(w.pins[i]);writer.Write(w.ages[i]);}
        foreach(var p in w.drops)Point(p);
        foreach(var p in w.convoys)Point(p);
        w.history.Write(writer);
        for(int i=0;i<3;i++){
            var c=_fighters[i];if(c==null||c.wh==null){writer.Write(false);continue;}
            var a=c.wh;writer.Write(true);
            writer.Write((byte)a.level);writer.Write(a.xp);writer.Write((byte)a.pots);writer.Write((byte)a.maxPots);
            writer.Write((byte)a.spent);writer.Write((sbyte)a.source);writer.Write(a.taken);writer.Write(a.visited);
            writer.Write((byte)c._options.Count);foreach(int v in c._options)writer.Write((byte)v);
            writer.Write((byte)c._dropKind);
            writer.Write(c.hasteUntil);writer.Write(c.rageUntil);writer.Write(c.guardUntil);
            writer.Write(c.noticeT>0);
            if(c.noticeT>0){writer.Write(c.noticeT);writer.Write((byte)c.noticeColor);writer.Write(c.notice);}
        }
        // Append presentation state in the same slot order as the full foe snapshot.
        // 255 denotes a standard bearer, 254 a paymaster. 0..200 are 50 ms of vulnerability.
        foreach(var u in _hostiles)if(u!=null)
            writer.Write((byte)(u.wildBanner?255:u.paymaster?254:Mathf.Clamp(Mathf.CeilToInt(u.wildOpening*20),0,200)));
        PortWriteFrame(writer);DawnWrite(writer);
    }
    void WildRead(BinaryReader reader){
        V Point()=>new V(reader.ReadInt16()/64f,0,reader.ReadInt16()/64f);
        if(wild==null)WildBoot();
        var w=wild;int prev=w.phase;var prior=w.mist;bool known=w.reveal;
        w.phase=reader.ReadByte();w.guard=reader.ReadByte();w.left=reader.ReadSingle();w.elapsed=reader.ReadSingle();
        w.ward=reader.ReadSingle();w.radius=reader.ReadSingle();w.mist=MistFront.Read(reader,w.radius);w.reveal=reader.ReadBoolean();w.done=reader.ReadUInt32();w.raids=reader.ReadUInt32();w.towers=reader.ReadUInt32();
        if(w.phase>5||w.guard>=Isles.Length||!float.IsFinite(w.radius)||!float.IsFinite(w.left)||!float.IsFinite(w.elapsed))
            throw new InvalidDataException("雾钟半岛阶段无效");
        if(prev==w.phase&&w.daylight)MistBell(prior,w.mist,!known&&w.reveal);
        if(prev!=w.phase){
            if((w.phase&1)==1){wildPage=0;wildClick=0;pendingClick=null;if(_portOpen)ClosePort();}
            Music((w.phase&1)==1?"Pulse":"Watch");
        }
        for(int i=0;i<3;i++){w.pins[i]=Point();w.ages[i]=reader.ReadSingle();}
        for(int i=0;i<w.drops.Length;i++)w.drops[i]=Point();
        for(int i=0;i<w.convoys.Length;i++)w.convoys[i]=Point();
        w.history.Read(reader);WildRecordPath();
        for(int i=0;i<3;i++){
            if(!reader.ReadBoolean())continue;
            var c=_fighters[i];if(c==null)throw new InvalidDataException("缺失席位");
            c.wild=w;var a=c.wh??=new WildHero(c.role);
            a.level=reader.ReadByte();a.xp=reader.ReadInt32();a.pots=reader.ReadByte();a.maxPots=reader.ReadByte();
            a.spent=reader.ReadByte();a.source=reader.ReadSByte();a.taken=reader.ReadUInt64();a.visited=reader.ReadUInt64();
            int num=reader.ReadByte();if(a.level<1||a.level>15||num>3||a.source< -3||a.source>=35)throw new InvalidDataException();
            c._options.Clear();
            for(int j=0;j<num;j++){
                int n=reader.ReadByte();
                if(n>=catalog.Length+stats.Length)throw new InvalidDataException();
                c._options.Add(n);
            }
            c._dropKind=reader.ReadByte();if(c._dropKind>2)throw new InvalidDataException();
            c.hasteUntil=reader.ReadSingle();c.rageUntil=reader.ReadSingle();c.guardUntil=reader.ReadSingle();
            c._rewardOpen=a.source!=-1;
            c.noticeT=0;
            if(reader.ReadBoolean()){c.noticeT=reader.ReadSingle();c.noticeColor=reader.ReadByte();c.notice=reader.ReadString();}
            c.WildStats();
        }
        bool hasOpenings=reader.BaseStream.Position<reader.BaseStream.Length;
        foreach(var u in _hostiles)if(u!=null){
            int value=hasOpenings?reader.ReadByte():0;
            u.wildBanner=value==255;u.paymaster=value==254;
            u.wildOpening=u.wildLead&&value<=200?value*.05f:0;
        }
        PortReadFrame(reader);DawnRead(reader);
    }
}
