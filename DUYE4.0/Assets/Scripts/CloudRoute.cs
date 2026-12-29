using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using System.Diagnostics;

// Temporary playtest route. The local origin accepts only a WebSocket upgrade
// on the single game endpoint. It does not serve files or forward requests.
internal sealed class CloudRoute : CoopRoute
{
    const string Endpoint="/duye/trial-9";
    const string HelperSHA256="6957105ACAF646BD45A85F651057BDE93738A7124DC41D6324F8ABFE530A7264";
    readonly bool _test;
    readonly int _testPort;
    readonly CancellationTokenSource _stop=new CancellationTokenSource();
    readonly ConcurrentQueue<Action> _events=new ConcurrentQueue<Action>();
    readonly ConcurrentDictionary<ulong,Connection> _peers=new ConcurrentDictionary<ulong,Connection>();
    TcpListener _gate;
    Process _agent;
    bool _owner,_bound;
    volatile bool _closed;
    string _site="";
    int _next=0,_queued=0,_opening=0;
    internal int Port => _gate==null?0:((IPEndPoint)_gate.LocalEndpoint).Port;

    internal CloudRoute(bool localCheck,int port){_test=localCheck;_testPort=port;}

    internal override void Open(bool host,string code)
    {
        _owner=host;
        if(!host)
        {
            Code=code;Status="正在连接房主…";
            string uri=_test?"ws://127.0.0.1:"+_testPort+Endpoint:"wss://"+HostName(code)+Endpoint;
            _=Task.Run(()=>Connect(uri));
            return;
        }
        Status="正在准备异地房间…";
        _gate=new TcpListener(IPAddress.Loopback,0);
        _gate.Start(8);
        _=Task.Run(Accept);
        if(_test){Code="DYD-LOCALTEST-"+Nonce();Ready=true;return;}
        var folder=UnityEngine.Application.streamingAssetsPath;
        var file=Path.Combine(folder,"cloudflared.exe");
        if(!File.Exists(file)){Error="联机组件缺失，请完整解压游戏文件。";return;}
        using(var buffer=File.OpenRead(file))
        using(var sha=SHA256.Create())
            if(BitConverter.ToString(sha.ComputeHash(buffer)).Replace("-","")!=HelperSHA256)
            {Error="联机组件校验失败，请使用完整的原版测试包。";return;}
        _agent=new Process{StartInfo=new ProcessStartInfo {
            FileName=file,WorkingDirectory=folder,CreateNoWindow=true,UseShellExecute=false,
            RedirectStandardError=true,RedirectStandardOutput=true,
            Arguments="tunnel --no-autoupdate --metrics 127.0.0.1:0 --url http://127.0.0.1:"+Port
        }};
        _agent.ErrorDataReceived+=LogLine;_agent.OutputDataReceived+=LogLine;
        _agent.Start();_agent.BeginErrorReadLine();_agent.BeginOutputReadLine();
        Status="正在申请临时中继，请稍候…";
    }

    void LogLine(object sender,DataReceivedEventArgs e)
    {
        string text=e.Data;
        if(string.IsNullOrEmpty(text)||_stop.IsCancellationRequested)return;
        var match=Regex.Match(text,@"https://([a-z0-9-]{3,63})\.trycloudflare\.com\b");
        if(match.Success)_events.Enqueue(()=>_site=match.Groups[1].Value.ToUpperInvariant());
        if(text.Contains("Registered tunnel connection"))_events.Enqueue(()=>_bound=true);
        if(text.Contains("status 429")||text.Contains("Too Many Requests"))
            _events.Enqueue(()=>Error="临时中继目前限流。请换一位房主、稍后重试或使用 Steam 备用。");
    }
    internal override void Update()
    {
        for(int i=0;i<256 && _events.TryDequeue(out var ev);i++)ev();
        if(_closed || Error.Length>0)return;
        if(_owner && !_test && _agent!=null)
        {
            if(_agent.HasExited){Error="临时中继未能连接。请稍后重试或选择 Steam 备用。";return;}
            if(!_bound && _site!="")Status="房间已申请，正在等待中继连接…";
            if(_site!=""&&_bound&&!Ready){Code="DYD-"+_site+"-"+Nonce();Ready=true;}
        }
    }

