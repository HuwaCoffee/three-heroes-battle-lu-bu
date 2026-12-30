using UnityEngine;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
public partial class Ash {
    static readonly string[] _elementKeys={"普攻","E","R"};
    static readonly string[] _elementNames={"空","火","岩","冰","晶","风","雷","毒","酸","影","血","光","水"};
    static readonly string[] _elementVerbs={"未装配","点燃","余震","减速","换招击碎","牵引","扩圈","留场","削弱","离手追击","夺回生命","护盾","疾行"};
    static readonly string[] _elementSchools={"火神殿","冰神殿","雷神殿","毒神殿","战神殿","守护神殿"};
    static readonly string[] _elementRules={
       "每刀首次命中定点，整刀共用一次效果。","首转定点，后续转到新敌人也能上状态。","第一斩定点，每个被斩目标各上一次状态。",
       "同一轮齐射共用首个命中点。","整扇箭雨共用首次落点，命中不同敌人可分别上状态。","台上首支命中的箭释放大招元素。光和水留到离台。",
       "首击定点，第二段不重复触发。","前两次横扫不铺场，最后一次砸地才释放。","只在落地砸击时释放，治疗不触发元素。"};
    static readonly Color[] _elementColors={
        Ink(0x8a9ca3),Ink(0xff8556),Ink(0xf5b96f),Ink(0x63c9ff),Ink(0xa6a3ff),
        Ink(0x87e8c2),Ink(0xffdc6b),Ink(0xc092ff),Ink(0xc3df63),Ink(0xdf9bff),
        Ink(0xff797e),Ink(0xffedac),Ink(0x57e1ea)};
    string ElInfo(int id){
        var t=_elements;
        switch(id){
            case ElFire:return $"每 {t.burnInterval:0.##} 秒灼烧一次，持续 {t.burnSeconds:0.##} 秒。重复点燃刷新时间。";
            case ElRock:return $"落点在 {t.quakeDelay:0.##} 秒后震击一次。先把敌人留在圈内。";
            case ElIce:return $"降低 {t.slowPercent:0.#}% 移速，持续 {t.slowSeconds:0.##} 秒。首领减速 {t.bossSlowPercent:0.#}%。";
            case ElCrystal:return $"结晶保留 {t.crystalSeconds:0.##} 秒。用另一招直接击中同一目标即可击碎。";
            case ElWind:return "将外围敌人向落点拉一次。精英位移减半，首领免疫。";
            case ElLightning:return $"元素范围扩大 {t.lightningRadius:0.##} 米，放电一次。原招射程不变。";
            case ElPoison:return $"留下 {t.mistSeconds:0.##} 秒毒雾。每个敌人首次入雾受伤，后来者也会沾上搭配的状态。";
            case ElAcid:return $"敌人直接攻击的伤害降低 {t.weakenPercent:0.#}%，持续 {t.weakenSeconds:0.##} 秒。对首领减半。";
            case ElShadow:return $"停打该敌人 {t.shadowDelay:0.##} 秒，影子补一击。换目标或躲招都能触发。";
            case ElBlood:return $"受伤后 {t.woundSeconds:0.##} 秒内命中，取回上次损失的 {t.recoverPercent:0.#}%，最多回复生命上限的 {t.healCapPercent:0.#}%。";
            case ElLight:return $"生成独立光盾，持续 {t.shieldSeconds:0.##} 秒。各招共用 {t.shieldCooldown:0.##} 秒冷却。";
            case ElWater:return $"{t.chargeSeconds:0.##} 秒内迈步，移速提高 {t.sprintPercent:0.#}%，持续 {t.sprintSeconds:0.##} 秒。";
            default:return "选择左侧空槽，点右侧元素装入。每招最多两个不同元素，先后顺序不影响效果。";
        }
    }
    string ElPair(int a,int b){
        if(a==0)return ElInfo(b);
        if(b==0)return ElInfo(a);
        int pair=(1<<a)|(1<<b);
        bool HasPair(int one,int two)=>pair==((1<<one)|(1<<two));
        if(HasPair(ElFire,ElPoison))return $"雾里持续点燃，后来进圈也会着火。离开后再烧约 {_elements.burnSeconds:0.##} 秒。";
        if(HasPair(ElWind,ElPoison))return "拉近外围敌人，之后新进雾的敌人也会被拉一次。";
        if(HasPair(ElCrystal,ElPoison))return "后来进雾的敌人也会结晶，换招击碎。同一片雾不会重复挂晶。";
        if(HasPair(ElIce,ElPoison))return "雾里持续减速，敌人出圈后还会慢一会儿。";
        if(HasPair(ElAcid,ElPoison))return "雾内持续削弱，离开后仍会暂时降低攻击伤害。";
        if(HasPair(ElRock,ElIce))return "先减速，再让原地的余震击中敌人。";
        if(HasPair(ElLightning,ElPoison))return "扩大毒雾覆盖。放电只发生一次。";
        if(HasPair(ElWind,ElRock))return "把周围的敌人拉进落点，接一次余震。";
        if(HasPair(ElShadow,ElCrystal))return "换目标让影子补刀，再换招回来碎晶。";
        if(HasPair(ElLightning,ElCrystal))return "放电范围内的敌人也会结晶，换一招打中即可击碎。";
        return _elementNames[a]+" · "+_elementVerbs[a]+"    ＋    "+_elementNames[b]+" · "+_elementVerbs[b]+"。移到元素上查看具体效果。";
    }
    string ElSkill(int slot)=>_elementTrial&&role==2&&slot==1&&Has("H06")?"飞星神锤":
        _elementTrial&&slot==0?basicForm.name:SkillName(role,slot);
    string ElRule(int slot){
        if(slot==0)return _elementRules[role*3]+$"元素间隔 {_elements.basicCooldown:0.##} 秒。";
        if(_elementTrial&&role==2&&slot==1&&Has("H06"))return "飞锤落地时释放一次。去程、回程和飞身拾锤不再铺场。";
        if((role==0||role==2)&&slot==2)return _elementRules[role*3+slot]+"光、水在收招后生效。";
        if(role==2&&slot==1&&(_elDraft[2]==ElWind||_elDraft[3]==ElWind))return "首轮横扫先牵引，最后砸地释放其他元素。";
        return _elementRules[role*3+slot];
    }
    bool ElemRoster(float x,float y,float width){
        int count=0;
        foreach(int n in ElementSlots)if(n!=0)count++;
        if(Btn("元素配装   B",x,y,216,false,56)){ElemOpen();return true;}
        T(count==0?"未装配   ·   可选":"已装备  "+count+" / 6",x+232,y,width-232,56,19,count==0?fog:gold,1);
        return false;
    }
    bool ElButton(string word,float left,float top,float width,float height,bool selected,Color tint,int size=20){
        bool hot=Hot(left,top,width,height);
        Box(left,top,width,height,selected?A(tint,.20f):hot?Ink(0x423b30):Ink(0x292620));
        if(selected){Frame(left,top,width,height,A(tint,.9f),1.25f);Box(left,top,3,height,tint);}
        T(word,left,top,width,height,size,selected?tint:ivory,0,true);
        return Tap(hot);
    }
    void ElemSelect(){
        Box(0,0,W,H,A(Ink(0x090908),.92f));
        float x=cx-629,y=cy-377;
        Color dim=Ink(0xbfb2a2),metal=Ink(0x554633),slab=Ink(0x242322);
        Box(x,y,1258,754,Ink(0x141416));Frame(x,y,1258,754,A(brass,.76f));
        Fade(x,y,1258,91,Ink(0x38291d),Ink(0x141416),true);
        T("元素配装",x+35,y+13,221,61,38,ivory,1,true);
        T("单人铸庭试炼    /    "+Titles[role],x+257,y+21,516,48,21,ochre,1,true);
        T(_elementTrial?"战斗已暂停，换装后重新计数":"全部可选，按英雄保存在本机",x+638,y+22,403,46,18,gold,2);
        if(Soft("取消   Esc",x+1070,y+22,151,44)){ElemClose(false);return;}
        Box(x+34,y+86,1190,1,metal);
        T("招式",x+38,y+106,96,48,23,ivory,1,true);
        T("每招两格    ·    顺序不限",x+129,y+106,293,48,18,fog,2);
        int focusType=-1;
        for(int j=0;j<3;j++){
            bool selected=_elCursor/2==j;
            float a=x+34,b=y+172+132*j;
            Box(a,b,397,117,slab);
            if(selected)Box(a,b,3,117,gold);
            T(_elementKeys[j],a+17,b+5,62,40,17,selected?gold:dim,1,true);
            T(ElSkill(j),a+79,b+5,219,40,22,ivory,1,true);
            for(int i=0;i<2;i++){
                int idx=j*2+i,kind=_elDraft[idx];
                float l=a+15+189*i;
                bool on=_elCursor==idx;
                if(Hot(l,b+50,177,51))focusType=kind;
                string label=kind==0?"＋   空槽":_elementNames[kind]+"   "+_elementVerbs[kind];
                if(ElButton(label,l,b+50,177,51,on,kind==0?gold:_elementColors[kind],kind==0?18:19))_elCursor=idx;
                if(kind!=0&&!on)Box(l,b+98,177,3,A(_elementColors[kind],.78f));
            }
        }
        int skill=_elCursor/2;
        T(ElRule(skill),x+38,y+566,392,66,18,ochre,1);
        Box(x+460,y+108,1,516,metal);
        T("装给  "+ElSkill(skill)+"  ·  第"+(_elCursor%2+1)+"格",x+488,y+103,409,49,24,gold,1,true);
        if(Soft("卸下此格",x+939,y+107,129,43))ElemPut(0);
        if(Soft("清空全部",x+1085,y+107,133,43)){System.Array.Clear(_elDraft,0,6);_elCursor=2;}
        int picked=_elDraft[_elCursor];
        for(int j=0;j<6;j++){
            float b=y+166+j*66;
            T(_elementSchools[j],x+488,b,118,53,19,fog,1);
            for(int i=0;i<2;i++){
                int id=1+j*2+i;
                float a=x+605+i*312;
                bool hot=Hot(a,b,300,53),sel=picked==id,pair=_elDraft[_elCursor^1]==id;
                var c=_elementColors[id];
                if(hot)focusType=id;
                Box(a,b,300,53,sel?A(c,.18f):hot?Ink(0x3b3430):slab);
                if(sel||hot||pair)Frame(a,b,300,53,A(c,sel?.95f:pair?.65f:.48f),sel?1.6f:1f);
                Pin(a+24,b+26,7,c);
                T(_elementNames[id],a+46,b-1,53,53,26,c,1,true);
                T(_elementVerbs[id],a+99,b,133,53,21,ivory,1);
                if(sel||pair)T(sel?"此格":"同招",a+232,b,55,53,16,c);
                if(Tap(hot))ElemPut(id);
            }
        }
        int one=_elDraft[skill*2],two=_elDraft[skill*2+1];
        string note=focusType>0?ElInfo(focusType):ElPair(one,two);
        string heading=focusType>0?_elementNames[focusType]:one*two>0?"组合":"说明";
        T(heading,x+489,y+562,57,69,21,focusType>0?_elementColors[focusType]:ochre,1,true);
        T(note,x+551,y+560,664,73,19,ivory,1);
        Box(x+34,y+642,1190,1,metal);
        T("快捷搭配",x+35,y+660,114,61,19,fog,1,true);
        for(int i=0;i<4;i++)if(ElButton((i+1)+"   "+_elPlans[i],x+150+144*i,y+666,131,52,false,gold,20))ElemPreset(i);
        T("Tab  切换槽位",x+741,y+669,161,46,17,fog);
        if(Plaque("应用    Enter",x+915,y+661,307,true,60))ElemClose(true);
    }
    string ElStat(int id){
        var d=_elementStats;
        switch(id){
            case ElFire:return "灼烧 "+d.damage[ElFire];
            case ElRock:return "震击 "+d.shock;
            case ElIce:return "减速 "+d.freeze+" 次";
            case ElCrystal:return "碎晶 "+d.shatter+" 次";
            case ElWind:return "牵引 "+d.pull+" 次";
            case ElLightning:return "放电命中 "+d.bolt;
            case ElPoison:return "入雾 "+d.enter;
            case ElAcid:return "减伤 "+d.reduced+" 次";
            case ElShadow:return "影袭 "+d.turn+" 次";
            case ElBlood:return "实回 "+d.gained.ToString("0.#");
            case ElLight:return "吸收 "+d.absorbed.ToString("0.#");
            case ElWater:return "疾行 "+d.runTime.ToString("0.0")+" 秒";
            default:return "";
        }
    }
    void ElemHUD(){
        var r=_elToggle;
        bool hot=Hot(r.x,r.y,r.width,r.height);
        Color c=hot?gold:_elementsActive?jade:brass;
        Fade(r.x,r.y,r.width,r.height,A(shadow,.91f),A(shadow,.59f));
        Box(r.x,r.y,2,r.height,c);
        T("元素配装",r.x+15,r.y,118,r.height,19,c,1,true);
        Cap("B",r.x+175,r.y+7,35,_elementsActive||hot);
        if(Tap(hot)){ElemOpen();return;}
        if(!_elementsActive)return;
        float x=r.x,y=r.y+r.height+2;
        int shown=0;
        bool shared=false;
        for(int j=0;j<3;j++){
            if(ElMask(j)==0)continue;
            Fade(x,y,309,32,A(shadow,.86f),A(shadow,.25f));
            T(_elementKeys[j],x+12,y,50,32,16,ochre,1,true);
            for(int i=0;i<2;i++){
                int kind=ElementSlots[2*j+i];
                if(kind==0)continue;
                bool repeated=(shown&(1<<kind))!=0;
                shared|=repeated;
                shown|=1<<kind;
                T(repeated?_elementNames[kind]+" · 同上":ElStat(kind),x+64+123*i,y,122,32,16,_elementColors[kind],1);
            }
            y+=33;
        }
        string hint="元素伤害    "+_elementStats.total+(shared?"    ·    同元素合计":"");
        if(_elCharge>timer)hint="疾行已备    移动时加速";
        if(_elFlow>timer)hint="疾行    "+(_elFlow-timer).ToString("0.0")+" 秒";
        if(_elShieldEnd>timer&&_elShield>0)hint="光盾    "+_elShield.ToString("0.#")+"     剩余 "+(_elShieldEnd-timer).ToString("0.0")+" 秒";
        if(System.Array.IndexOf(ElementSlots,ElBlood)>=0&&_elWound>0&&_elHurtEnd>timer)hint="回击夺血    "+(_elHurtEnd-timer).ToString("0.0")+" 秒";
        int crystals=0,shadows=0;float need=_elements.shadowDelay;int slotMask=0;
        foreach(var foe in mob){
            if(!Live(foe)||!_elMarks.TryGetValue(foe,out var m))continue;
            if(m.crystal>timer){crystals++;slotMask|=1<<m.crSlot;}
            if(m.shade>timer){shadows++;need=Min(need,m.shade-timer);}
        }
        if(shadows>0)hint="暂停追打    "+need.ToString("0.0")+" 秒后影袭";
        if(crystals>0)hint="结晶 "+crystals+" 人    "+(slotMask==1?"改用 E 或 R":slotMask==2?"改用普攻或 R":slotMask==4?"改用普攻或 E":"切换招式击碎");
        Fade(x,y,310,32,A(shadow,.84f),A(shadow,.3f));
        T(hint,x+12,y,296,32,16,jade,1);
    }
    void ElemReport(bool pause){
        if(pause){
            if(Btn("元素配装    B",cx-398,cy+232,227,false,44))ElemOpen();
            if(_elementsActive)T("当前搭配伤害   "+_elementStats.total,cx+153,cy+232,246,44,19,jade);
        }else if(_elementsActive){
            Mid($"当前搭配    ·    元素伤害 {_elementStats.total}     光盾吸收 {_elementStats.absorbed:0.#}     夺回生命 {_elementStats.gained:0.#}     后入雾 {_elementStats.late} 次",cy+213,18,jade);
        }
    }
    void ElemWorld(){
        foreach(var a in _elActions){
            if(!a.ready)continue;
            V spot=a.at+Y*.085f;
            if(a.mist){
                float left=Clamp01((a.until-timer)*3);
                var hue=a.Has(ElFire)?_elementColors[ElFire]:a.Has(ElIce)?_elementColors[ElIce]:a.Has(ElWind)?_elementColors[ElWind]:a.Has(ElAcid)?_elementColors[ElAcid]:_elementColors[ElPoison];
                glow.Disc(spot,a.rad,A(hue,left*.21f),true);
                glow.Halo(spot,a.rad,.064f,A(hue,.90f*left),0,PI*2,72);
                glow.Halo(spot,a.rad-.11f,.035f,A(_elementColors[ElPoison],.62f*left),0,PI*2*Clamp01((a.until-timer)/_elements.mistSeconds),62);
                for(int j=0;j<16;j++){
                    float u=Repeat(j*.479f+timer*.82f,1);
                    float alpha=Sin(u*PI);
                    float step=(.26f+.68f*Repeat(j*.734f,1))*(a.Has(ElWind)?1-u*.53f:1);
                    V p=spot+Dir(j*2.4f+.09f*timer)*(a.rad*step)+Y*(u*.29f);
                    if(a.Has(ElFire))glow.Fire(p,p+Y*(.31f+alpha*.29f),.27f,A(hue,left*alpha*.88f),u);
                    else glow.Disc(p,.12f,A(hue,left*alpha*.9f));
                }
            }
            if(a.Has(ElRock)&&!a.rocked){
                float k=Clamp01((timer-a.when)/_elements.quakeDelay);
                glow.Halo(spot,a.rad,.058f,A(_elementColors[ElRock],.72f));
                glow.Halo(spot,Max(.09f,a.rad*(1-k)),.08f,A(_elementColors[ElRock],.9f));
                for(int i=0;i<7;i++)Stone(spot+Dir(i*2*PI/7)*a.rad*.83f+Y*(.24f+.28f*k),.13f,2*i+timer*3);
            }
        }
        foreach(var u in mob){
            if(!Live(u)||!_elMarks.TryGetValue(u,out var m))continue;
            V at=u.p+Y*.12f;
            if(m.burn>timer)glow.Fire(at+X*.27f,at+X*.33f+Y*.92f,.32f,A(_elementColors[ElFire],.9f),timer*.76f);
            if(m.frost>timer)glow.Halo(at,u.size*.72f,.085f,A(_elementColors[ElIce],.9f));
            if(m.weaken>timer)for(int i=0;i<3;i++){
                V p=at+Dir(i*2*PI/3+timer)*u.size*.64f;
                glow.Beam(p+Y*.64f,p+Y*.16f,.075f,_elementColors[ElAcid],.12f);
            }
            V q=u.p+Y*(u.size*1.65f+.4f);
            if(m.crystal>timer){
                var c=_elementColors[ElCrystal];
                for(int i=-1;i<=1;i+=2){
                    glow.Beam(q+Y*.3f,q+X*.2f*i,.062f,c);
                    glow.Beam(q+X*.2f*i,q-Y*.3f,.062f,c);
                }
                glow.Disc(q,.15f,A(c,.72f));
            }
            if(m.shade>timer){
                float k=Clamp01(1-(m.shade-timer)/_elements.shadowDelay);
                glow.Halo(at+Y*.04f,u.size*.87f,.08f,A(_elementColors[ElShadow],.92f),timer*2,PI*2*k,44);
                glow.Disc(at+Dir(timer*2)*u.size*.87f,.18f,_elementColors[ElShadow]);
            }
        }
        if(_elFlow>timer&&h.run>.2f)for(int i=-1;i<=1;i+=2){
            V p=h.p+Y*.2f+Turn(h.d,90)*(.21f*i);
            glow.Beam(p,p-h.d*.97f,.083f,_elementColors[ElWater],.18f);
        }
    }
}
