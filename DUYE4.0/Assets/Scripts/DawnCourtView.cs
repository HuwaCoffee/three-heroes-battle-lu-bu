using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;

public partial class Ash
{
    bool CourtOverlay(){
        if(h==null||Gear==null)return false;
        if(h.hp<=0||_inRoom&&_party.Stage>=Party.Won){wildPage=0;return false;}
        if(wildPage==4){DawnPanel();return true;}
        if(wildPage==2||wildPage==3){wildPage=2;WCharacter();return true;}
        if(!_courtMarket.rest)return false;

        int next=_courtMarket.next,done=next-1;
        bool last=next==(_inRoom?Party.BossWave:5);
        string target=last?"铸钟之王":"第 "+next+" 波"+(_inRoom?"   ·   "+_party.Plan.Title:"");
        string bonus=done==0?"带着 "+DB.start+" C 出发   ·   可以留到下一波":
            "上波赏金  +"+(_inRoom?DB.courtTeam:DB.courtSolo)[done-1]+" C   ·   "+(last?"决战前最后一次采购":"下一波结束后补货");
        Fade(cx-348,0,696,120,A(wBlack,.94f),A(wBlack,0),true);
        WOneLine("整备     /     "+target,cx-330,14,660,43,27,wWhite,0,true);
        WOneLine(bonus,cx-337,60,674,34,19,wWarm);
        if(_inRoom){
            for(int i=0;i<3;i++){
                var p=_party.Players[i];if(!p.Active)continue;
                var mate=_fighters[i];if(mate?.Gear==null)continue;
                float y=23+59*i;
                bool ready=p.Choice!=0;var tint=ready?wGlow:wWarm;
                Box(24,y,303,51,A(wBlack,.83f));Box(24,y,3,51,tint);
                WOneLine((i==MySeat?"我":"P"+(i+1))+"   "+Titles[p.Kind],38,y+5,114,41,18,wWhite,1,true);
                WOneLine(mate.Gear.cash+" C",151,y+5,75,41,17,wWarm,2);
                WOneLine(ready?"已就绪":"整备中",230,y+5,84,41,16,tint);
                var at=Project(mate.h.p+Y*2.83f);
                Box(at.x-26,at.y-12,52,25,A(wBlack,.88f));
                WOneLine(i==MySeat?"我":"P"+(i+1),at.x-24,at.y-12,48,25,16,ready?wGlow:wWhite);
            }
        }else LifePlate(25,25,role,CeilToInt(h.hp),CeilToInt(h.max),"",false);
        DrawNumbers();CourtTray();
        bool waiting=CourtChoice==CourtWait;
        bool atCart=DawnNear()>=0;
        float bottom=H-177;
        bool body=wh.level/3>wh.spent;
        string label=!atCart?"走近行商":DawnNearest()!=null?"点此逛行商":"F    逛行商";
        if(DawnButton(label,cx-401,bottom,172,53,wWarm,false,atCart,19)){DawnPage(CourtStock);return true;}
        if(DawnButton("P    装配",cx-218,bottom,152,53,wSilver,false,true,18)){DawnPage(-1);return true;}
        if(DawnButton(body?"K    锻体  +"+(wh.level/3-wh.spent):"K    锻体",cx-55,bottom,158,53,body?wGlow:wSilver,false,true,18)){SatchelPage(2);return true;}
        if(DawnButton(waiting?"取消准备    Enter":_inRoom?"准备就绪    Enter":last?"挑战钟王    Enter":"开始战斗    Enter",cx+114,bottom,287,53,waiting?wSilver:wWarm,!waiting,true,20)){
            WildClick(CourtChoice);
        }
        if(_inRoom&&Time.unscaledTime<_tipUntil)WMessage(_tip,104,19,wWarm);
        else if(noticeT>0)WMessage(notice,105,18,wGlow);
        return true;
    }
    void CourtTray(){
        DawnHUD();
        float y=_inRoom?214:106;
        int points=wh.level/3-wh.spent;
        string line="Lv. "+wh.level+"    "+(points>0?"K  锻体 ×"+points:"P  装配");
        float x=_inRoom&&_courtMarket.rest?24:138;
        Fade(x,y,207,39,A(wBlack,.86f),A(wBlack,0));
        WOneLine(line,x+7,y,181,38,17,points>0?wGlow:wSilver,1,points>0);
        if(_rescuePractice&&DawnNearest()==null)WMessage(DawnNear()>=0?"F   练习行商":"靠近行商按 F",H-165,18,wWarm);
    }
    string CourtLedger(Ash c){
        int slots=0;foreach(byte n in c.Gear.open)slots+=n;
        return "Lv. "+c.wh.level+"    宝石 "+c.Gear.Installed+" / "+slots+"    花费 "+c.Gear.paid+" C";
    }
    void CourtRecord(){
        Mid(CourtLedger(this)+"     ·     锻体 "+wh.spent+" 次     ·     余 "+Gear.cash+" C",cy+48,19,wWarm);
        for(int i=0;i<4;i++){
            float x=cx-416+210*i;
            RelicItem(Gear.Row(i),x+4,cy+90,44);
            WOneLine(Gear.Row(i).name,x+54,cy+92,143,40,18,DawnHues[i],1,true);
        }
    }
}