    async Task Connect(string uri)
    {
        var ws=new ClientWebSocket();
        try
        {
            ws.Options.KeepAliveInterval=TimeSpan.FromSeconds(12);
            using(var timeout=CancellationTokenSource.CreateLinkedTokenSource(_stop.Token))
            {
                timeout.CancelAfter(20000);
                await ws.ConnectAsync(new Uri(uri),timeout.Token).ConfigureAwait(false);
            }
            var c=new Connection(ws,null);
            if(_closed){c.Close();return;}
            _peers[Server]=c;
            _events.Enqueue(()=>Ready=true);
            await Receive(Server,c).ConfigureAwait(false);
        }
        catch(Exception e)
        {
            ws.Dispose();
            if(!_stop.IsCancellationRequested)_events.Enqueue(()=>{
                UnityEngine.Debug.LogWarning("Online join: "+e.GetType().Name);
                Error="暂时无法连接房主。请确认房间还在，稍后重试或换备用线路。";
            });
        }
    }
    async Task Accept()
    {
        try
        {
            while(!_stop.IsCancellationRequested)
            {
                var client=await _gate.AcceptTcpClientAsync().ConfigureAwait(false);
                if(_stop.IsCancellationRequested || _peers.Count>=8 || _opening>=8){client.Close();continue;}
                Interlocked.Increment(ref _opening);
                _=Upgrade(client);
            }
        }
        catch(Exception){if(!_stop.IsCancellationRequested)_events.Enqueue(()=>Error="本机联机服务已停止。");}
    }
    async Task Upgrade(TcpClient client)
    {
        ulong id=(ulong)Interlocked.Increment(ref _next);
        Connection c=null;
        try
        {
            client.NoDelay=true;
            using var timeout=new CancellationTokenSource(5000);
            using var cancel=timeout.Token.Register(()=>client.Close());
            var stream=client.GetStream();
            byte[] header=new byte[8192];
            int n=0;
            string request="";
            while(n<header.Length)
            {
                int got=await stream.ReadAsync(header,n,header.Length-n,timeout.Token).ConfigureAwait(false);
                if(got<=0)return;
                n+=got;request=Encoding.ASCII.GetString(header,0,n);
                if(request.EndsWith("\r\n\r\n",StringComparison.Ordinal))break;
            }
            if(!request.StartsWith("GET "+Endpoint+" HTTP/1.1\r\n",StringComparison.Ordinal)
                || !request.EndsWith("\r\n\r\n",StringComparison.Ordinal))return;
            string key=null;
            bool upgrade=false,version=false,connection=false;
            foreach(var line in request.Split(new[]{"\r\n"},StringSplitOptions.None))
            {
                int pos=line.IndexOf(':');if(pos<=0)continue;
                string value=line.Substring(pos+1).Trim();
                switch(line.Substring(0,pos).ToLowerInvariant())
                {
                    case "upgrade":upgrade=value.ToLowerInvariant()=="websocket";break;
                    case "connection":connection=value.ToLowerInvariant().Contains("upgrade");break;
                    case "sec-websocket-version":version=value=="13";break;
                    case "sec-websocket-key":key=value;break;
                }
            }
            if(!upgrade||!version||!connection||key==null||key.Length!=24||Convert.FromBase64String(key).Length!=16)return;
            using var sha=SHA1.Create();
            string accept=Convert.ToBase64String(sha.ComputeHash(Encoding.ASCII.GetBytes(key+"258EAFA5-E914-47DA-95CA-C5AB0DC85B11")));
            byte[] reply=Encoding.ASCII.GetBytes("HTTP/1.1 101 Switching Protocols\r\nConnection: Upgrade\r\nUpgrade: websocket\r\nSec-WebSocket-Accept: "+accept+"\r\n\r\n");
            await stream.WriteAsync(reply,0,reply.Length,timeout.Token).ConfigureAwait(false);
            if(_closed)return;
            c=new Connection(WebSocket.CreateFromStream(stream,true,null,TimeSpan.FromSeconds(10)),client);
            _peers[id]=c;
        }
        catch(Exception){return;}
        finally{Interlocked.Decrement(ref _opening);if(c==null)client.Close();}
        await Receive(id,c).ConfigureAwait(false);
    }

