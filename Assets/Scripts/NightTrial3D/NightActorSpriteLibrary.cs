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
            _clips ??= LoadClips();
            if (!_clips.TryGetValue(name, out var clip))
                return null;

            // 战斗角度从右往屏幕下方增加。素材的角度顺序从右往屏幕上方增加。
            float turns = (float)(-facing / (2 * Math.PI));
            int direction = Mathf.RoundToInt(Mathf.Repeat(turns, 1f) * clip.directions) % clip.directions;
            float progress = clip.loopSeconds > 0f
                ? Mathf.Repeat(elapsedOrProgress / clip.loopSeconds, 1f)
                : Mathf.Clamp01(elapsedOrProgress);
            int step = Mathf.Min((int)(progress * clip.frameCount), clip.frameCount - 1);
            int index = direction * clip.frameCount + step;
            if (!clip.Sprites[index])
            {
                var frame = clip.frames[index];
                clip.Sprites[index] = Sprite.Create(clip.Sheet, new Rect(frame.x, frame.y, frame.w, frame.h),
                    new Vector2(frame.px, frame.py), clip.pixelsPerUnit, 0, SpriteMeshType.FullRect);
                clip.Sprites[index].name = name;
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
                    clip.frames?.Length != clip.frameCount * clip.directions)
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
        internal static Sprite Sample(NightActorSpriteLibrary library, NightRole role, bool moving,
            double facing, float elapsed, NightActionKind action = NightActionKind.None, float progress = 0f)
        {
            if (!library || role is not (NightRole.Hunter or NightRole.Rogue or NightRole.Knight))
                return null;

            string idle = role switch
            {
                NightRole.Hunter => "hunter-idle",
                NightRole.Rogue => "rogue-idle",
                _ => "knight-idle"
            };
            string attack = role switch
            {
                NightRole.Hunter => action == NightActionKind.Heavy ? "hunter-heavy" : "hunter-light",
                NightRole.Rogue => action is NightActionKind.Heavy or NightActionKind.RogueBarrage ? "rogue-heavy" : "rogue-light",
                _ => action switch
                {
                    NightActionKind.Light2 => "knight-light2",
                    NightActionKind.Light3 => "knight-light3",
                    NightActionKind.Heavy or NightActionKind.Parry => "knight-heavy",
                    _ => "knight-light1"
                }
            };
            switch (action)
            {
                case NightActionKind.Light1 or NightActionKind.Light2 or NightActionKind.Light3 or
                    NightActionKind.Heavy or NightActionKind.Slash or NightActionKind.Parry or
                    NightActionKind.RogueBarrage or NightActionKind.RogueShadow:
                    return library.Sample(attack, facing, progress);
                case NightActionKind.Dash or NightActionKind.HunterRush:
                    return library.Sample("hero-dash", facing, progress);
                case NightActionKind.Hurt:
                    return library.Sample("hero-hurt", facing, progress);
                default:
                    return library.Sample(moving ? role == NightRole.Hunter ? "hunter-move" : "hero-move" : idle, facing, elapsed);
            }
        }
    }
}
