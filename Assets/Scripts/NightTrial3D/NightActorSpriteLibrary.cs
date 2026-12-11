using System;
using System.Collections.Generic;
using UnityEngine;

namespace NightTrial.World3D
{
    public sealed class NightActorSpriteLibrary : ScriptableObject
    {
        [SerializeField] private TextAsset animationLayout;
        [SerializeField] private Texture2D[] textures;

        [Serializable]
        private sealed class Layout
        {
            public Clip[] clips;
        }

        [Serializable]
        private sealed class Clip
        {
            public string name;
            public int frameCount, directions;
            public int releaseFrame, recoveryFrame;
            public float loopSeconds, pixelsPerUnit;
            public Frame[] frames;
            [NonSerialized] internal Texture2D Sheet;
            [NonSerialized] internal Sprite[] Sprites;
        }

        [Serializable]
        private struct Frame
        {
            public int x, y, w, h;
            public float px, py;
        }

        private Dictionary<string, Clip> _clips;

        internal Sprite Sample(string name, double facing, float elapsedOrProgress)
        {
            if (!TryGetClip(name, out var clip))
                return null;
            float progress = clip.loopSeconds > 0f
                ? Mathf.Repeat(elapsedOrProgress / clip.loopSeconds, 1f)
                : Mathf.Clamp01(elapsedOrProgress);
            return SampleFrame(clip, facing, (int)(progress * clip.frameCount));
        }

        internal Sprite SampleAttack(string name, double facing, in NightActionState action, NightAttackSpec attack,
            NightComboTiming timing)
        {
            if (!TryGetClip(name, out var clip))
                return null;
            int firstActive = action.Windup + 1;
            int firstRecovery = firstActive + attack.Active;
            int last = clip.frameCount - 1;
            int frame = action.Frame;
            int lastTick = action.Windup + attack.Active + timing.Recovery - 1;

            // 让素材的出手帧和战斗的第一判定帧对齐，并保留收招动作。
            float step;
            if (clip.recoveryFrame == 0)
                step = Mathf.Lerp(0, last, frame / (float)Mathf.Max(1, lastTick));
            else if (frame < firstActive)
                step = Mathf.Lerp(0, clip.releaseFrame, frame / (float)firstActive);
            else if (frame < firstRecovery)
                step = Mathf.Lerp(clip.releaseFrame, clip.recoveryFrame, (frame - firstActive) / (float)attack.Active);
            else
                step = Mathf.Lerp(clip.recoveryFrame, last, (frame - firstRecovery) / (float)Mathf.Max(1, lastTick - firstRecovery));
            return SampleFrame(clip, facing, Mathf.FloorToInt(step));
        }

        private bool TryGetClip(string name, out Clip clip)
        {
            _clips ??= LoadClips();
            return _clips.TryGetValue(name, out clip);
        }

        private static Sprite SampleFrame(Clip clip, double facing, int frameIndex)
        {
            // 战斗角度从右往屏幕下方增加。素材的角度顺序从右往屏幕上方增加。
            float turns = (float)(-facing / (2 * Math.PI));
            int direction = Mathf.RoundToInt(Mathf.Repeat(turns, 1f) * clip.directions) % clip.directions;
            int step = Mathf.Clamp(frameIndex, 0, clip.frameCount - 1);
            int index = direction * clip.frameCount + step;
            if (!clip.Sprites[index])
            {
                var frame = clip.frames[index];
                clip.Sprites[index] = Sprite.Create(clip.Sheet, new Rect(frame.x, frame.y, frame.w, frame.h),
                    new Vector2(frame.px, frame.py), clip.pixelsPerUnit, 0, SpriteMeshType.FullRect);
                clip.Sprites[index].name = clip.name;
            }
            return clip.Sprites[index];
        }

