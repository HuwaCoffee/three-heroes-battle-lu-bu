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
    readonly Unit[] _friends=new Unit[3], _hostiles=new Unit[Party.MaxFoes];
    readonly int[] _heroKinds=new int[3], _seenAction=new int[Party.MaxFoes+3];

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
    void OnDestroy(){_link?.Dispose(); _link=null;}
    void CoopStart(bool hosting)
    {
        if(_link!=null)return;
        if(!hosting&&!AcceptCode(_invite)){CoopNote("请粘贴房主发来的完整邀请。");return;}
        _party=new Party();
        _link=new CoopLink{Member=_party.Occupy,Receive=CoopReceive};
        _lastKeys=-1; _pick=0;_stepBank=_sendAt=_snapshotAt=0;
        _shownStage=_shownWave=_shownCycle=-1; _tip="";
        try
        {
            if(hosting?_routeChoice!=2:CoopRoute.IsCode(_invite))
                _link.Internet(hosting,hosting?_routeChoice:_invite.StartsWith("DS5-")?1:_invite.StartsWith("DP5-")?3:0,_invite,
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
        int keys=r.ReadByte();bool manual=r.ReadBoolean();
        var aim=new V(r.ReadInt16()/1000f,0,r.ReadInt16()/1000f);
        int option=r.ReadByte(), wave=r.ReadByte(), cycle=r.ReadInt32();
        _party.Input(seat,keys,manual,aim,option,wave,cycle);
    }
    void CoopInput(int keys,bool manual,V aim)
    {
        if(_link.Host)_party.Input(0,keys,manual,aim,_pick,_party.Wave,_party.Cycle);
        else if(keys!=_lastKeys||_pick>0||Time.unscaledTime>=_sendAt)
        {
            _link.Send(CoopLink.Packet(CoopLink.Input,w=>{
                w.Write((byte)keys);w.Write(manual);
                w.Write((short)RoundToInt(1000*aim.x));w.Write((short)RoundToInt(1000*aim.z));
                w.Write((byte)_pick);w.Write((byte)_party.Wave);w.Write(_party.Cycle);
            }));
            _lastKeys=keys; _sendAt=Time.unscaledTime+(manual?.04f:.1f);
        }
        _pick=0;
    }

    void CoopUpdate(float dt)
    {
        if(_proof=="")
        {
            if(Key(KeyCode.M))muted=!muted;
            if(Key(KeyCode.F11))Screen.fullScreenMode=Screen.fullScreen?FullScreenMode.Windowed:FullScreenMode.FullScreenWindow;
            if(Key(KeyCode.Escape))
            {
                if(Connected && _link.Host && _party.Count>1 && _party.Stage<Party.Won && Time.unscaledTime>=_confirmLeave)
                {
                    _confirmLeave=Time.unscaledTime+3;
                    CoopNote("解散会让其他队员离开。3 秒内再按 Esc 确认。",3);
                }
                else {CoopLeave("",_link==null);return;}
            }
            if(Input.GetMouseButtonDown(0)){pendingClick=mode;clickPosition=Input.mousePosition;}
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
            if(_party.Stage==Party.Waiting || _party.Stage==Party.Pick)
                for(int i=0;i<3;i++)if(Key(KeyCode.Alpha1+i))_pick=i+1;
            if(_link.Host && (_party.Stage==Party.Waiting || _party.Stage>=Party.Won) && Key(KeyCode.Return))
                CoopBegin();
            if(Key(KeyCode.C))CoopCopy();
            int keys=0;
            bool manual=false;
            V aim=V.zero;
            if(_party.Stage==Party.Fight && Application.isFocused)
            {
                if(!Input.GetMouseButton(0))_awaitUp=false;
                if(Down(KeyCode.A))keys|=1;if(Down(KeyCode.D))keys|=2;
                if(Down(KeyCode.W))keys|=4;if(Down(KeyCode.S))keys|=8;
                manual=(!_awaitUp && Input.GetMouseButton(0))||Input.GetMouseButton(1);
                if(manual)aim=(Pointer()-_party.Players[MySeat].P).normalized;
                if(Down(KeyCode.J)||Down(KeyCode.Q)||(!_awaitUp&&Input.GetMouseButton(0)))keys|=Party.Fire;
                if(Down(KeyCode.E)||Input.GetMouseButton(1))keys|=Party.Skill;
                if(Down(KeyCode.Space))keys|=Party.Roll;
                if(Down(KeyCode.R))keys|=Party.Ultra;
            }
            CoopInput(keys,manual,aim);
        }
        else CoopBot();
        if(_link.Host)
        {
            _stepBank+=dt;
            while(_stepBank>=1/60f){_party.Step();_stepBank-=1/60f;}
            if(Time.unscaledTime>=_snapshotAt || _party.Stage!=_shownStage)
            {
                _snapshotAt=Time.unscaledTime+(_party.Stage==Party.Fight?1/30f:.1f);
                _link.Send(CoopLink.Packet(CoopLink.Frame,_party.Write));
            }
        }
        if(!InTrial){_shownStage=Party.Waiting;LobbyModels();return;}
        if(!_drawScene || _party.Cycle!=_shownCycle || _party.Wave!=_shownWave)
        {
            CoopClear();Clear();
            _shownCycle=_party.Cycle;_shownWave=_party.Wave; _drawScene=true;_awaitUp=true;
            timer=0;shake=flash=flare=shakeZoom=finale=0;practice=false;
            if(_party.Wave==1)Music("Watch");
            if(_party.Wave==5)Music("Pulse");
            cam.transform.rotation=Quaternion.Euler(48,0,0);
            cam.transform.position=-cam.transform.forward*37;
            Shader.SetGlobalFloat("_Night",_party.Wave==5?.7f:.2f);
            Array.Clear(_seenAction,0,_seenAction.Length);
        }
        if(_party.Stage!=_shownStage)
        {
            if(_party.Stage==Party.Pick||_party.Stage==Party.Won)Play("Choose");
            if(_party.Stage==Party.Lost)Play("Fall");
            _shownStage=_party.Stage;
        }
        CoopPose(dt);
    }
    void CoopBegin(){if(_link?.Host==true){_party.Begin();_pick=0;_snapshotAt=0;_awaitUp=true;}}
    void CoopPaste()
    {
        string text=(GUIUtility.systemCopyBuffer??"").Trim().ToUpperInvariant();
        if(AcceptCode(text)) {_invite=text;_tip="";}
        else CoopNote("剪贴板里没有可用的房间邀请。");
    }
    void CoopCopy()
    {
        GUIUtility.systemCopyBuffer=_link.Invite;
        CoopNote("邀请已复制，私发给队友即可。",3);
    }
    void CoopClear()
    {
        if(!_drawScene)return;
        h=boss=null;mob.Clear();
        foreach(var arr in new[]{_friends,_hostiles})for(int i=0;i<arr.Length;i++)
        {arr[i]?.rig.Dispose();arr[i]=null;}
        ClearFX();_drawScene=false;
    }

    void CoopPose(float dt)
    {
        timer+=dt; TickNumbers(dt);
        cam.orthographicSize=Max(8.1f,13.7f/cam.aspect);
        cam.transform.position=-cam.transform.forward*37;
        for(int i=0;i<3;i++)CoopUnit(_party.Players[i],i,true,dt);
        mob.Clear();boss=null;
        for(int i=0;i<Party.MaxFoes;i++)CoopUnit(_party.Foes[i],i,false,dt);
        h=_friends[MySeat];
        if(h==null)return;
        role=_heroKinds[MySeat];
        foreach(var u in _friends)if(u!=null && u!=h)
            dark.Disc(u.p+Y*.025f,.79f,A(Color.black,.94f),true);
        DrawFX(dt);
    }

    void CoopUnit(Party.Body p,int id,bool hero,float dt)
    {
        var units=hero?_friends:_hostiles;
        var unit=units[id];
        int k=hero?id:3+id;
        if(unit!=null && (!p.Active || (hero?_heroKinds[id]!=p.Kind:unit.kind!=p.Kind)))
        {
            if(!hero){Spray(unit.p+Y,fire,10,3);Ring(unit.p,1.2f,gold,.29f);}
            unit.rig.Dispose();units[id]=unit=null;
        }
        if(!p.Active)return;
        if(unit==null)
        {
            unit=units[id]=new Unit(hero?0:p.Kind,p.P,hero?p.Kind:0);
            if(hero)_heroKinds[id]=p.Kind;
            unit.hp=p.Hp;_seenAction[k]=p.Serial;
        }
        if(unit.hp>p.Hp)
        {
            Popup(p.P+Y*(hero?2.55f:1.8f*unit.size),"-"+RoundToInt(unit.hp-p.Hp),hero?danger:gold,hero);
            unit.hurt=.13f;Spray(p.P+Y,hero?danger:gold,5,2.5f);
        }
        unit.hurt=Max(0,unit.hurt-dt);
        unit.hp=p.Hp;unit.max=p.MaxHp;
        unit.p=V.Lerp(unit.p,p.P,1-Exp(-32*dt));unit.d=p.D;unit.target=p.Target;
        unit.run=MoveTowards(unit.run,p.Running?1:0,dt*9);unit.pace+=dt*(7+unit.run*6);
        unit.act=p.Action;unit.phase=p.Phase;unit.duration=Max(1,p.Duration)/60f;unit.blink=.13f;
        unit.release=p.HitAt/(float)Max(1,p.Duration);unit.reverse=p.Alternate;unit.dash=p.Dash/60f;
        unit.fired=p.Elapsed>=p.HitAt;
        if(hero && p.Kind==1)
        {
            if(p.Charge>0 && p.Action==0){unit.act=1;unit.phase=p.Charge/27f;unit.fired=false;}
            if(p.Action==6)unit.act=5;
        }
        if(!hero){mob.Add(unit);if(p.Kind==4){boss=unit;unit.enraged=p.Hp<p.MaxHp/2;}}
        unit.rig.root.gameObject.SetActive(p.Hp>0);
        if(p.Hp<=0)return;
        unit.rig.Pose(unit,timer);
        if(hero)
        {
            glow.Halo(unit.p+Y*.07f,.84f,.051f,Accents[p.Kind]);
            if(p.Dash>0)glow.Disc(unit.p+Y*.13f,1.33f,A(ice,.38f),true);
        }
        else if(p.Action>0 && p.Elapsed<p.HitAt)Warn(p.Target,Party.Radius(p.Kind),p.Elapsed/(float)Max(1,p.HitAt));
        if(_seenAction[k]==p.Serial)return;
        _seenAction[k]=p.Serial;
        if(hero)
        {
            var col=Accents[p.Kind];
            if(p.Action==6){Ring(p.P,6.4f,col,.55f);Spray(p.P+Y,col,24,5);Play("Weight1");}
            else if(p.Kind==1)
            {
                Play("Arrow");int count=p.Action==5?5:0;
                for(int j=-count;j<=count;j++)
                {
                    V a=p.P+Y*1.2f;
                    Add(2,a,.16f,.11f,col).b=count==0?p.Target+Y:a+Turn(p.D,5*j)*12;
                }
            }
            else
            {
                if(p.Action==5)Ring(p.P,4.7f,col,.39f);
                else Arc(p.P+Y,p.D,p.Kind==0?3.05f:3.8f,col,.2f);
                Play(p.Kind==0?"Cut0":"Weight1",.5f);
            }
        }
        else {Ring(p.Target,Party.Radius(p.Kind),danger,.3f);Play("Weight1",.3f);}
    }
}
