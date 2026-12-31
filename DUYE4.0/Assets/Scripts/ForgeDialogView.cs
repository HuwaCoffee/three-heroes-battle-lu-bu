using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    bool ForgeGrid=>_forgeDialog is ForgeDialog.Equip or ForgeDialog.Main or ForgeDialog.Preset;
    bool ForgeList=>_forgeDialog is ForgeDialog.Quota or ForgeDialog.Overview;
    bool ForgeAsk=>_forgeDialog is ForgeDialog.Open or ForgeDialog.Reset or ForgeDialog.Remove;
    int ForgeGridRows=>(ForgeChoiceCount+1)/2;
    Rect ForgeDialogRect(){
        float w=ForgeAsk?678:840;
        float ht=ForgeGrid?436+95*ForgeGridRows:ForgeList?278+Max(1,ForgeChoiceCount)*89:
            _forgeDialog==ForgeDialog.Help?702:_forgeDialog==ForgeDialog.Details?546:418;
        return new Rect(960-w*.5f,540-ht*.5f,w,ht);
    }
    Rect ForgeTile(Rect pane,int i)=>ForgeGrid?
        new Rect(pane.x+46+(i%2)*380,pane.y+169+(i/2)*95,368,84):
        new Rect(pane.x+46,pane.y+160+i*89,pane.width-92,80);
    static Rect ForgeDismiss(Rect pane)=>new(pane.xMax-82,pane.y+23,57,60);
    static Rect ForgeCancel(Rect pane)=>new(pane.x+46,pane.yMax-100,(pane.width-106)*.41f,56);
    Rect ForgeAccept(Rect pane){
        float start=ForgeGrid||ForgeAsk?ForgeCancel(pane).xMax+14:pane.x+46;
        return new Rect(start,pane.yMax-100,pane.xMax-46-start,56);
    }
    void ForgeDialogClick(){
        var rect=ForgeDialogRect();
        if(_forgeRight||!rect.Contains(mp)||ForgeDismiss(rect).Contains(mp)||
           (ForgeGrid||ForgeAsk)&&ForgeCancel(rect).Contains(mp)){
            _forgeDialog=ForgeDialog.None;return;
        }
        for(int i=0;i<ForgeChoiceCount;i++){
            if(!ForgeTile(rect,i).Contains(mp))continue;
            _forgeIndex=i;
            if(ForgeList)ForgeConfirm();
            return;
        }
        if(!ForgeAccept(rect).Contains(mp))return;
        if(ForgeList)_forgeDialog=ForgeDialog.None;
        else ForgeConfirm();
    }
    string ForgeDialogTitle()=>_forgeDialog switch{
        ForgeDialog.Equip=>ForgeBase.name+"   ·   "+(ForgeCurrentId==""?"装配强化":"更换强化"),
        ForgeDialog.Main=>ForgeBase.name+"   ·   特殊强化",
        ForgeDialog.Remove=>"卸下「"+FName(ForgeRow[0])+"」",
        ForgeDialog.Quota=>"选择开孔技能",
        ForgeDialog.Open=>"开启黄孔",
        ForgeDialog.Overview=>ForgeBase.name+"   ·   已装强化",
        ForgeDialog.Reset=>"重置配置",ForgeDialog.Preset=>Titles[_forgeHero]+"   ·   快捷搭配",
        ForgeDialog.Details=>FName(ForgeCurrentId)+(_forgeHole<0?"   ·   技能详情":"   ·   强化详情"),
        _=>"强化说明"
    };
    void ForgeDialogPaint(){
        var r=ForgeDialogRect();
        ForgeImage("dialog",r.x-60,r.y-60,r.width+120,r.height+120);
        float x=r.x+46,y=r.y,w=r.width-92;
        bool gem=_forgeDialog==ForgeDialog.Quota;
        if(gem)ForgeImage("gem",x,y+42,34,34);
        ForgeText(ForgeDialogTitle(),x+(gem?51:0),y+28,w-69,61,32,FsIvory,1,3);
        ForgeImage("etch",x-2,y+94,w,11);
        var exit=ForgeDismiss(r);
        ForgeText("×",exit.x,exit.y,exit.width,exit.height,40,exit.Contains(mp)?FsNumber:FsPaper);
        if(ForgeGrid)ForgeDrawGrid(r);
        else if(ForgeList)ForgeDrawList(r);
        else if(ForgeAsk){
            string message=_forgeDialog==ForgeDialog.Reset?
                "恢复「"+Titles[_forgeHero]+"」初始的蓝槽、黄孔与强化。其他角色的配置不会改变。":
                _forgeDialog==ForgeDialog.Remove?"将清空「"+ForgeBase.name+"」的蓝槽。"+ForgeDiff(ForgeBase):
                "为「"+ForgeBase.name+"」开启第 "+_forgeHole+" 个黄孔。试配不消耗道具，开孔后可直接装入强化，也可先留空。";
            ForgeText(message,x,y+125,w,157,23,FsPaper,1,1,true,true,1.7f);
        }else if(_forgeDialog==ForgeDialog.Help)ForgeHelp(x,y,w);
        else{
            var item=FItem(ForgeCurrentId);if(item==null)return;
            ForgePicture(ForgeArt(item.id),x,y+112,100,94);
            ForgeText(ForgeTypes[item.kind]+"    ·    "+ForgeActionsText[_forgeSlot],x+122,y+133,w-121,53,25,ForgeHue(item.kind),1);
            ForgeText(ForgeEffect(item),x,y+211,w,85,23,FsPaper,1,.6f,true,true);
            ForgeText(ForgeDiff(item),x,y+297,w,75,21,FsGold,1,.6f,true,true);
            string extra=_forgeHole<0?(FEdit.Special(_forgeSlot)==""?"尚未选择特殊强化":"蓝槽已装「"+FName(ForgeRow[0])+"」"):item.hint;
            ForgeText(extra,x,y+372,w,62,19,FsGrey,1,.6f,true);
        }
        if(ForgeGrid||ForgeAsk)ForgeButton(ForgeCancel(r),"取消",false,true,true);
        string label=_forgeDialog switch{
            ForgeDialog.Main when ForgeChoiceCount>0=>"装入"+FName(_forgeOffers[_forgeIndex].id),
            ForgeDialog.Remove=>"确认卸下",
            ForgeDialog.Equip=>ForgeCurrentId==""?"确认装配":"确认更换",
            ForgeDialog.Preset=>_forgeIndex==_forgePlans.Count?"清空配装":"使用搭配",
            ForgeDialog.Open=>"确认开孔",ForgeDialog.Reset=>"确定重置",_=>"返回"
        };
        bool enabled=!ForgeGrid||ForgeChoiceCount>0&&ForgeOptionEnabled(_forgeIndex);
        bool remove=_forgeDialog==ForgeDialog.Main&&ForgeChoiceCount>0&&!enabled;
        ForgeButton(ForgeAccept(r),remove?"卸下强化":enabled?label:"已装配",true,enabled||remove,true);
    }
    void ForgeDrawGrid(Rect r){
        float x=r.x+46,w=r.width-92;
        bool preset=_forgeDialog==ForgeDialog.Preset,main=_forgeDialog==ForgeDialog.Main;
        string intro=preset?"选择一套搭配，或按对应数字键直接使用":main?
            "蓝槽限装 1 项    /    "+(ForgeCurrentId==""?"尚未装配":"已装「"+FName(ForgeRow[0])+"」"):
            "第 "+_forgeHole+" 个黄孔    /    "+(FEdit.Special(_forgeSlot)==""?"当前仅可装通用强化":"可混装「"+FName(ForgeRow[0])+"」的专属强化和通用强化");
        ForgeText(intro,x,r.y+113,w,39,19,FsGrey,1);
        for(int i=0;i<ForgeChoiceCount;i++){
            var cell=ForgeTile(r,i);
            bool selected=_forgeIndex==i,enabled=ForgeOptionEnabled(i);
            float pad=selected?4:0,fade=enabled||selected?1:.52f;
            ForgeImage(selected?"tick":"choice",cell.x-pad,cell.y-pad,cell.width+pad*2,cell.height+pad*2,fade);
            if(cell.Contains(mp)&&!selected)Box(cell.x,cell.y,cell.width,cell.height,Ink(0xd8bc84,.1f));
            if(preset){
                bool clear=i==_forgePlans.Count;
                ForgeText(clear?"0":(i+1).ToString(),cell.x+12,cell.y,64,84,26,FsGold);
                ForgeText(clear?"清空配装":_forgePlans[i].title,cell.x+86,cell.y,252,84,23,FsPaper,1,2);
            }else{
                var item=_forgeOffers[i];
                ForgePicture(ForgeArt(item.id),cell.x+13,cell.y+11,62,62,fade);
                var tint=ForgeHue(item.kind);
                ForgeText(FName(item.id),cell.x+90,cell.y,201,84,22,A(tint,fade),1,1);
                if(!enabled)ForgeText("已装",cell.x+289,cell.y,63,84,17,A(tint,.72f),2);
            }
        }
        float y=r.y+169+ForgeGridRows*95;
        if(preset){
            bool clear=_forgeIndex==_forgePlans.Count;
            ForgeText(clear?"所有招式恢复原招，卸下所有强化，保留已开启的孔位。":_forgePlans[_forgeIndex].tip,
                x,y,w,82,22,FsPaper,1,1,true,true);
            ForgeText("只调整当前角色。应用前可按 Z 撤销。",x,y+89,w,42,20,FsGold,1);
            return;
        }
        if(_forgeOffers.Count==0)return;
        var choice=_forgeOffers[_forgeIndex];
        string description=ForgeEffect(choice);
        ForgeText(ForgeTypes[choice.kind],x,y+4,111,40,21,ForgeHue(choice.kind),1);
        ForgeText(description,x+118,y+1,w-118,76,21,FsPaper,1,.5f,true,true,1.5f);
        string cost=main&&!ForgeOptionEnabled(_forgeIndex)?ForgeDiff(ForgeBase):ForgeDiff(choice);
        ForgeText(cost,x,y+77,w,72,20,FsGold,1,.5f,true,true);
    }
    void ForgeDrawList(Rect r){
        ForgeCount(out _,out int available);
        bool quota=_forgeDialog==ForgeDialog.Quota;
        string caption=quota?"当前共可开 "+available+" 孔。每个技能的上限取决于可用强化。":
            ForgeCurrentId==""?"适用的强化已装齐。可先卸下，再换到空孔。":"选择孔位，查看已装强化或继续装配。";
        ForgeText(caption,r.x+46,r.y+111,r.width-92,36,20,FsGrey,1,1,false,true);
        if(ForgeChoiceCount==0)ForgeText("尚未开启额外孔位",r.x+46,r.y+160,r.width-92,80,22,FsGrey);
        for(int i=0;i<ForgeChoiceCount;i++){
            var cell=ForgeTile(r,i);
            bool enabled=ForgeOptionEnabled(i);
            string id=quota?ForgeOriginal(_forgeHero,i).id:i==0?FEdit.Special(_forgeSlot):ForgeRow[i];
            if(i==_forgeIndex||cell.Contains(mp))Box(cell.x,cell.y,cell.width,cell.height,Ink(0xdbc492,.08f));
            Box(cell.x,cell.yMax-1,cell.width,1.3f,Ink(0x978666,.39f));
            if(id=="")ForgeImage("plus",cell.x+32,cell.y+21,38,38);
            else ForgePicture(ForgeArt(id),cell.x+4,cell.y+9,103,62,enabled?1:.56f);
            ForgeText(id==""?"未装配":FName(id),cell.x+131,cell.y,285,80,23,!enabled?FsGrey:!quota&&i==0?FsBlue:FsGold,1);
            string value=quota?"已开 "+(FEdit.row[i].Count-1)+" / "+FEdit.MaxHoles(i,_forgeTuning)+" 孔":
                i==0?"蓝槽    特殊强化":"第 "+i+" 个黄孔    "+(id==""?"待装配":ForgeTypes[FItem(id).kind]);
            ForgeText(value,cell.x+387,cell.y,cell.width-448,80,20,FsGrey,2);
            if(enabled)ForgeImage("chevron",cell.xMax-33,cell.y+30,20,20);
        }
    }
    static readonly string[] ForgeGuide={
        "原技能","点技能插画查看原技能。蓝槽可装 1 件特殊强化，切换前会列出要卸下的强化。",
        "黄孔","点「开孔」后，可混装专属和通用强化。每孔放 1 件，同一招不能重复装配。",
        "选择","1 / 2 / 3 切换英雄，V 切换排列。Q、E、R、空格选蓝槽，方向键移到孔位，Enter 确认。",
        "编辑","右键或 Delete 卸下，点右侧图文看详情。P 选搭配，Z 撤销。Esc 关闭弹窗或放弃编辑。",
        "应用","按 B 保存三套配置并进入试炼。战斗中可按 B 暂停试配，换招保留生命比例、能量与冷却。"
    };
    void ForgeHelp(float x,float y,float w){
        for(int i=0;i<ForgeGuide.Length;i+=2){
            float lineY=y+121+i*46;
            ForgeText(ForgeGuide[i],x,lineY,120,70,22,FsGold,1);
            ForgeText(ForgeGuide[i+1],x+137,lineY,w-137,70,21,FsPaper,1,.4f,true);
            if(i+2<ForgeGuide.Length)Box(x,lineY+77,w,1,Ink(0x948668,.35f));
        }
    }
}
