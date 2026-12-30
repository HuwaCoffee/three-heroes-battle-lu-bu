using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // The invitation/transport stays the same. Extras are length-tested tails:
    // older peers run with no relic instead of interpreting a profile as game state.
    const byte PortWire=0xA2;
    static Relic PortReadItem(BinaryReader r){
        byte value=r.ReadByte();
        if(value>6)throw new InvalidDataException("未知信物");
        return (Relic)value;
    }
    static bool PortTail(BinaryReader r)=>r.BaseStream.Position<r.BaseStream.Length;
    void PortReceiveLoadout(int seat,int pick,BinaryReader r){
        if(_party.Stage!=Party.Waiting||!PortTail(r))return;
        int hero=r.ReadByte();Relic item=PortReadItem(r);
        var p=_party.Players[seat];
        // Same rule as changing a hero. A delayed packet cannot change a locked
        // loadout, nor may a packet arriving in battle change any equipped item.
        if(!p.Active||p.Ready&&pick!=Party.ReadyOn)return;
        if(hero!=p.Kind){
            if(pick==Party.ReadyOn)p.Ready=false;
            return;
        }
        p.keepsake=item;
    }
    void PortWriteFrame(BinaryWriter w){
        w.Write(PortWire);
        for(int j=0;j<6;j++)w.Write((byte)wild.pairs[PortShrines[j]]);
        for(int i=0;i<3;i++){
            var t=_fighters[i]?.wh?.port;
            if(t==null)continue;
            w.Write((byte)t.held);w.Write((ushort)t.facts);w.Write(t.churches);
            w.Write(t.claims);
            w.Write((ushort)t.procs);w.Write((byte)((t.back?1:0)|(t.away?2:0)));
            w.Write((ushort)Clamp(RoundToInt((t.until-wild.elapsed)*1000),0,65535));
            w.Write((ushort)Clamp(RoundToInt((t.ready-wild.elapsed)*1000),0,65535));
            if(t.held==Relic.Lantern){
                w.Write(Coordinate(t.light.x,50));w.Write(Coordinate(t.light.z,50));
            }
            w.Write(t.impact);w.Write((short)t.picked);
        }
    }
    void PortReadFrame(BinaryReader r){
        if(!PortTail(r))return;
        byte version=r.ReadByte();
        if(version!=0xA1&&version!=PortWire)throw new InvalidDataException("信物版本不一致");
        wild.pairs??=new int[32];
        foreach(int i in PortShrines){
            int pair=r.ReadByte();
            if(i==pair||System.Array.IndexOf(PortShrines,pair)<0)throw new InvalidDataException("错误的潮路");
            wild.pairs[i]=pair;
        }
        foreach(int i in PortShrines)if(wild.pairs[wild.pairs[i]]!=i)throw new InvalidDataException("潮路未配对");
        for(int i=0;i<3;i++){
            var t=_fighters[i]?.wh?.port;
            if(t==null)continue;
            t.held=PortReadItem(r);t.facts=(PortFact)r.ReadUInt16();t.churches=r.ReadByte();
            t.claims=r.ReadUInt32();
            t.procs=r.ReadUInt16();byte form=r.ReadByte();
            if(form>3||t.churches>7||(int)t.facts>8191)throw new InvalidDataException("错误的远征记录");
            t.back=(form&1)!=0;t.away=(form&2)!=0;
            int window=r.ReadUInt16(),ready=r.ReadUInt16();
            t.until=window==0?0:wild.elapsed+window*.001f;
            t.ready=ready==0?0:wild.elapsed+ready*.001f;
            if(t.held==Relic.Lantern)t.light=new V(r.ReadInt16()*.02f,0,r.ReadInt16()*.02f);
            if(version==PortWire){
                t.impact=r.ReadSingle();t.picked=r.ReadInt16();
                if(!(t.impact>=0&&t.impact<1e8f)||t.picked< -1||t.picked>=catalog.Length)
                    throw new InvalidDataException("错误的信物记录");
            }
        }
    }
}
