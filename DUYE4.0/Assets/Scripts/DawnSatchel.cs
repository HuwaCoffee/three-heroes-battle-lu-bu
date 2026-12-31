using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    const int PouchPageSize=16;
    int _pouchPending=-1,_pouchPreview,_pouchBefore,_pouchDrag=-1,_pouchSource,_pouchFlare=-1;
    float _pouchBegan,_pouchImpact,_pouchWait;
    XY _pouchStart;
    bool _pouchMoved;
    DawnOp _pouchOp;
    DawnItem _pouchHover;
    bool PouchWaiting=>_pouchPending>=0;
    int PouchAt(int i)=>i<0?0:i>=16?Gear.cores[i-16]:Gear.socket[i];
    bool PouchOpen(int i)=>i>=0&&i<16&&i%4<Gear.open[i/4];
    void PouchReset(){
        _pouchDrag=_pouchPending=_pouchFlare=-1;
        _pouchPreview=_pouchBefore=0;_pouchHover=null;
        _pouchBegan=StallClock;
    }
    void SatchelPage(int tab){
        if(h==null||h.hp<=0||Gear==null)return;
        if(tab==0){if(_dawnSchool)DawnPage(0);return;}
        if(wildPage!=4||AtStall)DawnPage(-1);
        if(tab==4)_dawnStyleIndex=_dawnSavedPlan!=null?-1:_dawnSchool?Clamp(_dawnStyle,0,3):0;
        _dawnFor=-1;_dawnShop=-1;DawnTab(tab);
        if(tab==2)_dawnSelected=DawnStats[0]+1;
    }
    bool SatchelKeys(){
        int t=Key(KeyCode.K)?2:Key(KeyCode.I)?3:Key(KeyCode.O)?4:0;
        if(t==0)return false;
        if(AtStall&&StallPaying)return true;
        if(wildPage==4&&_dawnTab==t)wildPage=0;else SatchelPage(t);
        return true;
    }
    void PouchSend(DawnOp op,int a,int b,int target,int expected){
        if(PouchWaiting||wildClick!=0)return;
        _pouchOp=op;_pouchWait=StallClock;_pouchPending=Gear.stamp;
        _dawnPendingInspect=target;_dawnPendingCode=expected;
        _pouchDrag=-1;DawnClick(op,a,b);
    }
    // Leave the selection on the original item until the authoritative player
    // returns both a changed revision and the expected post-action state.
    void PouchRefresh(){
        if(PouchWaiting&&StallClock-_pouchWait>6){
            _pouchPending=-1;_dawnPendingInspect=-1;DawnSay("未收到确认，请核对背包后重试",true);
        }
        if(_dawnStamp==Gear.stamp)return;
        _dawnStamp=Gear.stamp;
        if(noticeT>0)DawnSay(notice);
        int at=_dawnPendingInspect;
        if(PouchWaiting&&_pouchPending!=Gear.stamp){
            _pouchPending=-1;_dawnPendingInspect=-1;
            if(at>=0&&_dawnTab==1&&PouchOpenOrCore(at)&&PouchAt(at)==_dawnPendingCode){
                _pouchPreview=0;_dawnSelected=0;
                _dawnRow=at>=16?at-16:at/4;
                _dawnSlot=at>=16?-1:at;
                _dawnInspect=at;_dawnRemovalAt=Time.unscaledTime+.27f;
                _pouchImpact=StallClock;_pouchFlare=at;
                _dawnShelf=-1;DawnList();
                if(_pouchOp==DawnOp.Remove){
                    _dawnSelected=_pouchBefore;_dawnInspect=-1;_dawnSlot=-1;
                    _dawnPage=Max(0,_dawnGoods.IndexOf(_pouchBefore)/PouchPageSize);
                }
            }
        }
        if(_dawnTab==1&&_dawnSelected>0&&Gear.pack[_dawnSelected]==0)_dawnSelected=0;
    }
    bool PouchOpenOrCore(int i)=>i>=16&&i<20||PouchOpen(i);
    void PouchSelect(int where,int bag=0){
        if(PouchWaiting)return;
        _pouchPreview=0;_dawnInspect=where;_dawnSelected=bag;
        if(where>=0){
            _dawnRow=where>=16?where-16:where/4;
            _dawnSlot=where<16?where:-1;
        }
        if(bag>0){
            var a=Token(bag);
            if(!a.Universal&&!a.Tool&&a.hero==role&&(a.Core||!PouchOpen(_dawnSlot))){
                if(a.slot!=_dawnRow||a.Core)_dawnSlot=-1;
                _dawnRow=a.slot;
            }
            if(!PouchOpen(_dawnSlot)||a.Tool)_dawnSlot=-1;
        }
        MixCue("RelicInspect",.28f,.97f+.015f*_dawnRow,0,false);
    }
    void PouchTool(int at,bool hole){
        if(at<0||at>=16||PouchWaiting)return;
        if(hole){
            int next=NextHole(at/4);if(next<0)return;
            at=next;
        }else if(!PouchOpen(at)||Token(PouchAt(at))?.Next==null){
            DawnSay("请选择已镶嵌的雾白或寒月通用宝石",true);return;
        }
        PouchSelect(at);_pouchPreview=hole?1:2;_pouchBefore=PouchAt(at);
    }
    void PouchInstall(DawnItem item,int pos){
        if(item==null||Gear.pack[item.code]==0||PouchWaiting)return;
        if(item.Tool){PouchTool(pos,item.id=="awl");return;}
        if(DawnLocked){DawnSay("招式结束后可换装",true);return;}
        if(item.Core){
            if(item.hero!=role||pos!=16+item.slot){DawnSay("请放入"+Titles[item.hero]+"的"+DawnLines[item.slot]+"核心格",true);return;}
        }else if(!PouchOpen(pos)){
            DawnSay("请选一个已开启的宝石孔",true);return;
        }
        if(PouchAt(pos)==item.code){DawnSay("这里已装有同款");return;}
        PouchSend(DawnOp.Equip,item.code,item.Core?0:pos,pos,item.code);
    }
    void PouchRemove(int at){
        if(!PouchOpen(at)||PouchAt(at)==0||PouchWaiting)return;
        if(DawnLocked){DawnSay("招式结束后可卸下",true);return;}
        _pouchBefore=PouchAt(at);
        PouchSend(DawnOp.Remove,at,_pouchBefore,at,0);
    }
    void PouchThrow(DawnItem a,int at){
        if(PouchWaiting||a==null||a.price==0||a.Tool)return;
        DawnClick(DawnOp.Toss,a.code,at+1);wildPage=0;
    }
    void PouchTap(int at){
        if(PouchWaiting)return;
        var inHand=Token(_dawnSelected);
        if(at<16&&!PouchOpen(at)){PouchTool(at,true);return;}
        if(at<16&&inHand!=null&&inHand.Tool){
            if(inHand.id=="mallet")PouchTool(at,false);
            else DawnSay("请选择本行下一个未开启的孔");
            return;
        }
        if(at<16&&inHand!=null&&!inHand.Core&&at!=_dawnSlot){
            _dawnSlot=at;_dawnRow=at/4;_dawnInspect=-1;
            Play("MarketTick",.33f);return;
        }
        PouchSelect(at);
    }
    bool PouchSecondary=>_auditWorld?_proofRight:Input.GetMouseButtonDown(1);
    void PouchBeginDrag(int at,int code){
        if(PouchWaiting||code==0)return;
        _pouchDrag=code;_pouchSource=at;_pouchStart=mp;_pouchMoved=false;
    }
    void PouchDrop(int at,bool inBag){
        int from=_pouchSource,code=_pouchDrag;_pouchDrag=-1;
        if(PouchWaiting||code<=0||from==at&&!inBag)return;
        var a=Token(code);
        if(inBag){if(from>=0)PouchRemove(from);return;}
        if(at<0){DawnSay("移出装配区，操作已取消");return;}
        if(from<0){
            if(a.Tool){
                if(at>=16||a.id=="awl"&&PouchOpen(at))DawnSay(a.id=="awl"?"请拖至未开启的孔":"请选择已装配的通用宝石",true);
                else PouchTool(at,a.id=="awl");
            }else PouchInstall(a,at);
            return;
        }
        if(PouchAt(from)!=code){DawnSay("宝石位置已变化",true);return;}
        if(!PouchOpen(at)||DawnLocked){DawnSay(DawnLocked?"招式结束后可移动":"请放到已开启的孔上",true);return;}
        PouchSend(DawnOp.Swap,from,at,at,code);
    }
    void PouchEndDrag(float x,float y,int at){
        if(_pouchDrag<=0)return;
        if((mp-_pouchStart).sqrMagnitude>64)_pouchMoved=true;
        if(_auditWorld?!_proofHeld:!Input.GetMouseButton(0)){
            if(_pouchMoved&&(_auditWorld?_proofRelease:Input.GetMouseButtonUp(0)))PouchDrop(at,Hot(x+17,y+564,916,232));
            _pouchDrag=-1;return;
        }
        if(!_pouchMoved)return;
        var a=Token(_pouchDrag);
        WBegin();WGlow(mp,57,A(RelicBrass,.23f),22);GL.End();
        RelicItem(a,mp.x-38,mp.y-38,76,.98f,a.Core);
    }
    void PouchPulse(int i,XY p){
        if(_pouchFlare!=i)return;
        float s=(StallClock-_pouchImpact)/.94f;
        if(s<0||s>1)return;
        bool metal=_pouchOp==DawnOp.Temper||_pouchOp==DawnOp.Unlock;
        float k=1-s,rad=15+57*(1-k*k*k);
        Color fire=metal?RelicFire:RelicBlue;
        WBegin();WGlow(p,rad*1.59f,A(fire,k*(metal?.58f:.32f)),32);
        WArc(p,rad,2.1f*k,A(fire,k*k),0,PI*2,36);
        if(metal){
            for(int j=0;j<17;j++){
                float a=j*1.756f;
                XY d=new XY(Cos(a),Sin(a));
                XY q=p+d*(16+(57+j%4*19)*(1-k*k))+XY.up*(s*s*43-s*19);
                WEdge(q,q-d*(3+k*9),2.1f*k,A(RelicLight,k),.12f);
                WGlow(q,6*k,A(fire,k*.64f),7);
            }
        }
        GL.End();
    }
    void SatchelScene(float x,float y){
        float zoom=Max(W/1920,H/1080);
        ForgeImage("night",cx-960*zoom,cy-540*zoom,1920*zoom,1080*zoom);
        float hero=Max(H/1080,.87f),left=x+912;
        ForgeImage("portrait"+role,left,cy-540*hero,662*hero,1080*hero);
        ForgeImage("vignette",0,0,W,H,.83f);
        Fade(0,0,W*.73f,H,A(RelicInk,.62f),A(RelicInk,.11f));
        Fade(0,cy+45,W,H*.5f,A(RelicInk,0),A(RelicInk,.86f),true);
        Fade(0,0,W,y+100,A(Color.black,.84f),A(Color.black,0),true);
        ForgeImage("crest",x+6,y+1,70,76);
        ForgeText(DawnTabs[_dawnTab],x+78,y+5,130,65,39,RelicText,1,8);
        ForgeText(Titles[role]+"   Lv. "+wh.level,x+207,y+9,211,61,21,RelicBrass,1);
        RelicSprite(7,x+409,y+13,47,47);
        ForgeText(Gear.cash+" C",x+466,y+10,100,55,23,RelicText,1);
        int first=_dawnSchool?0:1;
        for(int j=first;j<=4;j++){
            string key=j==1?"P":j==2?"K":j==3?"I":j==4?"O":"F";
            string name=key+"  "+DawnTabs[j];
            if(j==2&&wh.level/3>wh.spent)name+=" +"+(wh.level/3-wh.spent);
            if(RuneButton(name,x+585+(j-first)*129,y+16,123,44,j==_dawnTab,true,18)&&j!=_dawnTab)SatchelPage(j);
        }
        if(!_dawnSchool&&DawnNear()>=0&&RuneButton("F  行商",x+1101,y+16,123,44,false,true,18))DawnPage(DawnNear());
        if(RuneButton("返回   Esc",x+1270,y+16,140,44,false,true,18))wildPage=0;
        ForgeImage("rule",x+12,y+75,1415,1.5f);
    }
    void SatchelPanel(){
        PouchRefresh();
        float x=cx-720,y=cy-425;
        if(_auditWorld&&_stallAuditPointer.HasValue)mp=_stallAuditPointer.Value+new XY(x,y);
        SatchelScene(x,y);
        if(wildPage!=4||AtStall)return;
        _pouchHover=null;
        int tab=_dawnTab;
        if(tab==1)PouchDraw(x,y);
        else if(tab==2)PhysiquePanel(x,y);
        else if(tab==4)BlueprintPanel(x,y);
        else LexiconPanel(x,y);
        if(_dawnTab!=tab||wildPage!=4)return;
        RuneLine(x+10,y+804,1416,RelicBrass);
        bool note=Time.unscaledTime<_dawnNewsEnd;
        string message=PouchWaiting?"等待队伍确认…":note?_dawnNews:tab==1?"左键选择  ·  拖动装配或交换  ·  右键快速装卸":
            tab==2?"每升 3 级获得 1 点锻体，本局生效":tab==3?"点选招式和种类，查看搭配"+(StallTeam?"  ·  选中物品可向队友求购":""):
            tab==0?"免费试装  ·  点选目标孔，再选宝石替换  ·  P 卸下":"收藏只记录目标，出征时依照行商的存货搭配";
        ForgeText(message,x+29,y+807,906,41,18,note?RelicLight:RelicAsh,1,.6f);
        string status=InCourt?CourtPanelTip:_dawnDrill?"渡口合练  ·  暂停":_dawnSchool?"试招场  ·  离场后清空":
            _inRoom?"联机中时间继续流动     "+WTime(wild.left):"单人暂停    ·    Esc 返回战斗";
        ForgeText(status,x+947,y+807,464,41,17,_inRoom?RelicFire:RelicAsh,2);
        if(_pouchHover!=null&&(_pouchDrag<0||!_pouchMoved))PouchTip(_pouchHover,x,y);
        if(_auditWorld&&_stallAuditPointer.HasValue)StallProofCursor();
        if(!_auditWorld&&StallClock-_pouchBegan<.16f)Box(0,0,W,H,A(RelicInk,Max(0,.36f-(StallClock-_pouchBegan)*2.25f)));
    }
}
