using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    // The host sends a compact team history. Each client retains its own path,
    // sampled by distance, with gaps at forced regroup and late join.
    sealed class WildHistory {
        public readonly List<V>[] paths={new(),new()};
        public readonly List<(byte key,ushort time)> clears=new();
        public void Mark(int phase,int site,float elapsed,bool vigil){
            int key=(phase>=2?64:0)+(vigil?32:0)+site;
            clears.Add(((byte)key,(ushort)Clamp(FloorToInt(elapsed),0,65535)));
        }
        public void Write(BinaryWriter output){
            output.Write((byte)clears.Count);
            foreach(var entry in clears){output.Write(entry.key);output.Write(entry.time);}
        }
        public void Read(BinaryReader input){
            int count=input.ReadByte();if(count>34)throw new InvalidDataException("足迹记录数异常");
            clears.Clear();
            for(int i=0;i<count;i++)clears.Add((input.ReadByte(),input.ReadUInt16()));
        }
    }
    bool _reviewTrail;
    int _trailDay;
    void WildRecordPath(){
        if(h==null||wild.phase>2||wild.phase==1||h.p.z>290)return;
        var path=wild.history.paths[wild.phase/2];
        if(path.Count<4096&&(path.Count==0||(path[path.Count-1]-h.p).sqrMagnitude>9))
            path.Add(h.p);
    }
    void WildTrailReport(){
        Box(0,0,W,H,A(wBlack,.96f));
        float left=cx-661,top=cy-330,width=825,height=660;
        float x=left+width+48,span=450;
        _wScale=height/480;
        _wOrigin=new XY(left+width*.5f,cy);
        WPaper(left-12,top-12,width+24,height+24,wEdge);
        Box(left,top,width,height,Ink(0x0f2233));
        WTerrain();WRoads(null);
        Frame(left,top,width,height,wEdge,1.2f);
        T("远征足迹",x,top-26,span,54,34,wWhite,0,true);
        if(Btn("第一日",x,top+46,211,_trailDay==0,45))_trailDay=0;
        if(wild.phase>=2){
            if(Btn("第二日",x+234,top+46,211,_trailDay==1,45))_trailDay=1;
        }else T("第二日",x+234,top+46,211,45,21,wSoft);
        Color ink=_trailDay==0?wWarm:wGlow;
        var path=wild.history.paths[_trailDay];
        WBegin();
        for(int i=1;i<path.Count;i++){
            if((path[i]-path[i-1]).sqrMagnitude>22*22)continue;
            XY a=WLand(path[i-1]),b=WLand(path[i]);
            WEdge(a,b,6,A(wBlack,.76f));WEdge(a,b,3.4f,ink);
        }
        for(int i=0;i<Isles.Length;i++){
            XY at=WLand(Isles[i].p);
            WArc(at,10,10,wPanel);
            WSiteIcon(at,Isles[i].type,6,A(wSoft,.8f));
        }
        GL.End();
        int count=0,guard=-1,total=0;
        foreach(var record in wild.history.clears)
            if((record.key>>6)==_trailDay&&(record.key&32)==0)total++;
        foreach(var record in wild.history.clears){
            if((record.key>>6)!=_trailDay)continue;
            int id=record.key&31;
            if((record.key&32)!=0){guard=id;continue;}
            var p=WLand(Isles[id].p);
            bool doubleColumn=total>12;
            float row=doubleColumn?30:Min(44,360f/Max(1,total));
            float xx=x+(doubleColumn?count%2*231:4),yy=top+163+(doubleColumn?count/2:count)*row;
            float ww=doubleColumn?213:434;
            bool hover=Hot(xx,yy,ww,row)||Hot(p.x-16,p.y-16,32,32);
            if(hover)Box(xx,yy,ww,row,A(ink,.14f));
            WBegin();
            if(hover)WGlow(p,48,A(ink,.75f));
            WArc(p,15,15,wBlack);WArc(p,15,hover?3:1.8f,ink);GL.End();
            string number=(++count).ToString("00");
            T(number,p.x-18,p.y-14,36,28,16,ink,0,true);
            string label=Isles[id].name+(_trailDay==1&&IsRaid(id)?" · 反攻":"");
            WOneLine(number+"   "+label,xx+6,yy,ww-76,row,doubleColumn?16:18,hover?ink:wSilver,1,true);
            if(!doubleColumn){
                var type=Isles[id].type;
                WBegin();WSiteIcon(new XY(xx+218,yy+row*.5f),type,7,WSiteTint(type));GL.End();
                T(WType(type),xx+239,yy,90,row,16,wSoft,1);
            }
            T(WTime(record.time),xx+ww-67,yy,61,row,doubleColumn?15:17,hover?ink:wSoft,2);
        }
        if(guard<0&&wild.phase/2==_trailDay&&wild.reveal)guard=wild.guard;
        if(guard>=0){
            XY p=WLand(Isles[guard].p);
            WBegin();WGlow(p,38,A(ink,.42f));WArc(p,15,2,ink);
            WStar(p,5,18,ink);WStar(p,14,4,ink);GL.End();
            T(Isles[guard].name,p.x-76,p.y+15,152,24,16,wWhite,0,true);
        }
        if(count==0)T("本日尚未攻克据点",x,top+205,span,40,20,wSoft);
        T("队伍攻克顺序    ·    "+count+" 处",x,top+108,span,33,19,ink);
        Ornament(x+span*.5f,top+150,span-10,wEdge);
        Ornament(x+span*.5f,top+539,span-10,wEdge);
        T("守夜地    "+(guard>=0?Isles[guard].name:"待揭晓"),x,top+550,span,35,20,ink);
        T("实线为个人路线，编号为队伍攻克顺序",left,top+height+21,width,34,17,wSilver);
        if(Btn("返回结算",x+98,top+611,254,true))_reviewTrail=false;
    }
}
