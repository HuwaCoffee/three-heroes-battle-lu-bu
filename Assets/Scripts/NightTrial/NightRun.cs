using System.Collections.Generic;
using System.Collections.ObjectModel;
using QFramework;

namespace NightTrial
{
    public enum NightPhase { Title, Fight, Rest, Lost, Won }
    public enum NightActionKind { None, Light1, Light2, Light3, Heavy, Slash, Dash, Skill, Art, Drink, Hurt, Parry, Grapple, GrapplePull, BlastCharge, BlastRecovery, GrappleLatch, BardConcert, RogueShadow, RogueBarrage, HunterRush, RoleCast, BowCharge, BowRelease, BowCancel }
    public enum NightEnemyMode { Intro, Seek, Telegraph, Recover, Stagger, Broken, Guard }
    public enum NightEnemyIntent { None, Sweep, Fan, Shockwave }
    public enum NightLootKind { Orb, Weapon, Medicine, Gate, Shrine, LostExperience, Supply, TreasureChest, StoneChest, SmithingStone, Anvil, Merchant, GaolSeal, Boon, Beacon, RestFlame }
    internal enum NightImpactKind { Light, Finisher, Heavy, Break }

    public sealed class NightTrialModel : AbstractModel
    {
        internal NightRun State { get; set; }
        protected override void OnInit() { }
        protected override void OnDeinit() => State = null;
    }

    public sealed class NightRun
    {
        public const int RoundCount = 4;
        public const int SlotCount = 6;
        public const int GroupSize = 3;
        public const int MaxMedicine = 2;
        public const int MaxFire = 2;
        public const int MaxEnergy = 100;

        public NightPhase Phase { get; internal set; }
        public int Level { get; internal set; } = 1;
        public int Round { get; internal set; } = 1;
        public int Experience { get; internal set; }
        public int Deaths { get; internal set; }
        public int MedicineCapacity { get; internal set; } = MaxMedicine;
        public int SmithingStones { get; internal set; }
        internal bool HasGaolKey;
        internal bool ShelterStoneBought;
        public int SettlementMarks { get; internal set; }
        internal bool HallCampaign;
        internal bool ReferenceWeaponsPreview;
        internal bool UsesReferenceBow => ReferenceWeaponsPreview && Role == NightRole.Rogue &&
            HeldWeapon.Kind == NightWeaponKind.Dagger;
        internal bool UsesReferenceMelee => ReferenceWeaponsPreview &&
            ((Role == NightRole.Knight && HeldWeapon.Kind == NightWeaponKind.Greatsword) ||
             (Role == NightRole.Hunter && HeldWeapon.Kind == NightWeaponKind.Blade));
        internal bool UsesReferenceWeapons => UsesReferenceBow || UsesReferenceMelee;
        internal bool SettlementRecorded;
        internal bool NightRevivalUsed;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        internal bool DebugUsed, DebugImmortal, DebugAim;
        internal int DebugSpeed = 1;
#endif
        public NightExpedition Expedition { get; internal set; }
        public NightBoonLoadout Boons { get; } = new();
        public bool BoonExpedition => Expedition?.UsesBoons == true;
        public int GodGauge { get; internal set; }
        public const int MaxGodGauge = 100;
        internal int LastGodCharge = -60;
        public IReadOnlyList<NightEnemy> Enemies { get; }
        public IReadOnlyList<NightEnemy> FieldEnemies { get; }
        internal List<NightEnemy> AttackTargets => Expedition?.Exploring == true ? DayEnemies : EncounterEnemies;
        public int Frame { get; internal set; }
        public NightRole Role { get; }
        public NightWeapon HeldWeapon => Slots[Held];
        public NightOffhand Offhand { get; internal set; }
        public bool LastStandUsed { get; internal set; }
        public NightPlayer Player { get; } = new();
        public NightEnemy Enemy { get; internal set; }
        public IReadOnlyList<NightWeapon> Slots { get; }
        public IReadOnlyList<NightTrait> Traits { get; }
        public IReadOnlyList<NightLoot> Loot { get; }
        public int Held { get; internal set; } = GroupSize;
        public bool Claimed { get; internal set; }
        public int BestDamage { get; internal set; }
        public int DamageTaken { get; internal set; }
        public int BulletCount => Bullets.Count;

