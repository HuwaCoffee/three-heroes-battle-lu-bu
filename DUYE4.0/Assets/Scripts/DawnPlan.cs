using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // One local shopping list per hero. This is a collection of stable item IDs,
    // never a source of money, XP, owned items, or open slots for a voyage.
    int _dawnPlanHero=-1,_dawnStyleIndex=-1,_dawnConfirm;
    DawnKit _dawnSavedPlan;
    readonly DawnKit[,] _dawnPresets=new DawnKit[4,3];
    readonly int[,] _dawnPrices=new int[4,3];
    // Reference plans are wish lists. A route through the market no longer guarantees them.
    static readonly string[,] DawnOpening={
        {
            "q1/e1/r1/d0",
            "q2 q21/e1/r1/d0",
            "q0 a/e1/r1/d0",
            "q0/e1 e11/r1 r12/d0 l"
        },{
            "bq1 n/be1 be12/br1/bd1 bd11",
            "bq2 bq22/be1/br1/bd1",
            "bq3 bq32/be1/br1/bd1",
            "bq1 l/be1 c/br1 br11/bd1"
        },{
            "hq2 hq21/he1/hr1/hd1",
            "hq1 hq12/he1/hr1 hr11/hd1",
            "hq3 hq32/he1/hr1/hd1",
            "hq1 a/he1 he13/hr1 hr11/hd1"
        }
    };
    static readonly string[,] DawnMiddle={
        {
            "q1 n q11 q13/e1 e14/r1/d0",
            "q2 q21 q22/e2 e21/r1 r11/d2",
            "q0 a d/e3 e31/r3 r31/d0",
            "q4 q44 q43/e1 e11/r1 r12/d0 l"
        },{
            "bq1 n bq11/be1 be12 be11/br2 br22/bd1 bd11",
            "bq2 bq22 bq23/be2 be21/br1 br11/bd2",
            "bq3 bq32 bq31/be1 be12/br2 br22/bd1 bd11",
            "bq1 l bq12/be1 c be13/br1 br11 a/bd2 bd21"
        },{
            "hq2 hq21 hq23/he1 he12/hr2 hr21/hd1 hd11",
            "hq1 hq12/he2 he22 he21/hr1 hr11/hd2 hd21",
            "hq3 hq32 hq31/he2 he21/hr1/hd2",
            "hq1 a hq11/he1 he13 he12/hr1 hr11/hd2 hd21"
        }
    };
    static readonly string[] DawnMilestones={"起步","成形","满配"};
    int _dawnStage=2;
    static int DawnSticker(DawnKit p){
        int cost=0;
        for(int i=0;i<4;i++){
            cost+=p.Row(i).price;
            for(int j=1;j<p.open[i];j++)cost+=Token("awl").price;
        }
        foreach(byte a in p.socket)if(a!=0)cost+=Token(a).price;
        return cost;
    }

    string DawnPlansDir=>_auditWorld?_auditRoot:Path.Combine(Application.persistentDataPath,"WhiteSail");
    string DawnPlanFile=>Path.Combine(DawnPlansDir,"market-plan-425-trial-"+role+".json");
    string DawnPreviousPlan{
        get{
            string last=Path.Combine(DawnPlansDir,"market-plan-424-trial-"+role+".json");
            if(!File.Exists(last))last=Path.Combine(DawnPlansDir,"market-plan-423-trial-"+role+".json");
            if(!File.Exists(last))last=Path.Combine(DawnPlansDir,"market-plan-422-trial-"+role+".json");
            return File.Exists(last)?last:Path.Combine(DawnPlansDir,"market-plan-"+role+".json");
        }
    }
    bool DawnPlanLocalOnly=>_portPreview||_inRoom&&_proof!=""&&!_auditWorld;
    DawnKit DawnExample(int style,int stage=2){
        var kit=new DawnKit(role);
        var rows=(stage==0?DawnOpening:stage==1?DawnMiddle:DawnStyles)[role,style].Split('/');
        for(int i=0;i<4;i++){
            var ids=rows[i].Split(' ');kit.cores[i]=Token(ids[0]).code;
            kit.open[i]=(byte)Max(1,ids.Length-1);
            for(int j=1;j<ids.Length;j++)kit.socket[i*4+j-1]=Token(ids[j]).code;
        }
        kit.Rebuild();return kit;
    }
    void DawnLoadPlan(){
        if(role==_dawnPlanHero)return;
        _dawnPlanHero=role;_dawnSavedPlan=null;_dawnConfirm=0;
        for(int i=0;i<4;i++)for(int stage=0;stage<3;stage++){
            var kit=DawnExample(i,stage);
            _dawnPresets[i,stage]=kit;_dawnPrices[i,stage]=DawnSticker(kit);
        }
        _dawnStyleIndex=0;
        if(DawnPlanLocalOnly)return;
        try{
            var file=new FileInfo(File.Exists(DawnPlanFile)?DawnPlanFile:DawnPreviousPlan);
            if(!file.Exists||file.Length>65536)return;
            var plan=JsonUtility.FromJson<DawnLog>(File.ReadAllText(file.FullName));
            var kit=new DawnKit(role);
            if(plan!=null&&plan.Restore(role,kit)){DawnUpdateLegacyKit(kit);_dawnSavedPlan=kit;_dawnStyleIndex=-1;}
        }catch(Exception e){Debug.LogWarning("收藏读取失败  "+e.Message);}
    }
    static bool DawnSame(DawnKit left,DawnKit right){
        if(left==null||right==null)return false;
        for(int i=0;i<4;i++)if(left.cores[i]!=right.cores[i])return false;
        for(int i=0;i<16;i++)if(left.socket[i]!=right.socket[i])return false;
        return true;
    }
    void DawnSavePlan(DawnKit source){
        var k=new DawnKit(role);
        var p=new DawnLog{level=1,slots=new string[20]};
        for(int row=0;row<4;row++){
            p.slots[row*5]=source.Row(row).id;
            // Do not price or reserve blank slots simply because the yard has them unlocked.
            int n=4;
            while(n>1&&source.socket[row*4+n-1]==0)n--;
            for(int j=0;j<4;j++)p.slots[row*5+j+1]=j>=n?"-":Token(source.socket[row*4+j])?.id??"";
        }
        if(!p.Restore(role,k))return;
        if(!DawnPlanLocalOnly){
            string file=DawnPlanFile;
            try{
                Directory.CreateDirectory(Path.GetDirectoryName(file));
                File.WriteAllText(file+".pending",JsonUtility.ToJson(p));
                if(File.Exists(file))File.Replace(file+".pending",file,null);
                else File.Move(file+".pending",file);
            }catch(Exception e){
                Debug.LogWarning("收藏保存失败  "+e.Message);DawnSay("未能保存，请检查存档目录。原方案不变",true);return;
            }
        }
        _dawnSavedPlan=k;_dawnStyleIndex=-1;_dawnConfirm=0;
        Play("JadeSet",.51f,.89f);
        DawnSay(DawnPlanLocalOnly?"已记在本次预览内":"已收藏这套方案   ·   下场出征认准金星，需自行获取装备");
    }
    void DawnTryPlan(DawnKit plan){
        if(!_dawnSchool||_inRoom||plan==null)return;
        Array.Copy(plan.cores,Gear.cores,4);Array.Copy(plan.socket,Gear.socket,16);
        _dawnCrowd=!plan.Row(0).valid.Contains("n");_dawnSentry=false;
        _dawnRehearsal=false;
        DawnStudyReset();Gear.stamp++;
        Play("JadeSet",.71f,.92f);Tell("已在试招场装上方案   ·   F 调整   T 重置",2,3.6f);
    }
    // Each physical stone can cover only one target. Reserve restricted grades
    // first, using the lowest qualifying stone, before budgeting any hammers.
    sealed class PlanSupply {
        public readonly int[] cover=new int[16],forge=new int[16];
        readonly int[] left=new int[256];
        public int hammers;
        public void Match(DawnKit kit,DawnKit plan){
            Array.Clear(cover,0,16);Array.Clear(forge,0,16);hammers=0;
            for(int i=0;i<left.Length;i++)left[i]=kit.pack[i];
            foreach(int c in kit.socket)if(c>0)left[c]++;
            for(int grade=3;grade>=0;grade--)for(int i=0;i<16;i++){
                var a=Token(plan.socket[i]);if(a==null||a.rank!=grade)continue;
                for(var alt=a;alt!=null;alt=alt.Next){
                    if(left[alt.code]<=0)continue;
                    cover[i]=alt.code;left[alt.code]--;break;
                }
            }
            for(int steps=1;steps<=2;steps++)for(int i=0;i<16;i++){
                var a=Token(plan.socket[i]);
                if(cover[i]>0||forge[i]>0||a==null||a.rank<=steps)continue;
                var from=Token(a.Family+(a.rank-steps==1?"":"_2"));
                if(left[from.code]<=0)continue;
                left[from.code]--;forge[i]=from.code;hammers+=steps;
            }
        }
        public static bool Fits(DawnItem ask,DawnItem a)=>a!=null&&(ask==a||
            ask.Universal&&a.Universal&&a.Family==ask.Family&&a.rank>=ask.rank);
        public static bool Worn(DawnKit kit,DawnKit plan,int row,DawnItem ask){
            int available=0,expected=0;
            for(int t=4*row;t<4*row+4;t++){
                if(Fits(ask,Token(plan.socket[t])))expected++;
                if(Fits(ask,Token(kit.socket[t])))available++;
            }
            return available>=expected;
        }
    }
    readonly PlanSupply _planSupply=new();
    bool DawnDesired(DawnItem a){
        var goal=_dawnSavedPlan;
        if(a==null||goal==null||DawnSubject!=this)return false;
        if(a.id=="awl"){
            int need=0;
            for(int r=0;r<4;r++)need+=Max(0,goal.open[r]-Gear.open[r]);
            return need>Chisels;
        }
        if(a.Core)return goal.Row(a.slot)==a&&!Gear.Carries(a.code);
        _planSupply.Match(Gear,goal);
        if(a.id=="mallet")return _planSupply.hammers>Embers;
        for(int i=0;i<16;i++){
            var ask=Token(goal.socket[i]);
            if(ask!=null&&_planSupply.cover[i]==0&&_planSupply.forge[i]==0&&PlanSupply.Fits(ask,a))return true;
        }
        return false;
    }
    void ViewGoalPiece(DawnItem piece,int row,bool held,bool forge){
        _dawnFor=-1;
        if(!_dawnSchool){
            if(Gear.pack[piece.code]>0){DawnBrowse(piece,row,1);return;}
            if(held||forge){
                for(int at=0;at<16;at++)if(Gear.socket[at]==piece.code){
                    DawnPage(-1);
                    if(forge)PouchTool(at,false);else PouchSelect(at);
                    return;
                }
            }
            int site=DawnNear();
            if(!held&&site>=0&&piece.Universal){
                foreach(var alt in Wares(site,role)){
                    if(PlanSupply.Fits(piece,alt)&&!Gear.sold.Contains(DawnSku(site,alt.code))){
                        DawnBrowse(alt,row,0);return;
                    }
                }
            }
        }
        DawnBrowse(piece,row,held&&!_dawnSchool?3:0);
    }
    void BlueprintPanel(float x,float y){
        bool saved=_dawnSavedPlan!=null&&_dawnStyleIndex<0;
        int scheme=Clamp(_dawnStyleIndex,0,3);
        var plan=saved?_dawnSavedPlan:_dawnPresets[scheme,_dawnStage];
        string title=saved?"我的收藏":"推荐   /   "+DawnSets[role,scheme];
        ForgeText(title,x+34,y+93,394,58,29,RelicText,1,2);
        if(RuneButton("收藏",x+469,y+99,155,43,saved,_dawnSavedPlan!=null)){_dawnStyleIndex=-1;_dawnConfirm=0;return;}
        if(RuneButton("下一套推荐",x+631,y+99,278,43)){_dawnStyleIndex=(_dawnStyleIndex+1)%4;_dawnConfirm=0;return;}
        if(!saved)for(int j=0;j<3;j++){
            if(RuneButton(DawnMilestones[j]+"    "+_dawnPrices[scheme,j]+" C",x+30+j*296,y+158,287,43,_dawnStage==j)){
                _dawnStage=j;_dawnConfirm=0;return;
            }
        }
        else ForgeText("我的目标只保留搭配，不会带入物品、钱币或已开孔位。",x+35,y+157,864,44,19,RelicAsh,1);
        int need=0,count=0,holes=0,dark=0;bool wearing=true;string groupOnly=null;
        _planSupply.Match(Gear,plan);
        int smith=Max(0,_planSupply.hammers-Embers);
        for(int row=0;row<4;row++){
            float top=y+224+row*126;
            Etch(x+29,top,880,115,RelicLine,.87f);
            ForgeImage("hKey"+row,x+50,top+43,row==3?100:77,26);
            int missing=Max(0,plan.open[row]-Gear.open[row]);
            holes+=missing;
            for(int j=0;j<5;j++){
                int pos=row*4+j-1;
                var a=j==0?plan.Row(row):Token(plan.socket[pos]);
                float left=x+172+j*146;
                if(a==null){
                    ForgeText(j>plan.open[row]?"－":"空孔",left,top+23,134,70,17,RelicSteel);continue;
                }
                if(SingleShelf&&NeedsPartner(a))groupOnly=a.name;
                bool held=j==0?Gear.Carries(a.code):_planSupply.cover[pos]!=0;
                bool forge=j>0&&_planSupply.forge[pos]>0;
                var actual=j==0?a:held?Token(_planSupply.cover[pos]):forge?Token(_planSupply.forge[pos]):a;
                if(j==0){if(Gear.Row(row)!=a)wearing=false;}
                else{
                    if(!PlanSupply.Worn(Gear,plan,row,a))wearing=false;
                    if(!plan.lit[pos])dark++;
                }
                if(a.price>0&&!held&&!forge){need+=a.price;count++;}
                bool hot=Hot(left,top+4,137,107);
                if(hot){Frame(left,top+4,137,107,A(RelicBrass,.88f));_pouchHover=a;}
                RelicItem(a,left+31,top+4,76,held?1:.77f);
                ForgeText(a.name,left+3,top+75,131,32,17,j>0&&!plan.lit[pos]?RelicRed:held?RelicBlue:RelicText);
                if(forge||held&&actual!=a)ForgeText(forge?"待锻":"已达标",left+91,top+4,49,27,15,forge?RelicFire:RelicBlue);
                else if(!held){WBegin();WStar(new XY(left+113,top+20),5,8,RelicLight);GL.End();}
                if(Tap(hot)){ViewGoalPiece(actual,row,held,forge);return;}
            }
        }
        int chisels=Max(0,holes-Chisels);need+=chisels*Token("awl").price+smith*Token("mallet").price;
        ForgeText("金星标出缺件。高阶宝石可抵同类低阶。点「待锻」查看可淬炼的宝石。",x+31,y+741,879,42,18,RelicAsh,1);
        Etch(x+948,y+413,476,380,RelicLine,.95f);
        string cost=wearing&&holes==0?"已按目标装配":count+chisels+smith==0?_planSupply.hammers>0?"材料已齐，可以淬炼":"物品已齐，去背包装配":"还需约 "+need+" C";
        ForgeText(_dawnSchool?"试装整套方案":cost,x+973,y+431,420,53,26,RelicLight,1,2);
        ForgeText("还缺   装备 "+count+"    ·    刻印凿 "+chisels+"    ·    余烬锤 "+smith,x+975,y+487,413,42,18,RelicBrass,1);
        RuneLine(x+973,y+539,422,RelicLine);
        string tip=groupOnly!=null?"「"+groupOnly+"」需要队友。单人行商不会出售这颗专属。":dark>0?dark+" 颗宝石暂不生效，调整核心或孔位后再试。":
            _planSupply.hammers>0?"预留 "+_planSupply.hammers+" 柄锤淬炼已有宝石。请先装入目标孔，再使用余烬锤。":
            "需再开 "+holes+" 孔。按缺件原价估算。队友可代买宝石，锻具请自己购买。";
        ForgeText(tip,x+976,y+548,413,76,18,RelicAsh,1,.7f,true);
        bool same=DawnSame(Gear,_dawnSavedPlan);
        int chosen=_dawnConfirm;
        void Save(int kind,DawnKit source){
            if(_dawnSavedPlan!=null&&chosen!=kind){_dawnConfirm=kind;return;}
            DawnSavePlan(source);
        }
        if(RuneButton(chosen==1?"确认覆盖收藏":same?"已收藏身上这套":"收藏身上这套",x+971,y+646,207,52,false,!same,17))Save(1,Gear);
        if(RuneButton(chosen==2?"确认覆盖收藏":saved?"已设为目标":"设为目标",x+1185,y+646,211,52,!saved,!saved,17))Save(2,plan);
        if(_dawnSchool){
            if(RuneButton("试装这套",x+971,y+709,425,58,true))DawnTryPlan(plan);
        }else ForgeText(chosen>0?"每名角色只保留一套。再点一次确认覆盖。":"每名角色可收藏一套，目标物品在行商处标星。",x+971,y+702,425,72,17,chosen>0?RelicFire:RelicAsh,1,.6f,true);
    }
}
