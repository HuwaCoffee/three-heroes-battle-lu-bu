using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

// The room code identifies both the route and a new per-room random invitation.
// Both transports carry the same small, bounded game messages.
internal abstract class CoopRoute : IDisposable
{
    internal string Code="", Error="", Status="正在连接…";
    internal bool Ready;
    internal ulong Server=1;
    internal Action<ulong,byte[]> Message;
    internal Action<ulong> Gone;
    internal abstract void Open(bool host,string code);
    internal abstract void Update();
    internal abstract void Send(ulong id,byte[] data);
    internal abstract void Drop(ulong id);
    public abstract void Dispose();
    internal static string Nonce()
    {
        var data=new byte[12];
        using(var rng=RandomNumberGenerator.Create())rng.GetBytes(data);
        return BitConverter.ToString(data).Replace("-","");
    }
    internal static bool IsCode(string text)
    {
        if(string.IsNullOrEmpty(text)||text.Length>100)return false;
        return Regex.IsMatch(text,@"\ADP7-[0-9A-F]{24}\z") ||
               Regex.IsMatch(text,@"\ADY7-[A-Z0-9](?:[A-Z0-9-]{1,61}[A-Z0-9])-[0-9A-F]{24}\z") ||
               Regex.IsMatch(text,@"\ADS7-[0-9]{17}-[0-9A-F]{24}\z");
    }
    internal static string HostName(string code)
    {
        if(!IsCode(code)||!code.StartsWith("DY7-"))throw new InvalidDataException();
        return code.Substring(4,code.Length-29).ToLowerInvariant()+".trycloudflare.com";
    }
}

internal sealed partial class CoopLink
{
    CoopRoute _route;
    readonly Dictionary<ulong,Peer> _remote=new Dictionary<ulong,Peer>();
    bool _serve, _started;
    float _deadline;
    internal bool Online => _route!=null;
    internal int CheckPort => _route is CloudRoute c?c.Port:0;
    internal string Status => _route?.Status??"正在连接房主…";

    internal void Internet(bool owner,int route,string code,bool localCheck=false,int checkPort=0)
    {
        _serve=owner;
        _route=route==1?(CoopRoute)new SteamRoute():route==3?(CoopRoute)new DirectRoute():new CloudRoute(localCheck,checkPort);
        _route.Message=Inbound;
        _route.Gone=key=>{if(_remote.TryGetValue(key,out var p))p.Dead=true;};
        _deadline=Time.realtimeSinceStartup+45;
        _route.Open(owner,code);
    }

    Peer PeerFor(ulong key)
    {
        if(_remote.TryGetValue(key,out var existing))return existing;
        if(_remote.Count>=8 || (!_serve && key!=_route.Server))return null;
        var p=new Peer(bytes=>_route.Send(key,bytes));
        _peers.Add(p);_remote[key]=p;
        return p;
    }
    void Inbound(ulong key,byte[] data)
    {
        if(!_started || data.Length<3 || data.Length>MaxFrame+2 || data.Length-2!=(data[0]|(data[1]<<8)))return;
        var p=PeerFor(key);
        if(p==null||p.Dead)return;
        try
        {
            using var reader=new BinaryReader(new MemoryStream(data,2,data.Length-2,false));
            Handle(p,reader);
            p.Last=Time.realtimeSinceStartup;
        }
        catch(Exception ex) when(ex is IOException || ex is ArgumentException){p.Dead=true;}
    }
    void RouteTick()
    {
        _route.Update();
        if(_route.Error!=""){Issue=_route.Error;return;}
        if(!_started)
        {
            if(Time.realtimeSinceStartup>_deadline){Issue="在线开房或连接超时，请稍后重试或选择备用线路。";return;}
            if(!_route.Ready)return;
            _started=true;
            Invite=_route.Code;
            if(_serve){Seat=0;Member(0,true);}
            else PeerFor(_route.Server).Queue(Packet(Hello,w=>w.Write(Encoding.ASCII.GetBytes(Invite))));
        }
        var dead=new List<ulong>();
        foreach(var pair in _remote)
        {
            var p=pair.Value;
            if(!p.Dead && Time.realtimeSinceStartup-p.Last<18)continue;
            if(_serve && p.Id>0)Member(p.Id,false);
            if(!_serve && Issue=="")Issue="与房主失去连接。请确认房主仍在线，或改用备用线路。";
            dead.Add(pair.Key);
        }
        foreach(var id in dead){_peers.Remove(_remote[id]);_remote.Remove(id);_route.Drop(id);}
    }
}
