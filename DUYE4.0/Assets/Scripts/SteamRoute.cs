using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using Steamworks;

internal sealed class SteamRoute : CoopRoute
{
    const int Channel=41746;
    readonly IntPtr[] _incoming=new IntPtr[48];
    readonly HashSet<ulong> _active=new HashSet<ulong>();
    Callback<SteamNetworkingMessagesSessionRequest_t> _request;
    Callback<SteamNetworkingMessagesSessionFailed_t> _failure;
    bool _init,_owner;

    internal override void Open(bool host,string code)
    {
        _owner=host;
        Status="正在通过 Steam 连接…";
        try
        {
            _init=SteamAPI.Init();
            if(!_init || !SteamUser.BLoggedOn())
            {Error="备用线路需要登录 Steam。请确认客户端在线，或改用在线开房。";return;}
            ulong me=SteamUser.GetSteamID().m_SteamID;
            if(host)Code="DSB-"+me+"-"+Nonce();
            else
            {
                Code=code;
                if(!ulong.TryParse(code.Split('-')[1],out Server)||Server==me || !new CSteamID(Server).IsValid())
                {Error="请在另一台电脑上使用自己的 Steam 账号加入。";return;}
                if(!SteamFriends.HasFriend(new CSteamID(Server),EFriendFlags.k_EFriendFlagImmediate))
                {Error="备用线路只接受 Steam 好友。请先与房主互加好友。";return;}
            }
            SteamNetworkingUtils.InitRelayNetworkAccess();
            _request=Callback<SteamNetworkingMessagesSessionRequest_t>.Create(request=>{
                var identity=request.m_identityRemote;
                ulong id=identity.GetSteamID64();
                if((host||id==Server) && SteamFriends.HasFriend(new CSteamID(id),EFriendFlags.k_EFriendFlagImmediate))
                {SteamNetworkingMessages.AcceptSessionWithUser(ref identity);_active.Add(id);}
            });
            _failure=Callback<SteamNetworkingMessagesSessionFailed_t>.Create(f=>Gone(f.m_info.m_identityRemote.GetSteamID64()));
            Ready=true;
        }
        catch(Exception){Error="无法初始化 Steam 联机。请检查客户端是否在线及文件是否完整。";}
    }
    internal override void Update()
    {
        if(!_init||!Ready)return;
        SteamAPI.RunCallbacks();
        if(!SteamUser.BLoggedOn()){Error="Steam 已离线，请重新连接。";return;}
        int n=SteamNetworkingMessages.ReceiveMessagesOnChannel(Channel,_incoming,_incoming.Length);
        for(int i=0;i<n;i++)
        {
            try
            {
                var msg=SteamNetworkingMessage_t.FromIntPtr(_incoming[i]);
                ulong id=msg.m_identityPeer.GetSteamID64();
                if(msg.m_cbSize<3 || msg.m_cbSize>CoopLink.MaxFrame+2 || (!_owner && id!=Server))continue;
                if(!_active.Contains(id) && !SteamFriends.HasFriend(new CSteamID(id),EFriendFlags.k_EFriendFlagImmediate))continue;
                byte[] data=new byte[msg.m_cbSize];
                Marshal.Copy(msg.m_pData,data,0,data.Length);
                Message(id,data);
            }
            finally{SteamNetworkingMessage_t.Release(_incoming[i]);}
        }
    }
    internal override void Send(ulong id,byte[] data)
    {
        if(!Ready)return;
        SteamNetworkingIdentity peer=default;
        peer.SetSteamID64(id);_active.Add(id);
        var handle=GCHandle.Alloc(data,GCHandleType.Pinned);
        try
        {
            int flags=Constants.k_nSteamNetworkingSend_ReliableNoNagle;
            var result=SteamNetworkingMessages.SendMessageToUser(ref peer,handle.AddrOfPinnedObject(),(uint)data.Length,flags,Channel);
            if(result!=EResult.k_EResultOK)Gone(id);
        }
        finally{handle.Free();}
    }
    internal override void Drop(ulong id)
    {
        if(!_init)return;
        SteamNetworkingIdentity peer=default;peer.SetSteamID64(id);
        SteamNetworkingMessages.CloseChannelWithUser(ref peer,Channel);
        _active.Remove(id);
    }
    public override void Dispose()
    {
        if(!_init)return;
        foreach(var id in new List<ulong>(_active))Drop(id);
        _request?.Dispose();_failure?.Dispose();
        SteamAPI.Shutdown();_init=Ready=false;
    }
}
