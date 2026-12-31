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
    // Openings require at most 100 C and only use the stock common to all landing stalls.
    // The second step uses goods carried permanently by full merchants.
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
            "q0 a s/e3 e31/r3 r31/d0",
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
            for(int j=1;j<p.open[i];j++)cost+=DB.slots[j-1];
        }
        foreach(byte a in p.socket)if(a!=0)cost+=Token(a).price;
        return cost;
    }

    string DawnPlansDir=>_auditWorld?_auditRoot:Path.Combine(Application.persistentDataPath,"WhiteSail");
    string DawnPlanFile=>Path.Combine(DawnPlansDir,"market-plan-422-trial-"+role+".json");
    string DawnPreviousPlan=>Path.Combine(DawnPlansDir,"market-plan-"+role+".json");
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
    static int DawnHeld(DawnKit kit,int code){
        int v=kit.pack[code];
        for(int i=0;i<4;i++)if(kit.cores[i]==code)v++;
        for(int i=0;i<16;i++)if(kit.socket[i]==code)v++;
        return v;
    }
    bool DawnDesired(DawnItem a){
        if(a==null||_dawnSavedPlan==null||DawnSubject!=this)return false;
        return DawnHeld(_dawnSavedPlan,a.code)>DawnHeld(Gear,a.code);
    }
    void DawnPlanCard(float x,float y){
        bool saved=_dawnSavedPlan!=null&&_dawnStyleIndex<0;
        int scheme=Clamp(_dawnStyleIndex,0,3);
        var plan=saved?_dawnSavedPlan:_dawnPresets[scheme,_dawnStage];
        string title=saved?"我的收藏":"推荐  ·  "+DawnSets[role,scheme];
        WOneLine(title,x,y+54,240,44,22,creamDawn,1,true);
        if(DawnButton("收藏",x+244,y+59,88,35,DawnActive,saved,_dawnSavedPlan!=null,16)){_dawnStyleIndex=-1;_dawnConfirm=0;return;}
        if(DawnButton("换一套推荐",x+342,y+59,194,35,wWarm,false,true,17)){
            _dawnStyleIndex=(_dawnStyleIndex+1)%4;_dawnConfirm=0;Play("MarketTick",.52f);return;
        }
        if(!saved)for(int j=0;j<3;j++){
            if(DawnButton(DawnMilestones[j]+"   "+_dawnPrices[scheme,j]+" C",x+j*182,y+104,172,34,DawnActive,_dawnStage==j,true,16)){
                _dawnStage=j;_dawnConfirm=0;Play("MarketTick",.53f);return;
            }
        }
        int total=0,need=0,locked=0,count=0,holes=0,dark=0;bool wearing=true;
        for(int row=0;row<4;row++){
            var core=plan.Row(row);float top=y+(saved?111+row*98:146+row*89);
            Fade(x,top,536,saved?91:84,Color.Lerp(DawnBlock,DawnHues[row],.071f),DawnPanelDeep);
            Frame(x,top,536,saved?91:84,A(DawnPanelEdge,.72f),1);
            Box(x,top,4,saved?91:84,DawnHues[row]);
            for(int k=1;k<plan.open[row];k++){
                total+=DB.slots[k-1];
                if(k>=Gear.open[row]){need+=DB.slots[k-1];locked+=DB.slots[k-1];holes++;}
            }
            for(int j=0;j<5;j++){
                int pos=row*4+j-1;
                var a=j==0?core:Token(plan.socket[pos]);
                float left=x+10+j*105;
                if(a==null){
                    WBegin();WStar(new XY(left+47,top+42),6,8,DawnPanelEdge);GL.End();continue;
                }
                int copies=1;
                if(j>0)for(int t=0;t<pos;t++)if(plan.socket[t]==a.code)copies++;
                bool held=DawnHeld(Gear,a.code)>=copies;
                if(j==0){if(Gear.Row(row)!=a)wearing=false;}
                else{
                    if(Gear.Count(row,a.code,(row+1)*4)<plan.Count(row,a.code,pos+1))wearing=false;
                    if(!plan.lit[pos])dark++;
                }
                if(a.price>0){total+=a.price;if(!held){need+=a.price;count++;}}
                bool hot=Hot(left,top+3,99,80);
                if(hot)Frame(left,top+3,99,80,A(wWarm,.82f));
                DawnIcon(a.icon,left+23,top+4,50,held?1:.71f);
                WOneLine(a.name,left+2,top+51,95,32,16,j>0&&!plan.lit[pos]?DawnNo:held?DawnActive:wSilver);
                if(!held){WBegin();WStar(new XY(left+78,top+15),5,7,wWarm);GL.End();}
                if(Tap(hot)){
                    _dawnFor=-1;
                    bool bag=Gear.pack[a.code]>0&&!_dawnSchool;
                    DawnBrowse(a,row,bag?1:0);
                    return;
                }
            }
        }
        string cost=_dawnSchool?"原价合计 "+total+" C   ·   含必要开槽费用":
            wearing&&holes==0?"目标已装好   ·   "+(dark>0?dark+" 颗按方案处于灰色":"所需招式与宝石均已生效"):
            count+holes==0?"物品和槽位已备齐   ·   去背包装上":"缺 "+count+" 件和 "+holes+" 格    原价 "+need+" C   ·   开槽自付 "+locked+" C";
        WOneLine(cost,x,y+503,536,39,19,wWarm,1,true);
        string tip=dark>0?"这套有 "+dark+" 颗暂未生效。点击灰色宝石查看原因。":
            saved?"金星是缺件。点击图标查看，开槽费用只能自己出。":
            InCourt?_dawnStage==0?"开场带来的 "+DB.start+" C 就能买齐，可以留钱。":"先买需要的招式。开槽只能自己付钱。":
            _dawnStage==0?"渡口就有货。100 C 够买整套，余款可以留到下一站。":
            _dawnStage==1?"途中商人备齐这些货。点图标查看，再决定自己买还是求购。":
            "试招场可一键试装。出征集齐全套可能需要队友帮忙。";
        WOneLine(tip,x,y+541,535,38,16,wSilver,1);
        bool same=DawnSame(Gear,_dawnSavedPlan);
        int chosen=_dawnConfirm;
        void Save(int kind,DawnKit source){
            if(_dawnSavedPlan!=null&&chosen!=kind){_dawnConfirm=kind;return;}
            DawnSavePlan(source);
        }
        float size=_dawnSchool?171:262;
        if(DawnButton(chosen==1?"确认替换收藏":same?"身上已收藏":"收藏身上这套",x,y+590,size,53,wWarm,false,!same,17))Save(1,Gear);
        if(DawnButton(chosen==2?"确认替换收藏":saved?"已设为目标":"设为目标",x+size+11,y+590,size,53,DawnActive,!saved,!saved,17))Save(2,plan);
        if(_dawnSchool&&DawnButton("试装这套",x+364,y+590,172,53,DawnActive,true,true,18)){DawnTryPlan(plan);return;}
        WOneLine(chosen>0?"每名角色保留一套。再点一次确认替换，切换页面取消。":"每名角色可收藏一套。换到其他方案不会立即购买。",x,y+650,536,35,16,chosen>0?wWarm:DawnMuted,1);
    }
}
