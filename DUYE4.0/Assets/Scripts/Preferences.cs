using UnityEngine;
using static UnityEngine.Mathf;

public partial class Ash
{
    enum Overlay { None, Settings, Quit, LeaveRoom }
    Overlay _overlay;
    float _musicGain=1, _effectsGain=1, _ambienceGain=1;
    int _fps=120;
    bool _numbers=true;
    Mode _practiceReturn;
    bool _cameraPage;
    void LoadPreferences(){
        _classicView41=PlayerPrefs.GetInt("court.orthographic42",1)!=0;
        _viewPitch=Clamp(PlayerPrefs.GetInt("court.pitch42",48),42,56);
        _viewScale=Clamp(PlayerPrefs.GetFloat("court.viewScale42",1f),.8f,1.28f);
        volume=PlayerPrefs.GetFloat("court.master",.72f);
        muted=PlayerPrefs.GetInt("court.muted")==1;
        _musicGain=PlayerPrefs.GetFloat("court.music",1);
        _effectsGain=PlayerPrefs.GetFloat("court.effects",1);
        _ambienceGain=PlayerPrefs.GetFloat("court.ambience",1);
        shakeGain=PlayerPrefs.GetFloat("court.shake",1);
        _numbers=PlayerPrefs.GetInt("court.numbers",1)==1;
        _fps=PlayerPrefs.GetInt("court.fps",120);
        Application.targetFrameRate=_fps;
        if(PlayerPrefs.HasKey("court.fullscreen")&&System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-screen-fullscreen")<0)
            Screen.fullScreenMode=PlayerPrefs.GetInt("court.fullscreen")==1?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed;
    }
    void SavePreferences(){
        if(auto||_proof!=""||Application.isBatchMode)return;
        PlayerPrefs.SetInt("court.orthographic42",_classicView41?1:0);
        PlayerPrefs.SetInt("court.pitch42",_viewPitch);
        PlayerPrefs.SetFloat("court.viewScale42",_viewScale);
        PlayerPrefs.SetFloat("court.master",volume);
        PlayerPrefs.SetInt("court.muted",muted?1:0);
        PlayerPrefs.SetFloat("court.music",_musicGain);
        PlayerPrefs.SetFloat("court.effects",_effectsGain);
        PlayerPrefs.SetFloat("court.ambience",_ambienceGain);
        PlayerPrefs.SetFloat("court.shake",shakeGain);
        PlayerPrefs.SetInt("court.numbers",_numbers?1:0);
        PlayerPrefs.SetInt("court.fps",_fps);
        PlayerPrefs.Save();
    }
    void BackFromPractice(){
        if(_practiceReturn==Mode.Roster){practice=false;OpenRoster();}
        else {Menu();mode=_practiceReturn;}
    }
    void ClosePanel(){_cameraPage=false;_overlay=Overlay.None;pendingClick=null;SavePreferences();}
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
        if(Plaque("游戏设置",cx-301,cy-368,285,!_cameraPage,54))_cameraPage=false;
        if(Plaque("出征镜头",cx+16,cy-368,285,_cameraPage,54))_cameraPage=true;
        Ornament(cx,cy-291,615,brass);
        float top=cy-270;
        if(_cameraPage){
            Option(top,"投影方式    F4",_classicView41?"正交俯视":"弱透视",()=>_classicView41=!_classicView41);
            T(_classicView41?"远近等大，上下移动的距离感更稳定。":"保留轻微的近大远小，镜头跟随角色。",cx-301,top+56,610,44,19,fog,1);
            void SetLens(float y,string title,string value,System.Action less,System.Action more){
                T(title,cx-302,y,235,52,22,ivory,1);
                if(Plaque("−",cx+30,y,52,false,50))less();
                if(Plaque("+",cx+252,y,52,false,50))more();
                T(value,cx+82,y,170,52,24,gold);
            }
            SetLens(top+139,"俯视角度",_viewPitch+"°",()=>_viewPitch=Max(42,_viewPitch-1),()=>_viewPitch=Min(56,_viewPitch+1));
            T("角度越大，越接近从正上方看。推荐 48°。",cx-301,top+198,610,44,19,fog,1);
            SetLens(top+282,"视野范围",RoundToInt(100*_viewScale)+"%",()=>_viewScale=Max(.8f,_viewScale-.04f),()=>_viewScale=Min(1.28f,_viewScale+.04f));
            T("数值越大，视野越宽。局内可用滚轮微调。",cx-301,top+344,610,44,19,fog,1);
            Mid("昼夜和首领战沿用同一组镜头设置",top+438,19,brass);
        }else{
        VolumeRow(top,"主音量",ref volume);
        VolumeRow(top+57,"音乐音量",ref _musicGain);
        VolumeRow(top+114,"音效音量",ref _effectsGain);
        VolumeRow(top+171,"环境音量",ref _ambienceGain);
        Option(top+228,"静音      M",muted?"开启":"关闭",ToggleMute);
        Option(top+285,"显示模式      F11",Screen.fullScreen?"全屏":"窗口",FullScreen);
        Option(top+342,"帧率上限",_fps+" FPS",()=>{_fps=_fps==60?90:_fps==90?120:_fps==120?144:60;Application.targetFrameRate=_fps;});
        Option(top+399,"画面震动",shakeGain==0?"关闭":shakeGain==1?"强":"弱",()=>shakeGain=shakeGain==1?.4f:shakeGain>0?0:1);
        Option(top+456,"伤害数字",_numbers?"显示":"隐藏",()=>_numbers=!_numbers);
        }
        Ornament(cx,cy+258,615,brass);
        if(Btn("恢复默认",cx-304,cy+292,250)){
            if(_cameraPage){_viewPitch=48;_viewScale=zoom=1;_classicView41=true;return;}
            muted=false;volume=.72f;_musicGain=_effectsGain=_ambienceGain=shakeGain=1;_numbers=true;Application.targetFrameRate=_fps=120;
            if(Screen.fullScreen)FullScreen();
        }
        if(Btn("保存并返回    Esc",cx-25,cy+292,329,true))ClosePanel();
    }
}
