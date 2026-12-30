using UnityEngine;

public partial class Ash
{
    // Local to the solo court. In the three vectors, X/Y/Z mean basic / special / ultimate.
    [System.Serializable]
    sealed class ElementTuning
    {
        [Header("普攻 / 特殊技 / 大招（X / Y / Z）")]
        public Vector3 radius = new(1.65f, 3.5f, 4.5f);
        public Vector3 damageScale = new(.42f, 1f, 1.32f);
        public Vector3 shieldPercent = new(5, 11, 15);
        [Min(0)] public float basicCooldown = .9f;

        [Header("火、岩、晶、影 · 时间为秒，伤害为攻击力百分比")]
        [Min(.1f)] public float burnSeconds = 3;
        [Min(.05f)] public float burnInterval = .5f;
        [Min(0)] public float burnDamage = 11;
        [Min(.1f)] public float quakeDelay = .95f;
        [Min(0)] public float quakeDamage = 78;
        [Min(.1f)] public float crystalSeconds = 5;
        [Min(0)] public float shatterDamage = 104;
        [Min(.1f)] public float shadowDelay = 1.5f;
        [Min(0)] public float shadowDamage = 104;

        [Header("冰、风、雷、毒、酸 · 距离为米")]
        [Min(.1f)] public float slowSeconds = 2.5f;
        [Range(0, 90)] public float slowPercent = 35;
        [Range(0, 90)] public float bossSlowPercent = 12;
        [Min(0)] public float pullMargin = 2;
        [Min(0)] public float basicPull = 1.15f;
        [Min(0)] public float skillPull = 2.55f;
        [Min(0)] public float lightningRadius = 1.7f;
        [Min(0)] public float lightningDamage = 30;
        [Min(.1f)] public float mistSeconds = 3.5f;
        [Min(.05f)] public float mistInterval = .2f;
        [Min(0)] public float entryDamage = 16;
        [Min(.1f)] public float weakenSeconds = 4;
        [Range(0, 90)] public float weakenPercent = 25;

        [Header("血、光、水 · 百分比按 0 到 100 填写")]
        [Min(.1f)] public float woundSeconds = 4;
        [Range(0, 100)] public float recoverPercent = 45;
        [Range(0, 100)] public float healCapPercent = 8;
        [Min(.1f)] public float shieldSeconds = 1.9f;
        [Min(0)] public float shieldCooldown = 3.5f;
        [Min(.1f)] public float chargeSeconds = 6;
        [Min(.1f)] public float sprintSeconds = 2.2f;
        [Min(0)] public float sprintCooldown = 3.5f;
        [Range(0, 100)] public float sprintPercent = 30;
    }

    [Header("单人铸庭试炼 · 元素配装")]
    [SerializeField] private ElementTuning _elements = new();
}
