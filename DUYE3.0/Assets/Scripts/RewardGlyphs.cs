using UnityEngine;
using V=UnityEngine.Vector2;
using static UnityEngine.Mathf;

// The glyph describes the action improved, never the slot or the relic's school.
// Keep the offer order intact. A first-camp reward still grants both items.
public partial class Dusk {
    enum MoveMark { Attack,Dash,Skill,Art,Heavy,Hit,Guard,Supply,Whirl,Chorus,Frost,Venom,Trap,Fire }
    static readonly string[] _markTitles={"普攻","冲刺","技能","绝技","重击","命中","生存","补给","旋斩","咒音","冰霜","毒层","猎桩","火环"};
    static readonly Color[] _markTones={Hex(0xf4ca82),Hex(0x85d3c1),Hex(0xb2bffe),Hex(0xf09a71),Hex(0xf29c72),Hex(0xd4bdeb),Hex(0xe59998),Hex(0xb9d7a3),Hex(0x91c9e4),Hex(0x9fdec6),Hex(0xa7dafa),Hex(0xbadd87),Hex(0xe6b886),Hex(0xeb9563)};
    static readonly MoveMark[] _relicMarks={
        MoveMark.Heavy,MoveMark.Heavy,MoveMark.Attack,MoveMark.Hit,MoveMark.Heavy,MoveMark.Attack,
        MoveMark.Dash,MoveMark.Dash,MoveMark.Dash,MoveMark.Dash,MoveMark.Dash,MoveMark.Dash,
        MoveMark.Skill,MoveMark.Skill,MoveMark.Guard,MoveMark.Hit,MoveMark.Skill,MoveMark.Skill
    };
    static readonly string[] _relicBrief={
        "重击和冲刺斩发出剑气","第三击引发余震","攻击距离 +28%","每 4 次命中触发连锁雷","第三击伤害 +85%","连击速度 +25%",
        "起点留下爆炸残影","穿敌造成 30 点伤害","冲刺冷却缩短 35%","冲刺斩射出 5 道碎片","冲刺斩命中回复 4 生命","追击接重击，缩短冲刺冷却",
        "震波引发连锁雷","震波更大，伤害 +55%","击杀或击中首领回血","命中缩短主动技冷却","震波散射 12 道碎片","震波回血并重置冲刺"
    };
    static readonly MoveMark[] _tideMarks={MoveMark.Attack,MoveMark.Dash,MoveMark.Hit,MoveMark.Hit,MoveMark.Hit,MoveMark.Attack,MoveMark.Hit,MoveMark.Heavy,MoveMark.Hit};
    static readonly string[] _tideBrief={"","穿敌造成伤害，缩短技能冷却","首次命中聚拢轻敌","闪电额外跳向两名敌人","首次命中爆炸并击退周围敌人","每次攻击追加贯穿射击","击杀时向附近传火","第三击和冲刺追击散射碎光","首次命中回能并缩短技能冷却"};
    static readonly string[] _crestBrief={"挥剑射出贯穿剑气","拨弦发出三道音波","法弹变为扇形三发","挥刀追加贯穿飞针","出刀放出两道刀光"};
    // PathNode order: step, orbit, fork, flow, echo, finisher, brand, spread.
    static readonly MoveMark[][] _traitMarks={
        new[]{MoveMark.Dash,MoveMark.Whirl,MoveMark.Heavy,MoveMark.Whirl,MoveMark.Heavy,MoveMark.Heavy,MoveMark.Whirl,MoveMark.Whirl},
        new[]{MoveMark.Dash,MoveMark.Chorus,MoveMark.Heavy,MoveMark.Skill,MoveMark.Chorus,MoveMark.Chorus,MoveMark.Chorus,MoveMark.Chorus},
        new[]{MoveMark.Dash,MoveMark.Frost,MoveMark.Attack,MoveMark.Skill,MoveMark.Frost,MoveMark.Frost,MoveMark.Attack,MoveMark.Frost},
        new[]{MoveMark.Dash,MoveMark.Venom,MoveMark.Attack,MoveMark.Skill,MoveMark.Skill,MoveMark.Venom,MoveMark.Skill,MoveMark.Venom},
        new[]{MoveMark.Dash,MoveMark.Trap,MoveMark.Trap,MoveMark.Dash,MoveMark.Trap,MoveMark.Trap,MoveMark.Trap,MoveMark.Trap},
        new[]{MoveMark.Dash,MoveMark.Fire,MoveMark.Dash,MoveMark.Dash,MoveMark.Fire,MoveMark.Heavy,MoveMark.Fire,MoveMark.Fire}
    };
    static readonly string[][] _traitBrief={
        new[]{"穿敌落地自动旋斩","范围 +30%，吸引轻敌","两侧各追加一道剑浪","首击回能，缩短冲刺冷却","满势剑浪追加一次追斩","剑势越多，剑浪越强","命中使敌人额外受伤 25%","击杀或击中首领延长旋斩"},
        new[]{"落地给近敌施加咒音","传唱更远，多传两人","第三击召唤两只丧鸟","共鸣回能并缩短技能冷却","共鸣后再响一次","三重咒音共鸣伤害 +70%","咒音削弱敌人攻击 25%","传唱时引发震荡"},
        new[]{"起点和终点留下寒印","碎冰范围扩大并扩散冰霜","法弹命中射出五根冰棱","碎冰回蓝并缩短技能冷却","碎冰后再落一根冰枪","只在满霜碎冰，伤害 +90%","第一击多叠一层霜","击杀带霜敌人散射冰针"},
        new[]{"穿敌叠加两层毒","毒层上限升至七层","背刺射出两把毒匕","拔毒缩短技能冷却","回影留下追斩","对半血以下敌人拔毒 +80%","影袭和背刺多叠一层毒","击杀带毒敌人扩散毒雾"},
        new[]{"落点再埋一枚猎桩","爆破范围 +30%，可眩晕","猎桩爆破射出六枚钢针","猎桩命中缩短冲刺与技能冷却","猎桩引爆附近其他桩","主动引爆伤害 +70%","爆破前先给敌人附加破绽","炸中多人或首领时补桩"},
        new[]{"再按冲刺可沿原路返回","火环随身旋转","落地向两侧抛出火轮","穿过火环缩短冲刺冷却","穿过火环依次引爆","重击收束火环引发爆炸","灼烧三次触发爆炸","环内击杀留下余火"}
    };
    void MarkGlyph(V p,float r,MoveMark mark,Color c){
        V At(float x,float y)=>p+new V(x,y)*r;
        void Slash(float x,float y,float u,float v,float w)=>Line(At(x,y),At(u,v),Max(1,r*w),c);
        if(mark==MoveMark.Attack||mark==MoveMark.Heavy){
            float w=mark==MoveMark.Heavy?.25f:.134f;
            V d=new V(.7071f,-.7071f),k=Turn(d),guard=p-d*(.43f*r),tip=p+d*r;
            V a=guard-k*w*r,b=guard+k*w*r;
            Quad(a,tip-d*(.29f*r)-k*(w*r),tip,guard,c);
            Quad(b,tip-d*(.29f*r)+k*(w*r),tip,guard,Color.Lerp(c,Ink,.35f));
            Line(guard,tip,Max(1,.04f*r),Ivory);
            Line(guard-k*.43f*r,guard+k*.43f*r,.105f*r,c);
            Line(guard,guard-d*.43f*r,.14f*r,c);
            Gem(guard-d*.48f*r,r*.115f,r*.12f,c);
            if(mark==MoveMark.Heavy){Slash(-.77f,-.38f,-.4f,-.75f,.08f);Slash(.42f,.74f,.76f,.4f,.08f);}
        }else if(mark==MoveMark.Dash){
            for(int k=0;k<2;k++){
                float x=.26f+k*.64f;
                for(int j=-1;j<=1;j+=2)Quad(At(x,0),At(x-.84f,.76f*j),At(x-.51f,.147f*j),At(x-.48f,0),c);
            }
            Slash(-.43f,0,-1,0,.088f);
        }else if(mark==MoveMark.Skill){
            Seal(p,r*.94f,c,6);Gem(p,r*.42f,r*.83f,c);
            Gem(p,r*.21f,r*.54f,Ink);Gem(p,r*.085f,r*.26f,Ivory);
            for(int j=-1;j<=1;j+=2)Gem(At(.83f*j,0),r*.105f,r*.175f,c);
        }else if(mark==MoveMark.Whirl){
            for(int j=0;j<3;j++){
                float a=j*PI*2/3;
                Arc(p,r*.84f,a,a+1.67f,r*.15f,c,1,16);
                V q=p+Dir(a)*r*.78f;Arrow(q,-Turn(Dir(a)),c,r*.27f);
            }
            Gem(p,r*.19f,r*.42f,c);
        }else if(mark==MoveMark.Chorus){
            Slash(-.42f,.51f,-.42f,-.53f,.105f);Slash(.59f,.27f,.59f,-.78f,.105f);
            Quad(At(-.46f,-.54f),At(.64f,-.84f),At(.64f,-.54f),At(-.46f,-.25f),c);
            Oval(At(-.62f,.56f),r*.265f,r*.205f,c,20);Oval(At(.39f,.3f),r*.265f,r*.205f,c,20);
        }else if(mark==MoveMark.Frost){
            for(int j=0;j<6;j++){
                V d=Dir(PI*j/3-PI/2);
                Line(p,p+d*r,.088f*r,c);
                for(int side=-1;side<=1;side+=2)Line(p+d*r*.45f,p+(d*.69f+Turn(d)*.25f*side)*r,r*.072f,c);
            }
            Gem(p,.13f*r,.22f*r,Ivory);
        }else if(mark==MoveMark.Venom){
            Tri(At(0,-.98f),At(-.54f,.06f),At(.54f,.06f),c);
            Oval(At(0,.29f),.588f*r,.612f*r,c,32);
            Arc(At(0,.29f),r*.386f,.34f,1.55f,r*.088f,Ink,1,10);
        }else if(mark==MoveMark.Trap){
            Seal(p,r*.68f,c,8);Seal(p,r*.37f,c,4);
            for(int j=0;j<6;j++){
                V d=Dir(PI*j/3-PI*.5f),basePt=p+d*r*.64f;
                Tri(basePt-Turn(d)*r*.164f,basePt+Turn(d)*r*.164f,p+d*r,c);
            }
        }else if(mark==MoveMark.Fire){
            Oval(At(0,.28f),.664f*r,.64f*r,c,26);
            Tri(At(-.67f,.24f),At(.02f,-1),At(.39f,.11f),c);
            Tri(At(.04f,.21f),At(.64f,-.57f),At(.65f,.35f),c);
            Gem(At(0,.29f),.28f*r,.54f*r,Ink);
        }else if(mark==MoveMark.Guard||mark==MoveMark.Supply){
            if(mark==MoveMark.Guard){
                for(int j=-1;j<=1;j+=2)Quad(At(0,-.88f),At(j*.73f,-.57f),At(j*.6f,.34f),At(0,.96f),c);
                Gem(p,.31f*r,.63f*r,Ink);
            }
            Color cross=mark==MoveMark.Supply?c:Ivory;
            Line(At(-.55f,0),At(.55f,0),r*.21f,cross);Line(At(0,-.61f),At(0,.61f),r*.21f,cross);
        }else{
            int n=mark==MoveMark.Art?10:8;
            for(int j=0;j<n;j++){
                V d=Dir(PI*2*j/n-PI*.5f);
                Tri(p+Turn(d)*(.17f*r),p-Turn(d)*(.17f*r),p+d*(j%2==0?r:r*.61f),c);
            }
            Gem(p,.22f*r,.31f*r,Ink);Gem(p,.085f*r,.15f*r,Ivory);
        }
    }
    // Shift is a pure inspection gesture and never rerolls or commits an offer.
    bool Inspecting=>_checkDetails||Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
    string Plain(string s)=>s.Replace("\n","，");
    void RewardDeck(bool tide){
        bool paired=!tide&&_pathOffer;
        bool full=!tide&&order.Count>=RelicSlots&&cards[0]>=0;
        string header=tide?"选择潮印":paired?"选择强化":"选择圣物";
        Center(640,88,header,38,Ivory,true);
        if(full)Center(640,134,"圣物已满，可替换或分解",16,Gold);
        int focusCard=-1;
        for(int i=0;i<3;i++){
            Rect r=Card(i);float x=r.center.x;
            int id=tide?-1:cards[i],t=_tier*3+i;
            int trait=paired?(int)_pathCards[i]:0,group=_emberRoute?5:(int)job;
            MoveMark m=tide?_tideMarks[t]:paired?_traitMarks[group][trait]:id<0?MoveMark.Supply:_relicMarks[id];
            Color c=_markTones[(int)m];
            string label=tide?TideName(_tier,i):paired?NodeName(_pathCards[i]):CardName(id);
            string brief=tide?(t==0?_crestBrief[(int)job]:t==1&&_emberRoute?"穿敌留下火径与火环":_tideBrief[t]):
                paired?_traitBrief[group][trait]:id<0?CardInfo(id):_relicBrief[id];
            bool hot=r.Contains(MousePoint());
            if(hot)focusCard=i;
            bool detail=Inspecting||hot;
            Fill(r.x-1,r.y-1,r.width+2,r.height+2,A(hot?Ivory:c,hot?.97f:.42f));
            Fill(r.x,r.y,r.width,r.height,Hex(0x121319));
            Fade(r.x,r.y,r.width,260,A(c,hot?.19f:.094f),A(c,0));
            Fill(r.x,r.y,r.width,hot?4:2,c);
            Txt(r.x+18,179,42,29,(i+1).ToString(),18,c,true);
            Center(x,195,_markTitles[(int)m],20,c);
            V p=new V(x,278);
            Glow(p,111,98,A(c,hot?.23f:.13f));Seal(p,57,A(c,.46f),64);
            Seal(p,52,A(c,.28f),52,true);
            for(int k=0;k<4;k++)Gem(p+Dir(k*PI*.5f)*57,3,5,c);
            MarkGlyph(p,37,m,c);
            Center(x,tide?381:371,label,30,Ivory,true);
            string body=detail?(tide?TideInfo(_tier,i):paired?NodeRule(_pathCards[i]):CardInfo(id)):brief;
            Txt(r.x+14,tide?411:396,r.width-28,54,body,detail?16:18,Ivory,true);
            Fill(r.x+36,tide?482:460,r.width-72,1,A(c,.27f));
            if(tide){Gem(new V(x,482),4,6,c);continue;}
            if(paired&&id>=0&&!detail){
                var extra=_relicMarks[id];
                MarkGlyph(new V(x-78,491),12,extra,_markTones[(int)extra]);
            }
            string sub=paired?(detail?CardName(id)+"  ·  "+Plain(CardInfo(id)):"+  "+CardName(id)):
                id<0?"补给":full?groups[id/6]+"   ·   可替换":PreviewGift(id);
            Txt(r.x+11,464,r.width-22,54,sub,detail?15:17,id<0?Gold:Accent(id/6),true);
        }
        if(paired&&_pathCount==2&&!_emberRoute)Center(640,565,"本次觉醒 R   ·   "+MasterText,16,Gold);
        else if(!tide&&focusCard>=0&&cards[focusCard]>=0){
            int group=cards[focusCard]/6;
            Center(640,565,groups[group]+"    "+(school[group]>=2?Masters[group]:Gifts[group]),16,Accent(group));
        }
        Center(640,619,"1 / 2 / 3   选取        按住 Shift   详情"+(tide?"        Esc   稍后再选":""),16,Steel);
    }
}
