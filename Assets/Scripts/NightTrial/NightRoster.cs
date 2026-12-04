namespace NightTrial
{
    public enum NightRole { Hunter, Rogue, SmokeMage, Knight, Bard }
    public enum NightWeaponKind { Greatsword, Dagger, SmokeStaff, Blade, Instrument, PlainStaff }
    public enum NightElement { Neutral, Fire, Poison, Smoke }
    public enum NightOffhand { None, Buckler }

    internal static class NightRoster
    {
        internal const int Count = 5;
        internal const int WeaponCount = 6;
        internal const string TravelLuteName = "尤克里里";

        internal static bool IsStaff(NightWeaponKind kind) =>
            kind is NightWeaponKind.SmokeStaff or NightWeaponKind.PlainStaff;

        internal static string SkillName(NightRole role) => role switch
        {
            NightRole.Knight => "钩索",
            NightRole.Rogue => "影袭",
            NightRole.SmokeMage => "元素法阵",
            NightRole.Bard => "乐章强化",
            _ => "寻隙冲刺"
        };

        internal static string ArtName(NightRole role) => role switch
        {
            NightRole.Knight => "火焰爆轰",
            NightRole.Rogue => "跃空散刃",
            NightRole.SmokeMage => "元素召唤",
            NightRole.Bard => "围观演奏",
            _ => "猎阵"
        };

        internal static string Name(NightRole role) => role switch
        {
            NightRole.Rogue => "盗贼",
            NightRole.SmokeMage => "术士",
            NightRole.Knight => "骑士",
            NightRole.Bard => "吟游诗人",
            _ => "猎人"
        };

        internal static string WeaponName(NightWeaponKind kind) => kind switch
        {
            NightWeaponKind.Dagger => "藏锋匕首",
            NightWeaponKind.SmokeStaff => "引烟杖",
            NightWeaponKind.Blade => "猎行刀",
            NightWeaponKind.Instrument => TravelLuteName,
            NightWeaponKind.PlainStaff => "小法杖",
            _ => "铁脊刀"
        };

        internal static string WeaponType(NightWeaponKind kind) => kind switch
        {
            NightWeaponKind.Dagger => "匕首",
            NightWeaponKind.SmokeStaff or NightWeaponKind.PlainStaff => "法杖",
            NightWeaponKind.Blade => "刀",
            NightWeaponKind.Instrument => "乐器",
            _ => "大剑"
        };

        internal static NightWeaponKind StartingWeapon(NightRole role) => role switch
        {
            NightRole.Rogue => NightWeaponKind.Dagger,
            NightRole.SmokeMage => NightWeaponKind.PlainStaff,
            NightRole.Bard => NightWeaponKind.Instrument,
            NightRole.Hunter => NightWeaponKind.Blade,
            _ => NightWeaponKind.Greatsword
        };

    }
}
