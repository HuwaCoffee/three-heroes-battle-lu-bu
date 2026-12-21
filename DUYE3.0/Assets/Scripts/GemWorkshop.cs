using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    Pattern _draft;
    int _socket;
    Page _gemBack;
    static readonly Rect BenchHome=new Rect(100,402,318,54),BenchTable=new Rect(306,631,184,45),
        BenchPause=new Rect(907,57,146,42),BenchRefuge=new Rect(802,593,339,50),
        BenchHUD=new Rect(1156,638,96,58);
    static readonly Rect SuggestGem=new Rect(58,631,158,54),SwitchGem=new Rect(226,631,140,54),
        CancelGem=new Rect(857,631,146,54),ApplyGem=new Rect(1015,631,207,54);
    static Rect StoneBox(int i)=>new Rect(58,148+i*89,307,79);
    static Rect TriggerBox(int i)=>new Rect(58,463+i*47,307,40);
    static Rect SupportBox(int i)=>new Rect(873,148+i*76,349,68);
    static readonly V Wheel=new V(619,243);
    static V SupportPoint(int i)=>Wheel+new V(i==0?-146:i==1?146:0,i==2?119:-41);

    void EditGems(){
        if(mapOpen||page!=Page.Run&&page!=Page.Pause&&page!=Page.Refuge)return;
        _gemBack=page;_firstLook=false;
        _draft=_pattern;_socket=_draft.NextEmpty();
        Open(Page.Gems);Sound(5);
    }
    void CloseGems(bool apply){
        if(page!=Page.Gems)return;
        bool exit=_firstLook&&!apply;
        _firstLook=false;
        if(apply){
            _pattern=_draft;
            if(_training)_remembered[(int)job]=_pattern;
            Sound(5);
        }
        if(exit){LeavePractice(false);return;}
        Open(_gemBack);
        if(apply&&_training)ResetPractice();
    }
    void SetMain(int index){
        _draft.stone=(Stone)index;_draft.off=false;Sound(0);
    }
    void SetBinding(int index){
        _draft.binding=(Binding)index;_draft.off=false;Sound(0);
    }
    void Mount(int index){
        var gem=(Support)index;
        bool removing=_draft[_socket]==gem;
        _draft.Set(_socket,gem);
        if(!removing)_socket=(_socket+1)%3;
        Sound(removing?2:5);
    }
    void Suggest(){
        _draft=Recipe(_draft.stone);_socket=0;Sound(5);
    }
    void BenchClick(V m){
        if(ApplyGem.Contains(m)){CloseGems(true);return;}
        if(CancelGem.Contains(m)){CloseGems(false);return;}
        if(SuggestGem.Contains(m)){Suggest();return;}
        if(SwitchGem.Contains(m)){_draft.off=!_draft.off;return;}
        for(int i=0;i<3;i++){
            if(StoneBox(i).Contains(m)){SetMain(i);return;}
            if(TriggerBox(i).Contains(m)){SetBinding(i);return;}
            if((SupportPoint(i)-m).sqrMagnitude<=44*44){_socket=i;Sound(0);return;}
        }
        for(int i=0;i<6;i++)if(SupportBox(i).Contains(m)){Mount(i);return;}
    }
    bool GemKeys(bool enter,bool esc){
        bool g=Input.GetKeyDown(KeyCode.G);
        if(page==Page.Gems){
            if(esc||enter||g){CloseGems(!esc);return true;}
            if(Input.GetKeyDown(KeyCode.Tab))SetBinding(((int)_draft.binding+1)%3);
            else if(Input.GetKeyDown(KeyCode.F))Suggest();
            else if(Input.GetKeyDown(KeyCode.X))_draft.off=!_draft.off;
            else if(Input.GetKeyDown(KeyCode.LeftArrow))_socket=(_socket+2)%3;
            else if(Input.GetKeyDown(KeyCode.RightArrow))_socket=(_socket+1)%3;
            else if(Input.GetKeyDown(KeyCode.Backspace)){_draft[_socket]=Support.Empty;Sound(2);}
            else for(int i=0;i<9;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i)){
                if(i<3)SetMain(i);else Mount(i-3);
                break;
            }
            if(Input.GetMouseButtonDown(0))BenchClick(MousePoint());
            return true;
        }
        if(g&&!mapOpen){
            if(page==Page.Camp||page==Page.Table){EnterPractice();return true;}
            if(page==Page.Run||page==Page.Refuge||page==Page.Pause){EditGems();return true;}
        }
        if(!_training||page!=Page.Run)return false;
        if(esc||enter){LeavePractice(enter);return true;}
        if(Input.GetKeyDown(KeyCode.C)){NextPracticeRole();return true;}
        if(Input.GetKeyDown(KeyCode.Tab)){_solo=!_solo;ResetPractice();return true;}
        if(Input.GetKeyDown(KeyCode.T)){ResetPractice();return true;}
        if(Input.GetKeyDown(KeyCode.F)){PreviewPair();return true;}
        for(int i=0;i<5;i++)if(Input.GetKeyDown(KeyCode.Alpha1+i)){PracticePreset(i);return true;}
        return false;
    }

    string SupportText(Support gem)=>gem switch{
        Support.Chain=>"首击再跳 2 人，每跳 "+Percent(gemLinks.chainPower)+" 伤害",
        Support.Echo=>gemLinks.echoDelay.ToString("0.##")+" 秒后重复 "+Percent(gemLinks.echoPower)+" 伤害，冷却 +"+gemLinks.echoCost.ToString("0.##")+" 秒",
        Support.Focus=>"主石伤害 +"+Percent(gemLinks.focusPower-1)+"，半径 −"+Percent(1-gemLinks.focusRange),
        Support.Draw=>"起手牵引 "+RoundToInt(gemLinks.draw)+" 内未蓄力的轻敌",
        Support.Drain=>"首次命中回复 "+gemLinks.heal+" 生命、"+gemLinks.energy+" 能量",
        _=>_draft.stone==Stone.Blades?"月刃优先追击最初目标":"追随最初目标，遇到遮挡停下"
    };
    string StoneText(Stone stone)=>stone switch{
        Stone.Anchor=>"立锚后，继续命中引雷",
        Stone.Meteor=>"延时坠落，炸开整片敌阵",
        _=>"召出三刃，依次追击近敌"
    };
    string BindingNote(Binding binding)=>binding switch{
        Binding.Finisher=>"第三击或冲刺斩命中",
        Binding.Step=>"冲刺落地时索敌",
        _=>"施展"+SkillName+"  ×"+gemLinks.techniquePower.ToString("0.##")
    };
    void WorkshopKey(Rect r,string label,bool active,Color c){
        bool hot=r.Contains(MousePoint());
        Panel(r,hot?Ivory:A(c,.72f),.96f);
        if(active)Fade(r.x,r.y,r.width,r.height,hot?Ivory:c,Color.Lerp(c,Black,.18f));
        else if(hot)Fill(r.x,r.y,r.width,r.height,A(c,.18f));
        Txt(r.x+7,r.y-1,r.width-14,r.height,label,17,active?Ink:hot?Ivory:c,true);
    }
    void BenchTitle(float x,string titleText,string key,float width){
        Txt(x,101,width-74,39,titleText,19,Gold,false,true);
        Txt(x+width-82,103,82,37,key,15,Steel,true);
    }
    void BenchCell(Rect r,Color c,bool active){
        bool hot=r.Contains(MousePoint());
        Panel(r,hot?Ivory:A(c,active?.85f:.33f),.96f);
        Fade(r.x,r.y,r.width,r.height,A(c,active?.22f:hot?.14f:.061f),A(c,active?.07f:.014f));
        if(active)Fill(r.x,r.y,3,r.height,c);
    }
    void BenchPanel(){
        Fill(0,0,1280,720,A(Black,.93f));
        Color main=StoneTone(_draft.stone);
        Glow(Wheel,422,397,A(main,.13f),48);
        Glow(new V(1208,0),616,216,A(Gold,.07f),32);
        for(int i=0;i<81;i++){
            V p=new V(378+Hash(i+33)*478,107+Hash(i+1)*308);
            float l=.52f+.35f*Sin(visual*1.6f+i);
            Gem(p,1.1f,1.7f,A(main,l*.61f));
        }
        Txt(58,24,236,56,"誓 石 工 坊",37,Ivory,false,true);
        Txt(279,28,348,54,RoleName+"   /   "+(_training?"试炼庭 · 全孔开放":"第 "+day+(night?" 夜":" 日")+" · 暂停中"),17,Gold);
        string progress=_training?"搭配随角色保留":
            "潮印 "+_tier+"   +   圣物 "+order.Count+"      /      "+(LinkCount==3?"三孔已全开":"再得 "+(LinkGoal(LinkCount)-_tier-order.Count)+" 件开第 "+(LinkCount+1)+" 孔");
        Txt(654,27,570,53,progress,17,Mint,true);
        Rule(58,88,1164);
        BenchTitle(58,"主石","1 – 3",307);
        for(int i=0;i<3;i++){
            var box=StoneBox(i);var s=(Stone)i;
            Color c=StoneTone(s);
            BenchCell(box,c,_draft.stone==s);
            CutStone(new V(box.x+42,box.center.y),s,26);
            Txt(box.x+84,box.y+7,180,32,StoneNames[i],23,_draft.stone==s?c:Ivory,false,true);
            Txt(box.x+84,box.y+40,215,31,StoneText(s),15,Steel);
            Txt(box.xMax-41,box.y+6,31,30,""+(i+1),16,c,true);
        }
        Txt(58,417,226,40,"触发动作",19,Gold,false,true);
        Txt(285,418,80,40,"Tab 切换",15,Steel,true);
        for(int i=0;i<3;i++){
            var r=TriggerBox(i);
            bool lit=(int)_draft.binding==i;
            BenchCell(r,Accent(i),lit);
            var mark=i==0?MoveMark.Heavy:(MoveMark)i;
            MarkGlyph(new V(r.x+22,r.center.y),13,mark,_markTones[(int)mark]);
            Txt(r.x+36,r.y,42,r.height,i==0?"J":i==1?"空格":"Q",16,_markTones[(int)mark],true);
            Txt(r.x+88,r.y,186,r.height,BindingNote((Binding)i),16,lit?Ivory:Steel);
            if(lit)Gem(new V(r.xMax-18,r.center.y),4,7,Accent(i));
        }
        BenchTitle(873,"辅石  /  镶入第 "+(_socket+1)+" 孔","4 – 9",349);
        for(int i=0;i<6;i++){
            var box=SupportBox(i);
            Support gem=(Support)i;int slot=_draft.SocketOf(gem);
            bool active=!_draft.off&&slot>=0&&slot<LinkCount;
            Color c=SupportTone(gem);
            BenchCell(box,c,active);
            V p=new V(box.x+36,box.center.y);
            SupportIcon(p,gem,20,c);
            Txt(box.x+70,box.y+4,98,30,SupportNames[i],19,c);
            bool hot=box.Contains(MousePoint());
            string label=hot?(slot==_socket?"卸下":slot>=0?"交换位置":"镶入"):(slot<0?"":(active?"生效":_draft.off?"停用":"预装")+"  "+(slot+1));
            Txt(box.x+212,box.y+3,79,30,label,14,active?Mint:Steel,true);
            Txt(box.xMax-42,box.y+3,34,30,""+(i+4),16,Steel,true);
            string brief=gem switch {
                Support.Chain=>"跳向更多敌人",Support.Echo=>"延时再触发一次",Support.Focus=>"增伤，缩小范围",
                Support.Draw=>"聚拢轻敌",Support.Drain=>"回复生命和能量",_=>"追踪最初目标"};
            Txt(box.x+70,box.y+31,box.width-80,31,hot||Inspecting?SupportText(gem):brief,15,hot||Inspecting?Ivory:Steel);
        }
        LinkWheel(main);GemReadout(main);
        Rule(58,613,1164);
        WorkshopKey(SuggestGem,"F   推荐搭配",false,Gold);
        WorkshopKey(SwitchGem,_draft.off?"X   启用":"X   停用",false,_draft.off?Coral:Steel);
        Txt(373,628,474,29,"← → 选孔   ·   点击辅石镶入或卸下",15,Ivory,true);
        Txt(373,656,474,29,Inspecting&&NativePath?PathTitle+"   ·   "+PathBond:"按住 Shift   详细数值",14,Steel,true);
        WorkshopKey(CancelGem,"Esc   取消",false,Steel);
        WorkshopKey(ApplyGem,_training?"Enter   开始试炼":"Enter   应用搭配",true,Gold);
    }
    void GemReadout(Color tint){
        float x=390,w=458;
        BandUI(x,438,w,160,tint,.93f);
        int count=LinkCount;
        float factor=GemPower(_draft,count)*Power;
        string amt=(StoneDamage(_draft.stone)*factor).ToString("0.#");
        int radius=RoundToInt(GemRadius(_draft,count));
        string cd=GemCooldown(_draft,count).ToString("0.##");
        string titleText=_draft.off?"宝石已停用":BindingTitle(_draft)+"   →   "+GemTitle(_draft);
        Txt(x+8,443,w-16,34,titleText,20,_draft.off?Coral:Ivory,true,true);
        string detail=_draft.stone switch{
            Stone.Anchor=>"落雷 "+amt+"，"+gemLinks.anchorLife.ToString("0.##")+" 秒内再命中可引雷 3 次\n每次追加 "+(gemLinks.anchorCharge*factor).ToString("0.#")+" 伤害  ·  锚圈半径 "+radius,
            Stone.Meteor=>gemLinks.fallDelay.ToString("0.##")+" 秒后陨火坠落\n半径 "+radius+" 内造成 "+amt+" 范围伤害",
            _=>"在自身周围 "+radius+" 内搜寻敌人\n依次放出 3 枚飞刃，每枚 "+amt+" 伤害"
        };
        if(!Inspecting&&!new Rect(x,438,w,160).Contains(MousePoint())){
            Txt(x+10,480,w-20,54,_draft.off?"停用中":StoneText(_draft.stone),17,tint,true);
            Fill(x+30,542,w-60,1,A(tint,.23f));
            if(!_draft.off)Txt(x+11,551,w-22,34,"单体全中 "+SoloDamage(_draft,count).ToString("0.#")+"    ·    冷却 "+cd+" 秒",16,Ivory,true);
            return;
        }
        Txt(x+10,481,w-20,55,detail,17,tint,true);
        Fill(x+30,542,w-60,1,A(tint,.23f));
        int family=(int)_draft.binding;
        string familyInfo=_training?groups[family]+"两件":groups[family]+" "+Min(school[family],2)+"/2";
        string bonus=familyInfo+(Resonant(_draft)?" 已共鸣":" 可共鸣")+"  +"+Percent(gemLinks.pairPower-1);
        string total=_draft.off?"已停用":"单体全中 "+SoloDamage(_draft,count).ToString("0.#");
        Txt(x+11,551,w-22,34,total+"    /    冷却 "+cd+" 秒    /    "+bonus,15,Resonant(_draft)?Gold:Steel,true);
    }
}
