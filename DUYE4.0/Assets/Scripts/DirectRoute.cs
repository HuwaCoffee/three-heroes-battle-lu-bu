using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Unity.WebRTC;
using UnityEngine;

// PeerServer exchanges the signed SDP offers and answers only. Each guest opens
// a separate WebRTC data channel to the owner. No media tracks are requested.
internal sealed class DirectRoute : CoopRoute
{
    const string Label="duye-v9";
    const string LinkError="直连未成功。请让房主改用中继开房，或选择 Steam 备用。";
    [Serializable] class Description {public string type, sdp;}
    [Serializable] class Info
    {
        public string type="data", connectionId, metadata, label=Label, serialization="raw";
        public bool reliable=true;
        public Description sdp;
    }
    [Serializable] class Outgoing { public string type,dst; public Info payload; }
    [Serializable] class Signal
    {
        public string type,src,dst;
        public Info payload;
    }
    enum Step { Creating, Local, Gathering, Waiting, Remote, Working }
    sealed class User
    {
        internal ulong Id;
        internal string Name;
        internal RTCPeerConnection Pc;
        internal RTCDataChannel Dc;
        internal AsyncOperationBase Op;
        internal Step Step;
        internal float Until, DropAt;
        internal bool Closed, Open, Received;
        internal float NextGreeting;
    }
    readonly ConcurrentQueue<string> _mail=new ConcurrentQueue<string>();
    readonly ClientWebSocket _signal=new ClientWebSocket();
    readonly SemaphoreSlim _lock=new SemaphoreSlim(1,1);
    readonly CancellationTokenSource _stop=new CancellationTokenSource();
    readonly Dictionary<ulong,User> _players=new Dictionary<ulong,User>();
    volatile bool _ended,_lost;
    bool _host,_opened;
    string _me,_room;
    float _ping,_cutoff;
    ulong _next;
    internal override void Open(bool host,string code)
    {
        _host=host;
        Code=host?"DPD-"+Nonce():code;
        using(var sha=SHA256.Create())
            _room="dya-"+BitConverter.ToString(sha.ComputeHash(Encoding.ASCII.GetBytes(Code)),0,12).Replace("-","").ToLowerInvariant();
        _me=host?_room:"dya-"+Nonce().ToLowerInvariant();
        Status="正在连接配对服务…";
        _cutoff=Time.realtimeSinceStartup+15;
        _=Task.Run(SignalLoop);
    }
    async Task SignalLoop()
    {
        try
        {
            string url="wss://0.peerjs.com/peerjs?key=peerjs&id="+_me+"&token="+Nonce()+"&version=1.5.5";
            await _signal.ConnectAsync(new Uri(url),_stop.Token).ConfigureAwait(false);
            var buf=new byte[32768];
            while(!_ended && _signal.State==WebSocketState.Open)
            {
                int n=0;
                WebSocketReceiveResult r;
                do
                {
                    if(n>=buf.Length)return;
                    r=await _signal.ReceiveAsync(new ArraySegment<byte>(buf,n,buf.Length-n),_stop.Token).ConfigureAwait(false);
                    if(r.MessageType!=WebSocketMessageType.Text)
                    {
                        if(!_ended)Debug.LogWarning("Pairing closed "+r.CloseStatus+" "+r.MessageType);
                        return;
                    }
                    n+=r.Count;
                }while(!r.EndOfMessage);
                if(_mail.Count>32)return;
                _mail.Enqueue(Encoding.UTF8.GetString(buf,0,n));
            }
        }
        catch(Exception e){if(!_ended)Debug.LogWarning("Pairing: "+e.GetType().Name+" "+e.GetBaseException().GetType().Name);}
        finally{_lost=true;}
    }
    async Task WriteSignal(string text)
    {
        try
        {
            await _lock.WaitAsync(_stop.Token).ConfigureAwait(false);
            try
            {
                await _signal.SendAsync(new ArraySegment<byte>(Encoding.UTF8.GetBytes(text)),WebSocketMessageType.Text,true,_stop.Token).ConfigureAwait(false);
            }
            finally{_lock.Release();}
        }
        catch(Exception e){if(!_ended)Debug.LogWarning("Pairing send: "+e.GetType().Name);_lost=true;}
    }

