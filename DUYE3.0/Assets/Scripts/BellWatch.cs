using System.Collections.Generic;
using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

public partial class Dusk {
    // The extra patrol belongs to today's bell. It never extends the clock or follows the player into the night.
    readonly List<Enemy> _watchLine=new List<Enemy>(6);
    int _watchRound,_forgeBells;
    bool ByBell=>!night&&!onBridge&&(hero-focus).sqrMagnitude<244*244&&Visible(hero,focus);
    bool CanRingBell=>ByBell&&_watchRound<3&&_watchLine.Count==0&&clock>=15;
    void ResetBell(){
        BeginBellLog();
        _watchRound=0;_watchLine.Clear();
        if(day==1)_forgeBells=0;
    }
    void CallWatch(){
        if(!CanRingBell)return;
        var post=new Watch();
        int count=3+_watchRound;
        for(int j=0;j<count;j++){
            V d=Dir((_watchRound+j*PI*2/count)+day);
            V p=Stand(focus+d*(400+j*32));
            for(int k=0;k<14&&(!Visible(p,focus)||(p-hero).sqrMagnitude<210*210);k++){
                d=Dir(Angle(d)+.46f);p=Stand(focus+d*(451-k*9));
            }
            int type=(j+_watchRound)%3;
            var e=Spawn(type,p);
            e.home=p;e.reward=6;
            e.hp=e.max=(day==1?326:532)*(1+.4f*_watchRound)*(type==2?1.36f:1);
            PostGuard(e,post,-d,V.zero);Engage(e,false);
            e.cd=.67f+j*.13f;
            Ring(p,Gold,89,.64f);_watchLine.Add(e);
        }
        _watchRound++;Sound(3);
        Tip("钟下守军  "+_watchRound+" / 3     ·     入夜即止");
    }
    void CheckBell(){
        if(_watchLine.Count==0)return;
        for(int i=_watchLine.Count-1;i>=0;i--)if(_watchLine[i].hp<=0)_watchLine.RemoveAt(i);
        if(_watchLine.Count!=0)return;
        Heal(15);GainEnergy(12);Sound(5);
        if(_watchRound==3){
            _thirdWatchAt=elapsed;
            _forgeBells++;
            Tip("守军击退    ·    "+TemperBenefit);
        }else Tip("守军击退  ·  恢复 15 生命、12 能量    /    可回钟下再战");
    }
    void BellGround(){
        if(night||_watchRound>=3||clock<15||_watchLine.Count>0||(hero-focus).sqrMagnitude>1150*1150)return;
        V p=ScreenPos(focus);
        Glow(p,144,98,A(FlameGold,.25f));
        for(int i=0;i<3;i++){
            float start=i*PI*2/3+visual;
            Arc(p,92,start,start+1.78f,2.5f,A(FlameGold,.68f));
            Gem(p+Proj(Dir(start))*92,4,6,FlameCore);
        }
        Gem(p-V.up*(37+Sin(visual*2)*5),11,18,FlameGold);
        Gem(p-V.up*(37+Sin(visual*2)*5),7,12,Ink);
    }
    void BellHUD(){
        if(night)return;
        if(_watchLine.Count>0){
            BandUI(490,91,300,30,FlameGold);
            Txt(490,91,300,30,"钟下守军  "+_watchRound+" / 3     ·     剩余 "+_watchLine.Count+" 人",15,FlameCore,true);
            var nearest=_watchLine[0];
            foreach(var e in _watchLine)if((e.p-hero).sqrMagnitude<(nearest.p-hero).sqrMagnitude)nearest=e;
            V to=ScreenPos(nearest.p)-HeroScreen;
            if(to.magnitude>315&&(hero-focus).magnitude<1650)Arrow(HeroScreen+to.normalized*123,to,FlameGold,10);
        }else if(CanRingBell&&Nearby()==null&&NearBeacon()<0){
            BandUI(444,550,392,44,FlameGold);
            Txt(450,550,380,44,"F   挑战守军 "+(_watchRound+1)+"/3   ·   胜三阵获强化",17,FlameCore,true);
        }
    }
}
