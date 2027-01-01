using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;
using V=UnityEngine.Vector3;
public partial class Ash
{
    string DawnStateText(int row){
        var s=_dawn;
        switch(row){
            case 0:
                if(Art("q0"))return "长按续刀";
                if(Art("q3"))return s.stride>=DawnStride-.0001f?"环斩就绪":"蓄势 "+RoundToInt(100*s.stride/DawnStride)+"%";
                if(Art("q4"))return NextJump?"下刀跳劈":"第 "+(swordStep+1)+" 刀";
                if(Art("q1"))return (Gem(0,'n')+1)+(Art("q11")?" 道血刃":" 道剑气");
                if(s.holdUntil>0)return "藏锋 "+s.holdUntil.ToString("0.0");
                if(Drawing&&h.act==1||role==2&&h.act==2)return RoundToInt(100*Min(1,h.phase))+"%";
                if(Art("q2")&&h.act==1&&strikeIndex==0)return "蓄力 "+RoundToInt(100*Clamp01(h.phase/h.release))+"%";
                return role==1||Art("hq2")?"松手攻击":"可用";
            case 1:
                if(s.mark>0)return "收痕 "+s.mark.ToString("0.0");
                if(s.cast==1)return "架刀中";
                if(role==2&&(hammerState==1||hammerState==2))return "飞身接锤";
                foreach(var ring in zones)if(ring.type=="JS2")return "旋转 "+Max(0,ring.life-ring.age).ToString("0.0");
                return cd[1]<=0?"可用":cd[1].ToString("0.0")+" 秒";
            case 2:
                if(s.focus>0)return s.focus.ToString("0.0")+" 秒";
                if(high)return Max(0,highDuration-highAge).ToString("0.0")+" 秒";
                if(s.field>0)return s.field.ToString("0.0")+" 秒";
                if(s.cast==2)return "蓄力中";
                return spirit>=100?"满能量":FloorToInt(spirit)+" / 100";
            default:
                if(s.returnAt>0)return "折返 "+s.returnAt.ToString("0.0");
                return cd[3]<=0?"可用":cd[3].ToString("0.0")+" 秒";
        }
    }
    // Reward feedback belongs next to this player's counters. The host shares
    // its floating combat numbers with the party, while each wallet is private.
    struct GainGlow {
        int last;
        float began;
        bool seen;
        public float Read(int amount,float now){
            if(!seen||amount<last){seen=true;began=now-2;}
            else if(amount>last)began=now;
            last=amount;
            return Clamp01(1-(now-began)/.92f);
        }
    }
    GainGlow _purseGlow,_experienceGlow;
    void DawnHUD(){
        float top=_inRoom?214:106;
        if(!_dawnSchool&&!(_inRoom&&InCourt&&_courtMarket.rest)){
            float pulse=_purseGlow.Read(Gear.earned,clock);
            Fade(15,top,173,39,A(wBlack,.89f),A(wBlack,0));
            if(pulse>0){
                Fade(15,top,168,39,A(wWarm,.18f*pulse),A(wWarm,0));
                WBegin();WGlow(new XY(46,top+19),26+16*(1-pulse),A(wWarm,.42f*pulse),21);GL.End();
            }
            DawnIcon(151,29,top+1,35);WOneLine(Gear.cash+" C",71,top,102,38,20,Color.Lerp(wWarm,wWhite,pulse),1,true);
        }
        float left=cx-320,deck=H-105;
        WVeil(new XY(cx,H-47).x,H-47,426,124);
        for(int i=0;i<4;i++){
            float x=left+i*161;
            bool recast=i==1&&(_dawn.mark>0||role==2&&hammerState>0&&hammerState<3)||i==3&&_dawn.returnAt>0;
            float available=i==0?Art("q3")?_dawn.stride/DawnStride:1:i==2?spirit/100:1-cd[i]/Max(.01f,cap[i]);
            available=recast?1:Clamp01(available);
            Color c=recast?wWarm:DawnHues[i];
            WVeil(x+77,deck+45,115,84);
            Box(x,deck,155,81,A(DawnPanelDeep,.88f));
            Frame(x,deck,155,81,A(c,available>=1?.81f:.32f),1.25f);
            if(recast||i==2&&available>=1)Fade(x,deck,155,80,A(c,.29f+.07f*Sin(clock*5)),A(c,0),true);
            RelicItem(Gear.Row(i),x+4,deck+1,52,available<1&&i>0?.64f:1);
            WOneLine(Gear.Row(i).name,x+57,deck+5,91,30,17,wWhite,1,true);
            WOneLine(DawnStateText(i),x+57,deck+32,92,25,15,c,1);
            WOneLine(DawnKeys[i],x+7,deck+49,46,27,15,wSilver,0,true);
            WBegin();
            for(int k=0;k<4;k++){
                XY at=new XY(x+66+k*21,deck+66);int n=i*4+k;
                bool open=k<Gear.open[i];
                WStar(at,open?5:3,open?5:3,!open?wEdge:Gear.socket[n]==0?DawnMuted:Gear.lit[n]?DawnTint(Token(Gear.socket[n])):DawnNo);
                if(open&&Gear.socket[n]==0)WStar(at,3,3,wBlack);
            }
            GL.End();
            Box(x,deck+79,155,3,wSlate);Box(x,deck+79,155*available,3,c);
        }
        foreach(int shop in DawnLocations){
            if(!DawnOpen(shop))continue;
            var at=DawnSite(shop);float d=Dist(at,h.p);
            if(d>21)continue;
            XY p=Project(at+Y*3.51f+Z*.81f);
            if(p.y<151||p.y>H-160||p.x<87||p.x>W-87)continue;
            Box(p.x-71,p.y-16,142,35,A(wBlack,.91f));
            Frame(p.x-71,p.y-16,142,35,A(warmDawn,.61f),1);
            DawnIcon(156,p.x-67,p.y-13,29);
            WOneLine(InCourt?"铸庭行商":shop==0?"渡口行商":shop>=32?"守夜行商":"武器商人",p.x-34,p.y-15,96,32,17,wWarm,0,true);
        }
        DawnStone nearest=DawnNearest();
        if(nearest==null)return;
        var a=Token(nearest.item);
        var tint=DawnTint(a);
        var v=Project(nearest.at+Y*1.88f);
        WBegin();WStar(v,9,11,tint);WStar(v,5,7,wBlack);GL.End();
        float y=H-331,x0=cx-265;
        if(InCourt&&_courtMarket.rest){
            y=H-310;
            // A dropped stone can land directly in front of its donor. Keep its mesh
            // and the interaction prompt legible, including in 16:10 and 4:3.
            var gem=Project(nearest.at+Y*.6f);
            if(gem.y>y-44&&gem.y<y+152&&Abs(gem.x-cx)<318)x0=gem.x>=cx?31:W-561;
        }
        WPaper(x0,y,530,104,tint);
        RelicItem(a,x0+11,y+16,69,1,a.Core);
        WOneLine(a.name,x0+90,y+6,205,34,22,tint,1,true);
        int underfoot=DawnNearbyStones();
        WOneLine((underfoot>1?"X 切换 "+underfoot+" 件    ":_inRoom?"P"+(nearest.owner+1)+" 放下    ":"")+"F  拾取",x0+293,y+6,216,34,17,wWarm,2);
        string label=a.Core?a.play:a.Universal?a.tag:a.tag+"  ·  "+a.desc;
        DawnText(label,x0+90,y+36,421,60,16,wSilver);
    }
    static readonly Color warmDawn=Ink(0xf2ca84);
}
