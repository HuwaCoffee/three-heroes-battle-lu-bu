using UnityEngine;
using static UnityEngine.Mathf;
public partial class Ash
{
    void LifePlate(float x,float y,int who,int hp,int max,string prefix,bool compact,Party.Body member=null)
    {
        var tint=Accents[who];
        float ht=compact?54:72;
        Fade(x,y,305,ht,A(shadow,.95f),A(shadow,.63f));
        Box(x,y,2,ht,tint);
        float c=y+ht*.5f;
        Pin(x+35,c,compact?31:38,tint);
        Diamond(x+35,c,compact?28:35,coal);
        T(Marks[who],x+9,c-20,52,40,compact?19:24,tint,0,true);
        if(member!=null&&member.CanRescue){
            T(prefix+Titles[who],x+70,c-16,159,32,17,ivory,1);
            T(RescueStatus(member),x+203,c-16,90,32,16,AidLilac,2);
            return;
        }
        T(prefix+Titles[who],x+70,y+(compact?1:6),155,32,compact?17:20,ivory,1);
        T(hp<=0?"倒地":hp+" / "+max,x+192,y+(compact?1:6),101,32,16,hp<=0?danger:paper,2);
        Bar(x+71,y+(compact?35:43),221,compact?7:10,(float)hp/Max(1,max),compact?tint:Ink(0xc54332));
    }
    void CombatTop(int wave,int tally,bool online)
    {
        bool king=wave==(online?Party.BossWave:5);
        float span=king?560:378;
        Fade(cx-span*.5f,0,span,95,A(shadow,.89f),A(shadow,0),true);
        string title;
        if(king){
            string phase=online?(_party.Batch==0?"   Ⅰ":_party.Batch==1?"   Ⅱ":"   Ⅲ")
                :boss!=null&&boss.enraged?"  Ⅱ":"";
            title="铸钟之王"+phase;
        }else title="第 "+wave+" 波"+(online?"   ·   "+_party.Plan.Title:"");
        T(title,cx-215,13,430,42,26,ivory,0,true);
        if(king){
            Bar(cx-250,62,500,10,boss==null?0:boss.hp/boss.max,Ink(0xce412e));
            if(online)foreach(int threshold in Party.KingPhases)
                Diamond(cx-250+5*threshold,67,6,gold);
            Pin(cx-250,67,12,brass);Pin(cx+250,67,12,brass);
        }else{
            int steps=online?Party.Rounds.Length:4;
            for(int i=0;i<steps;i++){
                float u=cx+(i-(steps-1)*.5f)*28;
                Pin(u,66,i==wave-1?14:9,i<wave?gold:line);
                if(i<wave)Diamond(u,66,i==wave-1?9:5,ochre);
            }
        }
        Fade(W-274,21,250,48,A(shadow,0),A(shadow,.84f));
        T((online?"剩余  "+tally:"击破  "+tally)+"     ·     "+(online?"伤害  "+_party.Players[MySeat].Damage:Stamp()),W-278,21,238,48,18,paper,2);
    }
    void SkillTray(float energy,float specialLeft,float dodgeLeft,bool online)
    {
        float top=H-115;
        Fade(cx-245,top+6,490,109,A(shadow,0),A(shadow,.86f),true);
        float size=61;
        bool ready=energy>=100;
        Color color=ready?jade:ochre;
        Bar(cx-160,top-1,320,4,energy/100,color);
        Pin(cx-162,top+1,9,color);Pin(cx+162,top+1,9,color);
        for(int i=0;i<3;i++){
            float x=cx+(i-1)*123-size*.5f,y=top+14;
            Icon(i*4,x,y,size);
            bool wait=i==1&&specialLeft>0||i==2&&!ready;
            Color tint=wait?line:hue[i];
            if(wait){
                Box(x,y,size,size,A(shadow,.68f));
                T(i==1?specialLeft.ToString("0.0"):FloorToInt(energy)+"%",x,y,size,size,21,ivory);
            }
            Frame(x,y,size,size,tint,1.45f);
            if(i==2&&ready)Frame(x-3,y-3,size+6,size+6,A(jade,.46f+.22f*Sin(clock*4)),1.4f);
            Cap(key[i],x-12,y+size-23,25,!wait);
            string word=ActionName(i);
            T(word,x-29,y+size+2,size+58,29,16,ivory);
        }
        if(dodgeLeft>0)T("闪避  "+dodgeLeft.ToString("0.0"),cx+195,top+39,140,36,18,fog,1);
    }
    void SoloMeters()
    {
        LifePlate(27,27,role,CeilToInt(h.hp),CeilToInt(h.max),"",false);
        Box(98,86,221*(1-Clamp01(cd[3]/cap[3])),2,brass);
        if(!practice){
            if(!InCourt)for(int i=0;i<got.Count;i++)Badge(got[i],29+i*44,111,37);
            CombatTop(round,kills,false);
            if(chain>=3){
                T("× "+chain,W-220,80,178,65,47,ivory,2,true);
                Box(W-44-118*burstTime/2.55f,151,118*burstTime/2.55f,2,brass);
            }
        }
        if(!InCourt)GrowthHUD();
        if(noticeT>0){
            float y=boss==null?91:106;
            float a=Min(.73f,noticeT*1.6f);
            Fade(cx-250,y,250,42,A(shadow,0),A(shadow,a));
            Fade(cx,y,250,42,A(shadow,a),A(shadow,0));
            T(notice,cx-250,y,500,42,20,A(noticeColor==2?gold:ivory,noticeT*3));
        }
        if(InCourt){CourtTray();return;}
        bool catchNow=role==2&&(hammerState==1||hammerState==2);
        SkillTray(spirit,catchNow?0:cd[1],cd[3],false);
        if(practice)PracticePanel();
    }
}
