using UnityEngine;

namespace NightTrial.World3D
{
    internal struct NightPilgrimPose
    {
        internal Vector3 Hips, ChestAngles, RightHand, LeftHand, RightFoot, LeftFoot, OffhandAngles;
        internal float BladeYaw, BladePitch, BladeRoll, RightBootAngle, LeftBootAngle;

        internal static NightPilgrimPose Blend(NightPilgrimPose from, NightPilgrimPose to, float progress)
        {
            return new NightPilgrimPose
            {
                Hips = Vector3.Lerp(from.Hips, to.Hips, progress),
                ChestAngles = Vector3.Lerp(from.ChestAngles, to.ChestAngles, progress),
                RightHand = Vector3.Lerp(from.RightHand, to.RightHand, progress),
                LeftHand = Vector3.Lerp(from.LeftHand, to.LeftHand, progress),
                OffhandAngles = Vector3.Lerp(from.OffhandAngles, to.OffhandAngles, progress),
                RightFoot = Vector3.Lerp(from.RightFoot, to.RightFoot, progress),
                LeftFoot = Vector3.Lerp(from.LeftFoot, to.LeftFoot, progress),
                BladeYaw = Mathf.Lerp(from.BladeYaw, to.BladeYaw, progress),
                BladePitch = Mathf.Lerp(from.BladePitch, to.BladePitch, progress),
                BladeRoll = Mathf.Lerp(from.BladeRoll, to.BladeRoll, progress),
                RightBootAngle = Mathf.Lerp(from.RightBootAngle, to.RightBootAngle, progress),
                LeftBootAngle = Mathf.Lerp(from.LeftBootAngle, to.LeftBootAngle, progress)
            };
        }
    }

    internal sealed class NightPilgrimMotion
    {
        private const float Tau = 2f * Mathf.PI;

        private static readonly NightPilgrimPose Ready = new()
        {
            Hips = new Vector3(0f, .91f, 0f),
            RightHand = new Vector3(.38f, 1.01f, .17f),
            LeftHand = new Vector3(-.34f, 1.11f, .20f),
            RightFoot = new Vector3(.172f, .147f, -.10f),
            LeftFoot = new Vector3(-.167f, .147f, .13f),
            BladeYaw = 26f,
            BladePitch = -29f,
            BladeRoll = -17f
        };

        // Weapon paths cross the forward axis on the first active frame of each attack.
        private static readonly AttackMotion FirstCut = new(
            Key(0f, .90f, -.09f, new(4f, 45f, -8f), new(.52f, 1.22f, -.10f), 104f, 13f, -33f, -.08f, .26f),
            Key(.02f, .86f, .10f, new(12f, 3f, -5f), new(.29f, 1.26f, .57f), 8f, 5f, 8f, .33f, -.14f),
            Key(-.09f, .88f, .09f, new(9f, -37f, 13f), new(-.15f, 1.29f, .43f), -111f, -12f, 37f, .26f, -.17f));

        private static readonly AttackMotion ReturnCut = new(
            Key(-.09f, .88f, -.04f, new(7f, -47f, 12f), new(-.16f, 1.20f, .30f), -110f, -13f, 38f, .23f, -.24f),
            Key(-.03f, .88f, .13f, new(10f, -7f, 5f), new(.16f, 1.25f, .57f), -7f, 11f, -12f, -.14f, .36f),
            Key(.10f, .88f, .05f, new(9f, 41f, -11f), new(.63f, 1.22f, .32f), 109f, 19f, -46f, -.21f, .30f));

        private static readonly AttackMotion RisingCut = new(
            Key(.10f, .73f, -.10f, new(23f, 32f, -13f), new(.51f, .76f, -.04f), 79f, -25f, -43f, -.25f, .25f),
            Key(.03f, .91f, .16f, new(7f, -3f, 7f), new(.37f, 1.54f, .50f), 1f, 31f, 20f, .38f, -.27f),
            Key(-.085f, .97f, .07f, new(-9f, -27f, 12f), new(.03f, 1.77f, .38f), -62f, 76f, 37f, .29f, -.23f));

        private static readonly AttackMotion HeavyCut = new(
            Key(.035f, .88f, -.085f, new(-16f, 12f, -7f), new(.25f, 1.87f, -.04f), 174f, 60f, 17f, .17f, -.29f, true),
            Key(.025f, .75f, .19f, new(29f, 2f, 1f), new(.12f, 1.00f, .65f), 1f, -9f, 10f, .46f, -.34f, true),
            Key(.02f, .66f, .10f, new(35f, -9f, 4f), new(.11f, .68f, .55f), -15f, -20f, 8f, .41f, -.36f, true));

