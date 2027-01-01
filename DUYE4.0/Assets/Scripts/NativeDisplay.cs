using System;
using UnityEngine;

public partial class Ash
{
    bool _observeDisplay, _lastFullscreen, _displayCLI;
    float _nextDisplaySample;
    Vector2Int _lastWindow, _lastOutput;
    const string WindowWKey="court.windowWidth424", WindowHKey="court.windowHeight424";

    // Keep the resizable window and the monitor's output independent. A maximised
    // window is not an appropriate render resolution for a borderless swapchain.
    static Vector2Int DisplayPixels(){
        var monitor=Screen.mainWindowDisplayInfo;
        if(monitor.width>0&&monitor.height>0)return new Vector2Int(monitor.width,monitor.height);
        var current=Screen.currentResolution;
        return new Vector2Int(current.width,current.height);
    }
    static Vector2Int ChoosePixels(bool full,Vector2Int desktop,Vector2Int window){
        int w=desktop.x>0?desktop.x:Mathf.Max(1,Screen.width);
        int h=desktop.y>0?desktop.y:Mathf.Max(1,Screen.height);
        if(full)return new Vector2Int(w,h);
        int width=window.x>=480?window.x:1440,height=window.y>=270?window.y:810;
        // If an external monitor disappeared, shrink the old rectangle to fit.
        float scale=Mathf.Min(1f,Mathf.Max(1,w-16)/(float)width,Mathf.Max(1,h-54)/(float)height);
        return new Vector2Int(Mathf.Max(1,Mathf.RoundToInt(width*scale)),Mathf.Max(1,Mathf.RoundToInt(height*scale)));
    }
    static bool DisplayOverride(string[] args)=>Array.IndexOf(args,"-screen-fullscreen")>=0||
        Array.IndexOf(args,"-screen-width")>=0||Array.IndexOf(args,"-screen-height")>=0;
    void InitDisplayMode(string[] args){
        _lastWindow=new Vector2Int(PlayerPrefs.GetInt(WindowWKey,1440),PlayerPrefs.GetInt(WindowHKey,810));
        _lastOutput=DisplayPixels();_lastFullscreen=Screen.fullScreen;_observeDisplay=true;
        _displayCLI=DisplayOverride(args);
        if(!_lastFullscreen)RememberWindow(false);
        if(_displayCLI)return;
        bool full=PlayerPrefs.GetInt("court.fullscreen",_lastFullscreen?1:0)==1;
        if(full||_lastFullscreen)ApplyDisplayMode(full);
    }
    void RememberWindow(bool store){
        if(!Screen.fullScreen&&Screen.width>=480&&Screen.height>=270)
            _lastWindow=new Vector2Int(Screen.width,Screen.height);
        if(!store)return;
        PlayerPrefs.SetInt(WindowWKey,_lastWindow.x);
        PlayerPrefs.SetInt(WindowHKey,_lastWindow.y);
    }
    void ApplyDisplayMode(bool full){
        _lastOutput=DisplayPixels();_lastFullscreen=full;
        var p=ChoosePixels(full,_lastOutput,_lastWindow);
        var desired=full?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed;
        if(Screen.width!=p.x||Screen.height!=p.y||Screen.fullScreenMode!=desired)
            Screen.SetResolution(p.x,p.y,desired);
        _nextDisplaySample=Time.unscaledTime+.85f;
    }
    void FullScreen(){
        if(auto||Application.isBatchMode||_proof!="")return;
        _displayCLI=false;
        bool target=!Screen.fullScreen;
        if(target)RememberWindow(true);
        ApplyDisplayMode(target);
        PlayerPrefs.SetInt("court.fullscreen",target?1:0);
        PlayerPrefs.Save();
    }
    void MonitorDisplayMode(){
        if(!_observeDisplay||Time.unscaledTime<_nextDisplaySample||!Application.isFocused)return;
        _nextDisplaySample=Time.unscaledTime+.45f;
        bool full=Screen.fullScreen;
        if(full!=_lastFullscreen){
            // Windows Alt+Enter goes through Unity instead of the F11 button.
            if(full)RememberWindow(true);
            _displayCLI=false;
            ApplyDisplayMode(full);
            PlayerPrefs.SetInt("court.fullscreen",full?1:0);
            PlayerPrefs.Save();
        }else if(!full)RememberWindow(false);
        else if(!_displayCLI&&_lastOutput!=DisplayPixels())ApplyDisplayMode(true);
    }
}
