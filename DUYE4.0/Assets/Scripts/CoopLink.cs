using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

// Direct host on one selected private interface. No account, discovery service or router configuration.
internal sealed partial class CoopLink : IDisposable
{
    internal const int Port = 27740;
    internal const byte Hello = 1, Input = 2, Frame = 3, Reject = 4, Bye = 5;
    // Single, bounded snapshot across all transports. The old trial still budgets 4 KiB.
    internal const int MaxFrame = 16 * 1024;
    internal const string Version = "DY47";
    internal int Seat = -1;
    internal string Invite = "";
    internal string Issue = "";
    internal bool Host => _listen != null || _serve;
    internal Action<int, bool> Member;
    internal Action<int, BinaryReader> Receive;
    TcpListener _listen;
    readonly List<Peer> _peers = new List<Peer>();
    IAsyncResult _connecting;
    bool _disposed;

    internal static bool Supported(IPAddress ip)
    {
        if (ip == null || ip.AddressFamily != AddressFamily.InterNetwork) return false;
        var a = ip.GetAddressBytes();
        return ip.Equals(IPAddress.Loopback) || a[0] == 10 ||
            a[0] == 192 && a[1] == 168 || a[0] == 172 && a[1] >= 16 && a[1] < 32 ||
            a[0] == 100 && a[1] >= 64 && a[1] < 128;
    }