    // The public peer name is distinct from the invitation. Only accept SDP
    // authenticated with the invitation shared privately by the players.
    string Proof(string from,string to,string kind,string sdp)
    {
        using var mac=new HMACSHA256(Encoding.ASCII.GetBytes(Code));
        return Convert.ToBase64String(mac.ComputeHash(Encoding.UTF8.GetBytes(from+"\n"+to+"\n"+kind+"\n"+sdp)));
    }
    User MakePeer(string name)
    {
        var cfg=new RTCConfiguration{iceServers=new[]{
            new RTCIceServer{urls=new[]{"stun:stun.cloudflare.com:3478","stun:stun.l.google.com:19302"}}
        }};
        var u=new User{Id=++_next, Name=name,Pc=new RTCPeerConnection(ref cfg),Until=Time.realtimeSinceStartup+22};
        _players.Add(u.Id,u);
        if(_host)u.Pc.OnDataChannel=dc=>Bind(u,dc);
        else
        {
            Bind(u,u.Pc.CreateDataChannel(Label));
            u.Step=Step.Creating;u.Op=u.Pc.CreateOffer();
        }
        return u;
    }
    void Bind(User u,RTCDataChannel dc)
    {
        if(_ended||u.Closed||u.Dc!=null||dc.Label!=Label){dc.Dispose();return;}
        u.Dc=dc;
        dc.OnClose=()=>{if(!_ended && !u.Closed)u.Closed=true;};
        dc.OnMessage=bytes=>{
            if(_ended||u.Closed||u.DropAt>0)return;
            if(!u.Received && Application.isBatchMode)Debug.Log("COOP_CHANNEL first packet "+bytes.Length);
            u.Received=true;
            if(!_host && bytes.Length==1 && bytes[0]==0){Ready=true;return;}
            if(bytes.Length<3||bytes.Length>CoopLink.MaxFrame+2){u.Closed=true;return;}
            Message(u.Id,bytes);
        };
    }
    void ReadSignal(string text)
    {
        Signal msg;
        try{msg=JsonUtility.FromJson<Signal>(text);}catch(ArgumentException){if(Application.isBatchMode)Debug.Log("COOP_SIGNAL unexpected response");return;}
        if(msg==null)return;
        if(Application.isBatchMode && msg.type!=null && Regex.IsMatch(msg.type,@"\A[A-Z-]{2,20}\z"))Debug.Log("COOP_SIGNAL event "+msg.type);
        if(msg.type=="OPEN" && !_opened)
        {
            _opened=true;
            if(_host)Ready=true;
            else {Status="正在与房主建立直连…";MakePeer(_room);}
            if(Application.isBatchMode)Debug.Log("COOP_SIGNAL connected");
            return;
        }
        if(msg.type=="ERROR"||msg.type=="ID-TAKEN"||msg.type=="INVALID-KEY"){_lost=true;return;}
        if(!_host && !Ready && msg.type=="EXPIRE"){Error="未找到房主。请确认邀请仍有效。";return;}
        if(!_opened || msg.type!=(_host?"OFFER":"ANSWER") || msg.src==null ||
            !Regex.IsMatch(msg.src,@"\Adya-[a-f0-9]{24}\z") || (!_host && msg.src!=_room))return;
        var sdp=msg.payload?.sdp?.sdp;
        if(string.IsNullOrEmpty(sdp)||sdp.Length>22000 || msg.payload.metadata!=Proof(msg.src,_me,msg.type,sdp))
        {if(Application.isBatchMode)Debug.Log("COOP_SIGNAL missing or invalid metadata");return;}
        User u;
        if(_host)
        {
            if(_players.Count>=5)return;
            foreach(var peer in _players.Values)if(peer.Name==msg.src)return;
            u=MakePeer(msg.src);
        }
        else if(!_players.TryGetValue(Server,out u)||u.Step!=Step.Waiting)return;
        var desc=new RTCSessionDescription { type=_host?RTCSdpType.Offer:RTCSdpType.Answer, sdp=sdp };
        u.Op=u.Pc.SetRemoteDescription(ref desc);u.Step=Step.Remote;
        if(Application.isBatchMode)Debug.Log("COOP_SIGNAL received "+msg.type);
    }
    void StepPeer(User u,float now)
    {
        if(u.DropAt>0){if(u.DropAt<now)u.Closed=true;return;}
        if(u.Closed)return;
        if(u.Dc!=null && u.Dc.ReadyState==RTCDataChannelState.Open)
        {
            if(!u.Open)
            {
                if(Application.isBatchMode)Debug.Log("COOP_CHANNEL open");
                u.Until=now+10;
            }
            u.Open=true;
            // Wait for the host to install its receive callback before sending Hello.
            if(!u.Received && now>u.Until){u.Closed=true;return;}
            if(_host && !u.Received && now>=u.NextGreeting)
            {
                u.Dc.Send(new byte[]{0});
                u.NextGreeting=now+.45f;
            }
            return;
        }
        if((u.Step!=Step.Gathering && now>u.Until) || u.Pc.ConnectionState==RTCPeerConnectionState.Failed){u.Closed=true;return;}
        if(u.Op!=null && !u.Op.IsDone)return;
        if(u.Op!=null && u.Op.IsError){u.Closed=true;return;}
        switch(u.Step)
        {
            case Step.Remote:
                if(_host){u.Op=u.Pc.CreateAnswer();u.Step=Step.Creating;}
                else u.Step=Step.Working;
                break;
            case Step.Creating:
                var d=((RTCSessionDescriptionAsyncOperation)u.Op).Desc;
                u.Op=u.Pc.SetLocalDescription(ref d);u.Step=Step.Local;
                break;
            case Step.Local:
                u.Step=Step.Gathering;u.Until=now+5;break;
            case Step.Gathering:
                if(u.Pc.GatheringState!=RTCIceGatheringState.Complete && now<u.Until-.05f)return;
                var s=u.Pc.LocalDescription.sdp;
                string kind=_host?"ANSWER":"OFFER";
                var info=new Info{connectionId="dc_"+(_host?u.Name:_me).Substring(4),sdp=new Description{type=kind.ToLowerInvariant(),sdp=s},metadata=Proof(_me,u.Name,kind,s)};
                _=WriteSignal(JsonUtility.ToJson(new Outgoing{type=kind,dst=u.Name,payload=info}));
                u.Until=now+18;u.Step=_host?Step.Working:Step.Waiting;
                if(Application.isBatchMode)Debug.Log("COOP_SIGNAL sent "+kind+" candidates="+s.Contains("a=candidate:")+" public="+s.Contains(" typ srflx"));
                break;
        }
    }
    internal override void Update()
    {
        if(_ended)return;
        float now=Time.realtimeSinceStartup;
        for(int i=0;i<12 && _mail.TryDequeue(out var line);i++)ReadSignal(line);
        if(!_lost && _opened && now>=_ping){_=WriteSignal("{\"type\":\"HEARTBEAT\"}");_ping=now+5;}
        bool active=false;
        List<User> remove=null;
        foreach(var u in _players.Values)
        {
            try{StepPeer(u,now);}
            catch(Exception e){Debug.LogWarning("Direct game: "+e.GetType().Name);u.Closed=true;}
            if(u.Closed){(remove??=new List<User>()).Add(u);}
            else if(u.Open)active=true;
        }
        if(remove!=null)foreach(var u in remove)
        {
            _players.Remove(u.Id);Release(u);
            if(!_host && !Ready)Error=LinkError;
            if(u.DropAt==0)Gone(u.Id);
        }
        if((!_opened && now>_cutoff || _lost) && !active && Error=="")
            Error="配对服务未连接。请改用中继开房，或选择 Steam 备用。";
    }
    internal override void Send(ulong id,byte[] data)
    {
        if(!_players.TryGetValue(id,out var u)||u.Dc==null||u.Closed||u.DropAt>0)return;
        try
        {
            if(u.Dc.ReadyState!=RTCDataChannelState.Open)return;
            if(u.Dc.BufferedAmount>65536 && data[2]==CoopLink.Frame)return;
            u.Dc.Send(data);
            if(Application.isBatchMode && data[2]==CoopLink.Hello)Debug.Log("COOP_CHANNEL sent hello");
        }
        catch(Exception){u.Closed=true;}
    }
    internal override void Drop(ulong id)
    {
        if(_players.TryGetValue(id,out var u))u.DropAt=Time.realtimeSinceStartup+.6f;
    }
    static void Release(User u)
    {
        u.Closed=true;
        u.Dc?.Dispose();u.Pc.Dispose();
    }
    public override void Dispose()
    {
        if(_ended)return;_ended=true;
        _stop.Cancel();
        _signal.Dispose();
        foreach(var u in _players.Values)Release(u);
        _players.Clear();
    }
}