        private static readonly AttackMotion DashCut = new(
            Key(.06f, .66f, .19f, new(35f, 30f, -14f), new(.52f, .82f, -.07f), 112f, -11f, -15f, .31f, -.40f),
            Key(.035f, .71f, .25f, new(31f, 1f, -6f), new(.26f, .93f, .69f), 3f, 2f, 13f, .52f, -.45f),
            Key(-.09f, .64f, .17f, new(25f, -43f, 12f), new(-.16f, .89f, .44f), -104f, 3f, 26f, .43f, -.42f));

        private static readonly NightPilgrimPose Dash = Key(.04f, .68f, .18f, new(41f, 16f, -13f),
            new(.43f, .88f, -.12f), 83f, -20f, -18f, .32f, -.40f);
        private static readonly NightPilgrimPose Recoil = Key(-.07f, .72f, -.10f, new(-23f, -14f, 19f),
            new(.47f, 1.12f, -.055f), 60f, -36f, 26f, .25f, -.35f);
        private static readonly NightPilgrimPose Cast = Key(.02f, .79f, .09f, new(15f, -23f, 3f),
            new(.42f, 1.34f, .39f), 28f, 31f, -10f, .26f, -.20f);

        private static readonly NightPilgrimPose DaggerReady = Key(.04f, .77f, .07f, new(19f, 23f, -8f),
            new(.42f, .91f, .12f), 122f, -14f, 29f, -.16f, .23f);
        private static readonly NightPilgrimPose StaffReady = Key(0f, .93f, -.055f, new(1f, -19f, 3f),
            new(.42f, 1.06f, .12f), 26f, 75f, 9f, -.12f, .19f);

        private static readonly AttackMotion DaggerSlice = new(
            DaggerReady,
            Key(.04f, .72f, .17f, new(24f, 2f, -4f), new(.27f, .92f, .62f), 11f, -4f, 23f, .33f, -.23f),
            Key(-.045f, .76f, .18f, new(22f, -42f, 11f), new(-.21f, 1.05f, .42f), -117f, 15f, 53f, .30f, -.18f));
        private static readonly AttackMotion DaggerBackhand = new(
            DaggerSlice.Finish,
            Key(-.04f, .75f, .13f, new(16f, -5f, 12f), new(.09f, 1.20f, .61f), -11f, 9f, -24f, -.24f, .31f),
            Key(.04f, .77f, .12f, new(17f, 45f, -13f), new(.60f, 1.27f, .23f), 110f, 16f, -31f, -.23f, .25f));
        private static readonly AttackMotion DaggerThrust = new(
            Key(.055f, .71f, -.04f, new(22f, 26f, -9f), new(.30f, .83f, -.08f), 5f, 15f, 11f, -.21f, .23f),
            Key(.06f, .72f, .22f, new(29f, 6f, -5f), new(.24f, 1.02f, .78f), 2f, 9f, 26f, .47f, -.32f),
            Key(.07f, .73f, .15f, new(26f, 7f, -10f), new(.29f, 1.07f, .59f), 4f, 9f, 33f, .39f, -.25f));
        private static readonly AttackMotion DaggerDash = new(
            Key(.07f, .61f, .24f, new(38f, 23f, -11f), new(.49f, .77f, -.06f), 108f, -15f, -16f, .33f, -.42f),
            Key(.05f, .66f, .29f, new(35f, -3f, -6f), new(.28f, .80f, .70f), 4f, 4f, 14f, .51f, -.46f),
            Key(-.03f, .69f, .19f, new(28f, -28f, 10f), new(-.12f, .86f, .48f), -73f, 12f, 32f, .39f, -.38f));
        private static readonly AttackMotion DaggerHeavy = new(
            Key(.08f, .74f, -.16f, new(5f, 37f, -15f), new(.47f, 1.15f, -.19f), -2f, 4f, -24f, -.18f, .30f),
            Key(.02f, .68f, .30f, new(34f, -3f, 8f), new(.20f, 1.11f, .76f), 0f, 1f, 11f, .52f, -.33f),
            Key(-.02f, .67f, .23f, new(29f, -15f, 10f), new(.12f, .93f, .59f), -8f, -11f, 23f, .43f, -.30f));

