using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

// QA-only real-time demonstration. Advance the unmodified drill 2 ticks
// per video frame. No hit-point overrides, victory shortcuts or item injection.
public partial class Ash
{
    IEnumerator DawnDrillFilm(){
        bool boards=Array.IndexOf(Environment.GetCommandLineArgs(),"-dawnBoards")>=0;
        UnityEngine.Random.InitState(21672);role=0;Menu();clean=false;_filmFrame=0;
        var original=cam.targetTexture;var active=RenderTexture.active;
        int width=Screen.width,height=Screen.height;
        var target=RenderTexture.GetTemporary(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,Max(1,QualitySettings.antiAliasing));
        var tex=new Texture2D(width,height,TextureFormat.RGB24,false);
        cam.targetTexture=target;
        using var audioLog=new StreamWriter(Path.Combine(_auditRoot,"cues.tsv"));
        using var track=new StreamWriter(Path.Combine(_auditRoot,"scenes.tsv"));
        _filmTake=new DawnSceneTake{key=""};
        _filmCue=(name,pitch,gain,pan)=>audioLog.WriteLine(FormattableString.Invariant($"{_filmFrame}\t{name}\t{pitch:F4}\t{gain:F4}\t{pan:F4}"));
        int chapter=0,start=0,last=0;
        string current="";
        bool duel=false;
        V walkTo=V.zero;
        void Caption(string text){
            if(current!="")track.WriteLine(FormattableString.Invariant($"{chapter++}\t{start}\t{_filmFrame}\t渡口合练\t{current}\t1"));
            start=_filmFrame;current=text;
            Debug.Log($"DRILL_TAKE {start} {current}");
        }
        void Need(bool value,string note){
            if(!value)throw new Exception($"drill film {note} at {_filmFrame} frame");
            Debug.Log("DAWN_TAKE_OK "+note);
        }
        void Run(){
            clock+=1/60f;
            if(!_dawnDrill)return;
            CombatInput input=default;
            if(duel&&!DrillClear){
                if(h.hp<h.max*.52f&&wh.pots>0&&wh.drink<=0)CoopInput(default,2);
                var enemy=Nearest(h.p);if(enemy!=null)input=MeasureInput(this,enemy);
            }else if(walkTo!=V.zero){
                V d=WildApproach(h.p,walkTo);
                input.keys=(d.x<-.45f?1:d.x>.45f?2:0)|(d.z>.45f?4:d.z<-.45f?8:0);input.point=walkTo;
            }
            if(h.act==0&&(last&CombatInput.Skill)!=0)input.keys&=~CombatInput.Skill;
            input.pressed=input.keys&~last;last=input.keys;
            CoopInput(input);DrillStep();
            if(_party.Stage!=Party.Fight)throw new Exception("drill ended early");
        }
        void Click(float x,float y){
            UIClick(cx-720+x,cy-425+y);
            int request=WildInput();if(request!=0)CoopInput(default,request);
        }
        void ChooseCore(){DawnPage(0);DawnBrowse(Token("q1"),0,0);}
        void Item(string id,int targetSlot){
            var item=Token(id);
            if(Gear.pack[item.code]==0)throw new Exception("gear missing "+id);
            DawnBrowse(item,0,1);_dawnSlot=targetSlot;
        }
        IEnumerable<int> Story(){
            int runs=_port.runs;
            Caption("主菜单 · F1 渡口合练");yield return 42;
            ClickMenu(MenuEntry.Expedition);cam.Render();yield return 37;
            UIClick(W-RosterLeft-DetailsWidth-109,cy+378);Need(_dawnDrill,"from title into local practice");yield return 75;
            Caption("买剑气 · 100 C 花掉 90 C");
            ChooseCore();yield return 63;Click(1235,760);
            Need(Art("q1")&&Gear.cash==10,"bought starter");yield return 38;
            wildPage=0;yield return 32;
            Caption("队友购买弹道和撕裂 · V 代购");
            DrillCall();yield return 124;
            Need(_drillGifts==2&&wild.stones.Count==2,"both partners threw gifts");
            Caption("F 拾取 · P 配装");
            for(int i=0;i<2;i++){
                for(int frame=0;DawnNearest()==null&&frame<80;frame++){
                    walkTo=wild.stones[0].at;yield return 1;
                }
                walkTo=V.zero;yield return 15;
                var s=DawnNearest();Need(s!=null,"physical pickup");
                CoopInput(default,DawnRequest(DawnOp.Pick,s.serial,s.serial>>8));yield return 29;
            }
            DawnPage(-1);Item("n",0);yield return 59;Click(1180,760);
            Need(Gear.Installed==1&&Gear.pack[Token("q11").code]==1,"only one socket available");
            yield return 27;
            Need(_dawnInspect==0,"inventory confirmation follows first gem");
            Click(409,160);yield return 47;
            wildPage=0;yield return 26;
            for(int phase=0;phase<2;phase++){
                int id=phase==0?10:9;
                Caption(phase==0?"北铸坊 · 双剑气":"黑铁要塞 · 两道红色剑气");
                DrillSail();Need(_drillSite==id,"new clearing");yield return 10;
                duel=true;
                for(int f=0;f<3300&&!DrillClear;f++)yield return 1;
                duel=false;
                Need(DrillClear&&Gear.earned==(phase==0?30:90),"cleared with full bounty");
                Caption(phase==0?"清场到账 30 C · 领取补给":"攻下要塞 · 再得 60 C");
                yield return 73;
                walkTo=wild.drops[id];
                for(int f=0;f<170&&Dist(walkTo,h.p)>1.54f;f++)yield return 1;
                walkTo=V.zero;yield return 8;
                CoopInput(default,1);Need(WildTaken(id),"collected reward through F");yield return 51;
                if(phase==0){
                    var stall=DawnSite(id);
                    walkTo=stall-Z*2.7f;
                    for(int f=0;f<170&&Dist(walkTo,h.p)>1.35f;f++)yield return 1;
                    walkTo=V.zero;yield return 30;
                    Need(DawnNear()==id,"reached actual seller");
                    Caption("花 35 C 买一枚刻印凿");
                    DawnPage(id);StallStock(0,Token("awl"));yield return 44;Click(1235,758);yield return 41;
                    Need(Chisels==1&&Gear.cash==5&&Gear.open[0]==1,"bought tool without opening a hole");
                    Caption("P 装配 · 使用刻印凿");
                    Click(1219,42);yield return 28;Click(552,161);yield return 44;
                    Need(_pouchPreview==1&&_dawnRow==0,"select second socket");Click(1212,750);yield return 36;
                    Need(Chisels==0&&Gear.open[0]==2&&Gear.cash==5,"paid for slot");
                    Caption("装上撕裂");DawnPage(-1);
                    Item("q11",1);yield return 52;Click(1182,760);yield return 44;
                    Need(_dawnInspect==1&&Gear.Installed==2&&Art("q11")&&Gem(0,'n')==1,"installed pair");
                    wildPage=0;yield return 30;
                }
            }
            if(wh.level>=3){
                Caption("角色本体 · 不花钱的锻体");
                DawnPage(-1);DawnTab(2);_dawnSelected=1;yield return 60;
                int money=Gear.cash;Click(1149,760);yield return 47;
                Need(wh.spent==1&&money==Gear.cash,"free body");wildPage=0;
            }
            yield return 60;
            DrillSail();Need(!_dawnDrill&&_port.runs==runs,"left training without a save");yield return 32;
            Caption("");
        }
        try{
            foreach(int span in Story()){
                for(int k=0;k<span;k++){
                    _stallAuditTime=_filmFrame/30f;Run();Run();
                    if(_dawnDrill)CoopPose(1/30f);else ShowHero();
                    if(!boards||_filmFrame%13==7){
                        cam.Render();RenderTexture.active=target;
                        tex.ReadPixels(new Rect(0,0,width,height),0,0);tex.Apply();
                        File.WriteAllBytes(Path.Combine(_auditRoot,$"f{_filmFrame:D5}.jpg"),tex.EncodeToJPG(94));
                    }
                    if(++_filmFrame%(boards?90:18)==0)yield return null;
                }
            }
            Debug.Log("DAWN_FILM_PASS F1 frames="+_filmFrame);
        }finally{
            _stallAuditTime=-1;_filmCue=null;_filmTake=null;cam.targetTexture=original;RenderTexture.active=active;
            RenderTexture.ReleaseTemporary(target);Destroy(tex);
        }
    }
}