        internal NightAttributes Attributes { get; }
        internal readonly NightRoleEffects RoleEffects = new();
        internal bool RosterEnabled { get; }
        internal readonly NightRandom Random;
        internal readonly NightWeapon[] Weapons = new NightWeapon[SlotCount];
        internal readonly List<NightTrait> BodyTraits = new();
        internal readonly List<NightLoot> Drops = new();
        internal readonly List<NightBullet> Bullets = new();
        internal readonly List<NightEnemy> EncounterEnemies = new();
        internal readonly List<NightEnemy> DayEnemies = new();
        internal readonly List<NightSmokeShot> SmokeShots = new();
        internal readonly int[] RememberedSlots = { -1, GroupSize };
        internal NightStats Stats;
        internal bool FirstPerfectUsed;
        internal bool FirstRefundUsed;
        internal bool FirstRestUsed;
        internal NightLoot Nearby;
        internal int NextId = 2;
        internal int Stop;
        internal int EnemyStop;

        internal NightRun(uint seed, NightPhase phase, NightTrialSettings settings, NightRole role, bool rosterEnabled,
            NightAttributes attributes, bool trialKit)
        {
            Random = new NightRandom(seed);
            Phase = phase;
            Role = role;
            Offhand = role == NightRole.Knight ? NightOffhand.Buckler : NightOffhand.None;
            Attributes = attributes.Copy();
            Enemies = EncounterEnemies.AsReadOnly();
            FieldEnemies = DayEnemies.AsReadOnly();
            RosterEnabled = rosterEnabled;
            var starter = rosterEnabled ? NightRoster.StartingWeapon(role) : NightWeaponKind.Greatsword;
            Weapons[Held] = new NightWeapon(1, NightTier.Gray, System.Array.Empty<NightWeaponAffix>(), starter);
            if (rosterEnabled && trialKit)
            {
                NightWeaponKind[] trialWeapons = { NightWeaponKind.Greatsword, NightWeaponKind.Dagger, NightWeaponKind.SmokeStaff };
                int slot = 0;
                foreach (NightWeaponKind kind in trialWeapons)
                {
                    if (kind == starter || ((role is NightRole.Hunter or NightRole.Bard) && kind == NightWeaponKind.SmokeStaff) ||
                        (role == NightRole.SmokeMage && kind == NightWeaponKind.Dagger))
                        continue;
                    Weapons[slot++] = new NightWeapon(NextId++, NightTier.Gray, System.Array.Empty<NightWeaponAffix>(), kind);
                }
                RememberedSlots[0] = 0;
            }
            Slots = new ReadOnlyCollection<NightWeapon>(Weapons);
            Traits = BodyTraits.AsReadOnly();
            Loot = Drops.AsReadOnly();
            Stats = NightStats.From(Weapons, Held, BodyTraits, settings, Attributes);
            Player.Hp = Stats.Hp;
            RefillResources();
        }

        internal void RefillResources()
        {
            Player.Fp = Attributes.MaxFp;
            Player.Stamina = Attributes.MaxStamina;
            Player.RegenDelay = Player.RegenFraction = 0;
            Player.StaminaWarning = Player.FpWarning = 0;
        }
    }

    public abstract class NightActor
    {
        public NightPoint Position { get; internal set; }
        public int Hp { get; internal set; }
        public double Facing { get; internal set; }

        internal int Flash;
        internal bool Moving;
    }

    public sealed class NightPlayer : NightActor
    {
        public int Energy { get; internal set; }
        public int Stamina { get; internal set; }
        public int Fp { get; internal set; }
        internal int RegenDelay, RegenFraction, StaminaWarning, FpWarning;
        public int Medicine { get; internal set; } = 1;
        public int Fire { get; internal set; }
        public int DashCooldown { get; internal set; }
        internal int BowDashUntil = -1;
        public int SkillCooldown { get; internal set; }
        public NightActionKind ActionKind => Action.Kind;
        public int ActionFrame => Action.Frame;
        public double? FlightHeight => Action.FlightHeight ?? Air.Height;