        private static readonly AttackMotion StaffSweepRight = StaffSweep(1f, false);
        private static readonly AttackMotion StaffSweepLeft = StaffSweep(-1f, false);
        private static readonly AttackMotion StaffHeavyRight = StaffSweep(1f, true);
        private static readonly AttackMotion StaffHeavyLeft = StaffSweep(-1f, true);

        private static AttackMotion StaffSweep(float side, bool heavy)
        {
            float lean = heavy ? .23f : .09f;
            var winding = Key(.045f * side, .90f - lean, -.11f, new(-10f, side * 44f, side * -9f),
                new(.22f + side * .36f, 1.26f + lean, .06f), side * 87f, heavy ? 43f : 21f, -12f, -.14f, .23f);
            winding.LeftHand = new Vector3(-.31f, 1.18f, .26f);
            var release = Key(0f, .86f - lean * .35f, lean, new(12f + lean * 47f, side * -6f, 0f),
                new(.21f, 1.28f, .55f), 0f, 11f, side * 9f, .23f + lean, -.25f);
            release.LeftHand = new Vector3(-.26f, 1.19f, .39f);
            var finish = Key(-.055f * side, .86f - lean * .35f, lean, new(17f, side * -36f, side * 10f),
                new(.20f - side * .38f, 1.13f, .32f), side * -83f, 14f, side * 16f, .23f + lean, -.25f);
            finish.LeftHand = new Vector3(-.32f, 1.14f, .25f);
            return new AttackMotion(winding, release, finish, heavy ? 7 : 5);
        }

        private static AttackMotion AttackPose(NightWeaponKind weapon, NightActionKind action, bool staffReverse = false) => weapon switch
        {
            NightWeaponKind.Instrument when action == NightActionKind.Heavy => HeavyCut,
            NightWeaponKind.Dagger => action switch
            {
                NightActionKind.Light1 => DaggerSlice,
                NightActionKind.Light2 => DaggerBackhand,
                NightActionKind.Light3 => DaggerThrust,
                NightActionKind.Heavy => DaggerHeavy,
                _ => DaggerDash
            },
            NightWeaponKind.SmokeStaff or NightWeaponKind.PlainStaff => action == NightActionKind.Heavy
                ? (staffReverse ? StaffHeavyLeft : StaffHeavyRight)
                : (staffReverse ? StaffSweepLeft : StaffSweepRight),
            _ => action switch
            {
                NightActionKind.Light1 => FirstCut,
                NightActionKind.Light2 => ReturnCut,
                NightActionKind.Light3 => RisingCut,
                NightActionKind.Heavy => HeavyCut,
                _ => DashCut
            }
        };

        private NightRun _lastRun;
        private int _frame, _round;
        private Vector3 _position, _travel = Vector3.forward, _hitDirection = Vector3.back;
        private float _phase, _strideWeight, _runWeight;
        private NightActionKind _lastAction;

