using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    enum Leaf { None, Blessings, Hero, Pouch, Growth, Map, Stall, Lesson }
    struct Mark {
        public Leaf leaf;
        public int row,inspect,slot,selected,page,shelf,shop,buyer,period,book,skill,stamp;
    }
    // One trail per player, independent of the shared market and map snapshot.
    readonly Mark[] _trailPages=new Mark[8];
    int _trailCount,_fieldPage;
    bool _turning;
    int wildPage{
        get=>_fieldPage;
        set{
            _fieldPage=value;
            if(value==0&&!_turning){_trailCount=0;_pouchDrag=-1;_pouchPreview=0;}
        }
    }
    Leaf CurrentLeaf=>wildPage switch {
        1=>Leaf.Map,2=>Leaf.Hero,3=>Leaf.Blessings,
        4=>AtStall?Leaf.Stall:_dawnTab==0?Leaf.Lesson:_dawnTab==2?Leaf.Growth:Leaf.Pouch,
        _=>Leaf.None
    };
    static string LeafName(Leaf leaf)=>leaf switch {
        Leaf.Blessings=>"赐福",Leaf.Hero=>"属性",Leaf.Pouch=>"装配",Leaf.Growth=>"锻体",
        Leaf.Map=>"地图",Leaf.Stall=>"行商",Leaf.Lesson=>"试装",_=>"战斗"
    };
    string BackLabel=>_trailCount==0?"Esc   返回":"Esc   回到"+LeafName(_trailPages[_trailCount-1].leaf);
    Mark RememberPage()=>new Mark{
        leaf=CurrentLeaf,row=_dawnRow,inspect=_dawnInspect,slot=_dawnSlot,selected=_dawnSelected,
        page=_dawnPage,shelf=_dawnShelf,shop=_dawnShop,buyer=_dawnFor,
        period=Market==null?0:StockPeriod,book=_wBook,skill=_wSkill,stamp=Gear?.stamp??-1
    };
    bool CanVisit(Leaf page)=>page switch{
        Leaf.Blessings=>!InCourt,
        Leaf.Map=>wild!=null&&!_dawnSchool,
        Leaf.Stall=>!_dawnSchool&&DawnNear()>=0,
        Leaf.Lesson=>_dawnSchool,
        _=>true
    };
    void VisitPage(Leaf page,bool toggle=false){
        if(page==Leaf.None||Gear==null||h==null||h.hp<=0||!CanVisit(page))return;
        if(AtStall&&_stallOrder?.pending==true||PouchWaiting&&wildPage==4&&!AtStall)return;
        if(page==CurrentLeaf){if(toggle)PreviousPage();return;}
        if(_trailCount>0&&_trailPages[_trailCount-1].leaf==page){PreviousPage();return;}
        if(wildPage!=0){
            // Drop the earliest visit on very long trails, keeping every recent step.
            if(_trailCount==_trailPages.Length){
                System.Array.Copy(_trailPages,1,_trailPages,0,--_trailCount);
            }
            if(_trailCount<_trailPages.Length)_trailPages[_trailCount++]=RememberPage();
        }
        TurnPage(page);
    }
    void TurnPage(Leaf page){
        pendingClick=null;click=false;_pouchDrag=-1;_pouchPreview=0;_pouchHover=null;
        _turning=true;
        try{
            switch(page){
                case Leaf.Hero:case Leaf.Blessings:
                    wildPage=page==Leaf.Hero?2:3;_wBook=0;_wSkill=-1;break;
                case Leaf.Map: wildPage=1;_mapLife=h.hp;break;
                case Leaf.Stall: DawnPage(DawnNear());break;
                case Leaf.Lesson:DawnPage(0);break;
                case Leaf.Pouch: DawnPage(-1);break;
                case Leaf.Growth: SatchelPage(2);break;
            }
        }finally{_turning=false;}
    }
    void PreviousPage(){
        pendingClick=null;click=false;
        if(AtStall&&_stallOrder?.pending==true)return;
        if(wildPage==4&&!AtStall&&_dawnTab==1){
            if(_pouchDrag>0){_pouchDrag=-1;return;}
            if(_pouchPreview!=0){int spot=_dawnInspect;PouchSelect(_pouchPreview==1?16+spot/4:spot);return;}
        }
        while(_trailCount>0){
            Mark m=_trailPages[--_trailCount];
            if(Gear==null||!CanVisit(m.leaf))continue;
            if(m.leaf==Leaf.Stall&&(m.shop!=DawnNear()||m.period!=StockPeriod))continue;
            TurnPage(m.leaf);
            if(m.leaf==Leaf.Blessings||m.leaf==Leaf.Hero){_wBook=m.book;_wSkill=m.skill;}
            if(m.leaf==Leaf.Pouch||m.leaf==Leaf.Growth||m.leaf==Leaf.Lesson){
                _dawnPage=m.page;_dawnShelf=m.shelf;_dawnRow=m.row;
                if(m.leaf==Leaf.Growth||m.stamp==Gear.stamp){
                    _dawnSelected=m.selected;_dawnInspect=m.inspect;_dawnSlot=m.slot;
                }else{
                    _dawnSelected=0;_dawnInspect=16+m.row;_dawnSlot=-1;
                }
            }else if(m.leaf==Leaf.Stall){
                if(m.buyer>=0&&m.buyer<3&&_inRoom&&WorldDawn.WildPlayer(m.buyer)?.Gear!=null)
                    StallChangeBuyer(WorldDawn.WildPlayer(m.buyer),m.buyer);
                var a=Token(m.selected);
                if(a!=null&&System.Array.IndexOf(_stockView,a)>=0){StallSelect(a);_dawnRow=m.row;}
            }
            return;
        }
        if(InCourt)CourtClose();
        else{wildPage=0;_dawnShop=-1;_menuLeftHeld=Input.GetMouseButton(0);_attackPressed=mouseAim=false;}
    }
    bool FieldPageKey(){
        if(Key(KeyCode.P)||Key(KeyCode.B)&&!_rescuePractice)VisitPage(Leaf.Pouch,true);
        else if(Key(KeyCode.K))VisitPage(Leaf.Growth,true);
        else if(Key(KeyCode.Tab))VisitPage(InCourt?Leaf.Hero:Leaf.Blessings,true);
        else if(Key(KeyCode.M)&&!InCourt&&!_dawnSchool)VisitPage(Leaf.Map,true);
        else if(Key(KeyCode.F)&&wildPage!=0&&(_dawnSchool||AtStall||DawnNear()>=0))
            VisitPage(_dawnSchool?Leaf.Lesson:Leaf.Stall,true);
        else return false;
        return true;
    }
    // Map-only navigation. Keep combat keys and both mouse buttons captured,
    // while allowing movement and the same world clock as the host.
    bool MovingAtlas=>wild!=null&&wild.daylight&&wild.mist.round>0&&!_dawnSchool&&!_dawnDrill&&
        wildPage==1&&!_portOpen&&wh!=null&&wh.source==-1&&_overlay==Overlay.None;
    CombatInput AtlasInput()=>AtlasWalk(Application.isFocused?WalkKeys():0);
    CombatInput AtlasWalk(int keys)=>new CombatInput{keys=MovingAtlas?keys&15:0};
    bool PauseForJournal(){
        bool hadPanel=WildModal;
        int cmd=WildInput();if(cmd!=0)WildCommand(0,cmd,wildPoint);
        if(hadPanel&&!WildModal){
            _menuLeftHeld=Input.GetMouseButton(0);_attackPressed=mouseAim=false;
        }
        if(!WildModal){Controls();return false;}
        ApplyCombat(AtlasInput());
        return !MovingAtlas;
    }
    float _mapLife;
    void CheckMapDanger(){
        if(!MovingAtlas)return;
        // Repeated mist ticks must not lock an escaping player out of the map.
        if(h.hp<=0||h.hp<_mapLife&&!wild.inFog(h.p)){
            wildPage=0;_dawnShop=-1;pendingClick=null;click=false;wildClick=0;
            _menuLeftHeld=Input.GetMouseButton(0);_attackPressed=mouseAim=false;_awaitUp=true;
        }
        _mapLife=h.hp;
    }
    string JournalTime=>InCourt?CourtPanelTip:_dawnDrill?"合练暂停":_dawnSchool?"试招场":
        _inRoom?"联机中   "+WTime(wild.left):"已暂停";
    // All character pages, including the map, share this same 1440-by-850 canvas.
    bool JournalFrame(float x,float y){
        Leaf page=CurrentLeaf;
        SatchelScene(x,y);
        ForgeText(LeafName(page),x+78,y+5,110,65,38,RelicText,1,8);
        ForgeText(Titles[role]+"   Lv. "+wh.level,x+188,y+8,169,61,20,RelicBrass,1);
        RelicSprite(7,x+361,y+16,42,42);
        ForgeText(Gear.cash+" C",x+410,y+9,83,57,21,RelicText,1);
        int free=wh.level/3-wh.spent;
        bool Link(Leaf target,string text,int column){
            if(!CanVisit(target))return false;
            if(!RuneButton(text,x+495+column*126,y+16,121,44,page==target,true,18)||page==target)return false;
            VisitPage(target);return true;
        }
        if(Link(Leaf.Blessings,"Tab  赐福",0)||Link(Leaf.Hero,InCourt?"Tab  属性":"角色属性",1)||
           Link(Leaf.Pouch,"P  装配",2)||Link(Leaf.Growth,"K  锻体"+(free>0?" +"+free:""),3)||
           Link(Leaf.Map,"M  地图",4)||Link(_dawnSchool?Leaf.Lesson:Leaf.Stall,_dawnSchool?"F  试装":"F  行商",5))return false;
        if(RuneButton(BackLabel,x+1258,y+16,158,44,false,true,17)){PreviousPage();return false;}
        ForgeImage("rule",x+12,y+75,1415,1.5f);
        return true;
    }
    void JournalFoot(float x,float y,string hint="",bool note=false){
        RuneLine(x+10,y+804,1416,RelicBrass);
        if(hint!="")ForgeText(hint,x+29,y+807,906,41,18,note?RelicLight:RelicAsh,1,.6f);
        ForgeText(JournalTime,x+947,y+807,464,41,17,_inRoom?RelicFire:RelicAsh,2);
    }
}
