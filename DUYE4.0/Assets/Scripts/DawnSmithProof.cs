using System;
using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    bool _proofHeld,_proofRelease,_proofRight;
    int SmithClick(float x,float y,bool send=true){
        _stallAuditPointer=new XY(x,y);UIClick(cx-720+x,cy-425+y);
        int cmd=WildInput();
        if(send&&cmd!=0)WildCommand(0,cmd,wildPoint);
        cam.Render();return cmd;
    }
    void DropGiftInAudit()=>SmithClick(1044,751);
    void CheckSmithUI(RenderTexture target){
        void Check(bool a,string b)=>WildAssert(a,"inlay "+b);
        void Shot(string title){_stallAuditPointer=null;WildShot(title);}
        XY GemAt(int slot)=>slot>=16?new XY(127,161+(slot-16)*111):new XY(405+slot%4*146,161+slot/4*111);
        XY BagAt(int code){
            DawnList();
            int slot=_dawnGoods.IndexOf(code)-_dawnPage*PouchPageSize;
            if(slot<0||slot>=PouchPageSize)throw new InvalidOperationException("hidden inventory item "+code);
            return new XY(74+slot%8*114,650+slot/8*97);
        }
        void Drag(int source,int code,int destination){
            var start=source<0?BagAt(code):GemAt(source);
            _proofHeld=true;
            try{
                if(SmithClick(start.x,start.y)!=0||_pouchDrag!=code||_pouchSource!=source)throw new InvalidOperationException("start drag "+code);
                _stallAuditPointer=destination>=0?GemAt(destination):destination==-2?new XY(1289,344):new XY(137,649);
                cam.Render();
                if(!_pouchMoved||_pouchDrag!=code)throw new InvalidOperationException("move drag "+code);
                _proofHeld=false;_proofRelease=true;cam.Render();
                if(_pouchDrag!=-1)throw new InvalidOperationException("release drag");
            }finally{_proofHeld=_proofRelease=false;}
            int command=WildInput();if(command!=0)WildCommand(0,command,wildPoint);cam.Render();
        }
        void Secondary(XY at){
            _stallAuditPointer=at;_proofRight=true;
            try{cam.Render();}finally{_proofRight=false;}
            int command=WildInput();if(command!=0)WildCommand(0,command,wildPoint);cam.Render();
        }
        int cash=Gear.cash;var stone=Token("d");int gem=stone.code;
        SmithClick(555,157);Check(_pouchPreview==1&&Chisels==1,"hole preview before spend");
        Shot("07a-hole");
        SmithClick(1026,751);Check(Chisels==1&&_pouchPreview==0,"cancel keeps awl");
        Drag(-1,Token("awl").code,1);Check(_pouchPreview==1&&Gear.open[0]==1,"drag chisel previews only");
        SmithClick(222,578);Check(_pouchPreview==0&&_dawnInspect==16&&_dawnSlot==-1&&Chisels==1,"filter closes pending preview");
        SmithClick(555,157);int req=SmithClick(1268,751,false);
        Check(Chisels==1&&Gear.open[0]==1&&PouchWaiting&&req!=0,"wait for host before spending");
        WildCommand(0,req,wildPoint);cam.Render();WildCommand(0,req,wildPoint);
        Check(!PouchWaiting&&Gear.open[0]==2&&Chisels==0&&Gear.cash==cash,"one chisel for exactly one hole");
        _stallAuditTime+=.13f;Shot("07b-impact");_stallAuditTime+=1;_dawnNewsEnd=0;
        SmithClick(700,157);SmithClick(1245,751);
        Check(Gear.open[0]==2&&Gear.cash==cash,"money cannot replace a chisel");
        SmithClick(1026,751);
        Drag(-1,Token("mallet").code,0);Check(_pouchPreview==2&&Embers==1,"drag hammer previews only");
        SmithClick(1026,751);SmithClick(404,156);SmithClick(1312,745);
        Check(_pouchPreview==2&&Embers==1&&PouchAt(0)==gem,"inspect current and next grade");
        Shot("07c-temper");
        req=SmithClick(1249,742);WildCommand(0,req,wildPoint);
        Check(Embers==0&&Gear.cash==cash&&PouchAt(0)==stone.Next.code&&Abs(DawnDamage(0)-1.22f)<.0001f,"upgrade kept position changed damage");
        _stallAuditTime+=.14f;Shot("07d-ember");
        _stallAuditTime+=1;_dawnNewsEnd=0;Shot("07e-inlay");
        DawnGive(Token("mallet").code);
        void Act(DawnOp op,int a,int b=0){WildCommand(0,DawnRequest(op,a,b),wildPoint);cam.Render();}
        Act(DawnOp.Temper,0,gem);Check(Embers==1,"stale upgrade refused");
        Act(DawnOp.Temper,0,stone.Next.code);Check(Embers==0&&Gear.socket[0]==stone.Next.Next.code&&Abs(DawnDamage(0)-1.36f)<.0001f,"second tier upgrade");
        DawnGive(Token("mallet").code);Act(DawnOp.Temper,0,stone.Next.Next.code);
        Check(Embers==1,"maximum cannot consume hammer");
        DawnGive(Token("q11").code);Drag(-1,Token("q11").code,-2);
        Check(Gear.pack[Token("q11").code]==1&&Gear.socket[1]==0,"drag cancel outside");
        Drag(-1,Token("q11").code,1);
        Check(Art("q11")&&Gear.socket[1]==Token("q11").code,"drag exclusive from bag");
        Act(DawnOp.Temper,1,Token("q11").code);Check(Embers==1,"exclusive cannot consume hammer");
        Drag(1,Token("q11").code,4);
        Check(!Gear.lit[4]&&Gear.socket[1]==0&&Gear.socket[4]==Token("q11").code&&!Art("q11"),"intentional mismatch occupies grey socket");
        _stallAuditTime+=.96f;_dawnNewsEnd=0;Shot("07f-grey");
        Drag(4,Token("q11").code,0);
        Check(Gear.lit[0]&&Art("q11")&&Gear.socket[4]==stone.Next.Next.code,"atomic occupied swap");
        Drag(4,stone.Next.Next.code,-1);
        Check(Gear.socket[4]==0&&Gear.pack[stone.Next.Next.code]>0,"drag back to bag");
        Drag(-1,stone.Next.Next.code,1);
        Check(Gear.lit[1],"back to earlier row");
        Secondary(GemAt(1));Check(Gear.socket[1]==0&&Gear.pack[stone.Next.Next.code]==1,"secondary to bag");
        Secondary(BagAt(stone.Next.Next.code));Check(Gear.socket[1]==stone.Next.Next.code&&Gear.lit[1],"secondary to socket");
        var extra=Token("n");DawnGive(extra.code);Drag(-1,extra.code,4);Drag(-1,Token("mallet").code,4);
        Check(_pouchPreview==2&&TemperOutcome(4,extra,out bool warn)!=""&&warn&&Embers==1,"warn on inactive temper");
        Shot("07fa-warning");SmithClick(1026,747);Drag(4,extra.code,-1);
        Check(Embers==1&&Gear.socket[4]==0,"cancel leaves hammer");

        Drag(-1,Token("q0").code,16);
        Check(Art("q0")&&!Gear.lit[0]&&Gear.lit[1]&&Gear.open[0]==2,"change core preserves incompatible gems");
        Drag(-1,Token("q1").code,16);Check(Art("q1")&&Art("q11")&&Gear.lit[0],"restored core lights old charm");
        foreach(var item in DB.items)if(!item.Archived&&(item.Universal||item.Tool||item.hero==0&&item.slot==0))DawnGive(item.code);
        _stallAuditTime+=1;_dawnNewsEnd=0;cam.Render();
        Shot("07g-pouch");
        SmithClick(883,576);Check(_dawnPage==1,"pouch second page");
        SmithClick(593,578);Check(_dawnShelf==3&&_dawnGoods.Count==2,"bound tools filter");
        SmithClick(772,37);Check(_dawnTab==2,"physique independent");
        wh.level=3;int spent=wh.spent;Shot("07h-body");SmithClick(1155,753);
        Check(wh.spent==spent+1&&Gear.cash==cash,"growth consumes level point only");
        SmithClick(901,37);SmithClick(438,274);
        Check(_dawnTab==3&&_dawnGoods.Count==18,"codex six families by three ranks");Shot("07i-codex");
        SmithClick(1030,37);SmithClick(731,116);Check(_dawnTab==4,"plans independent");Shot("07j-plan");
        SmithClick(630,37);Check(_dawnTab==1,"return to equipment");
        var sample=new DawnKit(0);var supply=new PlanSupply();var wish=new DawnKit(0);
        var white=Token("n");var moon=white.Next;var gold=moon.Next;
        sample.pack[gold.code]=1;
        wish.socket[0]=white.code;wish.socket[8]=gold.code;
        supply.Match(sample,wish);
        Check(supply.cover[8]==gold.code&&supply.cover[0]==0&&supply.hammers==0,"one superior stone cannot cover two targets");
        sample.socket[0]=moon.code;sample.pack[gold.code]=0;sample.pack[white.code]=1;
        supply.Match(sample,wish);
        Check(supply.cover[0]==white.code&&supply.forge[8]==moon.code&&supply.hammers==1,"reserve exact low grade and cost a single hammer");
        sample.pack[white.code]=0;wish.socket[8]=0;
        supply.Match(sample,wish);
        Check(supply.cover[0]==moon.code&&PlanSupply.Worn(sample,wish,0,white)&&supply.hammers==0,"higher grade covers a lower plan slot");
        wish.socket[1]=moon.code;wish.open[0]=2;sample.open[0]=2;
        Check(!PlanSupply.Worn(sample,wish,0,white)&&PlanSupply.Worn(sample,wish,0,moon),"no double-count when installed");
        sample.socket[1]=white.code;
        Check(PlanSupply.Worn(sample,wish,0,white)&&PlanSupply.Worn(sample,wish,0,moon),"order-independent minimum grades");

        _stallAuditPointer=null;
    }
}