        internal NightActionState Action;
        internal NightAirMotion Air;
        internal int Immune;
        internal int SkillBuff;
        internal int LastEnergy = -1000;
        internal int LastPerfect = -1000;
        internal bool NextStaffReverse;

        internal NightPlayer()
        {
            Position = new NightPoint(-166, 56);
            Hp = 100;
        }
    }

    internal struct NightAirMotion
    {
        internal double? Height;
        internal double VerticalSpeed;
        internal NightPoint HorizontalVelocity;
        internal NightPoint? GrappleOrigin;
    }

    public sealed class NightEnemy : NightActor
    {
        public const int MaxHp = 360;
        public const int MaxPoise = 100;

        public int Poise { get; internal set; } = MaxPoise;
        public int HpLimit { get; internal set; } = MaxHp;
        public int PoiseLimit { get; internal set; } = MaxPoise;
        public bool IsMinion { get; internal set; }
        public string Name { get; internal set; } = "掌闸人";
        internal double DamageScale = 1;
        internal int BoonBurnFrames, BoonBurnDamage, BoonChill;
        internal int ExperienceReward;
        internal NightCamp Camp;
        internal NightPoint Home;
        internal bool Rewarded;
        internal bool UsesFan = true;
        internal int FanProjectiles = 5;
        internal bool IsFinalBoss;
        public bool IsElite { get; internal set; }
        internal int ShockwavePulses, PendingShockwaves, AttacksStarted, HitStop;
        internal bool GuardsFront => ShockwavePulses > 0 &&
            Mode is NightEnemyMode.Intro or NightEnemyMode.Seek or NightEnemyMode.Telegraph;
        internal bool Bracing => Mode == NightEnemyMode.Telegraph && Intent == NightEnemyIntent.Shockwave;
        internal double ShockwaveReach => IsElite ? 162 : IsFinalBoss ? 236 : 205;
        internal int Windup(NightTrialSettings settings) => Intent switch
        {
            NightEnemyIntent.Sweep => settings.SweepWindup,
            NightEnemyIntent.Shockwave => settings.ExpeditionShockwaveWindup,
            _ => settings.FanWindup
        };
        internal double SweepReach => IsMinion ? 96 : IsFinalBoss ? 172 : 155;
        internal int CurrentFanProjectiles => IsFinalBoss && Hp * 2 <= HpLimit ? FanProjectiles + 2 : FanProjectiles;
        public NightEnemyMode Mode { get; internal set; }
        public NightEnemyIntent Intent { get; internal set; }
        public int Frame { get; internal set; }
        public int Weakened { get; internal set; }
        public double GrappleWeight { get; internal set; } = 1;

        internal NightPoint Velocity;
        internal NightReaction Reaction;
        internal int StaggerLock;

        internal NightEnemy()
        {
            Position = new NightPoint(154, -45);
            Facing = System.Math.PI * .9;
            Hp = MaxHp;
        }
    }

    public sealed class NightLoot
    {
        public NightLootKind Kind { get; }
        public NightPoint Position { get; }
        public NightTier Tier { get; }
        public int ExperienceAmount { get; }
        public NightWeapon Weapon { get; }
        internal bool ShrineUsed;
        internal NightBoonReward BoonReward;
        internal int BeaconDay;
        internal bool ContainsGaolKey;
        public bool ChestOpened { get; internal set; }
        internal bool IsChest => Kind is NightLootKind.TreasureChest or NightLootKind.StoneChest;
        public IReadOnlyList<NightReward> Options { get; }

        internal NightLoot(NightLootKind kind, NightPoint position, NightTier tier = NightTier.Gray,
            NightWeapon weapon = null, NightReward[] options = null, int experienceAmount = 0)
        {
            Kind = kind;
            Position = position;
            Tier = tier;
            Weapon = weapon;
            ExperienceAmount = experienceAmount;
            Options = options == null ? System.Array.Empty<NightReward>() : System.Array.AsReadOnly(options);
        }
    }