    internal static List<IPAddress> Addresses()
    {
        var ips = new List<IPAddress>();
        try
        {
            foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (adapter.OperationalStatus != OperationalStatus.Up) continue;
                foreach (var ua in adapter.GetIPProperties().UnicastAddresses)
                {
                    var ip = ua.Address;
                    if (!Supported(ip) || IPAddress.IsLoopback(ip) || ips.Contains(ip)) continue;
                    if (ip.GetAddressBytes()[0] == 100) ips.Insert(0, ip);
                    else ips.Add(ip);
                }
            }
        }
        catch (Exception) { }
        try
        {
            foreach (var ip in Dns.GetHostAddresses(Dns.GetHostName()))
                if (Supported(ip) && !IPAddress.IsLoopback(ip) && !ips.Contains(ip)) ips.Add(ip);
        }
        catch (Exception) { }
        ips.Add(IPAddress.Loopback);
        return ips;
    }

    internal static bool Parse(string text, out IPAddress ip)
    {
        ip = null;
        var parts = text.Split('-');
        if (parts.Length != 3 || parts[0] != Version || parts[2].Length != 24) return false;
        foreach (char c in parts[2]) if (!Uri.IsHexDigit(c)) return false;
        return IPAddress.TryParse(parts[1], out ip) && Supported(ip) && ip.ToString() == parts[1];
    }

    internal void Open(IPAddress ip)
    {
        if (!Supported(ip)) throw new ArgumentException("Invalid room address");
        byte[] random = new byte[12];
        using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(random);
        Invite = Version + "-" + ip + "-" + BitConverter.ToString(random).Replace("-", "");
        _listen = new TcpListener(ip, Port);
        _listen.Server.ExclusiveAddressUse = true;
        _listen.Start(6);
        Seat = 0;
        Member(0, true);
    }

    internal void Join(string code)
    {
        if (!Parse(code, out var ip)) throw new ArgumentException("Bad invitation");
        Invite = code;
        var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        var peer = new Peer(socket);
        _peers.Add(peer);
        _connecting = socket.BeginConnect(ip, Port, null, null);
    }

    sealed class Peer
    {
        internal readonly Socket Socket;
        internal int Id = -1;
        internal float Last = Time.realtimeSinceStartup;
        internal bool Dead;
        internal readonly byte[] Rx = new byte[MaxFrame + 2];
        internal int Used;
        readonly Queue<byte[]> _tx = new Queue<byte[]>();
        int _offset;

        readonly Action<byte[]> _online;
        internal Peer(Action<byte[]> send) { _online=send; }
        internal Peer(Socket socket) { Socket = socket; socket.NoDelay = true; }
        internal void Queue(byte[] data)
        {
            if (_online!=null){_online(data);return;}
            if (_tx.Count >= 32) { Dead = true; return; }
            _tx.Enqueue(data);
            Flush();
        }

        internal void Flush()
        {
            while (_tx.Count > 0 && !Dead)
            {
                var data = _tx.Peek();
                int n = Socket.Send(data, _offset, data.Length - _offset, SocketFlags.None, out var error);
                if (error == SocketError.WouldBlock) break;
                if (error != SocketError.Success || n == 0) { Dead = true; break; }
                _offset += n;
                if (_offset < data.Length) break;
                _tx.Dequeue();
                _offset = 0;
            }
        }

        internal void Pump(CoopLink owner)
        {
            Flush();
            for (int i = 0; i < 12 && !Dead; i++)
            {
                if (!Socket.Poll(0, SelectMode.SelectRead)) break;
                int n = Socket.Receive(Rx, Used, Rx.Length - Used, SocketFlags.None, out var error);
                if (error == SocketError.WouldBlock) break;
                if (error != SocketError.Success || n == 0) { Dead = true; break; }
                Used += n;
                while (Used >= 2 && !Dead)
                {
                    int len = Rx[0] | Rx[1] << 8;
                    if (len < 1 || len > MaxFrame) { Dead = true; break; }
                    if (Used < len + 2) break;
                    using (var reader = new BinaryReader(new MemoryStream(Rx, 2, len, false)))
                        owner.Handle(this, reader);
                    Used -= len + 2;
                    if (Used > 0) Buffer.BlockCopy(Rx, len + 2, Rx, 0, Used);
                    Last = Time.realtimeSinceStartup;
                }
            }
        }
    }

    internal static byte[] Packet(byte kind, Action<BinaryWriter> write)
    {
        using var buffer = new MemoryStream();
        using var writer = new BinaryWriter(buffer);
        writer.Write((ushort)0);
        writer.Write(kind);
        write?.Invoke(writer);
        if (buffer.Length > MaxFrame + 2) throw new InvalidDataException();
        buffer.Position = 0;
        writer.Write((ushort)(buffer.Length - 2));
        return buffer.ToArray();
    }

    void Handle(Peer peer, BinaryReader reader)
    {
        byte op = reader.ReadByte();
        if (Host)
        {
            if (op == Hello && peer.Id < 0)
            {
                string code = Encoding.ASCII.GetString(reader.ReadBytes(101));
                int slot = !_peers.Exists(p => p.Id == 1) ? 1 : !_peers.Exists(p => p.Id == 2) ? 2 : -1;
                if (code != Invite || slot < 0)
                {
                    peer.Queue(Packet(Reject, w => w.Write((byte)(code != Invite ? 1 : 2))));
                    peer.Dead = true;
                    return;
                }
                peer.Id = slot;
                Member(slot, true);
                peer.Queue(Packet(Hello, w => w.Write((byte)slot)));
                return;
            }
            if (op == Input && peer.Id > 0) { Receive(peer.Id, reader); return; }
        }
        else
        {
            if (op == Reject)
            {
                Issue = reader.ReadByte() == 2 ? "房间已满，最多三人。" : "邀请已失效，请向房主索取新邀请。";
                peer.Dead = true;
                return;
            }
            if (op == Hello && Seat < 0)
            {
                Seat = reader.ReadByte();
                if (Seat < 1 || Seat > 2) throw new InvalidDataException();
                peer.Id = 0;
                return;
            }
            if (op == Frame && Seat > 0) { Receive(0, reader); return; }
        }
        if (op == Bye && !Host) Issue = "房主已解散房间。";
        peer.Dead = true;
    }

    internal void Send(byte[] packet)
    {
        foreach (var p in _peers)
        {
            if (p.Id < 0 || p.Dead) continue;
            try { p.Queue(packet); }
            catch (SocketException) { p.Dead = true; }
        }
    }

    internal void Tick()
    {
        if (_disposed) return;
        if (Online) { RouteTick(); return; }
        if (Host)
        {
            for (int i = 0; i < 4 && _peers.Count < 8 && _listen.Pending(); i++)
            {
                var socket = _listen.AcceptSocket();
                socket.Blocking = false;
                _peers.Add(new Peer(socket));
            }
        }
        for (int i = _peers.Count - 1; i >= 0; --i)
        {
            Peer p = _peers[i];
            try
            {
                if (Time.realtimeSinceStartup - p.Last > (p.Id < 0 ? 9 : 12)) p.Dead = true;
                if (_connecting != null && !p.Dead)
                {
                    if (!_connecting.IsCompleted) continue;
                    p.Socket.EndConnect(_connecting);
                    _connecting = null;
                    p.Socket.Blocking = false;
                    p.Queue(Packet(Hello, w => w.Write(Encoding.ASCII.GetBytes(Invite))));
                }
                if (!p.Dead) p.Pump(this);
            }
            catch (Exception e) when (e is IOException || e is SocketException || e is ArgumentException)
            {
                p.Dead = true;
            }
            if (!p.Dead) continue;
            p.Socket.Close();
            _peers.RemoveAt(i);
            if (Host && p.Id > 0) Member(p.Id, false);
            if (!Host && Issue.Length == 0)
                Issue = Seat < 0 ? "连接失败。请确认邀请有效，且与房主在同一局域网或虚拟组网内。" : "与房主的连接已中断。";
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Send(Packet(Bye, null));
        _route?.Dispose();
        foreach (var p in _peers) p.Socket?.Close();
        _peers.Clear();
        _listen?.Stop();
        _listen = null;
    }
}
