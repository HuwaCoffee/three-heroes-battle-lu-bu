using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    enum Overlay { None, Settings, Quit, LeaveRoom }
    Overlay _overlay;
    float _musicGain=1, _effectsGain=1;
    int _fps=120;
    bool _numbers=true;
    Mode _practiceReturn;
    void LoadPreferences(){
        volume=PlayerPrefs.GetFloat("court.master",.72f);
        muted=PlayerPrefs.GetInt("court.muted")==1;
        _musicGain=PlayerPrefs.GetFloat("court.music",1);
        _effectsGain=PlayerPrefs.GetFloat("court.effects",1);
        shakeGain=PlayerPrefs.GetFloat("court.shake",1);
        _numbers=PlayerPrefs.GetInt("court.numbers",1)==1;
        _fps=PlayerPrefs.GetInt("court.fps",120);
        Application.targetFrameRate=_fps;
        if(PlayerPrefs.HasKey("court.fullscreen")&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-screen-fullscreen")<0)
            Screen.fullScreenMode=PlayerPrefs.GetInt("court.fullscreen")==1?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed;
    }
    void SavePreferences(){
        if(auto||_proof!="")return;
        PlayerPrefs.SetFloat("court.master",volume);
        PlayerPrefs.SetInt("court.muted",muted?1:0);
        PlayerPrefs.SetFloat("court.music",_musicGain);
        PlayerPrefs.SetFloat("court.effects",_effectsGain);
        PlayerPrefs.SetFloat("court.shake",shakeGain);
        PlayerPrefs.SetInt("court.numbers",_numbers?1:0);
        PlayerPrefs.SetInt("court.fps",_fps);
        PlayerPrefs.Save();
    }
    void BackFromPractice(){
        if(_practiceReturn==Mode.Roster){practice=false;OpenRoster();}
        else {Menu();mode=_practiceReturn;}
    }
    void ClosePanel(){_overlay=Overlay.None;pendingClick=null;SavePreferences();}
    void ToggleMute(){muted=!muted;SavePreferences();}
    void FullScreen(){
        bool target=!Screen.fullScreen;
        Screen.fullScreenMode=target?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed;
        if(!auto&&_proof==""){PlayerPrefs.SetInt("court.fullscreen",target?1:0);PlayerPrefs.Save();}
    }
    void Option(float y,string label,string value,System.Action change){
        T(label,cx-302,y,235,52,22,ivory,1);
        if(Plaque(value,cx+30,y,274,false,51))change();
    }
    void VolumeRow(float y,string label,ref float gain){
        T(label,cx-302,y,185,52,22,ivory,1);
        float x=cx-87;
        if(Plaque("−",x-55,y+5,44,false,42))gain=Clamp01(gain-.05f);
        if(Plaque("+",cx+260,y+5,44,false,42))gain=Clamp01(gain+.05f);
        if(Hot(x-4,y,266,52)&&(click||!auto&&Input.GetMouseButton(0))){
            gain=Clamp01(Round((mp.x-x)/2.58f)*.01f);click=false;
        }
        Box(x,y+23,258,6,line);Box(x,y+23,258*gain,6,ochre);
        Diamond(x+258*gain,y+26,13,gold);
        T(RoundToInt(100*gain)+"%",cx+173,y,78,52,19,paper);
    }
    void Panel(){
        Box(0,0,W,H,A(shadow,.74f));
        if(_overlay!=Overlay.Settings){
            bool room=_overlay==Overlay.LeaveRoom;
            Sheet(cx-315,cy-130,630,260,brass);
            Mid(room?"解散房间并返回主菜单？":"退出游戏？",cy-90,32,ivory,true);
            if(room)Mid("所有队员都将离开房间",cy-32,19,fog);
            if(Btn("取消    Esc",cx-261,cy+30,244,true)){ClosePanel();return;}
            if(Btn(room?"解散房间":"退出游戏",cx+17,cy+30,244)){
                ClosePanel();if(room)CoopLeave("",true);else Application.Quit();
            }
            return;
        }
        Sheet(cx-370,cy-393,740,786,brass);
        Mid("游戏设置",cy-366,38,ivory,true);
        Ornament(cx,cy-291,615,brass);
        float top=cy-270;
        VolumeRow(top,"主音量",ref volume);
        VolumeRow(top+64,"音乐音量",ref _musicGain);
        VolumeRow(top+128,"音效音量",ref _effectsGain);
        Option(top+192,"静音      M",muted?"开启":"关闭",ToggleMute);
        Option(top+256,"显示模式      F11",Screen.fullScreen?"全屏":"窗口",FullScreen);
        Option(top+320,"帧率上限",_fps+" FPS",()=>{_fps=_fps==60?90:_fps==90?120:_fps==120?144:60;Application.targetFrameRate=_fps;});
        Option(top+384,"画面震动",shakeGain==0?"关闭":shakeGain==1?"强":"弱",()=>shakeGain=shakeGain==1?.4f:shakeGain>0?0:1);
        Option(top+448,"伤害数字",_numbers?"显示":"隐藏",()=>_numbers=!_numbers);
        Ornament(cx,cy+258,615,brass);
        if(Btn("恢复默认",cx-304,cy+292,250)){
            muted=false;volume=.72f;_musicGain=_effectsGain=shakeGain=1;_numbers=true;Application.targetFrameRate=_fps=120;
            if(Screen.fullScreen)FullScreen();
        }
        if(Btn("保存并返回    Esc",cx-25,cy+292,329,true))ClosePanel();
    }
}
