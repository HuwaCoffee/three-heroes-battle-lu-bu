using UnityEngine;
using static UnityEngine.Mathf;
using XY=UnityEngine.Vector2;

public partial class Ash
{
    static Color WGiftTint(int id)
    {
        if(id>=catalog.Length)return wGlow;
        var item=catalog[id];
        if(item.pool==WeaponPool)return wWarm;
        return item.id[0] switch {
            'L'=>Ink(0xffdc82),'F'=>Ink(0xff946d),'W'=>Ink(0xff8491),'I'=>Ink(0x8cd7ff),
            'G'=>Ink(0x83dfc5),'P'=>Ink(0xb3df89),_=>wLilac
        };
    }
    static string WCategory(int id)
    {
        if(id>=catalog.Length)return "锻体";
        var it=catalog[id];
        return (it.pool==WeaponPool?"武器":it.owner)+"   ·   "+it.type;
    }
    string WDescription(int id)
    {
        if(id>=catalog.Length&&id<catalog.Length+stats.Length){
            var stat=stats[id-catalog.Length];
            if(stat.PercentOfBase)return stat.name+"提高初始值的 "+stat.step.ToString("0.##")+"%。"+stat.rule;
        }
        if(id<catalog.Length&&catalog[id].id=="G10"){
            var data=catalog[id].value;
            return $"免死一次，清空护盾，保留 {data[0]:0.##} 点生命并回复 {data[1]:0.##}% 最大生命。守夜胜利后重置次数。";
        }
        return RewardText(id);
    }
    // Etched sigils are drawn from the actual weapon / element of each offer.
    void WSigil(XY p,float r,int id)
    {
        var tone=WGiftTint(id);
        var it=id<catalog.Length?catalog[id]:null;
        char sign=it==null?'A':it.pool==WeaponPool?'B':it.id[0];
        WBegin();
        WGlow(p,1.73f*r,A(tone,.35f));
        WSeal(p,r,tone,r>=31);
        WGlow(p,r-.8f,A(tone,.23f));
        float scale=r*.65f;
        XY P(float x,float y)=>p+new XY(x,y)*scale;
        void L(float ax,float ay,float bx,float by,float t=.14f)=>WEdge(P(ax,ay),P(bx,by),Max(1.4f,t*scale),tone);
        if(sign=='L'){
            WEdge(P(.53f,-1),P(-.38f,.055f),0,tone,.4f*scale);
            WEdge(P(-.40f,.02f),P(.36f,-.06f),.19f*scale,wWhite);
            WEdge(P(.38f,-.065f),P(-.57f,1),.43f*scale,tone,0);
            if(it.type=="大招"){
                for(int k=0;k<8;k++){
                    XY d=WDir(k*PI*.25f+.15f);
                    WEdge(p+d*scale*.75f,p+d*scale*1.03f,scale*.13f,tone,0);
                }
            }else if(it.type=="特殊"){
                WArc(p,.88f*scale,.08f*scale,tone,.17f,1.59f,18);
                WArc(p,.88f*scale,.08f*scale,tone,3.31f,1.59f,18);
                WStar(P(.83f,-.18f),.11f*scale,.14f*scale,wWhite);
                WStar(P(-.83f,.18f),.11f*scale,.14f*scale,wWhite);
            }
        }else if(sign=='F'){
            WFace(P(-.72f,.38f),P(0,-1.1f),P(.03f,.26f),P(-.11f,.9f),tone);
            WFace(P(.83f,-.29f),P(.66f,.49f),P(-.18f,.96f),P(.29f,.16f),tone);
            WStar(P(-.1f,.55f),scale*.25f,scale*.47f,wBlack);
        }else if(sign=='W'){
            WSiteIcon(p,"elite",scale*.92f,tone);
            WStar(P(0,.74f),scale*.15f,scale*.26f,wWhite);
        }else if(sign=='I'){
            for(int i=0;i<6;i++){
                XY d=WDir(i*PI/3+PI/6)*scale;
                WEdge(p,p+d,scale*.1f,tone);
                WEdge(p+d*.53f,p+d*.53f+WDir((i+1)*PI/3+PI/6)*scale*.34f,scale*.1f,tone);
                WEdge(p+d*.53f,p+d*.53f+WDir((i-1)*PI/3+PI/6)*scale*.34f,scale*.1f,tone);
            }
        }else if(sign=='G'){
            L(-.78f,-.6f,0,-.92f);L(.78f,-.6f,0,-.92f);
            L(-.78f,-.6f,-.66f,.39f);L(.78f,-.6f,.66f,.39f);
            L(-.66f,.39f,0,.98f);L(.66f,.39f,0,.98f);
            WStar(p,.32f*scale,.57f*scale,tone);
        }else if(sign=='P'){
            WArc(P(0,.25f),.66f*scale,.15f*scale,tone,-.6f,PI+1.2f,17);
            L(-.49f,-.1f,0,-1);L(.49f,-.1f,0,-1);
            WStar(P(-.06f,.32f),scale*.17f,scale*.23f,wWhite);
        }else if(sign=='B'){
            void Sword(XY heel,XY point,float width,Color steel){
                XY blade=point-heel,d=blade.normalized,side=new XY(d.y,-d.x);
                WEdge(heel,point,width*.35f,steel,0);
                WEdge(heel+side*(width*.082f),point,width*.096f,wWhite,0);
                WEdge(heel-side*(width*.48f),heel+side*(width*.48f),width*.11f,steel);
                WEdge(heel,heel-d*(width*.48f),width*.14f,steel);
                WStar(heel-d*(width*.48f),width*.115f,width*.115f,wWhite);
            }
            if(it.id[0]=='R'){
                int count=it.id=="R05"?2:it.id=="R01"?3:1;
                for(int k=0;k<count;k++){
                    float a=(k-(count-1)*.5f)*.46f;
                    XY shaft=P(-.69f+a*.56f,.75f+a*.56f),tip=P(.68f+a*.89f,-.78f+a*.89f);
                    WEdge(shaft,tip,scale*.076f,tone);
                    WEdge(XY.Lerp(shaft,tip,.7f),tip,scale*.35f,wWhite,0);
                    WEdge(shaft,XY.Lerp(shaft,tip,.27f),scale*.18f,tone,scale*.055f);
                }
                if(it.id=="R03"){
                    WGlow(P(.57f,-.67f),.55f*scale,A(tone,.9f));
                    WStar(P(.57f,-.67f),scale*.39f,scale*.58f,wWhite);
                }else if(count==1){
                    WArc(p,.89f*scale,.087f*scale,tone,.16f,1.43f,17);
                    WArc(p,.89f*scale,.055f*scale,tone,3.29f,1.41f,17);
                }
            }else if(it.id[0]=='H'){
                WSiteIcon(p,"forge",scale*.92f,tone);
                if(it.id=="H01")WSiteIcon(P(-.41f,-.26f),"forge",scale*.6f,wWhite);
                else if(it.id=="H03")WArc(p,scale,scale*.12f,wWhite,.18f,1.61f,16);
                else if(it.id=="H04"){
                    L(.05f,.35f,.44f,.42f);L(.44f,.42f,.27f,.68f);L(.27f,.68f,.76f,.81f);
                }else WStar(P(-.51f,-.51f),scale*.18f,scale*.29f,wWhite);
            }else if(it.id=="J01"){
                Sword(P(.46f,.42f),P(-.77f,-.81f),scale*.84f,wSoft);
                Sword(P(-.46f,.42f),P(.77f,-.81f),scale*.84f,tone);
            }else if(it.id=="J04"){
                Sword(P(0,-.56f),P(0,.73f),scale,tone);
                for(int k=-1;k<=1;k+=2){
                    WEdge(P(.04f*k,.74f),P(.91f*k,.27f),scale*.12f,tone,0);
                    WEdge(P(.09f*k,.81f),P(.52f*k,.86f),scale*.11f,wWhite,0);
                    WEdge(P(.42f*k,-.27f),P(.21f*k,.34f),scale*.07f,wWhite,0);
                }
                WStar(P(0,.69f),scale*.18f,scale*.22f,wWhite);
            }else if(it.type=="剑刃风暴"){
                for(int k=0;k<3;k++)WArc(p+WDir(2.09f*k)*scale*.28f,scale*.64f,scale*.11f,tone,2.09f*k-1,2.47f,18);
            }else{
                Sword(P(-.49f,.37f),P(.86f,-.79f),scale,tone);
                if(it.id=="J13")WStar(P(.49f,.36f),scale*.23f,scale*.42f,wBlood);
                else{
                    WArc(p,.9f*scale,.094f*scale,tone,2.97f,1.78f,18);
                    WArc(p,.74f*scale,.038f*scale,wWhite,3.44f,1.52f,18);
                    if(it.id=="J02")WArc(p,.73f*scale,.1f*scale,tone,-.23f,1.7f,18);
                }
            }
        }else if(sign=='D'){
            WStar(P(-.34f,0),.62f*scale,scale,tone);
            WStar(P(.34f,0),.62f*scale,scale,wWhite);
            WStar(p,.23f*scale,.42f*scale,wBlack);
        }else if(id<catalog.Length+stats.Length){
            string stat=stats[id-catalog.Length].id;
            if(stat=="HP")WSiteIcon(p,"church",scale*.86f,tone);
            else if(stat=="DR")WSiteIcon(p,"fort",scale*.87f,tone);
            else if(stat=="MS"||stat=="AS"){
                for(int k=-1;k<=1;k++){
                    float a=k*.55f;
                    L(a-.21f,-.52f,a+.22f,0);L(a+.22f,0,a-.21f,.52f);
                }
                if(stat=="AS")L(-.84f,.83f,.81f,.83f,.09f);
            }else if(stat=="ATK")WSiteIcon(p,"elite",scale*.87f,tone);
            else if(stat=="CD"){
                WArc(p,.81f*scale,.14f*scale,tone,-1.53f,5.6f,28);
                L(0,-.52f,0,0);L(0,0,.35f,.21f);
            }else WSiteIcon(p,"shrine",scale,tone);
        }
        GL.End();
    }
    // The shared text renderer enforces a minimum pixel size. Reserve the full
    // label width, even in a small window where a narrow number would wrap.
    void WOneLine(string text,float x,float y,float width,float height,int size,Color color,int align=0,bool bold=false)
    {
        var font=bold?titleFont:regular;
        var style=bold?FontStyle.Bold:FontStyle.Normal;
        int px=Max(11,RoundToInt(size*sc));
        font.RequestCharactersInTexture(text,px,style);
        float length=0;
        foreach(char c in text)if(font.GetCharacterInfo(c,out CharacterInfo glyphInfo,px,style))length+=glyphInfo.advance/sc;
        if(length<=width){T(text,x,y,width,height,size,color,align,bold);return;}
        GL.PushMatrix();
        GL.MultMatrix(Matrix4x4.TRS(new Vector3(x,y,0),Quaternion.identity,new Vector3(width/(length+1),1,1)));
        T(text,0,0,length+1,height,size,color,align,bold);
        GL.PopMatrix();
    }
    // Apply the same passive bonuses, status windows and caps as combat. The
    // second column for crit distinguishes basic attacks from other direct hits.
    float WLiveStat(string id,float value,bool basic=false)
    {
        switch(id){
            case "HP":return LifeCap(value);
            case "AS":return Min(150,value+15*Gem(0,'s')+(_dawn.focus>0?45:0)+(timer<hasteUntil?P("W08"):0));
            case "CD":return Min(50,value+GemPoints(1,'c'));
            case "MS":return Min(10,value*(1+.01f*((timer<hasteUntil?P("W08",1):0)+(shield>0?P("G09",1):0))))*(role==2&&h.unarmed?1.15f:1);
            case "CR":return Min(100,value+(basic?P("W01"):0)+DawnCritical(basic?0:1)+(timer<rageUntil?P("W03",1):0)+(shield>0?P("G09"):0));
            case "CM":return Min(500,value+P("W04"));
            case "LS":return Min(LeechCap,value+(role==0?P("J13"):0));
            case "DR":
                float remaining=1-value*.01f;
                if(timer<guardUntil)remaining*=1-P("G02",1)*.01f;
                DawnDefence(ref remaining,false);
                if(Has("J22")&&(zone!=null||zones.Exists(z=>z.type=="JS2")))remaining*=1-P("J22")*.01f;
                return 100*(1-Max(.25f,remaining));
            default:return value;
        }
    }
    float WCastCD(float reduction)=>(Gear!=null?Gear.Row(1).cd:Has("H06")?7:special.cd)*(1-WLiveStat("CD",reduction)*.01f);
    float WBonus(int slot,float added=0)
    {
        float bonus=S("ALL")+(shield>0?P("G05"):0)+(slot==0?P("F01")+P("I01"):slot==1?P("W02"):0)+added;
        // Rain and hammer enhancements modify the skill coefficient before
        // Direct applies the global bonus. Multiplying avoids understating the gain.
        if(slot==1)bonus+=(100+bonus)*(role==1?P("R17",1):role==2?P("H07",1):0)*.01f;
        if(slot>=0&&slot<4)bonus+=(100+bonus)*.01f*GemPoints(slot,'d');
        return bonus;
    }
    string WPreview(Reward item)
    {
        if(item==null)return "";
        float step=item.value.Length>0?item.value[0]:0;
        float before,after;
        switch(item.id){
            case "W01":
                before=WLiveStat("CR",S("CR"),true);
                return $"普攻暴击   {before:0.#}%   →   {Min(100,before+step):0.#}%";
            case "W04":
                before=WLiveStat("CM",S("CM"));
                return $"暴击倍率   {before:0.#}%   →   {Min(500,before+step):0.#}%";
            case "J13":
                after=Floor(S("HP")*(1-item.value[1]*.01f));
                return $"生命上限   {h.max:0}   →   {after:0}";
            case "H06":return $"特殊技冷却   {WCastCD(S("CD")):0.##}   →   {7*(1-S("CD")*.01f):0.##} 秒";
            case "I01":case "F01":case "W02":
                bool specialHit=item.id=="W02";
                before=WBonus(specialHit?1:0);after=WBonus(specialHit?1:0,step);
                return (specialHit?"特殊技":"普攻")+$"增伤  {before:0.#}% → {after:0.#}%";
            default:return "";
        }
    }
    int _wOffer=-1;
    float _wOpened;
    void WCards()
    {
        int source=wh.source;
        if(_wOffer!=source){_wOffer=source;_wOpened=Time.unscaledTime;}
        bool initial=source==WildStarter,body=source==WildBody;
        bool active=Time.unscaledTime-_wOpened>.16f;
        Box(0,0,W,H,A(wBlack,.82f));
        WHealth();
        float y=cy-214;
        string title=initial?"选择初始武器强化":body?"锻体":WildPrize(source,source<32?Isles[source].type:"",IsRaid(source));
        string sub=initial?Titles[role]+"     ·     武器强化上限两项":body?"可锻体 "+Max(0,wh.level/3-wh.spent)+" 次    ·    每次选择一项":
            (source<32?Isles[source].name:"守夜奖励")+"     ·     "+Titles[role];
        if(wh.port.back){
            title=initial?"试铸  ·  特殊技强化":"借潮  ·  "+WildSchool(PortPair(source))+"赐福";
            sub=initial?Titles[role]+"    ·    两面合计只选一项":Isles[source].name+"    ·    选定后用去本局借潮机会";
        }
        WOneLine(title,cx-366,y-(sc<.56f?153:144),732,62,40,wWhite,0,true);
        WOneLine(sub,cx-358,y-78,716,32,19,wSoft);
        Ornament(cx,y-27,688,wEdge);
        int count=_options.Count;
        const float width=368,height=430,gap=26;
        for(int j=0;j<count;j++){
            int n=_options[j];
            float mid=cx+(j-(count-1)*.5f)*(width+gap),x=mid-width*.5f;
            bool hot=Hot(x,y,width,height);
            float top=hot?y-6:y;
            var color=WGiftTint(n);
            WPaper(x,top,width,height,hot?color:Color.Lerp(wEdge,color,.48f),hot);
            if(n<catalog.Length&&catalog[n].type=="双重")PortPairSigil(new XY(mid,top+75),42,n);
            else WSigil(new XY(mid,top+75),42,n);
            string mark=PortCardHint(n);
            if(mark!=""){
                Color colorTag=mark[0]=='会'?Ink(0xffab8f):wGlow;
                Box(x+10,top+9,width-20,27,A(wBlack,.92f));
                WOneLine(mark,x+16,top+8,width-32,29,17,colorTag,0,true);
            }
            WOneLine(WCategory(n),x+12,top+129,width-24,29,18,color);
            WOneLine(RewardName(n),x+11,top+164,width-22,52,31,wWhite,0,true);
            if(n>=catalog.Length&&n<catalog.Length+stats.Length){
                var stat=stats[n-catalog.Length];
                float raw=S(stat.id);
                float from=stat.id=="HP"?h.max:WLiveStat(stat.id,raw);
                float value=NextValue(stat);
                float to=WLiveStat(stat.id,value);
                string gain=stat.PercentOfBase?"初始值  "+StatGain(stat):$"+{value-raw:0.##}{stat.unit}";
                string preview=$"{from:0.##}{stat.unit}   →   {to:0.##}{stat.unit}";
                string rule=stat.rule;
                if(stat.id=="CR"&&Has("W01")){
                    preview="技能   "+preview;
                    rule=$"普攻   {WLiveStat("CR",raw,true):0.##}%   →   {WLiveStat("CR",value,true):0.##}%";
                }else if(stat.id=="CD")rule=$"特殊技冷却   {WCastCD(raw):0.##}   →   {WCastCD(value):0.##} 秒";
                else if(to<=from+.001f&&value>raw)rule="当前已达上限，其他加成消退后生效。";
                WOneLine(gain,x+12,top+218,width-24,41,stat.PercentOfBase?24:28,color,0,true);
                WOneLine(preview,x+12,top+267,width-24,34,20,wWhite);
                if(rule.Length>0)CardText(rule,x+21,top+304,width-42,59);
            }else{
                var item=n<catalog.Length?catalog[n]:null;
                string info=WPreview(item);
                bool timed=item!=null&&item.cooldown>0;
                int footer=(timed?1:0)+(info.Length>0?1:0);
                CardText(WDescription(n),x+23,top+224,width-46,footer==2?74:footer==1?100:137);
                if(info.Length>0)WOneLine(info,x+18,top+(timed?301:330),width-36,30,17,wSilver);
                if(timed)WOneLine($"触发间隔  {item.cooldown:0.###} 秒",x+18,top+330,width-36,32,17,wSoft);
            }
            Ornament(mid,top+373,width-66,A(color,.7f));
            WKey((j+1).ToString(),mid,top+400,34,hot?wWhite:color);
            if(active&&Tap(hot)){WildClick((wh.port.back?14:4)+j);return;}
        }
        if(PortCanFlip(source)){
            string swap=wh.port.back?"翻回原选项":initial?"翻面查看特殊技":"借取"+WildSchool(PortPair(source))+"赐福";
            if(Btn("Tab    "+swap,cx-166,y+445,332,true,49)){WildClick(8);return;}
            WOneLine(initial?"可来回翻看，按 1 / 2 / 3 取一张":"每局可借一次，翻看不消耗",cx-300,y+551,600,32,17,wSilver);
        }else T("点击卡片或按数字键选择",cx-312,y+461,624,35,19,wSilver);
        if(!initial){
            bool over=Hot(cx-108,y+502,216,39);
            T("Esc    稍后选择",cx-108,y+502,216,39,18,over?wWhite:wSoft);
            if(Tap(over))WildClick(3);
        }
        WModalClock();
    }
    void WModalClock()
    {
        if(InCourt)return;
        string phase=wDays[Clamp(wild.phase,0,5)];
        T(phase+"    "+WTime(wild.left>0?wild.left:wild.elapsed),W-336,18,297,40,19,wSilver,2);
    }
    bool WTab(string label,float x,float y,float width,bool on)=>
        RuneButton(label,x,y,width,46,on,true,19);
    void WCharacter()
    {
        float sx=cx-720,sy=cy-425;
        if(!JournalFrame(sx,sy))return;
        float x=cx-562,y=cy-271;
        Etch(x-35,y-30,1194,627,RelicLine,.83f);
        if(wildPage==2)WStatsPage(x,y);
        else WTalents(x,y);
        JournalFoot(sx,sy);
    }
    static readonly int[] wStatRows={1,2,3,4,12,6,7,8,5,9,10};
    string WMoveDetail(int slot)
    {
        float speed=1+BonusSpeed()*.01f;
        if(slot==0){
            if(role==0&&Has("J01"))return $"连斩间隔  {P("J01")/speed:0.##} / {P("J01",1)/speed:0.##} 秒";
            if(role==0&&Has("J04"))return $"第 {N("J04")} 刀跳劈   ·   {basicForm.power:0.#}% 攻击力";
            if(role==0&&Has("J03"))return $"蓄力 {basicForm.wind/speed:0.##} 秒   ·   {basicForm.power:0.#}% 攻击力";
            if(role==1)return $"满蓄 {(Has("R03")?P("R03"):basicForm.wind)/speed:0.##} 秒   ·   射程 {BowRange(1):0.##} 米";
            if(role==2&&!h.unarmed&&Has("H03"))return $"满蓄 {P("H03")/speed:0.##} 秒   ·   范围 +{100*(P("H03",2)-1):0.#}%";
            return $"普攻间隔  {(role==2&&h.unarmed?.32f:1/basicForm.rate)/speed:0.##} 秒";
        }
        return slot==1?$"冷却  {WCastCD(S("CD")):0.##} 秒":"消耗  100 能量";
    }
    string WMoveBrief(int slot)
    {
        if(slot==0){
            if(role==0&&Has("J01"))return "按住普攻，交替挥刀连续斩击。";
            if(role==0&&Has("J04"))return "两次斩击后原地跳劈，重创前方敌人。";
            if(role==0&&Has("J03"))return "蓄力后横斩前方敌人。";
            if(role==2&&h.unarmed)return "空手交替出拳，移速提高 15%。";
            if(Has("H01"))return Has("H03")?"蓄力后挥锤，连续两次命中，不再击退。":"双重锤击，每段伤害为攻击力的 65%。";
            if(Has("H03"))return "长按普攻蓄力，提高伤害、范围与击退。";
            if(Has("H02"))return "击飞首个击杀的小怪，对沿途敌人造成伤害。";
            if(Has("H04"))return "普攻附加震地伤害，减速命中的敌人。";
            if(Has("R03"))return "蓄力射出爆炸箭，对命中位置造成范围伤害。";
            if(Has("R01"))return "扇形射出三箭，每箭造成原伤害的 80%。";
            if(Has("R05"))return "同时射出两箭，射程缩短。";
            if(Has("R02"))return "箭矢最多弹射三次，每次弹射伤害递减。";
            if(Has("R04"))return "箭矢贯穿敌人，穿透后伤害不衰减。";
        }
        if(slot==1&&Has("H06"))return "投掷飞锤，再次施放可飞身砸地。";
        if(slot==1&&Has("J22"))return "原地旋转，减伤 70% 并免疫击退。";
        if(slot==1&&Has("R17"))return "蓄力后释放增强箭雨，提升箭速与伤害。";
        return SkillBriefs[role][slot];
    }
    void WStatsPage(float x,float y)
    {
        ForgeText("当前属性",x,y-6,270,47,25,RelicText,1,2);
        DawnIcon(138,x,y+45,37);
        ForgeText("生命",x+56,y+46,144,36,19,RelicAsh,1,1);
        ForgeText(CeilToInt(Max(0,h.hp))+" / "+CeilToInt(h.max),x+159,y+46,258,36,20,RelicText,2);
        WGlassBar(x,y+89,416,6,h.hp/Max(1,h.max),wBlood,true);
        for(int i=0;i<wStatRows.Length;i++){
            int index=wStatRows[i];var stat=stats[index];
            float pos=y+110+i*40;
            if(i%2==0)Box(x-6,pos,428,38,A(RelicSteel,.065f));
            DawnIcon(138+(index==4?3:index),x+1,pos+1,35);
            string label=stat.id switch{
                "CR"=>"暴击率  普攻 / 技能","LS"=>"普攻吸血","AS"=>"普攻速度",
                "CD"=>"技能冷却缩减","MS"=>"移动速度",_=>stat.name
            };
            ForgeText(label,x+55,pos,210,36,18,RelicAsh,1,.7f);
            float raw=S(stat.id),value=WLiveStat(stat.id,raw);
            string amount=value.ToString("0.##")+stat.unit;
            bool boosted=levels[stat.id]>0||value>raw+.001f;
            if(stat.id=="CR"){
                float basic=WLiveStat("CR",raw,true);
                boosted|=basic>value;
                amount=basic.ToString("0.##")+"% / "+amount;
            }
            ForgeText(amount,x+243,pos,166,36,19,boosted?RelicLight:RelicText,2);
        }
        float a=x+482;
        Box(x+447,y+5,1,542,A(RelicBrass,.32f));
        ForgeText("招式",a,y-6,230,47,25,RelicText,1,2);
        ForgeText("能量   "+FloorToInt(spirit)+" / 100",a+380,y,264,37,18,RelicBrass,2);
        for(int j=0;j<4;j++){
            float row=y+48+j*72;
            var move=Gear.Row(j);
            RelicItem(move,a,row,59);
            ForgeText(move.name,a+74,row-2,270,32,21,RelicLight,1,1.3f);
            ForgeText(j<3?SkillKeys[j]:"空格",a+428,row-2,207,32,17,RelicAsh,2);
            string extra=DawnCoreMetric(move);
            float bonus=WBonus(j);
            if(bonus>0&&move.valid.Contains("d"))extra+=$"    ·    增伤 +{bonus:0.##}%";
            int lit=0;for(int p=4*j;p<4*j+4;p++)if(Gear.lit[p])lit++;
            if(lit>0)extra+="    ·    生效 "+lit+"/"+Gear.open[j]+" 格";
            ForgeText(extra,a+74,row+29,563,29,17,RelicAsh,1,.45f);
        }
        RuneLine(a,y+344,642,RelicBrass);
        ForgeText("锻体",a,y+353,238,41,23,RelicText,1,2);
        int free=Max(0,wh.level/3-wh.spent);
        ForgeText(free>0?"可用 "+free+" 点":"已用  "+wh.spent+" / 5",a+372,y+357,260,38,18,free>0?RelicLight:RelicAsh,2);
        for(int i=1;i<=5;i++){
            float pos=a+62+(i-1)*126;
            bool reached=wh.level>=i*3;
            var color=i<=wh.spent?RelicBrass:reached?RelicLight:RelicLine;
            if(i!=5)Box(pos+10,y+421,106,1.7f,wh.level>=(i+1)*3?RelicBrass:RelicLine);
            Diamond(pos,y+422,13,color);Diamond(pos,y+422,7,i<=wh.spent?RelicText:RelicInk);
            ForgeText("Lv. "+i*3,pos-45,y+436,90,27,17,reached?RelicBrass:RelicSteel);
        }
        string state=wh.level>=15?"满级":"经验  "+wh.xp+" / 100";
        ForgeText(state,a,y+488,230,40,18,RelicAsh,1);
        if(InCourt)ForgeText($"赏金  {Gear.earned} C    ·    已花  {Gear.paid} C",a+212,y+488,424,40,18,RelicBrass,2);
        else ForgeText($"G   饮药    {wh.pots} / {wh.maxPots}",a+212,y+488,424,40,18,RelicBrass,2);
    }
    readonly System.Collections.Generic.List<int> _wRewards=new();
    string WNeed(string condition)
    {
        if(condition=="无")return "";
        string label="";
        foreach(string id in condition.Split('/')){
            int k=IndexOfReward(id);
            if(k<0)continue;
            if(Has(id))return RewardName(k)+"  已有";
            label+=(label.Length>0?" / ":"")+RewardName(k);
        }
        return label;
    }
    void WTalents(float x,float y)
    {
        int ownedCount=0;foreach(int n in got)if(n<catalog.Length)ownedCount++;
        bool view=_wBook<100;
        if(WTab("本局获得   "+ownedCount,x,y-8,223,view)){_wBook=0;_wSkill=-1;view=true;}
        if(WTab("双重与传奇",x+242,y-8,191,!view)){_wBook=100;_wSkill=-1;view=false;}
        _wRewards.Clear();
        if(view){
            foreach(int n in got)if(n<catalog.Length)_wRewards.Add(n);
        }else{
            for(int pass=0;pass<3;pass++)for(int i=0;i<catalog.Length;i++){
                var e=catalog[i];
                if(e.type!="双重"&&e.type!="传奇")continue;
                if((Has(e.id)?0:Allowed(e)?1:2)==pass)_wRewards.Add(i);
            }
        }
        const int pageSize=12;
        int pages=Max(1,(_wRewards.Count+pageSize-1)/pageSize);
        int page=Clamp(_wBook%100,0,pages-1);
        if(pages>1){
            if(WTab("上一页",x+478,y-9,87,false)){page=(page+pages-1)%pages;_wSkill=-1;}
            T((page+1)+" / "+pages,x+562,y-10,83,47,17,wSilver);
            if(WTab("下一页",x+638,y-9,87,false)){page=(page+1)%pages;_wSkill=-1;}
        }
        _wBook=page+(view?0:100);
        int start=page*pageSize,end=Min(_wRewards.Count,start+pageSize);
        if(_wSkill<start||_wSkill>=end)_wSkill=start;
        int focus=_wSkill;
        for(int j=start;j<end;j++){
            int local=j-start;
            float left=x+(local%2)*365,top=y+64+local/2*79;
            bool hot=Hot(left,top,349,68);
            if(hot){focus=j;if(Tap(true))_wSkill=j;}
            int n=_wRewards[j];
            Color tone=WGiftTint(n);
            var item=n<catalog.Length?catalog[n]:null;
            bool locked=!view&&item!=null&&!Has(item.id)&&!Allowed(item);
            if(locked)tone=wSoft;
            Fade(left,top,349,68,A(RelicBrass,hot||j==_wSkill?.25f:.068f),A(RelicInk,.35f));
            if(hot||j==_wSkill)Box(left,top,2,68,tone);
            WSigil(new XY(left+38,top+34),22,n);
            ForgeText(RewardName(n),left+76,top+2,267,35,20,locked?RelicAsh:RelicText,1,1.1f);
            string subtitle=view?WCategory(n):Has(item.id)?"已获得":locked?item.type:"可获得";
            ForgeText(subtitle,left+76,top+35,268,28,16,tone,1);
        }
        float detail=x+754;
        Box(detail-19,y+5,1,538,A(wEdge,.42f));
        if(end<=start){
            ForgeImage("crest",x+302,y+143,116,127,.63f);
            ForgeText("尚未获得赐福",x,y+283,720,51,24,RelicText,0,2);
            ForgeText("前往神殿，击败守卫",x,y+337,720,39,18,RelicAsh,0,1);
            return;
        }
        int picked=_wRewards[focus];
        var r=picked<catalog.Length?catalog[picked]:null;
        WSigil(new XY(detail+188,y+72),54,picked);
        T(WCategory(picked),detail,y+145,376,32,18,WGiftTint(picked));
        ForgeText(RewardName(picked),detail,y+181,376,52,30,RelicText,0,2);
        CardText(WDescription(picked),detail+8,y+240,360,118);
        if(r!=null&&r.cooldown>0)T($"触发间隔  {r.cooldown:0.###} 秒",detail,y+361,376,26,17,wSoft);
        Ornament(detail+188,y+407,351,wEdge);
        if(r!=null&&r.needs!="无"){
            ForgeText(r.also!="无"?"每组各需一项":"任选一项",detail,y+423,376,30,17,RelicAsh);
            T(WNeed(r.needs),detail,y+456,376,38,16,Needs(r.needs)?wGlow:wWarm);
            if(r.also!="无")T(WNeed(r.also),detail,y+501,376,38,16,Needs(r.also)?wGlow:wWarm);
        }else{
            ForgeText("本局赐福    "+ownedCount,detail,y+451,376,41,19,RelicAsh);
        }
    }
}