        internal NightPilgrimPose Sample(NightRun run, NightTrialSettings settings, Vector3 position, Vector3 facing,
            float scale, float clock, float airborneLift)
        {
            var player = run.Player;
            var kind = player.ActionKind;
            bool title = run.Phase == NightPhase.Title;
            UpdateGait(run, kind, position, facing, scale);

            var weapon = (player.Action.Weapon ?? run.HeldWeapon).Kind;
            var ready = weapon switch
            {
                NightWeaponKind.Dagger => DaggerReady,
                NightWeaponKind.SmokeStaff or NightWeaponKind.PlainStaff => StaffReady,
                _ => Ready
            };
            if (player.Hp <= 0)
                return Recoil;
            if (settings.Attack(kind, weapon) is { } attack)
            {
                bool staffReverse = player.Action.StaffReverse;
                var motion = AttackPose(weapon, kind, staffReverse);
                var entry = kind switch
                {
                    NightActionKind.Light2 => AttackPose(weapon, NightActionKind.Light1, !staffReverse).Finish,
                    NightActionKind.Light3 => AttackPose(weapon, NightActionKind.Light2, !staffReverse).Finish,
                    NightActionKind.Slash => Dash,
                    _ => ready
                };
                var timing = attack.Timing(run.RosterEnabled);
                return motion.Sample(entry, ready, player.ActionFrame, player.Action.Windup, attack.Active, timing.Recovery);
            }

            int frame = player.ActionFrame;
            switch (kind)
            {
                case NightActionKind.Dash:
                    return NightPilgrimPose.Blend(ready, Dash,
                        Ease(frame / 3f) * (1f - .55f * Ease((frame - 9f) / Mathf.Max(1f, settings.DashDuration - 9f))));
                case NightActionKind.Hurt:
                    var recoil = Recoil;
                    recoil.Hips += _hitDirection * .11f;
                    recoil.ChestAngles.z += _hitDirection.x * -21f;
                    return NightPilgrimPose.Blend(recoil, ready, Ease(frame / (float)Mathf.Max(1, player.Action.Duration)));
                case NightActionKind.RoleCast:
                    return TimedPose(ready, Cast, frame, player.Action.Duration);
                case NightActionKind.RogueShadow:
                    return NightPilgrimPose.Blend(ready, Dash, Ease(frame / 6f));
                case NightActionKind.RogueBarrage:
                    return NightPilgrimPose.Blend(Dash, Cast, .55f + Mathf.Sin(frame * .9f) * .42f);
                case NightActionKind.HunterRush:
                    return NightPilgrimPose.Blend(ready, Dash, Ease((frame + 1f) / 4f));
                case NightActionKind.BardConcert:
                    var playing = ready;
                    playing.ChestAngles = new Vector3(-6f, Mathf.Sin(frame * .11f) * 7f, 4f);
                    return playing;
                case NightActionKind.Skill:
                    return TimedPose(ready, Dash, frame, player.Action.Duration);
                case NightActionKind.Art:
                    return TimedPose(ready, Cast, frame, player.Action.Duration);
                case NightActionKind.Grapple:
                case NightActionKind.GrappleLatch:
                case NightActionKind.GrapplePull:
                    return GrapplePose(ready, player.Action);
                case NightActionKind.Parry:
                    return ParryPose(ready, player.Action, settings);
                case NightActionKind.BlastCharge:
                    return NightPilgrimPose.Blend(ready, Cast, Ease(frame / (float)settings.BlastMinCharge));
                case NightActionKind.BlastRecovery:
                    return NightPilgrimPose.Blend(Cast, ready, Ease(frame / (float)settings.BlastRecovery));
                case NightActionKind.Drink:
                    var drink = ready;
                    drink.LeftHand = new Vector3(-.045f, 1.61f, .24f);
                    drink.ChestAngles = new Vector3(-5f, -7f, 10f);
                    return TimedPose(ready, drink, frame, player.Action.Duration);
                default:
                    if (airborneLift > 0f)
                    {
                        var jump = ready;
                        jump.ChestAngles.x += 12f;
                        jump.LeftFoot += new Vector3(0f, .24f, .15f);
                        jump.RightFoot += new Vector3(0f, .16f, -.15f);
                        return NightPilgrimPose.Blend(ready, jump, Ease(airborneLift / .3f));
                    }
                    var idle = ready;
                    idle.Hips.y += .014f * Mathf.Sin((title ? clock : run.Frame / (float)NightGeometry.StepsPerSecond) * 3.1f);
                    return _strideWeight > .001f ? NightPilgrimPose.Blend(idle, Gait(ready), _strideWeight) : idle;
            }
        }

        private static NightPilgrimPose ParryPose(NightPilgrimPose ready, NightActionState action, NightTrialSettings settings)
        {
            var guard = ready;
            guard.Hips.y -= .08f;
            guard.LeftHand = new Vector3(-.19f, 1.26f, .48f);
            guard.ChestAngles = new Vector3(8f, 14f, -8f);
            guard.OffhandAngles = new Vector3(20f, 17f, 0f);
            if (action.ParryContactFrame == 0)
                return NightPilgrimPose.Blend(ready, guard,
                    Ease((action.Frame + 1f) / settings.ParryStart) *
                    Ease((action.Duration - action.Frame) / (float)settings.ParryRecovery));

            var contact = guard;
            contact.Hips += new Vector3(-.02f, -.07f, -.10f);
            contact.LeftHand = new Vector3(-.18f, 1.22f, .28f);
            contact.ChestAngles = new Vector3(-13f, 18f, -12f);
            var shove = contact;
            shove.Hips += new Vector3(0f, .04f, .24f);
            shove.LeftHand = new Vector3(-.28f, 1.23f, .72f);
            shove.ChestAngles = new Vector3(18f, -24f, 5f);
            shove.OffhandAngles = new Vector3(12f, -32f, -12f);
            int since = action.Frame - action.ParryContactFrame;
            var strike = NightPilgrimPose.Blend(contact, shove,
                Ease((since - settings.ParryDeflectDelay + 2f) / 2f));
            return NightPilgrimPose.Blend(strike, ready,
                Ease((since - settings.ParryDeflectDelay - 2f) / Mathf.Max(1f, action.Duration - action.ParryContactFrame - settings.ParryDeflectDelay - 2f)));
        }

