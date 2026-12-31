using System;
using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    // IDs are stable between builds, atlas indices and wire codes are not.
    [Serializable] sealed class DawnLog {
        public string[] slots;
        public int earn,paid,cash,level;
        public bool Complete=>slots!=null&&slots.Length==20&&level>=1&&level<=15&&
            earn>=0&&earn<65536&&paid>=0&&paid<65536&&cash>=0&&cash<65536;
        public bool Restore(int hero,DawnKit kit){
            if(!Complete||hero<0||hero>=3)return false;
            for(int row=0;row<4;row++){
                var k=slots[5*row];
                if(string.IsNullOrEmpty(k)||!DB.byId.TryGetValue(k,out var a)||!a.Core||a.hero!=hero||a.slot!=row)return false;
                kit.cores[row]=a.code;kit.open[row]=0;
                bool closed=false;
                for(int j=0;j<4;j++){
                    string id=slots[5*row+1+j];
                    if(id=="-"){closed=true;continue;}
                    if(closed)return false;
                    kit.open[row]++;
                    if(string.IsNullOrEmpty(id))continue;
                    if(!DB.byId.TryGetValue(id,out var item)||item.Core)return false;
                    kit.socket[4*row+j]=item.code;
                }
                if(kit.open[row]==0)return false;
            }
            kit.Rebuild();return true;
        }
    }
    // Convert a copy for live play only. Preserve the exact voyage in the journal.
    static bool DawnUpdateLegacyKit(DawnKit kit){
        bool changed=false;
        for(int row=0;row<4;row++){
            var a=kit.Row(row);
            if(a.Archived){kit.cores[row]=DB.basic[a.hero,row];changed=true;}
        }
        for(int j=0;j<16;j++)if(Token(kit.socket[j])?.Archived==true){kit.socket[j]=0;changed=true;}
        if(changed)kit.Rebuild();
        return changed;
    }
    DawnLog DawnRemember(){
        if(Gear==null||_dawnSchool)return null;
        var save=new DawnLog{level=wh.level,cash=Gear.cash,earn=Gear.earned,paid=Gear.paid,slots=new string[20]};
        for(int i=0;i<4;i++){
            save.slots[i*5]=Gear.Row(i).id;
            for(int j=0;j<4;j++)save.slots[i*5+j+1]=j>=Gear.open[i]?"-":Token(Gear.socket[4*i+j])?.id??"";
        }
        return save;
    }
    bool _dawnPicks,_dawnRehearsal;
    DawnLog _dawnLast;
    DawnKit _dawnRecall;
    void DawnRehearse(PortEntry entry){
        if(_inRoom||PortInField||entry.dawn==null)return;
        var result=new DawnKit(entry.hero);if(!entry.dawn.Restore(entry.hero,result))return;
        bool classic=DawnUpdateLegacyKit(result);
        var picks=entry.picks;
        DawnStudy(entry.hero);
        _dawnRehearsal=true;_dawnSentry=false;
        _dawnCrowd=!result.Row(0).valid.Contains("n");
        Array.Copy(result.cores,Gear.cores,4);Array.Copy(result.socket,Gear.socket,16);
        wh.level=entry.dawn.level;WildStats();DawnRefit(true);
        if(picks!=null)foreach(var k in picks){
            if(string.IsNullOrEmpty(k)||k[0]!='$'||wh.spent>=wh.level/3)continue;
            int i=PortPickIndex(k);
            if(i>=catalog.Length&&i<catalog.Length+stats.Length&&Grant(i))wh.spent++;
        }
        DawnStudyReset();
        Tell(classic?"旧版招式已换回斩击与翻滚，旧专属留空。原战报保留。":"已还原这一局的招式、宝石和锻体。试招场全开槽，不带神殿赐福。",2,5.5f);
    }
    bool DawnJournal(PortEntry entry,float x,float y){
        var record=entry.dawn;if(record==null||!record.Complete)return false;
        if(_dawnLast!=record){
            _dawnPicks=false;_dawnLast=record;
            _dawnRecall=new DawnKit(entry.hero);
            if(!record.Restore(entry.hero,_dawnRecall))_dawnRecall=null;
        }
        if(_dawnRecall==null)return false;
        if(DawnButton("终局配装",x,y+69,185,37,DawnActive,!_dawnPicks,true,17))_dawnPicks=false;
        if(DawnButton("赐福与锻体",x+194,y+69,185,37,wWarm,_dawnPicks,true,17))_dawnPicks=true;
        if(_dawnPicks)return false;
        string hint="";
        var k=_dawnRecall;
        for(int i=0;i<4;i++){
            float row=y+115+i*55;
            var a=k.Row(i);
            Box(x,row,380,52,A(DawnBlock,.57f));
            DawnIcon(a.icon,x+3,row+3,46);
            WOneLine(a.name,x+55,row,112,51,18,DawnHues[i],1,true);
            if(Hot(x,row,170,52))hint=DawnLines[i]+"  ·  "+a.play;
            for(int j=0;j<4;j++){
                int at=4*i+j;float left=x+169+j*52;
                if(j>=k.open[i]){DawnIcon(152,left+8,row+10,32,.52f);continue;}
                var stone=Token(k.socket[at]);
                if(stone==null){Diamond(left+23,row+26,7,DawnPanelEdge);Diamond(left+23,row+26,4,wBlack);continue;}
                DawnIcon(stone.icon,left+1,row+4,44,k.lit[at]?1:.35f);
                if(Hot(left,row,50,52))hint=a.name+"  ·  "+stone.name+"    "+(k.lit[at]?stone.tag:"未生效");
            }
        }
        if(hint=="")hint="击败首领 +"+record.earn+" C    花费 "+record.paid+" C    余 "+record.cash+" C";
        WOneLine(hint,x,y+337,380,34,16,wSilver,1);
        bool can=!_inRoom&&!PortInField&&(mode==Mode.Title||mode==Mode.Won||mode==Mode.Lost||mode==Mode.Roster);
        if(DawnButton(can?"去试招场还原配装":"回主菜单后可试招",x,y+377,380,44,DawnActive,can,can,18))DawnRehearse(entry);
        return true;
    }
}
