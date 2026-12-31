using UnityEngine;

public partial class Ash
{
    // Presets and saved slots are always ordered Q1, Q2, E1, E2, R1, R2.
    // Keep the IDs stable. Zero is a deliberately empty socket.
    const int ElFire=1, ElRock=2, ElIce=3, ElCrystal=4, ElWind=5, ElLightning=6, ElPoison=7, ElAcid=8, ElShadow=9, ElBlood=10, ElLight=11, ElWater=12;
    static readonly string[] _elPlans={"封路","留人","换招","反击"};
    static readonly int[][] _elKits={
        new[]{0,0,ElFire,ElPoison,0,0}, new[]{ElIce,ElWater,ElWind,ElRock,ElFire,ElPoison},
        new[]{ElShadow,ElWater,ElLightning,ElCrystal,ElIce,ElRock}, new[]{ElBlood,ElIce,ElAcid,ElLight,ElLightning,ElPoison}
    };
    readonly int[][] _elSets=new int[3][];
    readonly int[] _elDraft=new int[6], _elBoundAt=new int[3];
    bool _elementTrial, _elementsActive, _elementPanel;
    int _elCursor=2;
    const string ElementKey="court.elements.v1.";
    bool ElementRoster=>mode==Mode.Roster&&oldTrial&&!_inRoom;
    bool ElementEditable=>!_inRoom&&!practice&&wild==null&&_overlay==Overlay.None&&
        (ElementRoster&&_forgeClassic||(_elementTrial&&finale<=0&&(mode==Mode.Fight||mode==Mode.Pause)));

    static int[] ReadElementSlots(string value)
    {
        var slots=new int[6];
        if(value==null||value.Length!=slots.Length)return slots;
        for(int i=0;i<slots.Length;i++){
            int n=value[i]-'A';
            if(n<0||n>ElWater||((i&1)==1&&n==slots[i-1]))continue;
            slots[i]=n;
        }
        return slots;
    }
    static string WriteElementSlots(int[] slots)
    {
        var data=new char[6];
        for(int i=0;i<6;i++)data[i]=(char)('A'+slots[i]);
        return new string(data);
    }
    int[] ElementSlots{
        get{
            if(_elSets[role]==null)
                _elSets[role]=ReadElementSlots(Application.isBatchMode?"":PlayerPrefs.GetString(ElementKey+role,""));
            return _elSets[role];
        }
    }
    int ElMask(int slot)
    {
        var slots=ElementSlots;
        return ((1<<slots[slot*2])|(1<<slots[slot*2+1]))&~1;
    }
    void ElemBeginTrial()
    {
        if(_inRoom||practice||wild!=null||!oldTrial||mode!=Mode.Fight)return;
        _elementTrial=true;
        _elementStats=new ElementStats();
        ElemNextWave();
    }
    void ElemLeave()
    {
        bool wasTrial=_elementTrial;
        _elementTrial=_elementsActive=_elementPanel=false;
        if(wasTrial)ElemResetEffects();
    }
    void ElemNextWave()
    {
        ElemResetEffects();
        _elArmorCD=_elFlowCD=0;
        System.Array.Clear(_elementCooldown,0,_elementCooldown.Length);
    }
    void ElemResetEffects()
    {
        // Never rebind a projectile already in flight, a spinning blade, or a returning hammer.
        for(int i=0;i<3;i++)_elBoundAt[i]=uses[i];
        _elBowReady=false;
        _elActions.Clear();
        _elMarks.Clear();
        _elFlow=_elWound=_elHurtEnd=_elCharge=_elShield=_elShieldEnd=0;
        _elementsActive=_elementTrial&&(ElMask(0)|ElMask(1)|ElMask(2))!=0;
    }
    void ElemOpen()
    {
        if(!ElementEditable)return;
        ElementSlots.CopyTo(_elDraft,0);
        _elCursor=2;
        _elementPanel=true;
        ElemReleaseInput();
    }
    void ElemReleaseInput()
    {
        pendingClick=null;
        _attackPressed=mouseAim=false;
        _menuLeftHeld=true;
    }
    void ElemClose(bool apply)
    {
        if(!_elementPanel)return;
        _elementPanel=false;
        ElemReleaseInput();
        if(!apply)return;
        var slots=ElementSlots;
        bool changed=false;
        for(int i=0;i<6;i+=2){
            int a=_elDraft[i],b=_elDraft[i+1];
            // Swapping two sockets on the same skill keeps the live effects and totals.
            if(!((a==slots[i]&&b==slots[i+1])||(b==slots[i]&&a==slots[i+1])))changed=true;
            slots[i]=a;slots[i+1]=b;
        }
        if(!Application.isBatchMode){
            PlayerPrefs.SetString(ElementKey+role,WriteElementSlots(slots));
            PlayerPrefs.Save();
        }
        if(changed&&_elementTrial){
            // Keep HP, skill cooldowns, energy, loot and enemy positions. Drop old timed effects.
            ElemResetEffects();
            _elementStats=new ElementStats();
            Tell(_elementsActive?"已应用新搭配，元素统计重新计数":"已卸下全部元素",2,1.25f);
        }
    }
    void ElemPreset(int i)
    {
        _elKits[i].CopyTo(_elDraft,0);
        _elCursor=2;
    }
    void ElemPut(int type)
    {
        int other=_elCursor^1;
        if(type!=0&&_elDraft[other]==type)_elDraft[other]=_elDraft[_elCursor];
        _elDraft[_elCursor]=type;
        if(type!=0&&_elDraft[other]==0)_elCursor=other;
    }
    static readonly Rect _elToggle=new(27,192,226,40);
    bool ElemInput()
    {
        if(!ElementEditable)return false;
        bool down=Input.GetMouseButtonDown(0);
        if(!_elementPanel){
            bool toggle=mode==Mode.Fight&&!clean&&down&&sc>0&&
                _elToggle.Contains(new Vector2(Input.mousePosition.x/sc,H-Input.mousePosition.y/sc));
            if(!toggle&&!Key(KeyCode.B))return false;
            ElemOpen();
            return true;
        }
        if(Key(KeyCode.Escape)){ElemClose(false);return true;}
        if(Key(KeyCode.B)||Key(KeyCode.Return)||Key(KeyCode.KeypadEnter)){ElemClose(true);return true;}
        if(Key(KeyCode.Tab))_elCursor=(_elCursor+1)%6;
        if(Key(KeyCode.LeftArrow)||Key(KeyCode.RightArrow))_elCursor^=1;
        if(Key(KeyCode.UpArrow))_elCursor=(_elCursor+4)%6;
        if(Key(KeyCode.DownArrow))_elCursor=(_elCursor+2)%6;
        if(Key(KeyCode.Delete)||Key(KeyCode.Backspace))ElemPut(0);
        for(int i=0;i<4;i++)if(Key(KeyCode.Alpha1+i))ElemPreset(i);
        if(down){pendingClick=mode;clickPosition=Input.mousePosition;}
        return true;
    }
}
