using UnityEngine;
using static UnityEngine.Mathf;
using System.Collections.Generic;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;
public partial class Ash
{
    static readonly int[] NightSites={5,12,14,15,21};
    int ChooseGuard(int avoid){
        int first=R.Range(0,NightSites.Length);
        return NightSites[first]==avoid?NightSites[(first+1)%NightSites.Length]:NightSites[first];
    }
    void WildBoot(){
        _portOpen=false;_portToast="";_portToastUntil=0;
        wild=new WildState();_trailDay=0;
        _court.gameObject.SetActive(false);cam.farClipPlane=135;
        cam.transform.rotation=Quaternion.Euler(48,0,0);zoom=1;
        DawnResetView();WildUIReset();_reviewTrail=false;wildClick=0;pendingClick=null;clean=false;
        WildBuild();
    }
    void WildStart(){
        WildBoot();
        wild.seed=R.Range(1,999999);wild.guard=ChooseGuard(-1);wild.players=_inRoom?3:1;
        wild.pairs=PortPairs(wild.seed);
        if(!_dawnSchool&&!_dawnDrill)WildRoadDay();
        for(int i=0;i<TargetCount;i++){
            var c=WildPlayer(i);if(c==null)continue;
            c.wild=wild;c.wh=new WildHero(c.role);c.saved=false;
            c.wh.port.sailed=!_dawnSchool;
            c.wh.port.held=_dawnSchool?Relic.None:_inRoom?_party.Players[i].keepsake:_port.Equipped(c.role);
            c.h.p=Isles[0].p+X*(_inRoom?(i-1)*2f:0);
            c.h.d=Z;c.h.v=V.zero;c.h.iframe=2;c.spirit=0;
            c.DawnInit();
        }
        focus=h.p;Music("Watch");
    }
    void WildJoin(int seat){
        if(wild==null)return;
        var c=WildPlayer(seat);if(c==null)return;
        Ash partner=null;
        for(int j=0;j<TargetCount&&partner==null;j++)if(j!=seat)partner=Living(j);
        c.wild=wild;c.wh=new WildHero(c.role);
        c.wh.port.sailed=_party.Stage==Party.Fight;
        if(wild.reserves[seat]>=0)c.Gear.cash=wild.reserves[seat];
        c.h.p=partner?.h.p??(wild.phase==5?WildFinal:Isles[wild.guard].p);
        c.h.iframe=6;
        if(partner!=null&&partner!=c&&partner.wh!=null)c.WildXP((partner.wh.level-1)*100);
        c.DawnInit();
    }
    void WildStop(){
        if(wild==null)return;
        PortObserve();DawnClearWorld();
        _reviewTrail=false;WildClear();WildUIReset();_court.gameObject.SetActive(true);cam.farClipPlane=90;
        for(int i=0;i<3;i++){
            var c=_fighters[i];if(c==null)continue;
            c.wild=null;c.wh=null;c.ResetReward();
        }
        wh=null;wild=null;_dawnSchool=false;wildClick=0;ResetReward();Shader.SetGlobalFloat("_Night",0);
    }
    void WildNotice(string msg,int tone=2,float life=2.5f){
        for(int i=0;i<TargetCount;i++)WildPlayer(i)?.Tell(msg,tone,life);
    }
    // Fixed framing keeps near/far combat distances symmetric. F4 offers a long lens.
    bool _classicView41=true;
    int _viewPitch=48;
    float _viewScale=1;
    void SwapView42(){
        _classicView41=!_classicView41;
        Tell((_classicView41?"正交俯视":"弱透视")+"  ·  "+_viewPitch+"°",2,1.4f);
        SavePreferences();
    }
    void WildView(float dt){
        if(wild==null||h==null)return;
        V center=Surface41(h.act==6?omniCenter:h.p);center.z+=_dawnSchool&&!_dawnCrowd?2.62f:.8f;
        if((focus-center).sqrMagnitude>900)focus=center;
        focus=V.Lerp(focus,center,1-Exp(-13*dt));
        cam.orthographicSize=Clamp(11.4f*_viewScale*zoom,8.3f,15.25f)-shakeZoom*shakeGain*.4f;
        cam.orthographic=_classicView41;
        float range=_classicView41?46:104;
        if(!_classicView41)cam.fieldOfView=Atan(cam.orthographicSize/range)*2*Rad2Deg;
        cam.transform.rotation=Quaternion.Euler(_viewPitch,0,0);
        cam.transform.position=focus+Dir(clock*87)*shake*shakeGain*.72f-cam.transform.forward*range;
        Shader.SetGlobalVector("_Flare",new Vector4(floc.x,1.71f,floc.z,flare));Shader.SetGlobalColor("_Torch",fcolor);
        WildDraw(dt);
        PortSailsView();DawnScene();
        PortLanternView();
        WildDrawOpenings();
        if(wild.ward>0)WildDrawWard();
        for(int i=1;i<=WildSecond;i++){
            V p=wild.drops[i];if(p==V.zero||WildTaken(i)||Dist(p,h.p)>37)continue;
            bool shrine=i>=32||Isles[i].type=="shrine"||IsRaid(i)||i==19;
            Color c=shrine?ice:gold;
            var a=p+Y*.12f;
            float t=clock*2+i;
            glow.Halo(a,1.05f,.048f,A(c,.82f));glow.Halo(a,.87f,.077f,A(c,.96f),t,PI*.72f);
            glow.Beam(a,a+Y*4.5f,.26f,A(c,.32f));glow.Beam(a,a+Y*4.2f,.055f,c);
            V mid=a+Y*(1.22f+Sin(t)*.16f);
            glow.Disc(mid,.59f,A(c,.74f));
            for(int j=0;j<4;j++){
                V q=mid+Dir(t+j*PI*.5f)*.35f;
                glow.Beam(mid+Y*.65f,q,.052f,c);glow.Beam(mid-Y*.6f,q,.052f,c);
            }
        }
        if(wild.phase<4&&wild.reveal&&Dist(h.p,Isles[wild.guard].p)<35){
            V a=Isles[wild.guard].p+Y*.1f;
            glow.Halo(a,4.8f,.056f,A(ice,.64f));glow.Halo(a,4.62f,.043f,A(ice,.74f),clock*.14f,PI*.82f);
        }
    }
    void WildStep(float dt){
        var w=wild;
        if(w==null)return;
        if(w.pending>=0){int n=w.pending;w.pending=-1;WildAdvance(n);return;}
        bool ready=false;
        for(int i=0;i<TargetCount;i++){
            if(w.ages[i]>0&&(w.ages[i]-=dt)<=0)w.pins[i]=V.zero;
            var c=WildPlayer(i);if(c==null||c.wh==null)continue;
            var personal=c.wh;
            if(!c._dawnSchool&&!_dawnDrill)c.PortTick();
            if(personal.source!=WildStarter)ready=true;
            if(personal.drink>0)personal.drink-=dt;
            if(personal.source>=0&&(c.h.hp<=0||!c.WildCanTake(personal.source)))c.WildCancel();
            if(personal.source==WildBody&&(c.h.hp<=0||!c.WildRestHere()))c.WildCancel();
        }
        if(!ready)return;
        DawnLandings(w,dt);w.ward=Max(0,w.ward-dt);
        if(_dawnSchool){DawnSchoolStep(dt);return;}
        if(_dawnDrill){DrillClock(dt);return;}
        if(w.phase==4){
            w.left=Max(0,w.left-dt);
            if(w.left<=0)WildNight(true);
            return;
        }
        bool sun=w.phase%2==0;
        if(sun){
            float prev=w.left;w.left=Max(0,w.left-dt);
            if(!w.reveal&&w.left<=240){
                w.reveal=true;WildNotice("守夜地已揭晓  ·  "+Isles[w.guard].name,2,4);Play("Far");
            }
            if(prev>120&&w.left<=120){WildNotice("夜雾渐近  ·  赶往"+Isles[w.guard].name,1,4);Play("Far");}
            if(prev>30&&w.left<=30)WildNotice("还有三十秒入夜 · 尽快归队",1,3);
            w.radius=w.left>120?800:Lerp(18,682,w.left/120);
            if(w.left<=0){WildNight(false);return;}
        }
        if((w.bleed-=dt)<=0){
            w.bleed=1;
            V target=w.phase==5?WildFinal:Isles[w.guard].p;
            for(int i=0;i<TargetCount;i++){
                Ash c=Living(i);if(c==null)continue;
                if(Dist(c.h.p,target)>w.radius+.5f){
                    EnemyHit(i,sun?6:12,target);c.Tell("夜雾侵蚀  ·  返回光圈",1,.94f);
                }
            }
        }
        if((w.sweep-=dt)>0)return;
        w.sweep=.24f;
        if(sun){WildRecordPath();WildExplore();PassPatrol41();}
        WildRetinue();
    }
    void WildRemove(Unit e){
        if(_inRoom)TeamDespawn(e);
        else {mob.Remove(e);e.rig.Dispose();if(boss==e)boss=null;}
    }
    void WildSweep(){
        if(_inRoom)TeamClearFoes();
        else{foreach(var e in mob)e.rig.Dispose();mob.Clear();boss=null;}
        wild.patrols.Clear();System.Array.Clear(wild.convoys,0,wild.convoys.Length);
        wild.ward=0;jobs.Clear();System.Array.Clear(wild.active,0,35);
        for(int j=0;j<TargetCount;j++){
            var c=WildPlayer(j);if(c==null)continue;
            c.StopBlade();c.ClearThrown();
            c.h.act=0;c.h.jump=false;c.h.v=V.zero;c.h.dash=0;c.h.pushTime=0;
            if(c.wh.source!=WildStarter)c.WildCancel();
            c.wh.port.ClearWindow();
            c.h.iframe=1.8f;
        }
    }
    void WildNight(bool final){
        var w=wild;
        if(_portOpen)ClosePort();
        WildSweep();
        w.phase=final?5:w.phase+1;w.radius=final?19:18;w.reveal=true;w.left=0;
        // A daytime route should not pull anyone back out of the night arena.
        System.Array.Clear(w.pins,0,w.pins.Length);System.Array.Clear(w.ages,0,w.ages.Length);
        wildPage=0;wildClick=0;pendingClick=null;
        V center=final?WildFinal:Isles[w.guard].p;
        int id=final?WildEnd:w.phase==1?WildFirst:WildSecond;
        for(int i=0;i<TargetCount;i++){
            Ash c=WildPlayer(i);if(c==null)continue;
            if(final||Dist(c.h.p,center)>17){
                if(!final&&c.wh.pots>0)c.wh.pots--;
                c.h.p=center-Z*5+X*(i-1)*2.6f;c.h.d=Z;
                if(_inRoom&&c.h.hp<=0)_party.Players[i].DownAt=c.h.p;
            }

            c.wh.visited|=1UL<<w.guard;
        }
        if(!final)w.history.Mark(w.phase,w.guard,w.elapsed,true);
        w.active[id]=1;
        int baseHP=final?w.tuning.kingHP:id==WildFirst?w.tuning.knightHP:w.tuning.priestHP;
        var king=WildSpawn(id,4,center+Z*6,baseHP,true);
        if(king!=null){
            bool gates=HasWildBit(w.done,9),fireOut=HasWildBit(w.done,20),beast=HasWildBit(w.done,19);
            string intel=final?(beast?"巨兽已陨  ·  终暮的追踪落印减少":"雾潮退去  ·  当心交错落印"):
                w.phase==1?(gates&&fireOut?"要塞已破，祭坛已灭  ·  援军锐减，追踪落火消失":
                    gates?"要塞已破  ·  援军锐减，首波无护印":
                    fireOut?"祭坛已灭  ·  骑士的追踪落火消失":"守住光圈  ·  当心横向裂地"):
                fireOut?"祭坛已灭  ·  司祭不再追加落火":"守住光圈  ·  避开连续落火";
            WildNotice(intel,2,4.1f);
        }
        Ring(center,13.5f,ice,1.25f);Play("Far");Music("Pulse");
    }
    void WildAdvance(int id){
        var w=wild;
        for(int i=0;i<TargetCount;i++)WildPlayer(i)?.wh?.port.Complete(id);
        if(id==WildEnd){
            if(_inRoom)TeamEnd(true);else Finish(true);
            return;
        }
        WildSweep();
        if(_inRoom)TeamResetRescue();
        for(int i=0;i<TargetCount;i++){
            var c=WildPlayer(i);if(c==null)continue;
            if(c.h.hp<=0)c.h.hp=c.h.max*.4f;
            c.saved=false;c.Heal(c.h.max*.3f);c.wh.pots=Max(2,c.wh.pots);
            c.wh.visited=0;
        }
        if(id==WildFirst){
            w.phase=2;w.left=w.tuning.secondDaySeconds;w.radius=800;w.reveal=false;
            w.guard=ChooseGuard(w.guard);w.towers=0;w.raids=0;
            // Do not overwrite an outstanding personal claim with an invasion.
            var candidates=new List<int>();
            for(int i=1;i<32;i++){
                string t=Isles[i].type;if(t!="camp"&&t!="elite"||!HasWildBit(w.done,i))continue;
                bool all=true;
                for(int j=0;j<TargetCount;j++){var c=WildPlayer(j);if(c!=null&&!c.WildTaken(i))all=false;}
                if(all)candidates.Add(i);
            }
            // Longer first-day sweeps leave fewer new stops. Only retake fully
            // claimed camps and elites. Pending rewards stay where they fell.
            int cleared=0;
            for(int i=1;i<32;i++)if(HasWildBit(w.done,i)&&!Facility(i))cleared++;
            int raids=Min(6,2+Max(0,cleared-7)/3);
            for(int k=0;k<raids&&candidates.Count>0;k++){
                int ix=R.Range(0,candidates.Count);int i=candidates[ix];candidates.RemoveAt(ix);
                w.raids|=1u<<i;w.done&=~(1u<<i);w.drops[i]=V.zero;
                for(int j=0;j<TargetCount;j++){var c=WildPlayer(j);if(c!=null)c.wh.taken&=~(1UL<<i);}
            }
            WildRoadDay();
            WildNotice("第二日  ·  首夜赐福与行商已到，地图标出运饷队",2,5);
        }else{
            w.phase=4;w.left=w.tuning.preparationSeconds;w.radius=800;w.reveal=true;
            WildNotice("终战整备   ·   F 领取补给，再按 F 购物   ·   "+w.tuning.preparationSeconds+" 秒后决战",2,5);
        }
        Play("Choose");Music("Watch");
    }
    void WildReport(){
        bool pause=mode==Mode.Pause;
        if(_reviewTrail&&!pause){WildTrailReport();return;}
        Sheet(cx-443,cy-375,886,750,brass);
        Mid(pause?"雾钟半岛  ·  暂歇":mode==Mode.Won?"长夜已尽":"雾钟沉寂",cy-350,40,ivory,true);
        int clear=0;for(int i=1;i<32;i++)if(HasWildBit(wild.done|wild.raids,i))clear++;
        int t=(int)wild.elapsed;
        Mid($"{Titles[role]}   Lv.{wh.level}      {t/60:00}′{t%60:00}″      攻克 {clear} 处      击破 {kills}",cy-277,21,gold);
        Ornament(cx,cy-221,746,brass);
        Mid($"攻击 {S("ATK"):0}      生命 {h.max:0}      暴击 {S("CR")}%      减伤 {S("DR")}%      充能 {S("ER")}% ",cy-195,18,ivory);
        Mid($"宝石 {Gear.Installed}      赐福 {godCount}      锻体 {wh.spent}",cy-144,19,ice);
        for(int i=0;i<Min(got.Count,24);i++){
            float x=cx-385+(i%4)*196,y=cy-94+i/4*36;
            T(RewardName(got[i]),x,y,184,36,18,got[i]>=catalog.Length?jade:catalog[got[i]].pool==0?gold:ice);
        }
        if(pause){
            WOneLine("左键 / Q  普攻     右键 / E  特殊技     R  满能量大招     空格  闪避     G  饮药",cx-385,cy+147,770,32,18,paper);
            WOneLine("M  地图标点     P  装配     Tab  赐福     L  白帆渡     F  交互     V  到岸交灯",cx-385,cy+184,770,32,18,fog);
            if(Btn("游戏设置",cx-103,cy+235,206,false,42))_overlay=Overlay.Settings;
        }else {
            if(PortResult(cx-385,cy+133,770))return;
            T($"总伤害  {amount[0]+amount[1]+amount[2]+amount[3]}    ·    大招施放  {uses[2]} 次",cx-318,cy+207,416,47,20,ivory,1);
            if(Btn("远征足迹",cx+111,cy+209,210,false,44))_reviewTrail=true;
        }
        if(Btn("返回主菜单",cx-338,cy+295,200)){Menu();return;}
        if(Btn("重新选角",cx-98,cy+295,196)){OpenRoster();return;}
        if(Btn(pause?"继续战斗":"再次出征",cx+138,cy+295,200,true)){
            if(pause)mode=Mode.Fight;else StartRun(false,true);
        }
    }
}