    async Task Receive(ulong id,Connection c)
    {
        try
        {
            using var handshake=new CancellationTokenSource(12000);
            using var timeout=handshake.Token.Register(()=>c.Close());
            byte[] buf=new byte[CoopLink.MaxFrame+2];
            bool first=true;
            while(!_stop.IsCancellationRequested && c.Socket.State==WebSocketState.Open)
            {
                int total=0;WebSocketReceiveResult part;
                do
                {
                    if(total>=buf.Length)return;
                    part=await c.Socket.ReceiveAsync(new ArraySegment<byte>(buf,total,buf.Length-total),_stop.Token).ConfigureAwait(false);
                    if(part.MessageType!=WebSocketMessageType.Binary)return;
                    total+=part.Count;
                }while(!part.EndOfMessage);
                if(total<3 || total-2!=(buf[0]|buf[1]<<8))return;
                if(first){handshake.CancelAfter(Timeout.Infinite);first=false;}
                byte[] packet=new byte[total];Buffer.BlockCopy(buf,0,packet,0,total);
                if(Interlocked.Increment(ref _queued)>240){Interlocked.Decrement(ref _queued);return;}
                _events.Enqueue(()=>{Interlocked.Decrement(ref _queued); Message(id,packet);});
            }
        }
        catch(Exception){}
        finally
        {
            _peers.TryRemove(id,out _);
            c.Close();
            if(!_stop.IsCancellationRequested)_events.Enqueue(()=>Gone(id));
        }
    }

    sealed class Connection
    {
        internal readonly WebSocket Socket;
        readonly TcpClient _client;
        readonly SemaphoreSlim _write=new SemaphoreSlim(1,1);
        int _pending, _done;
        internal Connection(WebSocket ws,TcpClient client){Socket=ws;_client=client;}
        internal async Task Write(byte[] data,CancellationToken stop)
        {
            if(Interlocked.Increment(ref _pending)>32){Close();return;}
            try
            {
                await _write.WaitAsync(stop).ConfigureAwait(false);
                try{await Socket.SendAsync(new ArraySegment<byte>(data),WebSocketMessageType.Binary,true,stop).ConfigureAwait(false);}
                finally{_write.Release();}
            }
            catch(Exception){Close();}
            finally{Interlocked.Decrement(ref _pending);}
        }
        internal async Task Finish()
        {
            try
            {
                using var timeout=new CancellationTokenSource(1100);
                await _write.WaitAsync(timeout.Token).ConfigureAwait(false);
                try
                {
                    if(Socket.State==WebSocketState.Open)
                        await Socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure,"",timeout.Token).ConfigureAwait(false);
                }
                finally{_write.Release();}
                await Task.Delay(450).ConfigureAwait(false);
            }
            catch(Exception){}
            finally{Close();}
        }
        internal void Close()
        {
            if(Interlocked.Exchange(ref _done,1)!=0)return;
            try{Socket.Abort();Socket.Dispose();}catch(Exception){}
            _client?.Close();
        }
    }

    internal override void Send(ulong id,byte[] data)
    {
        if(_peers.TryGetValue(id,out var peer))_=peer.Write(data,_stop.Token);
    }
    internal override void Drop(ulong id)
    {
        if(_peers.TryRemove(id,out var peer))
        {
            if(_closed)peer.Close();
            else _=peer.Finish();
        }
    }
    public override void Dispose()
    {
        if(_closed)return;
        _closed=true;
        _gate?.Stop();
        _stop.Cancel();
        foreach(var id in _peers.Keys)Drop(id);
        if(_agent!=null)
        {
            try{if(!_agent.HasExited)_agent.Kill();}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}
            _agent.Dispose();
        }
    }
}
