using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    const int PouchPageSize=16;
    int _pouchDragStamp;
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
        _pouchDragStamp=Gear.stamp;_pouchDrag=code;_pouchSource=at;_pouchStart=mp;_pouchMoved=false;
    }
    void PouchDrop(int at,bool inBag){
        int from=_pouchSource,code=_pouchDrag;_pouchDrag=-1;
        if(PouchWaiting||code<=0||from==at&&!inBag)return;
        if(_pouchDragStamp!=Gear.stamp){DawnSay("物品已变化，请重新拖动",true);return;}
        var a=Token(code);
        if(inBag){if(from>=0)PouchRemove(from);return;}
        if(at<0){DawnSay("移出装配区，操作已取消");return;}
        if(from<0){
            if(a.Tool)PouchForgeDrop(a,at);else PouchInstall(a,at);
            return;
        }
        if(PouchAt(from)!=code){DawnSay("宝石位置已变化",true);return;}
        if(!PouchOpen(at)||DawnLocked){DawnSay(DawnLocked?"招式结束后可移动":"请放到已开启的孔上",true);return;}
        PouchSend(DawnOp.Swap,from,at,at,code);
    }
    // A drag is a deliberate action. A click is still available to inspect the
    // outcome first. The same host command validates both inventory and target.
    void PouchForgeDrop(DawnItem tool,int at){
        if(PouchWaiting||Gear.pack[tool.code]==0||wildClick!=0)return;
        if(DawnLocked){DawnSay("收招后可用",true);return;}
        if(at<0||at>=16){DawnSay(tool.id=="awl"?"请拖到开孔处":"请拖到通用宝石",true);return;}
        if(tool.id=="awl"){
            if(at!=NextHole(at/4)){
                DawnSay(PouchOpen(at)?"这个孔已开启":"请先开前一孔",true);return;
            }
            _pouchPreview=0;
            PouchSend(DawnOp.Unlock,at/4,at%4,at,0);return;
        }
        var stone=Token(PouchAt(at));
        if(!PouchOpen(at)||stone==null||stone.Next==null){
            DawnSay(stone?.rank==3?"已是烬金":"请拖到可淬炼的通用宝石",true);return;
        }
        _pouchPreview=0;
        PouchSend(DawnOp.Temper,at,stone.code,at,stone.Next.code);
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
        RelicItem(a,mp.x+7,mp.y-61,61,.98f,a.Core);
        if(!a.Tool||at<0||at>=16)return;
        bool bore=a.id=="awl";
        var stone=Token(PouchAt(at));
        bool valid=!DawnLocked&&(bore?at==NextHole(at/4):stone?.Next!=null);
        if(!valid)return;
        string tip=bore?"松手开孔":Gear.lit[at]?stone.tag+"  →  "+stone.Next.tag:"松手升阶  ·  暂不生效";
        float width=bore?124:286;
        float lx=Clamp(mp.x-width*.5f,8,W-width-8),ly=mp.y+28;
        Etch(lx,ly,width,36,RelicBrass,.97f);
        ForgeText(tip,lx+4,ly+1,width-8,34,17,bore||Gear.lit[at]?RelicLight:RelicRed);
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
    void JournalPortrait(float x,float y,float w,float ht){
        var image=ForgeTexture("portrait"+role);
        if(!image)return;
        // The illustration ends inside the viewport on wide displays. Feather
        // just the outside of the painting, without rescaling the character.
        ink.mainTexture=image;ink.SetPass(0);GL.Begin(GL.QUADS);
        void Strip(float a,float b,float low,float high){
            GL.Color(A(Color.white,low));
            Vertex(x+w*a,y,a,1);Vertex(x+w*a,y+ht,a,0);
            GL.Color(A(Color.white,high));
            Vertex(x+w*b,y+ht,b,0);Vertex(x+w*b,y,b,1);
        }
        Strip(0,.09f,0,1);
        Strip(.09f,.77f,1,1);
        Strip(.77f,.90f,1,.58f);
        Strip(.90f,1,.58f,0);
        GL.End();
    }
    void SatchelScene(float x,float y){
        float zoom=Max(W/1920,H/1080);
        ForgeImage("night",cx-960*zoom,cy-540*zoom,1920*zoom,1080*zoom);
        float hero=Max(H/1080,.87f),left=x+912;
        JournalPortrait(left,cy-540*hero,662*hero,1080*hero);
        ForgeImage("vignette",0,0,W,H,.83f);
        Fade(0,0,W*.73f,H,A(RelicInk,.62f),A(RelicInk,.11f));
        Fade(0,cy+45,W,H*.5f,A(RelicInk,0),A(RelicInk,.86f),true);
        Fade(0,0,W,y+100,A(Color.black,.84f),A(Color.black,0),true);
        ForgeImage("crest",x+6,y+1,70,76);
    }
    void SatchelPanel(){
        PouchRefresh();
        float x=cx-720,y=cy-425;
        if(_auditWorld&&_stallAuditPointer.HasValue)mp=_stallAuditPointer.Value+new XY(x,y);
        if(!JournalFrame(x,y)||wildPage!=4||AtStall)return;
        _pouchHover=null;
        int tab=_dawnTab;
        if(tab==1)PouchDraw(x,y);
        else if(tab==2)PhysiquePanel(x,y);
        else if(tab==4)BlueprintPanel(x,y);
        else LexiconPanel(x,y);
        if(_dawnTab!=tab||wildPage!=4)return;
        bool note=Time.unscaledTime<_dawnNewsEnd;
        string hint=PouchWaiting?"等待确认…":note?_dawnNews:tab==1?"拖动装配    ·    右键装卸    ·    拖放锻具直接使用":tab==0?"免费试装":"";
        JournalFoot(x,y,hint,note);
        if(_pouchHover!=null&&(_pouchDrag<0||!_pouchMoved))PouchTip(_pouchHover,x,y);
        if(_auditWorld&&_stallAuditPointer.HasValue)StallProofCursor();
        if(!_auditWorld&&StallClock-_pouchBegan<.16f)Box(0,0,W,H,A(RelicInk,Max(0,.36f-(StallClock-_pouchBegan)*2.25f)));
    }
}
