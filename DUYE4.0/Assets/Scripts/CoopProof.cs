using System;
using System.Collections;
using System.IO;
using System.Net;
using UnityEngine;
using static UnityEngine.Mathf;
using V = UnityEngine.Vector3;

// 后台回归测试。只从显式指定的本机测试目录读取本次进程组的邀请。
public partial class Ash
{
    string _proof="", _proofDir="";
    float _proofStart,_fullAt;
    int _logWave=-1,_logCount=-1;
    bool _didFight,_didRestart;

    void CoopProofSetup()
    {
        if(!Application.isBatchMode || auto)return;
        var args=Environment.GetCommandLineArgs();
        int pos=Array.IndexOf(args,"-coopCheck");
        if(pos<0 || args.Length<=pos+2)return;
        _proof=args[pos+1];_proofDir=args[pos+2];
        if(!Directory.Exists(_proofDir)){Application.Quit(3);return;}
        Application.runInBackground=true;
        Application.targetFrameRate=60;
        _proofStart=Time.realtimeSinceStartup;
        StartCoroutine(CoopVerify());
    }

    void CoopBot()
    {
        int keys=0;
        if(_party.Stage==Party.Pick)_pick=MySeat+1;
        if(_party.Stage==Party.Fight)
        {
            var p=_party.Players[MySeat];var e=_party.Near(p.P);
            if(e!=null && p.Hp>0)
            {
                V d=e.P-p.P;
                if(d.magnitude>(p.Kind==1?5.3f:2.25f))
                {
                    if(d.x<-.5f)keys|=1;if(d.x>.5f)keys|=2;
                    if(d.z>.5f)keys|=4;if(d.z<-.5f)keys|=8;
                }
                if(p.Kind==0?(_party.Tick%10<5):p.Kind==1?(_party.Tick%24<19):true)keys|=Party.Fire;
                if(p.Special==0 && d.magnitude<4.3f)keys|=Party.Skill;
                if(p.Energy>=100 && d.magnitude<6)keys|=Party.Ultra;
                if(e.Action>0 && e.Elapsed>=e.HitAt-7 && e.Elapsed<e.HitAt && p.Dodge==0)keys|=Party.Roll;
            }
        }
        CoopInput(keys,false,V.zero);
    }

    void CoopShot(string filename)
    {
        if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
        if(rt==null)
        {
            logdir=_proofDir;rt=new RenderTexture(Screen.width,Screen.height,24);
            rt.Create();cam.targetTexture=rt;
        }
        Shot(filename);
    }

    void CheckEnd(bool pass,string info)
    {
        Debug.Log("COOP_TEST "+_proof+" "+(pass?"PASS ":"FAIL ")+info);
        _link?.Dispose();_link=null;
        Application.Quit(pass?0:4);
    }

