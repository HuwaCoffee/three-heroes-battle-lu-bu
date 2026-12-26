using System;
using System.IO;
using System.Net;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    CoopLink _link;
    Party _party;
    List<IPAddress> _adapters;
    int _adapter, _pick, _lastKeys=-1, _shownWave=-1, _shownCycle=-1, _shownStage=-1;
    float _stepBank, _sendAt, _snapshotAt, _tipUntil;
    string _invite="", _tip="";
    bool _inRoom, _oldBackground, _drawScene, _awaitUp;
    int _soloRole, _routeChoice;
    int _webTestPort;
    bool AcceptCode(string text)=>CoopRoute.IsCode(text)||CoopLink.Parse(text,out _);
    float _confirmLeave;
    int MySeat => _link==null?-1:_link.Seat;
    bool Connected => MySeat>=0 && _party.Players[MySeat].Active;
    bool InTrial => Connected && _party.Stage!=Party.Waiting;
    void CoopOpen()
    {
        if(_inRoom)return;
        _soloRole=role;
        _routeChoice=3;
        _oldBackground=Application.runInBackground;
        Application.runInBackground=true;
        _inRoom=true;
        _adapters=_proof=="lan"?CoopLink.Addresses():new List<IPAddress>{IPAddress.Loopback}; _adapter=0;
        _invite=_tip="";pendingClick=null;
    }
    void CoopNote(string text,float seconds=6){_tip=text;_tipUntil=Time.unscaledTime+seconds;}
    void CoopLeave(string reason="",bool menu=false)
    {
        _link?.Dispose();_link=null;
        CoopClear();_party=null;
        role=_soloRole;
        _tip="";_pick=0; _invite="";pendingClick=null; _confirmLeave=0;
        if(reason!="")CoopNote(reason,12);
        if(menu){_inRoom=false;Application.runInBackground=_oldBackground;}
        Menu();
    }
    void OnDestroy(){ClearShelf();_link?.Dispose(); _link=null;}
    void CoopStart(bool hosting)
    {
        if(_link!=null)return;
        if(!hosting&&!AcceptCode(_invite)){CoopNote("请粘贴房主发来的完整邀请。");return;}
        _party=new Party(this);
        _link=new CoopLink{Member=_party.Occupy,Receive=CoopReceive};
        _lastKeys=-1; _pick=0;_stepBank=_sendAt=_snapshotAt=0;
        _shownStage=_shownWave=_shownCycle=-1; _tip="";
        try
        {
            if(hosting?_routeChoice!=2:CoopRoute.IsCode(_invite))
                _link.Internet(hosting,hosting?_routeChoice:_invite.StartsWith("DSB-")?1:_invite.StartsWith("DPB-")?3:0,_invite,
                    _proof!="" && _proofDir.EndsWith("-ws"),_webTestPort);
            else if(hosting)_link.Open(_adapters[_adapter]);
            else _link.Join(_invite);
            if(_link.Online && _link.Status!="")_link.Tick();
            if(_link.Issue!="")CoopLeave(_link.Issue);
        }
        catch(Exception e)
        {
            Debug.LogWarning("Coop connection: "+e.GetType().Name);
            CoopLeave(hosting?"开房失败。请完整解压游戏或选择备用方式。":"无法连接，请检查网络和邀请。");
        }
    }
    void CoopReceive(int seat,BinaryReader r)
    {
        if(!_link.Host){_party.Read(r);return;}
        var input=new CombatInput{keys=r.ReadUInt16(),pressed=r.ReadUInt16(),
            point=new V(r.ReadInt16()/100f,0,r.ReadInt16()/100f)};
        _party.Input(seat,input,r.ReadByte(),r.ReadByte(),r.ReadInt32());
    }
    void CoopInput(CombatInput input)
    {
        if(_link.Host)_party.Input(0,input,_pick,_party.Wave,_party.Cycle);
        else if(input.keys!=_lastKeys||input.pressed!=0||_pick>0||Time.unscaledTime>=_sendAt)
        {
            _link.Send(CoopLink.Packet(CoopLink.Input,w=>{
                w.Write((ushort)input.keys);w.Write((ushort)input.pressed);
                w.Write((short)RoundToInt(100*Clamp(input.point.x,-100,100)));
                w.Write((short)RoundToInt(100*Clamp(input.point.z,-100,100)));
                w.Write((byte)_pick);w.Write((byte)_party.Wave);w.Write(_party.Cycle);
            }));
            _lastKeys=input.keys;_sendAt=Time.unscaledTime+(input.keys!=0?1/60f:.1f);
        }
        _pick=0;
    }

    void CoopUpdate(float dt)
    {
        if(_proof=="")
        {
            if(Key(KeyCode.M))ToggleMute();
            if(Key(KeyCode.F11))FullScreen();
            if(_overlay!=Overlay.None&&Key(KeyCode.Escape))ClosePanel();
            else if(Key(KeyCode.Escape))
            {
                if(Connected&&_link.Host&&_party.Count>1&&_party.Stage>=Party.Won)_overlay=Overlay.LeaveRoom;
                else if(Connected && _link.Host && _party.Count>1 && _party.Stage<Party.Won && Time.unscaledTime>=_confirmLeave)
                {
                    _confirmLeave=Time.unscaledTime+3;
                    CoopNote("3 秒内再按 Esc 解散房间",3);
                }
                else {CoopLeave("",_link==null||InTrial&&_party.Stage>=Party.Won);return;}
            }
            if((!InTrial||_party.Stage!=Party.Fight)&&Input.GetMouseButtonDown(0)){pendingClick=mode;clickPosition=Input.mousePosition;}
        }
        if(_link==null)
        {
            ShowHero();
            if(_proof!="")return;
            if(Key(KeyCode.V)&&(Down(KeyCode.LeftControl)||Down(KeyCode.RightControl)))CoopPaste();
            else foreach(char c in Input.inputString)
            {
                if(c=='\b'&&_invite.Length>0)_invite=_invite.Substring(0,_invite.Length-1);
                else if(_invite.Length<100 && (char.IsLetterOrDigit(c)||c=='.'||c=='-'))_invite+=char.ToUpperInvariant(c);
            }
            if(Key(KeyCode.Return))CoopStart(false);
            return;
        }
        try{_link.Tick();}
        catch(Exception e){Debug.LogWarning("Coop transport: "+e.GetType().Name);CoopLeave("网络中断，请重建房间。");return;}
        if(_link.Issue!=""){CoopLeave(_link.Issue);return;}
        if(!Connected){ShowHero();return;}
        if(_proof=="")
        {
            bool collecting=_party.Stage==Party.Pick&&_party.Players[MySeat].Choice==0;
            bool picking=collecting&&_rewardOpen&&Time.realtimeSinceStartup-pickTime>.24f;
            if(_overlay==Overlay.None&&(_party.Stage==Party.Waiting||picking))
                for(int i=0;i<3;i++)if(Key(KeyCode.Alpha1+i))_pick=i+1;
            if(Key(KeyCode.Return)&&_overlay==Overlay.None){
                if(_party.Stage==Party.Waiting){
                    if(_link.Host)CoopBegin();else ToggleReady();
                }else if(_link.Host&&_party.Stage>=Party.Won)Regroup();
            }
            if(Key(KeyCode.C)&&_overlay==Overlay.None)CoopCopy();
            CombatInput input=default;
            if(_party.Stage==Party.Fight && Application.isFocused){
                if(!Input.GetMouseButton(0))_awaitUp=false;
                input=SampleCombat(!_awaitUp&&Input.GetMouseButton(0),!_awaitUp&&Input.GetMouseButtonDown(0));
                // A rescue uses a held key. Loot still requires a fresh press after the wave.
                if(Down(KeyCode.F))input.keys|=CombatInput.Interact;
            }
            if(collecting&&!_rewardOpen&&Application.isFocused){
                input.keys=WalkKeys();
                if(Key(KeyCode.F))input.pressed=CombatInput.Interact;
            }
            CoopInput(input);
        }
        else CoopBot();
        if(_link.Host)
        {
            _stepBank+=dt;
            while(_stepBank>=1/60f){_party.Step();_stepBank-=1/60f;}
            if(Time.unscaledTime>=_snapshotAt || _party.Stage!=_shownStage)
            {
                _snapshotAt=Time.unscaledTime+(_party.Stage==Party.Fight||_party.Stage==Party.Pick?1/30f:.1f);
                _link.Send(CoopLink.Packet(CoopLink.Frame,_party.Write));
            }
        }
        if(!InTrial){_shownStage=Party.Waiting;LobbyModels();return;}
        if(_party.Stage!=_shownStage)
        {
            if(_party.Stage==Party.Pick||_party.Stage==Party.Won)Play("Choose");
            if(_party.Stage==Party.Lost)Play("Fall");
            if(_party.Stage==Party.Pick){
                _dropBorn=clock;pendingClick=null;_pick=0;
                if(!_link.Host){
                    ClearFX();
                    foreach(var c in _fighters)if(c!=null){c.ClearShelf();c.ClearThrown();c.trail.Clear();}
                }
            }
            _shownStage=_party.Stage;
        }
        CoopPose(dt);
    }
    void ToggleReady(){
        if(MySeat>0&&_party.Stage==Party.Waiting&&_pick==0)
            _pick=_party.Players[MySeat].Ready?Party.ReadyOff:Party.ReadyOn;
    }
    void ReturnToLobby(){
        CoopClear();Menu();HideHero();_pick=0;_confirmLeave=0;_tipUntil=0;_shownStage=Party.Waiting;
        _shownWave=_shownCycle=-1;_stepBank=0;_snapshotAt=0;pendingClick=null;
    }
    void Regroup(){if(_link?.Host==true)_party.Regroup();}
    void CoopBegin(){
        if(_link?.Host!=true||_party.Stage!=Party.Waiting)return;
        if(!_party.CanStart){CoopNote(_party.Count<3?"等待三名玩家到齐":"请等待两名队员准备完毕",2);return;}
        if(_pick>0)_party.Input(0,default,_pick,0,_party.Cycle);
        _party.Begin();_pick=0;_snapshotAt=0;_awaitUp=true;_tipUntil=0;_confirmLeave=0;
    }
    void CoopPaste()
    {
        string text=(GUIUtility.systemCopyBuffer??"").Trim().ToUpperInvariant();
        if(AcceptCode(text)) {_invite=text;_tip="";}
        else CoopNote("剪贴板里没有可用的房间邀请。");
    }
    void CoopCopy()
    {
        GUIUtility.systemCopyBuffer=_link.Invite;
        CoopNote("邀请已复制",3);
    }
    int _poseTick=-1;
    void CoopPose(float dt)
    {
        TickNumbers(dt);
        if(!_link.Host)UpdateThrown(dt,true);
        // Rendering can run faster than the room. A duplicate pose would reset the running clip to idle.
        bool changed=_poseTick!=_party.Tick;
        _poseTick=_party.Tick;
        cam.orthographicSize=TeamScale*Max(8.1f,13.7f/cam.aspect);
        cam.transform.position=-cam.transform.forward*37+Dir(87*clock)*shake*shakeGain;
        for(int i=0;i<3;i++){
            var c=_fighters[i];if(c==null)continue;
            var u=c.h;
            u.rig.root.gameObject.SetActive(u.hp>0);
            if(u.hp<=0)continue;
            if(changed)u.rig.Pose(u,_party.Stage==Party.Pick?clock:c.timer,c.high?c.highAge:-1);
        }
        foreach(var e in _party.Foes)if(e.Active){
            var u=e.unit;
            if(changed)u.rig.Pose(u,clock);

        }
        if(_party.Stage==Party.Fight)DrawTrialWarnings();
        DrawFX(dt);
    }
}
