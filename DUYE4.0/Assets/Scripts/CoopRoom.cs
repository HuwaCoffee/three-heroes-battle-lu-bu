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
    bool InExpedition => InTrial && _party.Expedition && _party.Stage==Party.Fight && wild!=null;
    void CoopOpen(bool localPractice=false)
    {
        if(_inRoom)return;
        if(_portPreview&&!localPractice){OpenPort(1);PortPrompt("预览仅限单人，联机请启动正常存档版。");return;}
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
        _rescuePractice=false;
        _link?.Dispose();_link=null;
        CoopClear();_party=null;_dawnDrill=false;
        role=_soloRole;
        _tip="";_pick=0; _invite="";pendingClick=null; _confirmLeave=0;
        if(reason!="")CoopNote(reason,12);
        if(menu){_inRoom=false;Application.runInBackground=_oldBackground;}
        Menu();
    }
    void OnDestroy(){
        ReleaseForgeSkin();
        _portStore?.Release();
        // On scene teardown the camera, court and map can be destroyed in any order.
        // Release runtime meshes here without trying to re-open the lobby.
        try{if(_island!=null)WildClear();ClearShelf();}
        finally{ReleaseBatches();var link=_link;_link=null;link?.Dispose();}
    }
    void CoopStart(bool hosting)
    {
        if(_link!=null)return;
        if(!hosting&&!AcceptCode(_invite)){CoopNote("请粘贴房主发来的完整邀请。");return;}
        _party=new Party(this);
        _party.SetExpedition(hosting&&(_proof==""||_wildProof));
        _link=new CoopLink{Member=_party.Occupy,Receive=CoopReceive};
        _lastKeys=-1; _pick=0;_stepBank=_sendAt=_snapshotAt=0;
        _shownStage=_shownWave=_shownCycle=-1; _tip="";
        try
        {
            if(hosting?_routeChoice!=2:CoopRoute.IsCode(_invite))
                _link.Internet(hosting,hosting?_routeChoice:_invite.StartsWith("DSD-")?1:_invite.StartsWith("DPD-")?3:0,_invite,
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
        int keys=r.ReadUInt16(),pressed=r.ReadUInt16();
        int x=r.ReadInt16(),z=r.ReadInt16(),pick=r.ReadByte(),header=r.ReadByte(),cycle=r.ReadInt32();
        bool expedition=(header&128)!=0;
        int wave=header&127;
        // Ignore in-flight lobby actions from before a game mode or round change.
        if(expedition!=_party.Expedition||cycle!=_party.Cycle||wave!=_party.Wave)return;
        float scale=expedition?.02f:.01f;
        var input=new CombatInput{keys=keys,pressed=pressed,point=new V(x*scale,0,z*scale)};
        bool locked=_party.Stage==Party.Waiting&&_party.Players[seat].Ready;
        _party.Input(seat,input,pick,wave,cycle);
        if(!expedition&&_party.MarketTrial){_party.CourtCommand(seat,r.ReadInt32());return;}
        if(expedition){
            int command=r.ReadInt32();
            if(_party.Stage==Party.Waiting&&!locked&&command==0)PortReceiveLoadout(seat,pick,r);
            if(command!=0&&InExpedition){
                V point=new V(r.ReadInt16()*.02f,0,r.ReadInt16()*.02f);
                WildCommand(seat,command,point);
            }
        }
    }
    void CoopInput(CombatInput input,int command=0)
    {
        if(_link.Host){
            _party.Input(0,input,_pick,_party.Wave,_party.Cycle);
            if(command!=0&&InExpedition)WildCommand(0,command,wildPoint);
            else if(command!=0&&InCourt)_party.CourtCommand(0,command);
        }
        else if(input.keys!=_lastKeys||input.pressed!=0||_pick>0||command!=0||Time.unscaledTime>=_sendAt)
        {
            bool expedition=_party.Expedition;
            _link.Send(CoopLink.Packet(CoopLink.Input,w=>{
                w.Write((ushort)input.keys);w.Write((ushort)input.pressed);
                float scale=expedition?50:100;
                w.Write(Coordinate(input.point.x,scale));w.Write(Coordinate(input.point.z,scale));
                w.Write((byte)_pick);w.Write((byte)(_party.Wave|(expedition?128:0)));w.Write(_party.Cycle);
                if(!expedition&&_party.MarketTrial)w.Write(command);
                if(expedition){
                    w.Write(command);
                    if(command!=0){w.Write(Coordinate(wildPoint.x,50));w.Write(Coordinate(wildPoint.z,50));}
                    if(_party.Stage==Party.Waiting){
                        int kind=_pick>=1&&_pick<=3?_pick-1:_party.Players[MySeat].Kind;
                        w.Write((byte)kind);w.Write((byte)_port.Equipped(kind));
                    }
                }
            }));
            _lastKeys=input.keys;_sendAt=Time.unscaledTime+(input.keys!=0?1/60f:.1f);
        }
        _pick=0;
    }

    void CoopUpdate(float dt)
    {
        if(_rescuePractice){UpdateRescuePractice(dt);return;}
        if(_dawnDrill){DrillUpdate(dt);return;}
        bool portInput=false;
        if(_proof=="")
        {
            if(Key(KeyCode.M)&&!InExpedition)ToggleMute();
            if(Key(KeyCode.F11))FullScreen();
            portInput=_overlay==Overlay.None&&PortInput();
            if(!portInput&&_overlay!=Overlay.None&&Key(KeyCode.Escape))ClosePanel();
            else if(!portInput&&Key(KeyCode.Escape)&&!((InExpedition||InCourt)&&WildModal))
            {
                if(Connected&&_link.Host&&_party.Count>1&&_party.Stage>=Party.Won)_overlay=Overlay.LeaveRoom;
                else if(Connected && _link.Host && _party.Count>1 && _party.Stage<Party.Won && Time.unscaledTime>=_confirmLeave)
                {
                    _confirmLeave=Time.unscaledTime+3;
                    CoopNote("3 秒内再按 Esc 解散房间",3);
                }
                else {CoopLeave("",_link==null||InTrial&&_party.Stage>=Party.Won);return;}
            }
            if((!InTrial||_party.Stage!=Party.Fight||InExpedition||InCourt)&&Input.GetMouseButtonDown(0)){pendingClick=mode;clickPosition=Input.mousePosition;}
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
        int previousCount=_party.Count;
        try{_link.Tick();}
        catch(Exception e){Debug.LogWarning("Coop transport: "+e);CoopLeave("网络中断，请重建房间。");return;}
        if(_link.Issue!=""){CoopLeave(_link.Issue);return;}
        if(!Connected){ShowHero();return;}
        if((InExpedition||InCourt)&&previousCount>_party.Count&&Time.unscaledTime>=_confirmLeave)
            CoopNote("队友已离开  ·  按 C 复制邀请，补充队员",5);
        if(_proof=="")
        {
            bool collecting=!InCourt&&_party.Stage==Party.Pick&&_party.Players[MySeat].Choice==0;
            bool picking=collecting&&_rewardOpen&&Time.realtimeSinceStartup-pickTime>.24f;
            if(!portInput&&_overlay==Overlay.None&&(_party.Stage==Party.Waiting||picking))
                for(int i=0;i<3;i++)if(Key(KeyCode.Alpha1+i))_pick=i+1;
            if(!portInput&&Key(KeyCode.Return)&&_overlay==Overlay.None){
                if(_party.Stage==Party.Waiting){
                    if(_link.Host)CoopBegin();else ToggleReady();
                }else if(_link.Host&&_party.Stage>=Party.Won)Regroup();
            }
            if(!portInput&&!WildModal&&Key(KeyCode.C)&&_overlay==Overlay.None&&(!InExpedition||_party.Count<3&&Time.unscaledTime>=_confirmLeave))CoopCopy();
            CombatInput input=default;
            int command=0;
            if(InCourt&&_party.Stage==Party.Pick&&_shownStage==Party.Pick&&Application.isFocused){
                bool shown=WildModal;
                command=CourtInput();
                if(!shown&&!WildModal)input.keys=WalkKeys();
                if(WildModal&&command==0&&_party.Players[MySeat].Choice!=0)command=CourtWait;
            }
            if(_party.Stage==Party.Fight && Application.isFocused){
                bool modal=(InExpedition||InCourt)&&WildModal;
                if(InExpedition)command=WildInput();
                else if(InCourt)command=CourtInput();
                if(modal||(InExpedition||InCourt)&&WildModal){
                    _awaitUp=true;
                    if(InExpedition)input=AtlasInput();
                }
                else {
                    if(InExpedition&&Key(KeyCode.F4))SwapView42();
                    if(InExpedition)zoom=Clamp(zoom-Input.mouseScrollDelta.y*.06f,.78f,1.36f);
                    if(!Input.GetMouseButton(0))_awaitUp=false;
                    input=SampleCombat(!_awaitUp&&Input.GetMouseButton(0),!_awaitUp&&Input.GetMouseButtonDown(0));
                }
            }
            if(collecting&&!_rewardOpen&&Application.isFocused){
                input.keys=WalkKeys();
                if(Key(KeyCode.F))input.pressed=CombatInput.Interact;
            }
            CoopInput(input,command);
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
            if(InCourt)CourtClose();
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
        if(_party.Expedition)_party.Players[0].keepsake=_port.Equipped(_party.Players[0].Kind);
        _party.Begin(market:true);_pick=0;_snapshotAt=0;_awaitUp=true;_tipUntil=0;_confirmLeave=0;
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
    int _poseTick=-1,_lastWorldPhase=-1;
    void CoopPose(float dt)
    {
        // No combat tick drains shake in a draft or on a results screen.
        if(_party.Stage!=Party.Fight||h.hp<=0)shake=shakeZoom=0;
        TickNumbers(dt);
        if(!_link.Host)UpdateThrown(dt,true);
        // Rendering can run faster than the room. A duplicate pose would reset the running clip to idle.
        bool changed=_poseTick!=_party.Tick;
        _poseTick=_party.Tick;
        if(_party.Expedition){
            if(_lastWorldPhase!=wild.phase){
                _lastWorldPhase=wild.phase;pendingClick=null;_awaitUp=true;
                WildUIReset();wildClick=0;
                nums.Clear();fx.Clear();hitred=flash=flare=shakeZoom=0;
                if(!_link.Host)foreach(var c in _fighters)if(c!=null){
                    c.ClearShelf();c.ClearThrown();c.trail.Clear();
                }
            }
            hitred-=dt;flash*=Exp(-9*dt);flare*=Exp(-2*dt);shakeZoom*=Exp(-9*dt);
            WildView(dt);
        }
        else {
            cam.orthographicSize=TeamScale*Max(8.1f,13.7f/cam.aspect);
            cam.transform.position=-cam.transform.forward*37+Dir(87*clock)*shake*shakeGain;
        }
        for(int i=0;i<3;i++){
            var c=_fighters[i];if(c==null)continue;
            var u=c.h;
            bool prone=_party.Stage==Party.Fight&&_party.Players[i].CanRescue;
            u.rig.root.gameObject.SetActive(u.hp>0||prone);
            if(prone){if(changed)u.rig.Crawl(u,_party.Tick/60f,c.AidBreath);continue;}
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