    IEnumerator CoopVerify()
    {
        for(int i=0;i<8;i++)yield return null;
        string path=Path.Combine(_proofDir,"invite.txt");
        bool hosting=_proof=="host"||_proof=="lan"||_proof=="web"||_proof=="direct";
        if(hosting)
        {
            CoopShot("home");
            if(rt!=null)
            {
                pendingClick=mode;clickPosition=new Vector2(MenuX*sc, Screen.height-(MenuRow(1)+34)*sc);
                cam.Render();
                if(!_inRoom){CheckEnd(false,"menu click");yield break;}
                Debug.Log("COOP_MENU_BUTTON_OK");
            }
        }
        CoopOpen();
        _routeChoice=_proof=="web"?0:_proof=="direct"?3:2;
        if(hosting)
        {
            _adapter=_proof=="host"?_adapters.Count-1:0;
            if(_proof=="lan" && IPAddress.IsLoopback(_adapters[_adapter])){CheckEnd(false,"no LAN");yield break;}
            CoopShot("connect");
            CoopStart(true);
            if(_proof=="web"||_proof=="direct")
            {
                while(_link!=null&&!Connected)yield return null;
                if(_link!=null && _proofDir.EndsWith("-ws"))File.WriteAllText(Path.Combine(_proofDir,"port.txt"),_link.CheckPort.ToString());
            }
            if(_link==null){CheckEnd(false,_tip);yield break;}
            File.WriteAllText(path,_link.Invite);
            Debug.Log("COOP_LISTEN "+_proof);
        }
        else
        {
            if(!File.Exists(path)){CheckEnd(false,"missing invitation");yield break;}
            _invite=File.ReadAllText(path).Trim();
            if(_proofDir.EndsWith("-ws"))_webTestPort=int.Parse(File.ReadAllText(Path.Combine(_proofDir,"port.txt")));
            if(!CoopRoute.IsCode(_invite) && (!CoopLink.Parse(_invite,out var address) || !_adapters.Contains(address)))
                {CheckEnd(false,"test requires local address");yield break;}
            if(_proof=="wrong")_invite=_invite.Substring(0,_invite.Length-1)+(_invite.EndsWith("F")?"A":"F");
            CoopStart(false);
        }
        while(Time.realtimeSinceStartup-_proofStart<145)
        {
            yield return null;
            if(hosting && File.Exists(Path.Combine(_proofDir,"abort.txt"))){CheckEnd(false,"cancelled after failed join");yield break;}
            if(_link==null)
            {
                bool ok=_proof=="wrong"?_tip.Contains("失效"):_proof=="fourth"?_tip.Contains("已满"):_didFight && _didRestart;
                CheckEnd(ok,_tip);yield break;
            }
            if(!Connected)continue;
            var m=_party;
            if(m.Count!=_logCount || _logWave!=m.Wave)
            {
                _logCount=m.Count;_logWave=m.Wave;
                Debug.Log($"COOP_STATE seat={MySeat} count={m.Count} wave={m.Wave} kills={m.Kills} stage={m.Stage}");
            }
            if(m.Count==3 && m.Stage==Party.Waiting && hosting)
            {
                if(_fullAt==0){_fullAt=Time.realtimeSinceStartup;CoopShot("lobby");}
                if(Time.realtimeSinceStartup-_fullAt>6 || File.Exists(Path.Combine(_proofDir,"start.txt")))CoopBegin();
            }
            if(m.Stage==Party.Fight && m.Count==3 && m.Players[0].Damage>0 && m.Players[1].Damage>0 && m.Players[2].Damage>0 && !_didFight)
            {
                _didFight=true;
                Debug.Log($"COOP_HITS {m.Players[0].Damage} {m.Players[1].Damage} {m.Players[2].Damage}");
                if(hosting)CoopShot("battle");
            }
            if(m.Stage==Party.Pick && hosting && !File.Exists(Path.Combine(_proofDir,"reward.png")))CoopShot("reward");
            if(m.Stage==Party.Lost){CheckEnd(false,"party wiped");yield break;}
            if(m.Stage==Party.Won && !_didRestart)
            {
                Debug.Log($"COOP_CLEAR kills={m.Kills} total={m.Players[0].Damage+m.Players[1].Damage+m.Players[2].Damage}");
                if(hosting)CoopShot("won");
                _didRestart=true;
                if(hosting){yield return new WaitForSecondsRealtime(1.5f);CoopBegin();}
            }
            if(_didRestart && m.Cycle==2 && m.Wave==1)
            {
                if(hosting)
                {
                    yield return new WaitForSecondsRealtime(1.2f);
                    CoopLeave(); _routeChoice=2;_adapter=_adapters.Count-1; CoopStart(true);
                    bool success=_link!=null && Connected && _party.Count==1;
                    CoopLeave("",true);
                    yield return null;
                    success=success && !_inRoom && mode==Mode.Title && _link==null && h==null && mob.Count==0;
                    if(success)
                    {
                        OpenRoster();ChooseRole(0);Deploy();
                        success=mode==Mode.Fight && h!=null && mob.Count>0;
                        Menu();
                    }
                    CheckEnd(success && _didFight,"host restarted, returned to single player");yield break;
                }
            }
        }
        CheckEnd(false,"timeout");
    }
}