    internal struct NightActionState
    {
        internal NightActionKind Kind;
        internal double Angle;
        internal int Frame;
        internal int Windup;
        internal int Duration;
        internal int DashGuard;
        internal bool Perfect;
        internal bool FollowUp;
        internal bool Hit;
        internal bool Fire;
        internal bool End;
        internal NightStats Stats;
        internal NightWeapon Weapon;
        internal NightPoint Start;
        internal NightPoint Target;
        internal double StartHeight;
        internal double RecoilScale;
        internal double TargetHeight;
        internal NightElement Element;
        internal bool HookEnemy;
        internal bool CanPullEnemy;
        internal int ParryContactFrame;
        internal bool ParriedMelee;
        internal bool StaffReverse;
        internal bool BowDash;
        internal bool ReferenceMelee;
        internal double GrappleShotProgress => System.Math.Clamp((double)(Frame - Windup) / System.Math.Max(1, Duration - Windup), 0, 1);
        internal double GrappleTravelProgress => GrappleProgressAt(Frame);
        internal NightPoint GrappleJumpVelocity
        {
            get
            {
                double progressStep = GrappleTravelProgress - GrappleProgressAt(Frame - 1);
                // 牵引末段减速时，借力起跳至少使用整段牵引的平均速度。
                if (Frame > Duration / 2)
                    progressStep = System.Math.Max(progressStep, 1d / Duration);
                return (Target - Start) * progressStep;
            }
        }

        private double GrappleProgressAt(int frame)
        {
            double t = System.Math.Clamp((double)frame / Duration, 0, 1);
            return t * t * (3 - 2 * t);
        }
        internal double? FlightHeight => Kind == NightActionKind.RogueBarrage
            ? StartHeight + 76 * System.Math.Sin(System.Math.PI * Frame / System.Math.Max(1, Duration))
            : Kind == NightActionKind.GrapplePull
            ? NightGeometry.GrappleFlightHeight(StartHeight, TargetHeight, GrappleTravelProgress) : null;
    }

    internal struct NightReaction
    {
        internal NightImpactKind Kind;
        internal double Angle;
        internal int Left;
        internal int Length;

        internal NightReaction(NightImpactKind kind, double angle, int length)
        {
            Kind = kind;
            Angle = angle;
            Left = Length = length;
        }
    }

    internal struct NightSmokeShot
    {
        internal const double LaunchHeight = 30;
        internal NightPoint Position;
        internal double Height;
        internal int Age;
        internal bool Hit;
        internal NightActionState Attack;
        internal NightAttackSpec Spec;
        internal NightSmokeSpec Smoke;

        internal double Progress => (double)Age / Smoke.Lifetime;
        internal double Drift => Progress * (1.6 - .6 * Progress);
        private double Spread => Progress * (2 - Progress);
        internal double Radius => Smoke.InitialRadius + (Smoke.FinalRadius - Smoke.InitialRadius) * Spread;
        internal double Density => 1 - (1 - Smoke.FinalDamage) * Spread;
        internal double Opacity => Density * (1 - Progress * Progress * Progress);

        internal NightPoint PuffCenter(int index)
        {
            double angle = Attack.Angle + index * 2.4 + Progress * (index % 2 == 0 ? 1.4 : -1.4);
            double offset = index == 0 ? 0 : Radius * (.36 + .12 * (index % 3));
            return Position + NightPoint.Unit(angle) * offset;
        }
    }

    internal struct NightBullet
    {
        internal const double LaunchHeight = 32.5;
        internal NightPoint Position;
        internal NightPoint Velocity;
        internal readonly double Height;
        internal readonly NightEnemy Source;
        internal int Ttl;
        internal bool Deflected;
        internal int DeflectDelay;

        internal NightBullet(NightPoint position, NightPoint velocity, double height, NightEnemy source = null)
        {
            Position = position;
            Velocity = velocity;
            Height = height;
            Source = source;
            Ttl = 155;
            Deflected = false;
            DeflectDelay = 0;
        }
    }
}
