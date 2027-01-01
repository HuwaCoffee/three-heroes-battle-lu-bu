using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;
using V=UnityEngine.Vector3;

public partial class Ash
{
    int _dawnShop=-1,_dawnRow,_dawnTab,_dawnShelf,_dawnPage,_dawnSelected,_dawnSlot=-1,_dawnInspect=-1;
    int _dawnStamp;
    int _dawnPendingInspect=-1,_dawnPendingCode;
    float _dawnRemovalAt;
    string _dawnNews="";
    float _dawnNewsEnd;
    static Texture2D _dawnAtlas;
    readonly List<int> _dawnGoods=new();
    static readonly Color[] DawnHues={Ink(0xffba6c),Ink(0x77cdff),Ink(0xd1a4ff),Ink(0x9ee4ac)};
    static readonly Color DawnPanelBase=Ink(0x0b151c),DawnPanelDeep=Ink(0x081217),DawnPanelEdge=Ink(0x395463),
        DawnMuted=Ink(0x9cb2bb),DawnActive=Ink(0x63e6d3),DawnNo=Ink(0xff9a84),DawnBlock=Ink(0x162b36);
    static Color DawnTint(DawnItem item)=>item==null?wEdge:item.Tool?RelicBrass:item.Universal?GemColor(item.rank):!item.Core?DawnRed:DawnHues[item.slot];
    static readonly string[] DawnTabs={"试装","装配","锻体","图鉴","方案"};
    static readonly string[] DawnShelves={"核心","专属","通用","锻具"};
    static readonly int[] DawnStats={0,1,2,3,5,6,7,8,9,10,12};
    bool DawnLocked=>_inRoom&&_link!=null&&!_link.Host?_dawnRemoteBusy:DawnBusy;
    void DawnIcon(int icon,float x,float y,float size,float dim=1){
        if(icon==156){VowIcon(11,x,y,size,dim);return;}
        if(icon==151){RelicSprite(7,x,y,size,size,dim,true);return;}
        if(icon>=138&&icon<=150){
            int s=System.Array.IndexOf(DawnStats,icon-138);
            if(s>=0){VowIcon(s,x,y,size,dim);return;}
        }
        if(icon>=170&&icon<=189){RelicGlyph(icon,x,y,size,dim);return;}
        if(icon==160||icon==161){
            var accent=icon==160?DawnHues[0]:DawnHues[3];
            var center=new XY(x+size*.5f,y+size*.5f);
            WBegin();WArc(center,size*.46f,size*.46f,A(accent,.29f*dim),DawnPanelDeep,0,2*PI,28);
            WArc(center,size*.46f,Max(1,size*.028f),A(accent,.86f*dim),0,2*PI,28);
            WArc(center,size*.41f,1,A(accent,.33f*dim),0,2*PI,28);GL.End();
            ForgePicture(icon==160?"art5":"art9",x+size*.025f,y,size*.95f,size,dim);
            return;
        }
        if(!_dawnAtlas)_dawnAtlas=Resources.Load<Texture2D>("DawnSigils");
        if(!_dawnAtlas||icon<0)return;
        RectTex(x,y,size,size,new Color(dim,dim,dim,1),_dawnAtlas,(icon%16)/16f,1-(icon/16+1)/16f,1/16f,1/16f);
    }
    void DawnResetView(){
        DropComparison();StallReset();_purseGlow=_experienceGlow=default;
        _dawnStage=_dawnSchool?2:0;_dawnFor=-1;_dawnShop=-1;_dawnRow=_dawnPage=_dawnTab=_dawnShelf=_dawnSelected=0;_dawnSlot=_dawnInspect=-1;
        _dawnPendingInspect=-1;_dawnNews="";_dawnNewsEnd=0;_dawnStamp=0;_dawnIncoming=_dawnPinned=0;
    }
    int DawnTrialSlot(int row)=>_dawnSlot>=0&&_dawnSlot/4==row?_dawnSlot:Gear.Spare(row);
    void DawnPage(int shop){
        if(h==null||h.hp<=0||Gear==null)return;
        if(_dawnSchool){
            bool half=_sampleKit!=null;
            _priorDamage=-1;_sampleKit=null;
            if(half||DawnBusy)DawnStudyReset();
            if(half)Tell("对照结束，已还原完整配装",2,2.2f);
        }
        DawnLoadPlan();
        _dawnFor=-1;_dawnRow=Clamp(_dawnRow,0,3);_dawnShop=shop;
        wildPage=4;pendingClick=null;wildClick=0;_dawnNewsEnd=0;_dawnStamp=Gear.stamp;
        DawnTab(shop<0?1:0);
        if(AtStall)StallEnter();
        if(shop<0){
            _dawnShelf=-1;
            if(DawnPackCount()==0)_dawnInspect=16+_dawnRow;
            else if(_dawnIncoming>0&&Gear.pack[_dawnIncoming]>0){
                var stone=Token(_dawnIncoming);
                if(!stone.Tool&&!stone.Universal&&stone.hero==role)_dawnRow=stone.slot;
                DawnList();_dawnSelected=_dawnIncoming;_dawnPage=Max(0,_dawnGoods.IndexOf(_dawnIncoming)/PouchPageSize);
                _dawnIncoming=0;
            }
        }
        Play(AtStall?"UnfoldGoods":shop<0?"Satchel":"MarketOpen",.71f,shop>=0?1:.97f);
    }
    void DawnTab(int tab){
        _dawnPendingInspect=-1;_dawnConfirm=0;_dawnTab=tab;PouchReset();_dawnPage=_dawnSelected=0;_dawnShelf=tab==1?-1:0;
        _dawnInspect=-1;_dawnSlot=-1;
    }
    int DawnPackCount(){
        int count=0;foreach(byte num in Gear.pack)count+=num;return count;
    }
    void DawnSay(string words,bool failed=false){
        _dawnNews=words;_dawnNewsEnd=Time.unscaledTime+2.7f;if(failed)Play("MarketFail",.63f);
    }
    bool DawnButton(string title,float x,float y,float width,float height,Color accent,bool selected=false,bool available=true,int font=18){
        bool hot=available&&Hot(x,y,width,height);
        var c=selected?accent:hot?Color.Lerp(accent,wWhite,.39f):available?wSilver:DawnMuted;
        if(selected&&available){
            Fade(x,y,width,height,Color.Lerp(accent,wWhite,hot?.43f:.15f),Color.Lerp(accent,DawnBlock,.18f),true);
            Box(x+2,y+2,width-4,1,A(wWhite,.49f));
            c=DawnPanelDeep;
        }else{
            Box(x,y,width,height,available?(hot?Color.Lerp(DawnBlock,accent,.16f):DawnBlock):DawnPanelDeep);
            Frame(x,y,width,height,hot?accent:available?DawnPanelEdge:A(DawnPanelEdge,.57f),hot?1.6f:1);
        }
        WOneLine(title,x+7,y-1,width-14,height,font,c,0,selected);
        return Tap(hot);
    }
    void DawnBadge(string label,float x,float y,float w,Color color,int size=15){
        Box(x,y,w,25,A(color,.11f));Frame(x,y,w,25,A(color,.29f),1);
        WOneLine(label,x+4,y-1,w-8,25,size,color);
    }
    string DawnCoreMetric(DawnItem core){
        if(core.slot==3)return "冷却 "+DashD().ToString("0.##")+" 秒";
        if(core.slot==2)return "100 能量";
        if(core.slot==1)return "冷却 "+CoolD(core.cd).ToString("0.##")+" 秒";
        if(Art("q0"))return "间隔 "+(1/(basicForm.rate*(1+BonusSpeed()*.01f))).ToString("0.##")+" 秒";
        if(Art("q3"))return "走满 "+DawnStride+" 米";
        if(Art("q1"))return (1+Gem(0,'n'))+" 道剑气";
        if(Art("q4"))return "第三刀跳劈";
        if(Art("q2"))return "蓄力 "+(.55f/(1+BonusSpeed()*.01f)).ToString("0.##")+" 秒";
        if(role==1)return (Gem(0,'n')+(Has("R05")?2:Has("R01")?3:1))+" 支箭";
        return Art("hq2")?"按住蓄力":Art("hq3")?"两段命中":"正面挥击";
    }
    void DawnList(){
        _dawnGoods.Clear();
        if(_dawnTab==2){_dawnGoods.AddRange(DawnStats);return;}
        for(int pass=0;pass<(_dawnTab==1?1:2);pass++)foreach(var a in DB.items){
            if(a.Archived||a.Tool&&_dawnTab!=1)continue;
            if(_dawnTab==1){
                if(Gear.pack[a.code]==0)continue;
                if(_dawnShelf>=0&&(_dawnShelf==0?!a.Core:_dawnShelf==1?a.kind!=2:_dawnShelf==3?!a.Tool:!a.Universal))continue;
            }else{
                if(a.hero>=0&&(a.hero!=DawnSubject.role||a.slot!=_dawnRow))continue;
                if(_dawnTab==0&&!DawnStock(_dawnShop,a,DawnSubject.role))continue;
                if(_dawnShelf==0?!a.Core:_dawnShelf==1?a.kind!=2:!a.Universal)continue;
                if((a.kind==2&&a.parent!=DawnSubject.Gear.Row(_dawnRow).id)!=(pass==1))continue;
            }
            _dawnGoods.Add(a.code);
        }
    }
    void DawnPanel(){
        if(h.hp<=0){wildPage=0;return;}
        if(_dawnShop<0&&_dawnTab==0)DawnTab(1);
        if(AtStall){StallPanel();return;}
        SatchelPanel();
    }
}