        private Dictionary<string, Clip> LoadClips()
        {
            var clips = new Dictionary<string, Clip>(StringComparer.Ordinal);
            var layout = animationLayout ? JsonUtility.FromJson<Layout>(animationLayout.text) : null;
            if (layout?.clips == null || textures == null || layout.clips.Length != textures.Length)
            {
                Debug.LogError("角色素材的帧布局与贴图数量不符。", this);
                return clips;
            }
            for (int i = 0; i < textures.Length; i++)
            {
                var clip = layout.clips[i];
                if (!textures[i] || clip == null || clip.frameCount < 1 || clip.directions < 1 ||
                    clip.frames?.Length != clip.frameCount * clip.directions || clip.releaseFrame < 0 ||
                    clip.recoveryFrame < clip.releaseFrame || clip.recoveryFrame >= clip.frameCount)
                {
                    Debug.LogError($"角色素材的第 {i + 1} 个动作缺少帧或贴图。", this);
                    continue;
                }
                clip.Sheet = textures[i];
                clip.Sprites = new Sprite[clip.frames.Length];
                clips.Add(clip.name, clip);
            }
            return clips;
        }

        private void OnDisable()
        {
            if (_clips == null)
                return;
            foreach (var clip in _clips.Values)
            foreach (var sprite in clip.Sprites)
            {
                if (!sprite)
                    continue;
                if (Application.isPlaying)
                    Destroy(sprite);
                else
                    DestroyImmediate(sprite);
            }
            _clips = null;
        }
    }

    internal static class NightHeroSprites
    {
        internal static bool SupportsRole(NightRole role) => role is NightRole.Hunter or NightRole.Rogue or NightRole.Knight;

        internal static Sprite SampleLocomotion(NightActorSpriteLibrary library, NightRole role, bool moving,
            double facing, float elapsed)
        {
            if (!library || !SupportsRole(role))
                return null;

            string idle = role switch
            {
                NightRole.Hunter => "hunter-idle",
                NightRole.Rogue => "rogue-idle",
                _ => "knight-idle"
            };
            string move = role == NightRole.Hunter ? "hunter-move" : "hero-move";
            return library.Sample(moving ? move : idle, facing, elapsed);
        }

        internal static Sprite Sample(NightActorSpriteLibrary library, NightRun run, NightTrialSettings settings,
            double facing, float elapsed)
        {
            var player = run.Player;
            var role = run.Role;
            if (!SupportsRole(role))
                return null;

            ref readonly var action = ref player.Action;
            var kind = action.Kind;
            if (action.Weapon is { } weapon && settings.Attack(kind, weapon.Kind) is { } attack)
                return library.SampleAttack(AttackClip(role, kind), facing, action, attack, attack.Timing(run.RosterEnabled));

            int duration = kind == NightActionKind.Dash ? settings.DashDuration : action.Duration;
            float progress = action.Frame / (float)Mathf.Max(1, duration - 1);
            return kind switch
            {
                NightActionKind.Parry or NightActionKind.RogueBarrage or NightActionKind.RogueShadow =>
                    library.Sample(AttackClip(role, kind), facing, progress),
                NightActionKind.BowCharge => library.Sample("rogue-light", facing, progress * .45f),
                NightActionKind.BowRelease => library.Sample("rogue-light", facing, .45f + progress * .55f),
                NightActionKind.BowCancel => library.Sample("rogue-light", facing, (1f - progress) * .12f),
                NightActionKind.Dash or NightActionKind.HunterRush => library.Sample("hero-dash", facing, progress),
                NightActionKind.Hurt => library.Sample("hero-hurt", facing, progress),
                _ => SampleLocomotion(library, role, player.Moving, facing, elapsed)
            };
        }

        private static string AttackClip(NightRole role, NightActionKind kind) => role switch
        {
            NightRole.Hunter => kind == NightActionKind.Heavy ? "hunter-heavy" : "hunter-light",
            NightRole.Rogue => kind is NightActionKind.Heavy or NightActionKind.RogueBarrage ? "rogue-heavy" : "rogue-light",
            _ => kind switch
            {
                NightActionKind.Light2 => "knight-light2",
                NightActionKind.Light3 => "knight-light3",
                NightActionKind.Heavy or NightActionKind.Parry => "knight-heavy",
                _ => "knight-light1"
            }
        };
    }
}