        private static NightPilgrimPose GrapplePose(NightPilgrimPose ready, NightActionState action)
        {
            var aim = ready;
            aim.ChestAngles = new Vector3(-8f, 25f, -5f);
            aim.LeftHand = new Vector3(-.38f, 1.30f, .16f);
            var launch = aim;
            launch.LeftHand = new Vector3(-.23f, 1.32f, .65f);
            launch.ChestAngles = new Vector3(1f, 4f, -4f);
            if (action.Kind == NightActionKind.Grapple)
                return action.Frame < action.Windup
                    ? NightPilgrimPose.Blend(ready, aim, Ease((action.Frame + 1f) / action.Windup))
                    : NightPilgrimPose.Blend(aim, launch, Ease((action.Frame - action.Windup + 1f) / 3f));

            var brace = ready;
            brace.Hips += new Vector3(-.06f, -.17f, -.19f);
            brace.ChestAngles = new Vector3(-21f, 28f, -8f);
            brace.LeftHand = new Vector3(-.30f, 1.03f, .32f);
            brace.LeftFoot.z += .26f;
            brace.RightFoot.z -= .17f;
            var loaded = brace;
            loaded.Hips += new Vector3(0f, -.10f, -.12f);
            loaded.ChestAngles.x -= 9f;
            loaded.LeftHand += new Vector3(.06f, -.08f, -.14f);
            float progress = action.Frame / (float)Mathf.Max(1, action.Duration);
            if (action.Kind == NightActionKind.GrappleLatch)
            {
                var catchPose = NightPilgrimPose.Blend(launch, brace, Ease(progress / .32f));
                return NightPilgrimPose.Blend(catchPose, loaded, Ease((progress - .42f) / .58f));
            }

            var fly = Dash;
            fly.LeftHand = new Vector3(-.24f, 1.27f, .60f);
            fly.LeftFoot += new Vector3(0f, .17f, .12f);
            fly.RightFoot += new Vector3(0f, .15f, -.08f);
            var leap = NightPilgrimPose.Blend(loaded, fly, Ease(progress * 5f));
            return NightPilgrimPose.Blend(leap, ready, Ease((progress - .72f) / .28f));
        }

        private void UpdateGait(NightRun run, NightActionKind kind, Vector3 position, Vector3 facing, float scale)
        {
            if (run != _lastRun || run.Round != _round)
            {
                _lastRun = run;
                _round = run.Round;
                _frame = run.Frame;
                _position = position;
                _phase = _strideWeight = _runWeight = 0f;
                _travel = Vector3.forward;
                _lastAction = kind;
                return;
            }
            if (_frame == run.Frame)
                return;

            int frames = run.Frame - _frame;
            Vector3 movement = position - _position;
            movement.y = 0f;
            float distance = movement.magnitude / Mathf.Max(.01f, scale);
            bool moving = (run.Phase is NightPhase.Fight or NightPhase.Rest) &&
                kind == NightActionKind.None && run.Player.Moving && distance > .0001f;
            float transition = 1f - Mathf.Exp(-frames * .31f);
            _strideWeight = Mathf.Lerp(_strideWeight, moving ? 1f : 0f, transition);
            if (moving)
            {
                float speed = distance * NightGeometry.StepsPerSecond / frames;
                _runWeight = Mathf.Lerp(_runWeight, Mathf.InverseLerp(1.6f, 4.3f, speed), transition);
                _travel = Quaternion.Inverse(Quaternion.LookRotation(facing)) * movement.normalized;
                _phase = Mathf.Repeat(_phase + distance / Mathf.Lerp(.93f, 1.54f, _runWeight) * Tau, Tau);
            }
            if (kind == NightActionKind.Hurt && _lastAction != NightActionKind.Hurt)
                _hitDirection = distance > .0001f
                    ? Quaternion.Inverse(Quaternion.LookRotation(facing)) * movement.normalized : Vector3.back;

            _frame = run.Frame;
            _position = position;
            _lastAction = kind;
        }

