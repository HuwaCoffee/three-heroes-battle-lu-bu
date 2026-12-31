using UnityEngine;
using static UnityEngine.Mathf;
using System.Net;
public partial class Ash
{
    static string CoopShort(string code)=>code.Length<24?code:code.Substring(0,10)+"  …  "+code.Substring(code.Length-6);
    void CoopPaint()
    {
        if(!InTrial)
        {
            if(Connected){RosterScreen(true);if(Connected&&!InTrial)ExpeditionSelector();return;}
            Mist();
            float x=W*.24f,y=cy-300;
            T("三人联机",x-290,y,580,90,53,ivory,0,true);
            Ornament(x,y+103,499,brass);
            if(_link==null)
            {
                _adapter=_adapters.Count-1;
                if(Btn("在线开房",x-233,y+150,466,true,66)){_routeChoice=3;CoopStart(true);return;}
                if(Soft("中继开房",x-210,y+231,185,43)){_routeChoice=0;CoopStart(true);return;}
                Diamond(x,y+253,6,brass);
                if(Soft("Steam 备用",x+25,y+231,185,43)){_routeChoice=1;CoopStart(true);return;}
                Ornament(x,y+317,467,A(brass,.6f),54);
                T("或",x-40,y+297,80,40,18,brass);
                Box(x-233,y+366,466,60,A(shadow,.78f));
                Box(x-233,y+425,466,1.6f,brass);
                T(_invite.Length==0?"粘贴邀请    Ctrl + V":CoopShort(_invite),x-219,y+365,344,60,19,_invite.Length==0?fog:ivory,1);
                if(Soft("粘贴",x+143,y+372,87,48))CoopPaste();
                if(Btn("加入房间    Enter",x-233,y+454,466,AcceptCode(_invite),62)){CoopStart(false);return;}
                if(Soft("返回    Esc",x-110,y+553,220,48)){CoopLeave("",true);return;}
            }
            else
            {
                T(_link.Status,x-260,cy-58,520,94,23,ivory);
                if(Btn("取消连接",x-114,cy+110,228)){CoopLeave();return;}
            }
            if(Time.unscaledTime<_tipUntil)T(_tip,x-285,y+611,570,70,18,gold);
            return;
        }
        if(_dawnDrill&&_party.Stage!=Party.Fight){DrillHUD();return;}
        if(InExpedition){
            WildGUI();
            if(!WildModal&&!clean)RescueHints();
            else if(Time.unscaledTime<_tipUntil)WMessage(_tip,52,19,wWarm);
            return;
        }
        if(_party.Expedition&&_party.Stage>=Party.Won){TeamSummary();return;}
        if(InCourt&&CourtOverlay())return;
        if(_party.Stage==Party.Pick&&_rewardOpen){
            RewardHUD();
            if(Time.unscaledTime<_confirmLeave)Mid(_tip,102,19,gold);
            return;
        }
        if(_party.Stage==Party.Fight)DrawNumbers();
        for(int i=0;i<3;i++)
        {
            var p=_party.Players[i];if(!p.Active)continue;
            var c=Accents[p.Kind];
            LifePlate(23,22+i*59,p.Kind,p.Hp,p.MaxHp,i==MySeat?"我  ":"P"+(i+1)+"  ",true,p);
            if(_fighters[i]!=null && p.Hp>0)
            {
                Vector2 v=Project(_fighters[i].h.rig.root.position+Y*2.56f);
                Box(v.x-19,v.y-28,38,23,A(shadow,.78f));
                T(i==MySeat?"我":"P"+(i+1),v.x-19,v.y-28,38,23,16,i==MySeat?ivory:c);
                Diamond(v.x,v.y-4,5,c);
            }
        }
        foreach(var u in mob)if(u.kind!=4&&u.hp<u.max){
            var v=Project(u.p+Y*(u.size*2.12f+.19f));
            Bar(v.x-30,v.y,60,5,u.hp/u.max,danger);
        }
        var me=_party.Players[MySeat];
        if(_party.Stage==Party.Fight){
            if(_rescuePractice)RescuePracticeHUD();
            else CombatTop(_party.Wave,_party.Remaining,true);
            if(Time.unscaledTime<_tipUntil)Mid(_tip,103,19,gold);
            RescueHints();
            if(me.Hp>0){
                if(InCourt){
                    CourtTray();
                    if(noticeT>0&&Time.unscaledTime>=_tipUntil)WMessage(notice,106,17,wWarm);
                    return;
                }
                SkillTray(spirit,hammerState==1||hammerState==2?0:cd[1],cd[3],true);
                for(int i=0;i<got.Count;i++)Badge(got[i],24+43*i,203,36);
                GrowthHUD();
            }
            return;
        }
        if(_party.Stage==Party.Pick)
        {
            if(me.Choice==0)RewardHUD();
            else {
                int waiting=0;foreach(var p in _party.Players)if(p.Active&&p.Choice==0)waiting++;
                if(waiting>0){
                    Box(cx-123,H-100,246,46,A(shadow,.82f));
                    T("等待 "+waiting+" 位队友",cx-123,H-100,246,46,20,ivory);
                }
            }
            if(Time.unscaledTime<_confirmLeave)Mid(_tip,102,19,gold);
        }
        else
        {
            Box(0,0,W,H,A(shadow,.69f));
            Sheet(cx-493,cy-207,986,414,brass);
            Caption(_party.Stage==Party.Won?"日蚀已尽":_party.Expedition?"守夜失败":"铸庭失守",cy-180);
            int seconds=_party.FightTicks/60;
            Mid($"战斗  {seconds/60:00}∶{seconds%60:00}     ·     击破  {_party.Kills}",cy-78,19,paper);
            for(int i=0;i<3;i++){
                var p=_party.Players[i];if(!p.Active)continue;
                T((i==MySeat?"我  ":"P"+(i+1)+"  ")+Titles[p.Kind],cx-453+302*i,cy-30,302,46,24,Accents[p.Kind],0,true);
                T(p.Damage+" 伤害",cx-453+302*i,cy+15,302,36,19,ivory);
                if(InCourt)WOneLine(CourtLedger(p.fighter),cx-453+302*i,cy+48,302,35,16,wWarm);
            }
            if(Btn("返回主菜单",cx-332,cy+88,267)){if(_link.Host&&_party.Count>1)_overlay=Overlay.LeaveRoom;else CoopLeave("",true);return;}
            if(_link.Host){if(Btn("再次挑战   Enter",cx+47,cy+88,295,true))Regroup();}
            else T("等待房主返回备战",cx+47,cy+88,295,56,22,gold);
        }
    }
}
