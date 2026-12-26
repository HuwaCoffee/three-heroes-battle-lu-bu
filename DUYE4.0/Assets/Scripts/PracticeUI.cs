using UnityEngine;
using static UnityEngine.Mathf;
using System.Collections.Generic;
public partial class Ash
{
    readonly List<int>[] _practiceSets={new(),new(),new()};
    bool _trialFold;
    float TrialX=>W-290;
    void EnterPractice(int who)
    {
        bool swapping=practice&&mode==Mode.Fight;
        if(!swapping){
            _practiceReturn=mode==Mode.Roster||mode==Mode.Help?mode:Mode.Title;
            foreach(var list in _practiceSets)list.Clear();
            _trialFold=false;
        }else{
            var saved=_practiceSets[role];saved.Clear();
            if(who!=role)foreach(var item in got){
                int index=System.Array.IndexOf(trialKeys,catalog[item].id);
                if(index>0)saved.Add(index);
            }
        }
        StartPractice(who);
        foreach(var index in _practiceSets[who])PracticePick(index);
        noticeT=0;
    }
    void PracticeInput(bool down)
    {
        if(Key(KeyCode.Tab))_trialFold=!_trialFold;
        if(!down||clean||sc<=0)return;
        Vector2 point=new Vector2(Input.mousePosition.x/sc,H-Input.mousePosition.y/sc);
        if(!new Rect(TrialX,27,264,_trialFold?60:610).Contains(point))return;
        _menuLeftHeld=true;_attackPressed=mouseAim=false;
        pendingClick=mode;clickPosition=Input.mousePosition;
    }
    void PracticePanel()
    {
        float x=TrialX,y=27;
        Sheet(x,y,264,_trialFold?60:610,brass,.91f);
        T("训练场",x+19,y,121,60,26,ivory,1,true);
        if(Soft(_trialFold?"展开  Tab":"收起  Tab",x+144,y+9,108,42)){_trialFold=!_trialFold;return;}
        if(_trialFold)return;
        for(int i=0;i<3;i++){
            float l=x+12+81*i;
            bool active=role==i,over=Hot(l,y+62,77,69);
            Color c=Accents[i];
            Box(l,y+62,77,69,active?A(c,.2f):over?A(c,.13f):A(shadow,.53f));
            if(active){Box(l,y+129,77,2,c);Diamond(l+38.5f,y+130,8,c);}
            T(Marks[i],l,y+64,77,39,27,active||over?c:ivory,0,true);
            T("F"+(6+i),l,y+101,77,24,15,active?c:fog);
            if(Tap(over)){EnterPractice(i);return;}
        }
        T("招式",x+21,y+140,128,38,18,ochre,1);
        for(int n=0;n<2;n++){float p=x+207+n*23;Pin(p,y+160,13,brass);if(n<hammerCount)Diamond(p,y+160,10,gold);}
        int split=role==2?5:role==1?6:4;
        int hover=-1;
        for(int i=0;i<trialKeys.Length;i++){
            string id=trialKeys[i];
            bool active=i==0?(role!=0?hammerCount==0:basicForm==forms[0]):Has(id);
            float v=y+182+i*38+(i>=split?11:0);
            if(i==split)Ornament(x+132,v-6,230,A(brass,.6f));
            bool over=Hot(x+12,v,240,37);
            if(over)hover=i;
            Color c=Accents[role];
            if(active||over)Fade(x+10,v,242,36,A(c,active?.23f:.13f),A(c,.03f));
            if(active){Box(x+10,v,2.5f,36,c);Diamond(x+230,v+18,8,c);}
            Cap((i+1).ToString(),x+21,v+5,27,active);
            string label=i==0?SkillName(role,0):RewardName(IndexOfReward(id));
            T(label,x+65,v,163,36,19,active?c:over?ivory:Ink(0xd8cebd),1);
            if(Tap(over)){PracticePick(i);return;}
        }
        Box(x+15,y+545,234,1,A(brass,.45f));
        if(Soft("重置",x+10,y+552,110,45)){EnterPractice(role);return;}
        if(Soft("返回  Esc",x+122,y+552,131,45)){BackFromPractice();return;}
        if(hover>0){
            float top=y+131+hover*38;
            Sheet(x-348,top,334,122,brass);
            CardText(RewardText(IndexOfReward(trialKeys[hover])),x-333,top+6,304,110);
        }else if(hover==0)T(role==0?"恢复斩击":"清空强化",x-215,y+177,200,45,18,ivory);
    }
}
