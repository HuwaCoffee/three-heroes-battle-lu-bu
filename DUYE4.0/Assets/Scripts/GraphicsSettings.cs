using UnityEngine;

public partial class Ash
{
    // The numeric values are persisted in PlayerPrefs.
    enum GraphicsPreset { Performance=0, Balanced=1, Original=2 }
    const GraphicsPreset DefaultGraphics=GraphicsPreset.Balanced;
    GraphicsPreset _graphicsPreset=DefaultGraphics;
    bool _graphicsPending, _showFps;
    FrameRateMeter _frameRate;

    struct FrameRateMeter
    {
        const double RefreshSeconds=.5;
        double _seconds;
        int _frames;
        public int FramesPerSecond {get;private set;}
        public string Label {get;private set;}

        public void Sample(float seconds){
            if(seconds<=0)return;
            _frames++;
            _seconds+=seconds;
            if(_seconds<RefreshSeconds)return;
            int rate=Mathf.RoundToInt((float)(_frames/_seconds));
            if(rate!=FramesPerSecond||Label==null){
                FramesPerSecond=rate;
                Label=rate+" FPS";
            }
            _frames=0;_seconds=0;
        }
    }

    void ShowFps(bool show){
        _showFps=show;
        _frameRate=default;
    }
    void DrawFrameRate(){
        if(!_showFps||(clean&&mode==Mode.Fight))return;
        float y=mode==Mode.Title&&!_inRoom?28:H-42;
        Box(24,y,119,36,A(shadow,.85f));
        Box(24,y,3,36,ochre);
        T(_frameRate.Label??"– FPS",27,y,116,36,19,gold);
    }
    void SelectGraphics(GraphicsPreset preset){
        if(_graphicsPreset==preset)return;
        _graphicsPreset=preset;
        // Buttons run inside OnPostRender. Change the back buffer on the next Update.
        _graphicsPending=true;
    }
    void ApplyGraphics(){
        _graphicsPending=false;
        int samples=_graphicsPreset==GraphicsPreset.Original?4:_graphicsPreset==GraphicsPreset.Balanced?2:0;
        if(QualitySettings.antiAliasing!=samples)QualitySettings.antiAliasing=samples;
        _island?.SetGraphics(_graphicsPreset);
    }
}
