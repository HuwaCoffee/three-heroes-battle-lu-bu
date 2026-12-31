using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    // Preserve the game's run totals while separating the current kit for comparisons.
    readonly int[] _forgeUseAt=new int[4],_forgeHitAt=new int[4],_forgeDamageAt=new int[4];
    bool _forgeShowTotals,_forgeWasChanged;
    int _forgeFriendDamage,_forgeFriendAt;
    void ForgeResetReport(bool start){
        _forgeShowTotals=false;_forgeWasChanged=!start;
        if(start)_forgeFriendDamage=0;
        _forgeFriendAt=_forgeFriendDamage;
        for(int i=0;i<4;i++){
            _forgeUseAt[i]=uses[i];_forgeHitAt[i]=hits[i];_forgeDamageAt[i]=amount[i];
        }
    }
    bool ForgeCurrent=>_forgeActive&&!_forgeShowTotals;
    void ForgeReport(bool pause,bool hover){
        int friend=_forgeFriendDamage-(_forgeShowTotals?0:_forgeFriendAt);
        if(!hover){
            int sum=0;
            for(int i=0;i<4;i++)sum+=amount[i]-(_forgeShowTotals?0:_forgeDamageAt[i]);
            string source=_forgeShowTotals?"本局合计":"当前搭配";
            Mid(source+"    角色伤害 "+(sum-friend)+(friend>0?"    陪练伤害 "+friend:""),cy+(pause?130:202),18,ForgeTeal);
        }
        if(_forgeWasChanged&&Btn(_forgeShowTotals?"查看当前搭配":"查看整局统计",cx+185,cy+232,225,false,44))
            _forgeShowTotals=!_forgeShowTotals;
    }
    void ForgeHUD(){
        var r=ForgeToggle;
        bool hot=Hot(r.x,r.y,r.width,r.height);
        Fade(r.x,r.y,r.width,r.height,A(shadow,.93f),A(shadow,hot||ForgeHealthScale>1?.68f:0));
        Box(r.x,r.y,2,r.height,hot?gold:brass);
        Cap("B",r.x+15,r.y+9,33,true);
        T("技能强化",r.x+62,r.y,110,r.height,19,hot?gold:paper,1,true);
        if(ForgeHealthScale>1)WOneLine("敌人生命 ×"+ForgeHealthScale,r.x+170,r.y,121,r.height,16,gold,2);
        if(Tap(hot)){ForgeOpen();return;}
        if(hot||timer<8){
            Fade(r.x,r.yMax,r.width,35,A(shadow,.84f),A(shadow,.45f));
            WOneLine("T  补满大招      Y  切换敌人生命",r.x+15,r.yMax,r.width-28,35,16,ivory,1);
        }
        string hint=null;
        if(role==0){
            if(h.act==6){
                if(Ft(2,"JR2"))hint="封脉   "+_forgeSealed.Count+" 名";
                if(Ft(2,"JR1"))hint="剑印   "+_forgeMarks.Count+" 名";
            }else if(zone!=null&&Ft(1,"JE1A")&&zone.age>=1)hint="E   提前收风";
            else if(h.act==1&&Ft(0,"JQ2")&&strikeIndex==0)hint=timer<_forgeFullAt?"拔刀蓄力":timer<_forgeFullAt+.15f&&Ft(0,"JQ2B")?"松手   居合":"松手   拔刀";
            else if(_forgeRend!=null)hint="裂口   近身补刀";
            else if(swordStep==2)hint="下一刀   跳劈";
        }
        if(role==1&&Drawing&&h.act==1&&Ft(0,"RQ3A")&&ForgePin)hint="松手   定点引爆";
        if(role==2){
            if(_forgeField!=null){
                int left=_forgeField.count-_forgeField.beats;
                hint=Ft(1,"HE3B")&&_forgeField.beats>=2?"E   收震   结算 "+Min(3,left)+" 次":"震荡地带   剩 "+left+" 次";
            }
            if(h.act==5&&strikeIndex==1&&Ft(1,"HE2A"))hint=_forgeEarly?"截锤已就绪":"E   截锤";
            if(_forgeKeepUntil>timer)hint="按住普攻   续蓄";
        }
        if(timer<_forgeRecallUntil&&h.act==0)hint="空格   折返";
        if(hint!=null){
            float y=H-(high||timer<lockUntil?202:177);
            Fade(cx-169,y,338,41,A(shadow,.91f),A(shadow,.6f));
            T(hint,cx-164,y,328,41,21,gold,0,true);
        }
        if(Live(_forgeCompanion)&&(_forgeBuddyShield>0||ForgeCover)){
            var pt=Project(_forgeCompanion.p+Y*2.2f);
            T(_forgeBuddyShield>0?"护盾 "+CeilToInt(_forgeBuddyShield):"护圈  −20%",pt.x-73,pt.y-57,146,27,17,ForgeTeal);
        }
        foreach(var e in mob){
            if(!Live(e)||!ForgeMarked(e))continue;
            var pos=Project(e.p+Y*e.size*2.08f);
            if(_forgeSealed.Contains(e))ForgeLabel(pos,"封脉",jade);
            else if(_forgeMarks.TryGetValue(e,out int recorded))ForgeLabel(pos,"剑印  "+recorded,ForgeOrange);
            else if(e==_forgeRend)ForgeLabel(pos,"裂口",gold);
        }
    }
    bool ForgeMarked(Unit e)=>_forgeSealed.Contains(e)||_forgeMarks.ContainsKey(e)||e==_forgeRend;
    void ForgeLabel(Vector2 p,string word,Color color){
        float x=Clamp(p.x,69,W-69),y=Clamp(p.y-46,88,H-110);
        Box(x-54,y,108,33,A(shadow,.83f));
        T(word,x-54,y,108,33,18,color,0,true);
    }
    void ForgeWorld(){
        if(_forgeField!=null){
            var f=_forgeField;
            float t=Repeat((timer-f.first)/f.period,1),a=.4f+.36f*(1-t);
            V p=f.at+Y*.067f;
            if(f.strip){
                V side=Turn(f.dir,90)*f.radius,end=ClampArena(f.at+f.dir*8)+Y*.068f;
                glow.Quad(p-side,p+side,end+side,end-side,A(fire,.20f),A(gold,.13f));
                foreach(int sign in sides)glow.Beam(p+side*sign,end+side*sign,.055f,A(gold,a));
                glow.Beam(p-side,p+side,.06f,gold);glow.Beam(end-side,end+side,.06f,gold);
                for(int i=0;i<4;i++){
                    V at=V.Lerp(p,end,(t+i)*.25f);
                    glow.Beam(at-side*.8f,at+side*.8f,.075f,A(gold,a));
                }
            }else{
                glow.Disc(p,f.radius,A(fire,.16f),true);
                glow.Halo(p,f.radius,.062f,A(gold,.83f));
                glow.Halo(p,f.radius*t,.12f,A(gold,.75f*(1-t)));
            }
        }
        if(timer<_forgeRecallUntil){
            glow.Halo(_forgeRollFrom+Y*.06f,.53f,.06f,jade);
            glow.Beam(h.p+Y*.09f,_forgeRollFrom+Y*.05f,.031f,A(jade,.58f));
        }
        if(Live(_forgeCompanion)){
            glow.Halo(_forgeCompanion.p+Y*.06f,.66f,.045f,jade);
            if(ForgeCover||_forgeBuddyShield>0)glow.Halo(_forgeCompanion.p+Y*.39f,.85f,.08f,ForgeTeal);
        }
        if(role==1&&h.act==1&&Drawing&&ForgePin){
            V aim=ForgePinPoint();
            glow.Halo(aim+Y*.08f,P("R03",1)*ForgeRadius(0)*(Ft(0,"RQ3B")?.8f:1),.065f,fire);
        }
        foreach(var u in _forgeSealed)if(Live(u)){
            V center=u.p+Y*.1f;
            glow.Halo(center,1,.075f,jade);
            for(int i=0;i<4;i++){
                V v=Dir(i*PI*.5f)*.94f;
                glow.Beam(center+v,center+v*.6f+Y*1.35f,.053f,A(jade,.72f));
            }
        }
        foreach(var e in _forgeMarks.Keys)if(Live(e)){
            V center=e.p+Y*.10f;
            for(int j=0;j<4;j++)glow.Halo(center,1.1f,.073f,gold,j*PI*.5f+timer*3,1.1f,10);
        }
        if(Live(_forgeRend))glow.Halo(_forgeRend.p+Y*.13f,.82f,.086f,fire,0,PI*2*Clamp01((_forgeRendEnd-timer)/Max(.1f,_forgeTuning.swordSplit.z)));
    }
}