        private NightPilgrimPose Gait(NightPilgrimPose pose)
        {
            float swing = Mathf.Sin(_phase);
            float lift = Mathf.Cos(_phase);
            float stride = Mathf.Lerp(.24f, .395f, _runWeight);
            float clearance = Mathf.Lerp(.14f, .27f, _runWeight);
            pose.Hips.y += Mathf.Abs(lift) * Mathf.Lerp(.037f, .078f, _runWeight) - .037f;
            pose.ChestAngles = new Vector3(_travel.z * (5f + 13f * _runWeight), -swing * 10f,
                -_travel.x * (3f + 10f * _runWeight));
            pose.RightFoot = new Vector3(.17f, .147f + Mathf.Max(0f, lift) * clearance, 0f) + _travel * (swing * stride);
            pose.LeftFoot = new Vector3(-.17f, .147f + Mathf.Max(0f, -lift) * clearance, 0f) - _travel * (swing * stride);
            pose.RightBootAngle = -lift * (11f + 19f * _runWeight);
            pose.LeftBootAngle = lift * (11f + 19f * _runWeight);
            pose.RightHand -= _travel * (swing * (.13f + .075f * _runWeight));
            pose.LeftHand += _travel * (swing * (.22f + .085f * _runWeight));
            pose.RightHand.y += .12f * _runWeight;
            pose.LeftHand.y += .11f * _runWeight;
            pose.BladeYaw += swing * 9f + 17f * _runWeight;
            pose.BladePitch += lift * 8f + 12f * _runWeight;
            return pose;
        }

        private static NightPilgrimPose Key(float x, float height, float z, Vector3 chest, Vector3 hand,
            float bladeYaw, float bladePitch, float bladeRoll, float rightFoot, float leftFoot, bool twoHands = false)
        {
            var offHand = twoHands
                ? hand - Quaternion.Euler(-bladePitch, bladeYaw, 0f) * Vector3.forward * .18f
                : new Vector3(-.36f, height + .20f, .17f - chest.y * .007f);
            return new NightPilgrimPose
            {
                Hips = new Vector3(x, height, z),
                ChestAngles = chest,
                RightHand = hand,
                LeftHand = offHand,
                RightFoot = new Vector3(.195f, .147f, rightFoot),
                LeftFoot = new Vector3(-.19f, .147f, leftFoot),
                BladeYaw = bladeYaw,
                BladePitch = bladePitch,
                BladeRoll = bladeRoll
            };
        }

        private static float Ease(float t) => Mathf.SmoothStep(0f, 1f, t);

        private static NightPilgrimPose TimedPose(NightPilgrimPose ready, NightPilgrimPose pose, int frame, int duration)
        {
            float progress = frame / (float)Mathf.Max(1, duration);
            return NightPilgrimPose.Blend(ready, pose, Ease(progress * 4f) * Ease((1f - progress) * 3f));
        }

        private readonly struct AttackMotion
        {
            private readonly NightPilgrimPose _windup, _impact;
            private readonly int _swingLead;
            internal readonly NightPilgrimPose Finish;

            internal AttackMotion(NightPilgrimPose windup, NightPilgrimPose impact, NightPilgrimPose finish, int swingLead = 0)
            {
                _windup = windup;
                _impact = impact;
                _swingLead = swingLead;
                Finish = finish;
            }

            internal NightPilgrimPose Sample(NightPilgrimPose entry, NightPilgrimPose ready, int frame, int windup, int active, int recovery)
            {
                if (frame <= windup)
                {
                    int releaseLead = Mathf.Clamp(Mathf.Max(active / 2, _swingLead), 1, Mathf.Max(1, windup - 1));
                    int preparation = windup - releaseLead;
                    if (frame <= preparation)
                        return NightPilgrimPose.Blend(entry, _windup, Ease(frame / (float)Mathf.Max(1, preparation)));

                    float advance = (frame - preparation) / (float)(releaseLead + 1);
                    return NightPilgrimPose.Blend(_windup, _impact, Ease(advance));
                }

                int activeFrame = frame - windup - 1;
                if (activeFrame < active)
                    return NightPilgrimPose.Blend(_impact, Finish, Ease(activeFrame / (float)Mathf.Max(1, active - 1)));

                int recoverFrame = activeFrame - active + 1;
                if (active == 1 && recoverFrame <= 3)
                    return NightPilgrimPose.Blend(_impact, Finish, Ease(recoverFrame / 3f));

                float progress = active == 1
                    ? (recoverFrame - 3f) / Mathf.Max(1, recovery - 3)
                    : recoverFrame / (float)Mathf.Max(1, recovery);
                return NightPilgrimPose.Blend(Finish, ready, Ease(progress));
            }
        }
    }
}
