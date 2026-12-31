using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    static float ForgeScale=>Min(Screen.width/1920f,Screen.height/1080f);
    static Vector2 ForgeOrigin=>new((Screen.width-1920*ForgeScale)*.5f,(Screen.height-1080*ForgeScale)*.5f);
    static Vector2 ForgeScreenPoint(float x,float y){
        var pos=ForgeOrigin+new Vector2(x,y)*ForgeScale;return new Vector2(pos.x,Screen.height-pos.y);
    }
    static readonly Rect FsMainAction=new(1380,852,264,56),FsSecondAction=new(1658,852,186,56),
        FsRefund=new(1687,921,157,46),FsApply=new(1550,1006,294,56),FsSave=new(1380,1006,154,56),
        FsPlans=new(255,1006,188,56),FsBuddy=new(459,1006,155,56),FsUndo=new(806,1006,132,56),
        FsReset=new(640,1006,150,56),FsBack=new(65,1006,145,56),FsHelp=new(391,42,59,56),
        FsQuota=new(869,145,196,56),FsHorizontal=new(1086,146,112,52),FsVertical=new(1198,146,112,52);
    static Rect ForgeHeroRect(int i)=>new(618+i*232,43,228,81);
    bool ForgeHover(Rect r)=>_forgeDialog==ForgeDialog.None&&r.Contains(mp);
    Rect ForgeCell(int s,int k){
        int limit=_forgeTuning.Limit(s);
        if(_forgeAcross){
            if(k<0)return new Rect(76,222+174*s,303,160);
            if(k==0)return new Rect(394,236+174*s,170,132);
            float width=limit>5?111:135;
            return new Rect(583+(k-1)*(width+9),236+174*s,width,132);
        }
        if(k<0)return new Rect(74+313*s,222,297,201);
        if(k==0)return new Rect(87+313*s,439,271,76);
        float ht=limit>5?52:64;
        return new Rect(87+313*s,534+(k-1)*(ht+8),271,ht);
    }
    bool ForgeSecondary=>_forgeHole<0||!string.IsNullOrEmpty(ForgeCurrentId)||ForgeCanRefund;
    Rect ForgePrimary=>ForgeSecondary?FsMainAction:new Rect(1380,852,464,56);
    void ForgeClick(){
        if(!click)return;
        Tap(true);
        if(_forgeDialog!=ForgeDialog.None){ForgeDialogClick();return;}
        for(int s=0;s<4;s++)for(int k=-1;k<=_forgeTuning.Limit(s);k++){
            if(!ForgeCell(s,k).Contains(mp))continue;
            ForgePickCell(s,k,_forgeRight);return;
        }
        if(_forgeRight)return;
        for(int i=0;i<3;i++)if(ForgeHeroRect(i).Contains(mp)){ForgeFocusHero(i);return;}
        if(FsHelp.Contains(mp))ForgeShowDialog(ForgeDialog.Help);
        else if(FsHorizontal.Contains(mp))_forgeAcross=true;
        else if(FsVertical.Contains(mp))_forgeAcross=false;
        else if(FsQuota.Contains(mp))ForgeShowDialog(ForgeDialog.Quota);
        else if(ForgePrimary.Contains(mp))ForgeInspect();
        else if(ForgeSecondary&&FsSecondAction.Contains(mp)){
            if(_forgeHole<0)ForgeShowDialog(ForgeDialog.Overview);
            else if(_forgeHole==0)ForgeClearSlot();
            else if(ForgeCurrentId=="")ForgeRefund();
            else ForgeClearSlot();
        }
        else if(ForgeCanRefund&&ForgeCurrentId!=""&&FsRefund.Contains(mp))ForgeRefund();
        else if(!string.IsNullOrEmpty(ForgeCurrentId)&&Hot(1375,548,478,289))ForgeShowDialog(ForgeDialog.Details);
        else if(FsReset.Contains(mp))ForgeShowDialog(ForgeDialog.Reset);
        else if(FsPlans.Contains(mp))ForgeShowDialog(ForgeDialog.Preset);
        else if(_forgeUndo.Count>0&&FsUndo.Contains(mp))ForgeUndo();
        else if(FsBuddy.Contains(mp))ForgeCompanionToggle();
        else if(FsApply.Contains(mp))ForgeApply(true);
        else if(mode==Mode.Roster&&FsSave.Contains(mp))ForgeApply(false);
        else if(FsBack.Contains(mp))ForgeClose(false);
    }
    void ForgeSelect(){
        var oldMouse=mp;float oldScale=sc;
        mp=(mp*oldScale-ForgeOrigin)/ForgeScale;sc=ForgeScale;
        GL.PushMatrix();
        try{
            var offset=ForgeOrigin/sc;
            GL.LoadPixelMatrix(-offset.x,1920+offset.x,1080+offset.y,-offset.y);
            ForgeClick();
            if(_forgeDialog==ForgeDialog.None)ForgeBoardPaint(offset);
            else{
                ForgeDimBoard(offset);
                ForgeDialogPaint();
            }
            // The normal bottom-left meter would cover the back button.
            // Use the free span between the title and the first hero tab.
            if(_showFps&&!(clean&&mode==Mode.Fight))
                ForgeText(_frameRate.Label??"– FPS",452,49,143,44,21,FsGold);
        }finally{GL.PopMatrix();mp=oldMouse;sc=oldScale;_forgeRight=false;}
    }
    // Render the live loadout beneath the overlay. Downsampling the paused
    // background softens the fine engravings without a framebuffer readback.
    void ForgeDimBoard(Vector2 pad){
        var restore=RenderTexture.active;
        int w=RoundToInt(1920+pad.x*2),ht=RoundToInt(1080+pad.y*2);
        var board=RenderTexture.GetTemporary(w/2,ht/2,0,RenderTextureFormat.ARGB32);
        var mid=RenderTexture.GetTemporary(w/4,ht/4,0,RenderTextureFormat.ARGB32);
        var blur=RenderTexture.GetTemporary(w/8,ht/8,0,RenderTextureFormat.ARGB32);
        try{
            board.filterMode=mid.filterMode=blur.filterMode=FilterMode.Bilinear;
            board.wrapMode=mid.wrapMode=blur.wrapMode=TextureWrapMode.Clamp;
            GL.PushMatrix();
            try{
                RenderTexture.active=board;
                GL.LoadPixelMatrix(-pad.x,1920+pad.x,1080+pad.y,-pad.y);
                ForgeBoardPaint(pad);
                Graphics.Blit(board,mid);Graphics.Blit(mid,blur);
            }finally{RenderTexture.active=restore;GL.PopMatrix();}
            Box(-pad.x,-pad.y,w,ht,Ink(0x02060c));
            RectTex(-pad.x,-pad.y,w,ht,A(Color.white,.32f),blur,0,0,1,1);
        }finally{RenderTexture.ReleaseTemporary(blur);RenderTexture.ReleaseTemporary(mid);RenderTexture.ReleaseTemporary(board);}
    }
    void ForgeBoardPaint(Vector2 extra){
        float w=1920+2*extra.x,ht=1080+2*extra.y;
        // Bleed the rain and the masked portrait to the edges. Keep the action
        // cards on the original safe canvas on 16:10 and ultrawide monitors.
        float zoom=Max(w/1920,ht/1080),portrait=Max(ht/1080,(662+extra.x)/662);
        ForgeImage("night",960-960*zoom,540-540*zoom,1920*zoom,1080*zoom);
        ForgeImage("portrait"+_forgeHero,1920+extra.x-662*portrait,-extra.y-(1080*portrait-ht)*.29f,
            662*portrait,1080*portrait);
        ForgeImage("vignette",-extra.x,-extra.y,w,ht);
        ForgeImage("rule",42,121,1291,Max(1,1/sc));ForgeImage("crest",57,10);
        ForgeImage("title",159,44);ForgeImage("help",407,57);
        ForgeImage("heroes"+_forgeHero,584,25);
        for(int i=0;i<3;i++)if(ForgeHover(ForgeHeroRect(i))&&i!=_forgeHero)
            Box(618+232*i,48,228,72,Ink(0xf8d59b,.09f));
        if(ForgeHover(FsHelp))ForgeImage("help",407,57);
        ForgeCount(out int opened,out int available);
        ForgeImage("solo",74,158,28,28);
        string run=_forgeActive?(round==5?"首领":"第 "+round+" 波"):"铸庭";
        ForgeText("单人  ·  "+run,112,148,163,48,22,FsIvory,1);
        Box(287,162,1.4f,20,Ink(0x8c887c,.57f));
        ForgeText("蓝槽 "+FEdit.SpecialCount+" / 4",307,148,135,48,22,FsBlue);
        Box(462,162,1.4f,20,Ink(0x8c887c,.57f));
        ForgeText("黄孔 "+FEdit.Count+" / "+opened,482,148,159,48,22,FsGold);
        if(_forgeActive)ForgeText("战斗已暂停",651,148,200,48,21,FsGrey);
        Color quota=ForgeHover(FsQuota)?FsIvory:available>0?FsGold:FsGrey;
        ForgeImage("gem",893,157,28,28);ForgeImage("chevron",1044,163,17,17);
        ForgeText("可开 "+available+" 孔",924,148,118,48,22,quota);
        ForgeImage(ForgeAxis+"Layout",1081,145);
        if(ForgeHover(FsHorizontal)||ForgeHover(FsVertical))
            Box(mp.x<1198?1087:1199,150,110,44,Ink(0xe2c697,.11f));
        for(int s=0;s<4;s++)ForgeDrawSkill(s);
        ForgeImage("special",66,928,36,36);ForgeText("原技能",105,923,90,46,20,FsIvory,1);
        ForgeImage("rare",192,930,32,32);ForgeText("特殊强化",226,923,98,46,20,FsBlue,1);
        ForgeImage("normal",333,930,32,32);ForgeText("专属与通用",367,923,126,46,20,FsGold,1);
        if(_forgeNotice!=null&&Time.unscaledTime<_forgeNoticeEnd)
            ForgeText(_forgeNotice,509,918,801,56,20,FsGold,2,.4f,true);
        else if(ForgeHover(FsBack))ForgeText("返回将放弃本次编辑",874,923,436,46,20,FsGold,2);
        else if(ForgeHover(FsBuddy))ForgeText("陪练会协助射击，可测试友军强化",874,923,436,46,20,FsGrey,2);
        else if(ForgeHover(FsHelp))ForgeText("H  强化说明与快捷键",874,923,436,46,20,FsGrey,2);
        ForgeDrawDetail();ForgeCommands();
    }
    void ForgeDrawSkill(int s){
        bool horiz=_forgeAcross,active=s==_forgeSlot,selected=active&&_forgeHole<0;
        var main=ForgeCell(s,-1);string prefix=ForgeAxis;string id=ForgeOriginal(_forgeHero,s).id;
        int count=_forgeTuning.Limit(s);float x=horiz?74:main.x,y=main.y;
        ForgeImage(prefix+(active?"FrameLit":"Frame"),x-(active?14:19),y-14);
        if(count<5){
            if(horiz)ForgeImage("hSigil",1080+(count-3)*72,y+33,count<4?128:86,94);
            else ForgeImage("vSigil",x+101,755+(count-3)*36,94,count<4?126:84);
        }
        var hot=ForgeHover(main);var tint=selected?FsNumber:hot?Color.white:FsIvory;
        string name=FName(id);
        float grow=hot?4:0;
        if(horiz){
            ForgePicture(ForgeArt(id),76-grow,y+27-grow,145+grow*2,105+grow*2);
            ForgeImage("hKey"+s,225,y+38);
            ForgeImage("special",215,y+88,38,38);
            ForgeText(name,250,y+85,122,45,26,tint,1);
            ForgeImage("hLine",378,y+10,Max(1,1/sc),140);
            if(selected)Diamond(378,y+80,10,FsNumber);
        }else{
            ForgePicture(ForgeArt(id),x+26-grow,245-grow,245+grow*2,119+grow*2);
            ForgeImage("vKey"+s,x+15,237);
            float width=Min(224,name.Length*34);
            ForgeImage("special",x+main.width*.5f-width*.5f-26,367,38,38);
            ForgeText(name,x+main.width*.5f-width*.5f+15,363,width+6,45,31,tint,0,3);
            ForgeImage("vLine",x+13,412);
            if(selected)Diamond(x+148.5f,420,9,FsNumber);
        }
        for(int k=0;k<=count;k++)ForgeDrawSocket(s,k);
    }
    void ForgeDrawSocket(int s,int k){
        var r=ForgeCell(s,k);var row=FEdit.row[s];
        bool lit=s==_forgeSlot&&k==_forgeHole;
        bool blue=k==0;
        var item=blue?FItem(FEdit.Special(s)):k<row.Count?FItem(row[k]):null;
        string style=blue?"exclusive":item!=null?"common":k<row.Count?"empty":
            k==row.Count&&ForgeCanOpen(s)?(lit?"ready":"Ready"):(lit?"lock":"Locked");
        float p=lit?19:0;
        bool hot=ForgeHover(r);
        float alpha=!hot&&style=="Locked"?.58f:1;
        ForgeImage(ForgeAxis+style+(lit?"Lit":""),r.x-p,r.y-p,r.width+2*p,r.height+2*p,alpha);
        if(hot&&!lit){
            Box(r.x,r.y,r.width,r.height,Ink(0xecdbbd,.075f));
            Frame(r.x,r.y,r.width,r.height,Ink(0xe0c8a2,.7f));
        }
        if(blue&&item==null){
            if(_forgeAcross){
                ForgeImage("rare",r.center.x-29,r.y+17,58,58);
                ForgeText("选择特殊强化",r.x+4,r.y+87,r.width-8,36,21,FsBlue);
            }else{
                ForgeImage("rare",r.x+21,r.y+11,54,54);
                ForgeText("选择特殊强化",r.x+96,r.y,141,r.height,22,FsBlue,1);
            }
            return;
        }
        if(item==null)return;
        string name=FName(item.id);var tone=hot?Color.white:blue?FsBlue:FsGold;
        if(_forgeAcross){
            ForgePicture(ForgeArt(item.id),r.center.x-38,r.y+9,76,76);
            ForgeText(name,r.x+6,r.y+89,r.width-12,35,22,tone,0,1.5f);
        }else{
            float size=Min(blue?70:59,r.height-5);
            ForgePicture(ForgeArt(item.id),r.x+48-size*.5f,r.center.y-size*.5f,size,size);
            ForgeText(name,r.x+96,r.y+1,135,r.height,24,tone,1,1);
        }
    }
}
