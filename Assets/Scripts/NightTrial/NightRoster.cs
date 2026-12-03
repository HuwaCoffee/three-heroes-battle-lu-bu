namespace NightTrial
{
    public enum NightRole { Hunter, Rogue, SmokeMage }
    public enum NightWeaponKind { Greatsword, Dagger, SmokeStaff }

    internal static class NightRoster
    {
        internal const int Count = 3;

        internal static string Name(NightRole role) => role switch
        {
            NightRole.Rogue => "盗贼",
            NightRole.SmokeMage => "烟术师",
            _ => "巡灯猎手"
        };

        internal static string WeaponName(NightWeaponKind kind) => kind switch
        {
            NightWeaponKind.Dagger => "藏锋匕首",
            NightWeaponKind.SmokeStaff => "引烟杖",
            _ => "铁脊刀"
        };

        internal static string WeaponType(NightWeaponKind kind) => kind switch
        {
            NightWeaponKind.Dagger => "匕首",
            NightWeaponKind.SmokeStaff => "法杖",
            _ => "大剑"
        };

        internal static NightWeaponKind StartingWeapon(NightRole role) => role switch
        {
            NightRole.Rogue => NightWeaponKind.Dagger,
            NightRole.SmokeMage => NightWeaponKind.SmokeStaff,
            _ => NightWeaponKind.Greatsword
        };

    }
}
