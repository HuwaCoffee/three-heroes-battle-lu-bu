using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;
public partial class Dusk {
    static readonly Rect SelectPathRegion=new Rect(104,631,184,45),PreviewRegion=new Rect(508,631,184,45);
    void SwitchPath(){_chooseEmbers=!_chooseEmbers;Sound(5);}
    void DrawPathSelector(){
        WorkshopKey(SelectPathRegion,"X   "+(_chooseEmbers?"切回职业":"改用焚影"),false,Gold);
        WorkshopKey(PreviewRegion,"V    试招",false,Ivory);
    }
    void PreviewAtTable(){if(_chooseEmbers)PreviewFire();else PreviewStyle();}
    void PreviewStyle(){
        if(!_training){
            _practiceBack=page;_solo=false;SetupPractice();
        }
        ResetPath();_emberRoute=false;_practicePath=true;
        LearnNode(PathNode.Step);LearnNode(PathNode.Orbit);LearnNode(PathNode.Fork);
        LearnNode(PathNode.Echo);LearnNode(PathNode.Finisher);
        ResetPractice();
    }
    string StyleAction=>job switch{
        Job.Knight=>"剑舞与劈波", Job.Bard=>"和鸣",Job.Mage=>"碎冰",Job.Rogue=>"拔毒",_=>"猎桩起爆"
    };
    string StyleMeter=>job switch{
        Job.Knight=>"剑势", Job.Bard=>"咒音",Job.Mage=>"积霜",Job.Rogue=>"毒层",_=>"猎桩"
    };
    void StyleBar(){
        int n=job==Job.Hunter?_pegs.Count:job==Job.Knight?_force:Marks(_focusMark);
        int max=job==Job.Hunter?StakeCap:job==Job.Knight?3:MarkCap;
        Color c=PathTint;
        float left=640-38-max*9;
        BandUI(left,602,76+max*18,29,c,.88f);
        if(_visualKick>0)Fill(left,602,76+max*18,29,A(c,_visualKick*.53f));
        Txt(left+4,602,57,29,StyleMeter,15,c,true);
        for(int j=0;j<max;j++){
            V p=new V(left+69+j*18,616);
            Gem(p,5,7,j<n?c:Steel);
            if(j>=n)Gem(p,4,6,Ink);else{Gem(p,2,3,Ivory);Glow(p,13,15,A(c,.35f));}
        }
    }
}
