using UnityEngine;

namespace NightTrial
{
    internal sealed class NightTrialPresentation : ScriptableObject
    {
        [SerializeField] private Texture2D backdrop;
        [SerializeField] private Texture2D vignette;
        [SerializeField] private Texture2D titleFade;
        [SerializeField] private Texture2D topFade;
        [SerializeField] private Texture2D bottomFade;
        [SerializeField] private Texture2D dialogFill;
        [SerializeField] private Texture2D playerHealth;
        [SerializeField] private Texture2D bossHealth;
        [SerializeField] private Texture2D brandIcon;
        [SerializeField] private Font fallbackFont;
        [SerializeField] private Texture2D greatswordIcon;
        [SerializeField] private Texture2D daggerIcon;
        [SerializeField] private Texture2D smokeStaffIcon;
        [SerializeField] private Texture2D bladeIcon;
        [SerializeField] private Texture2D plainStaffIcon;
        [SerializeField] private Texture2D instrumentIcon;
        [SerializeField, Tooltip("顺序与 NightSound 枚举一致。")] private AudioClip[] sounds;

        internal Texture2D Backdrop => backdrop;
        internal Texture2D Vignette => vignette;
        internal Texture2D TitleFade => titleFade;
        internal Texture2D TopFade => topFade;
        internal Texture2D BottomFade => bottomFade;
        internal Texture2D DialogFill => dialogFill;
        internal Texture2D PlayerHealth => playerHealth;
        internal Texture2D BossHealth => bossHealth;
        internal Texture2D BrandIcon => brandIcon;
        internal Texture2D WeaponIcon(NightWeaponKind kind) => kind switch
        {
            NightWeaponKind.Dagger => daggerIcon,
            NightWeaponKind.SmokeStaff => smokeStaffIcon,
            NightWeaponKind.Blade => bladeIcon,
            NightWeaponKind.PlainStaff => plainStaffIcon,
            NightWeaponKind.Instrument => instrumentIcon,
            _ => greatswordIcon
        };
        internal Font FallbackFont => fallbackFont;
        internal AudioClip Sound(NightSound sound) => sounds[(int)sound];

        internal bool IsReady => backdrop && vignette && titleFade && topFade && bottomFade &&
                                 dialogFill && playerHealth && bossHealth && brandIcon && fallbackFont &&
                                 sounds != null && sounds.Length == System.Enum.GetValues(typeof(NightSound)).Length &&
                                 System.Array.TrueForAll(sounds, clip => clip != null);
    }
}
