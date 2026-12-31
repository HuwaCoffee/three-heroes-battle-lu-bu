using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

// Deterministic pointer and clock are set only by the headless Unity audits.
// Transactions are delivered via the production UI and voyage input envelope.
public partial class Ash
{
    XY? _stallAuditPointer;
    void StallProofCursor(){
        var a=mp;
        WBegin();
        WFace(a,a+new XY(1,26),a+new XY(9,18),a+new XY(23,17),Ink(0x271307));
        WEdge(a+new XY(6,11),a+new XY(15,28),8,Ink(0x271307));
        WFace(a+new XY(2,4),a+new XY(3,21),a+new XY(9,16),a+new XY(18,15),StallIvory);
        WEdge(a+new XY(7,12),a+new XY(15,27),4,StallIvory);
        GL.End();
    }
    void StallProof(){
        UnityEngine.Random.InitState(1132);role=0;Menu();StartRun(false,true);
        var saved=cam.targetTexture;var active=RenderTexture.active;
        var target=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);
        float t=15;
        void Check(bool good,string name)=>WildAssert(good,"stall "+name);
        void Go(int site){DawnPage(site);_stallAuditTime=t;_stallAuditPointer=new XY(440,410);cam.Render();}
        void Advance(float seconds){t+=seconds;_stallAuditTime=t;cam.Render();}
        int ClickAt(float x,float y,bool deliver=true){
            _stallAuditPointer=new XY(x,y);
            UIClick(cx-720+x,cy-425+y);var request=WildInput();
            if(deliver&&request!=0)WildCommand(0,request,wildPoint);
            cam.Render();return request;
        }
        int wave=Token("q1").code,number=Token("n").code;
        try{
            cam.targetTexture=target;cam.Render();
            Go(0);
            Check(AtStall&&Gear.cash==100&&Art("q0")&&Art("d0"),"enter without draft or wallet change");
            WildShot("01-entry");
            var old=DawnRemember();
            old.slots[0]="q3";old.slots[1]="q31";old.slots[15]="d1";old.slots[16]="d13";
            var clone=new DawnKit(0);
            Check(old.Restore(0,clone)&&clone.Row(0).id=="q3","archive remains readable");
            Check(DawnUpdateLegacyKit(clone)&&clone.Row(0).id=="q0"&&clone.Row(3).id=="d0"&&clone.socket[0]==0&&clone.socket[12]==0&&
                old.slots[0]=="q3"&&old.slots[16]=="d13","read-only conversion for active kits");
            Check(!DawnStock(0,Token("d1"),0)&&!DawnStock(15,Token("q32"),0),"retired offers hidden at start and full shelves");
            string before=JsonUtility.ToJson(old);
            string fixture=Path.Combine(_auditRoot,"market-plan-0.json");
            if(!_auditWorld||fixture!=DawnPreviousPlan||File.Exists(fixture))throw new InvalidOperationException("Isolated audit folder required");
            File.WriteAllText(fixture,before);_dawnPlanHero=-1;DawnLoadPlan();
            Check(_dawnSavedPlan?.Row(0).id=="q0"&&_dawnSavedPlan.Row(3).id=="d0","favourite remains usable on first open");
            DawnSavePlan(Gear);
            Check(File.Exists(DawnPlanFile)&&File.ReadAllText(DawnPreviousPlan)==before&&DawnPlanFile!=DawnPreviousPlan,"separate trial favourites");
            _dawnNewsEnd=0;
            _stallAuditPointer=new XY(724,340);
            WildShot("02-hover");
            Check(_stallHover==Token("q11")&&_dawnSelected==wave&&Gear.paid==0&&wildClick==0,"inspect without locking or paying");
            ClickAt(724,340);_stallAuditPointer=null;
            Check(_dawnSelected==Token("q11").code&&Gear.paid==0,"selection persists after pointer leaves");
            WildShot("03-selected");
            ClickAt(689,531);
            Check(_dawnSelected==number&&!StallDirect(Token("n"),0),"quantity can be stored for later");
            ClickAt(898,683);
            Check(_dawnRow==1&&Gear.Reason(1,Token("n"))!="","preview incompatible storm");
            WildShot("04-grey");
            ClickAt(1260,765);
            Check(_stallOrder!=null&&!_stallOrder.pending&&!_stallOrder.equipped&&Gear.pack[number]==1&&Gear.cash==60,"purchase for bag only");
            Advance(.70f);WildShot("05-bag-receipt");Advance(2.6f);
            ClickAt(156,795);
            Check(wildPage==4&&_dawnTab==1&&!AtStall&&_dawnSelected==number,"P button opens a separate bag on actual purchase");
            WildShot("06-bag");
            // A manual fit keeps the grey item in its slot.
            WildCommand(0,DawnRequest(DawnOp.Equip,number,4),wildPoint);
            Check(Gear.socket[4]==number&&!Gear.lit[4]&&Gem(1,'n')==0,"grey is permitted and inert");
            Go(0);ClickAt(1054,49);ClickAt(483,743);
            Check(_stallPunch&&_dawnRow==0&&Gear.open[0]==1,"pick personal row for service");
            WildShot("07-open");
            int request=ClickAt(1273,768,false);
            Check(request!=0&&Gear.cash==60&&Gear.open[0]==1&&_stallOrder.pending&&_stallOrder.receipt==null,"no false success while waiting");
            Check(ClickAt(1273,768,false)==0,"no repeat request during transit");
            WildShot("08-pending");
            WildCommand(0,request,wildPoint);WildCommand(0,request,wildPoint);Advance(.12f);
            Check(Gear.cash==25&&Gear.open[0]==2&&Gear.paid==75&&!_stallOrder.pending,"unlock once on host reply");
            Advance(.58f);WildShot("09-opened");Advance(2.45f);
            Check(ClickAt(1268,765)==0&&Gear.cash==25&&Gear.open[0]==2,"insufficient cash no command");
            ClickAt(1056,48);ClickAt(590,578);
            Check(_stallCommonPage==1&&_dawnSelected==Token("l").code,"second page of common items");
            ClickAt(547,50);ClickAt(784,170);ClickAt(1240,758);
            Check(Gear.cash==25&&!Art("q1"),"insufficient cash on core");
            ClickAt(1340,45);Check(!WildModal,"close button returns control");
            DawnCredit(9,120);
            Go(0);_stallAuditPointer=null;
            var kit=Gear;
            int stale=ClickAt(1240,764,false);var from=h.p;
            h.p=DawnSite(15);WildCommand(0,stale,wildPoint);cam.Render();
            Check(kit.cash==145&&!StallSold(Token("q1"))&&_stallOrder==null,"shop changed before delivery, no false receipt");
            h.p=from;Go(0);
            ClickAt(1267,692);Advance(.52f);
            Check(Gear.pack[wave]==1&&Art("q0")&&Gear.cash==55&&_stallOrder!=null&&!_stallOrder.equipped,"optional stash without auto equip");
            Advance(1.8f);Go(0);ClickAt(1245,762);
            Check(Gear.pack[wave]==1&&Gear.paid==165,"closing and reopening cannot bypass local stock");
            h.p=DawnSite(15);Go(15);_stallAuditPointer=null;
            Check(DawnNear()==15&&_stallCores.Count>5,"full range at later merchant");
            WildShot("10-full");
            ClickAt(591,208);
            Check(_stallCorePage==1&&_dawnSelected==_stallCores[5].code,"second core page");
            WildShot("11-next");
            for(int z=0;z<4;z++){
                ClickAt(650+z*98,48);
                Check(_stallFilter==z&&_stallCommon.Count==12&&_stallCores.TrueForAll(a=>a.slot==z)&&_stallFamilies.TrueForAll(a=>a.slot==z),"filter "+z);
                WildShot("12-tab-"+z);
            }
            for(int hero=0;hero<3;hero++){
                Menu();role=hero;StartRun(false,true);h.p=DawnSite(15);Go(15);
                var offered=new HashSet<string>();
                foreach(var a in _stallCores)offered.Add(a.id);
                foreach(var a in _stallCommon)offered.Add(a.id);
                for(int j=0;j<_stallFamilies.Count;j++){
                    StallFamily(j);
                    if(_stallExtras.Count>4)throw new InvalidOperationException("Bad family");
                    foreach(var a in _stallExtras)offered.Add(a.id);
                }
                foreach(var a in DB.items)if(DawnStock(15,a,role)!=offered.Contains(a.id))throw new InvalidOperationException("Missing "+a.id);
                Check(offered.Count>30,"all full-stock entries accessible hero "+hero+" count "+offered.Count);
                Go(15);_stallAuditPointer=null;WildShot("13-hero-"+hero);
            }
            Menu();DawnTrain(0);
            var companion=_fighters[1];var wanted=Token("bq2");
            WildCommand(1,companion.DawnRequest(DawnOp.Want,wanted.code,0),wildPoint);
            Go(0);ClickAt(235,585);
            Check(StallTeam&&DawnSubject==companion&&_dawnSelected==wanted.code,"click the other player's shopping request");
            Check(ClickAt(1056,48)==0&&!_stallPunch,"cannot buy a teammate's slots");
            WildShot("14-request");
            ClickAt(1274,758);
            Check(Gear.pack[wanted.code]==1&&Gear.cash==100-wanted.price&&companion.Gear.cash==100&&Art("q0"),"paid from own wallet and stashed teammate core");
            Advance(.72f);WildShot("15-purchased");Advance(1.03f);ClickAt(157,792);
            Check(!AtStall&&_dawnSelected==wanted.code,"purchase highlights the gift in the pack");
            WildShot("16-ready-to-drop");
            ClickAt(918,772);
            Check(wild.stones.Count==1&&wild.stones[0].item==wanted.code&&Gear.pack[wanted.code]==0,"inventory drops real gift via UI");
            for(int f=0;f<43;f++){CoopInput(default);DrillStep();clock+=1/60f;}
            var drop=wild.stones[0];companion.h.p=drop.at;
            WildCommand(1,companion.DawnRequest(DawnOp.Pick,drop.serial,drop.serial>>8),wildPoint);
            Check(companion.Gear.pack[wanted.code]==1&&companion.Gear.wish==0&&wild.stones.Count==0,"recipient picks up, wish clears");
            Go(0);ClickAt(692,534);ClickAt(1191,692);
            Check(Gear.wish==number&&Gear.cash==30,"player asks from the stall without spending C");
            ClickAt(1191,692);Check(Gear.wish==0,"cancel own request");
            CoopLeave("",true);
            Menu();DawnStudy(0);DawnPage(0);
            Check(!AtStall&&!DawnStock(0,Token("q3"),0)&&!DawnStock(0,Token("d1"),0)&&DawnStock(0,Token("q0"),0)&&DawnStock(0,Token("d0"),0),"free yard refreshed independently");
            Menu();
            Debug.Log("STALL_CHECK_PASS "+Screen.width+"x"+Screen.height);
        }finally{
            _stallAuditPointer=null;_stallAuditTime=-1;
            cam.targetTexture=saved;RenderTexture.active=active;RenderTexture.ReleaseTemporary(target);
        }
    }

    IEnumerator StallShow(){
        UnityEngine.Random.InitState(1132);role=0;Menu();StartRun(false,true);
        WildView(1);h.rig.Pose(h,timer);DrawFX(.016f);
        const int fps=30;
        int w=Screen.width,ht=Screen.height;
        var saved=cam.targetTexture;var active=RenderTexture.active;
        var target=RenderTexture.GetTemporary(w,ht,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,Max(1,QualitySettings.antiAliasing));
        var tex=new Texture2D(w,ht,TextureFormat.RGB24,false);
        using var track=new StreamWriter(Path.Combine(_auditRoot,"cues.tsv"));
        bool silent=muted;
        cam.targetTexture=target;muted=false;
        _filmCue=(name,pitch,gain,pan)=>track.WriteLine(FormattableString.Invariant($"{_filmFrame}\t{name}\t{pitch:F4}\t{gain:F4}\t{pan:F4}"));
        var path=new (int f,XY p)[]{
            (0,new XY(399,391)),(51,new XY(389,381)),(78,new XY(1022,175)),
            (119,new XY(1016,173)),(141,new XY(720,337)),(180,new XY(720,337)),
            (197,new XY(794,167)),(233,new XY(793,179)),(263,new XY(1263,753)),
            (302,new XY(1261,750)),(321,new XY(686,532)),(369,new XY(685,529)),
            (394,new XY(170,788)),(450,new XY(170,788))
        };
        try{
            for(_filmFrame=0;_filmFrame<450;_filmFrame++){
                int frame=_filmFrame;
                clock+=1f/fps;
                _stallAuditTime=20f+frame/(float)fps;
                if(frame<33){
                    ApplyCombat(default);Sim(1f/fps);WildView(1f/fps);h.rig.Pose(h,timer);DrawFX(1f/fps);
                }
                if(frame==33)DawnPage(DawnNear());
                if(AtStall){
                    int k=1;while(path[k].f<frame)k++;
                    var last=path[k-1];var next=path[k];
                    XY p=XY.Lerp(last.p,next.p,SmoothStep(0,1,(float)(frame-last.f)/(next.f-last.f)));
                    _stallAuditPointer=p;
                    if(frame==151||frame==212||frame==270||frame==332||frame==401){
                        UIClick(cx-720+p.x,cy-425+p.y);
                        int request=WildInput();if(request!=0)WildCommand(0,request,wildPoint);
                    }
                }
                if(frame==175)WildAssert(_dawnSelected==Token("q11").code&&Gear.cash==100,"show inspection");
                if(frame==295)WildAssert(Gear.cash==10&&Art("q1")&&_stallOrder?.equipped==true,"show real receipt");
                if(frame==435)WildAssert(wildPage==4&&_dawnTab==1&&Gear.pack[Token("q0").code]==1,"show personal bag");
                cam.Render();RenderTexture.active=target;
                tex.ReadPixels(new Rect(0,0,w,ht),0,0);tex.Apply();
                File.WriteAllBytes(Path.Combine(_auditRoot,$"f{frame:D4}.jpg"),tex.EncodeToJPG(96));
                if(frame%13==12)yield return null;
            }
            Debug.Log("STALL_SHOW_PASS 450 frames");
        }finally{
            _filmCue=null;_stallAuditTime=-1;_stallAuditPointer=null;muted=silent;
            cam.targetTexture=saved;RenderTexture.active=active;RenderTexture.ReleaseTemporary(target);Destroy(tex);
        }
    }
}
