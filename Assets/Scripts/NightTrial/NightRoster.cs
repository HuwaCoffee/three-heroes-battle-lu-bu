namespace NightTrial
{
    public enum NightRole { Hunter, Rogue, SmokeMage, Knight }
    public enum NightWeaponKind { Greatsword, Dagger, SmokeStaff }
    public enum NightOffhand { None, Buckler }

    internal static class NightRoster
    {
        internal const int Count = 4;
        internal const int WeaponCount = 3;
        internal static NightRole BaseRole(NightRole role) => role == NightRole.Knight ? NightRole.Hunter : role;

        internal static string Name(NightRole role) => role switch
        {
            NightRole.Rogue => "盗贼",
            NightRole.SmokeMage => "烟术师",
            NightRole.Knight => "骑士",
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
