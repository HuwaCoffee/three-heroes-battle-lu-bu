using System;
using UnityEngine;

namespace NightTrial
{
    public enum NightTarget { TideWarden, IronGatekeeper }

    internal readonly struct NightRelic
    {
        internal readonly string Name;
        internal readonly string Effect;
        internal readonly int RequiredMarks;
        internal readonly int Hp, Fp, Stamina, Medicine;

        internal NightRelic(string name, string effect, int marks, int hp = 0, int fp = 0, int stamina = 0, int medicine = 0) =>
            (Name, Effect, RequiredMarks, Hp, Fp, Stamina, Medicine) = (name, effect, marks, hp, fp, stamina, medicine);
    }

    [Serializable]
    internal sealed class NightHallProfile
    {
        internal const string SaveKey = "NightTrial.PilgrimHall.v1";
        public int role;
        public int target;
        public int marks;
        public int victories;
        public int[] equipped = { -1, -1, -1, -1, -1 };

        internal static readonly NightRelic[] Relics =
        {
            new("护心铜叶", "最大生命 +12", 0, hp: 12),
            new("清露瓶塞", "最大蓝量 +10", 0, fp: 10),
            new("行路绳结", "最大精力 +8", 2, stamina: 8),
            new("备用药匣", "初始药瓶 +1", 4, medicine: 1)
        };

        internal static NightHallProfile Load()
        {
            NightHallProfile profile = null;
            string saved = PlayerPrefs.GetString(SaveKey, "");
            if (saved.Length > 0)
            {
                try { profile = JsonUtility.FromJson<NightHallProfile>(saved); }
                catch (ArgumentException) { }
            }

            profile ??= new NightHallProfile();
            profile.role = Math.Clamp(profile.role, 0, NightRoster.Count - 1);
            profile.target = Math.Clamp(profile.target, 0, 1);
            profile.marks = Math.Max(0, profile.marks);
            profile.victories = Math.Max(0, profile.victories);
            if (profile.equipped == null || profile.equipped.Length != NightRoster.Count)
                profile.equipped = new[] { -1, -1, -1, -1, -1 };
            for (int i = 0; i < profile.equipped.Length; i++)
                if (!profile.CanEquip(profile.equipped[i]))
                    profile.equipped[i] = -1;
            return profile;
        }

        internal bool CanEquip(int index) => (uint)index < Relics.Length && marks >= Relics[index].RequiredMarks;

        internal void Save()
        {
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }

        internal static string TargetName(NightTarget target) =>
            target == NightTarget.IronGatekeeper ? "铁门掌闸人" : "暮潮守阙";
    }

    internal sealed class NightHallLaunch
    {
        internal const string HallScene = "NightCampHall";
        internal const string ExpeditionScene = "NightTrial3D";
        internal static NightHallLaunch Pending;
        internal readonly NightRole Role;
        internal readonly NightTarget Target;
        internal readonly NightRelic Relic;

        internal NightHallLaunch(NightHallProfile profile, NightRole? selectedRole = null)
        {
            Role = selectedRole ?? (NightRole)profile.role;
            Target = (NightTarget)profile.target;
            int selected = profile.equipped[(int)Role];
            if (profile.CanEquip(selected))
                Relic = NightHallProfile.Relics[selected];
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Pending = null;
    }
}
