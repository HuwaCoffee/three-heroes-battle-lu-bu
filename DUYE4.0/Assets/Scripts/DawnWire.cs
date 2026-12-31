using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // The host sends complete loadouts. Placement, prices, compatibility, payment, cooldowns
    // and the removal of a particular stone are never decided by the joining client.
    void DawnWrite(BinaryWriter w){
        void Point(V p){w.Write(Coordinate(p.x,64));w.Write(Coordinate(p.z,64));}
        void Delay(float t)=>w.Write((ushort)Clamp(CeilToInt(t*1000),0,65535));
        w.Write((byte)0xD4);w.Write(Market.seed);
        w.Write((byte)Market.stones.Count);
        foreach(var s in Market.stones){
            w.Write(s.serial);w.Write(s.item);w.Write(s.owner);Point(s.at);Point(s.from);Delay(Market.elapsed-s.born);
        }
        foreach(var e in _hostiles)if(e!=null)w.Write((byte)Clamp(CeilToInt((e.dawnWound-Market.elapsed)*50),0,255));
        for(int i=0;i<3;i++){
            var c=_fighters[i];if(c?.wh==null)continue;
            var t=c.Gear;
            w.Write((ushort)t.cash);w.Write((ushort)t.earned);w.Write((ushort)t.paid);w.Write((ushort)t.stamp);w.Write(t.mold);
            w.Write(t.wish);w.Write(t.wishRow);
            w.Write(t.cores);w.Write(t.open);w.Write(t.socket);
            for(int j=1;j<=DB.items.Length;j++)if(t.pack[j]>0){w.Write((byte)j);w.Write(t.pack[j]);}
            w.Write((byte)0);
            w.Write((byte)t.sold.Count);foreach(ushort k in t.sold)w.Write(k);
            var a=c._dawn;
            w.Write(c.cap[3]);w.Write((byte)a.cast);Delay(a.castAge);Delay(a.castMax);
            Delay(a.stride);Delay(a.holdUntil);Delay(a.mark);Delay(a.field);Delay(a.returnAt);Delay(a.frost);Delay(a.focus);
            Delay(a.fissure);Delay(a.repeat);Delay(a.quick);Delay(a.wardLeft);w.Write(a.ward);
            if(a.mark>0){Point(a.markAt);Point(a.markDir);w.Write((byte)a.block);}
            if(a.field>0)Point(a.fieldAt);
            if(a.returnAt>0)Point(a.dashStart);
            if(a.frost>0){Point(a.frostA);Point(a.frostB);}
            if(a.fissure>0){Point(a.crack);Point(a.crackDir);}
            if(a.repeat>0)Point(a.epicenter);
            w.Write(c.DawnBusy);
        }
    }
    bool _dawnRemoteBusy;
    void DawnRead(BinaryReader r){
        V Point()=>new V(r.ReadInt16()/64f,0,r.ReadInt16()/64f);
        float Delay()=>r.ReadUInt16()*.001f;
        byte Item(bool empty=false){
            byte n=r.ReadByte();if((!empty&&n==0)||n>DB.items.Length)throw new InvalidDataException("物品编号无效");return n;
        }
        if(r.ReadByte()!=0xD4)throw new InvalidDataException("配装版本不一致");
        Market.seed=r.ReadInt32();
        int count=r.ReadByte();if(count>DawnGroundMax)throw new InvalidDataException("地面物品数量异常");
        for(int j=0;j<count;j++){
            if(j==Market.stones.Count)Market.stones.Add(new DawnStone());
            var s=Market.stones[j];s.serial=r.ReadUInt16();s.item=Item();s.owner=r.ReadByte();
            if(s.owner>=3||Token(s.item).Tool||Token(s.item).Archived)throw new InvalidDataException("物品所属玩家异常");
            s.at=Point();s.from=Point();s.born=Market.elapsed-Delay();
        }
        if(Market.stones.Count>count)Market.stones.RemoveRange(count,Market.stones.Count-count);
        foreach(var e in _hostiles)if(e!=null)e.dawnWound=Market.elapsed+.02f*r.ReadByte();
        for(int i=0;i<3;i++){
            var c=_fighters[i];if(c?.wh==null)continue;
            var t=c.Gear;t.cash=r.ReadUInt16();t.earned=r.ReadUInt16();t.paid=r.ReadUInt16();t.stamp=r.ReadUInt16();t.mold=r.ReadBoolean();
            t.wish=Item(true);t.wishRow=r.ReadByte();if(t.wishRow>3)throw new InvalidDataException("心愿行无效");
            bool changed=t.active.Count==0;
            for(int j=0;j<4;j++){
                var key=Item();var item=Token(key);
                if(!item.Core||item.Archived||item.hero!=c.role||item.slot!=j)throw new InvalidDataException("核心槽无效");
                changed|=t.cores[j]!=key;t.cores[j]=key;
            }
            for(int j=0;j<4;j++){
                int n=r.ReadByte();if(n<1||n>4)throw new InvalidDataException("开槽数量异常");
                changed|=t.open[j]!=n;t.open[j]=(byte)n;
            }
            for(int j=0;j<16;j++){
                var key=Item(true);if(key!=0&&(Token(key).Core||Token(key).Tool||Token(key).Archived||j%4>=t.open[j/4]))throw new InvalidDataException("宝石槽无效");
                changed|=key!=t.socket[j];t.socket[j]=key;
            }
            int prev=0;
            for(byte id=Item(true);id!=0;id=Item(true)){
                int qty=r.ReadByte();
                if(id<prev)throw new InvalidDataException("背包顺序错误");
                if(c==this&&qty>t.pack[id]&&Token(id).price>0)_dawnIncoming=id;
                Array.Clear(t.pack,prev,id-prev);t.pack[id]=(byte)qty;prev=id+1;
            }
            Array.Clear(t.pack,prev,t.pack.Length-prev);
            t.sold.Clear();for(int j=r.ReadByte();j>0;j--)t.sold.Add(r.ReadUInt16());
            if(changed)c.DawnRefit(false,true);
            var a=c._dawn;
            c.cap[3]=r.ReadSingle();a.cast=r.ReadByte();a.castAge=Delay();a.castMax=Delay();
            a.stride=Delay();a.holdUntil=Delay();a.mark=Delay();a.field=Delay();a.returnAt=Delay();a.frost=Delay();a.focus=Delay();
            a.fissure=Delay();a.repeat=Delay();a.quick=Delay();a.wardLeft=Delay();a.ward=r.ReadSingle();
            if(a.mark>0){a.markAt=Point();a.markDir=Point().normalized;a.block=r.ReadByte();}
            if(a.field>0)a.fieldAt=Point();
            if(a.returnAt>0)a.dashStart=Point();
            if(a.frost>0){a.frostA=Point();a.frostB=Point();}
            if(a.fissure>0){a.crack=Point();a.crackDir=Point().normalized;}
            if(a.repeat>0)a.epicenter=Point();
            c._dawnRemoteBusy=r.ReadBoolean();
        }
    }
}
