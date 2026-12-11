using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace NightTrial.World3D
{
    internal sealed class NightHadesReferencePreview : IDisposable
    {
        private const string CacheDirectory = "HadesReferencePreview";
        private const int CacheVersion = 2;

        [Serializable]
        private sealed class Catalog
        {
            public int version;
            public string build;
            public Clip[] clips;
            public Motion[] actions;
        }

        [Serializable]
        private sealed class Clip
        {
            public string name, video;
            public int width, height, directions, framesPerDirection;
            public int[] ends, indices;
            public float pivotY;
            public bool loop, cancelOnMove;
        }

        [Serializable]
        private sealed class Motion
        {
            public string role, action;
            public int delay;
            public Segment[] segments;
        }

        [Serializable]
        private sealed class Segment
        {
            public string clip;
            public int ticks;
            public bool terminalLoop;
        }

        private readonly string _directory;
        private readonly Dictionary<string, Clip> _clips = new(StringComparer.Ordinal);
        private readonly Dictionary<(NightRole, string), Motion> _motions = new();
        private Motion _motion;
        private int _startedAt, _lastTick, _lastActionFrame;
        private NightRun _run;
        private NightRole _role;
        private NightActionKind _lastAction;
        private Texture2D _texture;
        private Sprite _sprite;
        private string _framePath;
        private float _pivotY;

        private NightHadesReferencePreview(string directory, Catalog catalog)
        {
            _directory = directory;
            foreach (var clip in catalog.clips)
                _clips.Add(clip.name, clip);
            foreach (var motion in catalog.actions)
                _motions.Add((Enum.Parse<NightRole>(motion.role), motion.action), motion);
        }

        internal static NightHadesReferencePreview Open()
        {
            string path = Environment.GetEnvironmentVariable("HADES_REFERENCE_CACHE");
            if (string.IsNullOrWhiteSpace(path))
                path = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Library", CacheDirectory);
            string catalogPath = Path.Combine(path, "timing.json");
            if (!File.Exists(catalogPath))
                return null;
            try
            {
                var catalog = JsonUtility.FromJson<Catalog>(File.ReadAllText(catalogPath));
                if (catalog is not { version: 1 or CacheVersion, build: "11706", clips: not null, actions: not null })
                    throw new InvalidDataException("素材预览帧缓存的版本不匹配。");
                return new NightHadesReferencePreview(path, catalog);
            }
            catch (Exception error) when (error is ArgumentException or IOException or InvalidDataException)
            {
                Debug.LogWarning($"《哈迪斯》帧缓存无法读取。请重新运行准备工具。{error.Message}");
                return null;
            }
        }

        internal Sprite Sample(NightRun run, double facing, int tick)
        {
            var player = run.Player;
            var action = player.ActionKind;
            int actionFrame = player.ActionFrame;
            if (_run != run || _role != run.Role || tick < _lastTick)
            {
                _run = run;
                _role = run.Role;
                _motion = null;
                _lastAction = NightActionKind.None;
            }
            _lastTick = tick;

            if (action != NightActionKind.None)
            {
                if (action != _lastAction || actionFrame < _lastActionFrame)
                    Begin(action.ToString(), tick - actionFrame);
                else if (player.Action.ReferenceMelee ||
                    action is NightActionKind.BowCharge or NightActionKind.BowRelease or NightActionKind.BowCancel)
                    _startedAt = tick - actionFrame;
            }
            else
                UpdateLocomotion(player.Moving, tick);

            _lastAction = action;
            _lastActionFrame = actionFrame;
            if (_motion == null)
                return null;

            Clip clip = SelectClip(tick - _startedAt, out int localTick);
            int relative = FindFrame(clip.ends, clip.indices, clip.loop, localTick);
            int direction = Mathf.RoundToInt(Mathf.Repeat((float)(-facing / (Math.PI * 2)), 1)
                * clip.directions) % clip.directions;
            int absolute = direction * clip.framesPerDirection + relative;
            return ReadFrame(clip, absolute);
        }

        private void Begin(string motion, int tick)
        {
            _motions.TryGetValue((_role, motion), out _motion);
            _startedAt = tick;
        }

        private void UpdateLocomotion(bool moving, int tick)
        {
            string action = _motion?.action;
            if (action == null)
                Begin(moving ? "Start" : "Idle", tick);
            else if (moving && action is not ("Start" or "Run") &&
                (action is "Idle" or "Stop" || SelectClip(tick - _startedAt, out _).cancelOnMove))
                Begin("Start", tick);
            else if (!moving && action is ("Start" or "Run"))
                Begin("Stop", tick);
            else if (HasEnded(tick - _startedAt))
                Begin(moving ? "Run" : "Idle", tick);
        }

        private bool HasEnded(int elapsed)
        {
            elapsed -= _motion.delay;
            foreach (var s in _motion.segments)
            {
                if (s.terminalLoop || elapsed < s.ticks)
                    return false;
                elapsed -= s.ticks;
            }
            return true;
        }

        private Clip SelectClip(int elapsed, out int localTick)
        {
            // Source weapons with a charge delay and no charge graphic retain the
            // current stance until their original firing animation would start.
            if (elapsed < _motion.delay)
            {
                localTick = _lastTick;
                return _clips[_motions[(_role, "Idle")].segments[0].clip];
            }

            elapsed -= _motion.delay;
            foreach (var segment in _motion.segments)
            {
                if (segment.terminalLoop || elapsed < segment.ticks)
                {
                    localTick = elapsed;
                    return _clips[segment.clip];
                }
                elapsed -= segment.ticks;
            }

            var last = _motion.segments[^1];
            localTick = last.ticks - 1;
            return _clips[last.clip];
        }

        internal static int FindFrame(int[] ends, int[] indices, bool loop, int tick)
        {
            int duration = ends[^1];
            int time = loop ? Math.Max(0, tick) % duration : Math.Clamp(tick, 0, duration - 1);
            int i = Array.BinarySearch(ends, time + 1);
            return indices[i < 0 ? ~i : i];
        }

        private Sprite ReadFrame(Clip clip, int index)
        {
            int digits = (clip.directions * clip.framesPerDirection).ToString().Length;
            string file = Path.Combine(_directory, clip.video, $"f{index.ToString($"D{digits}")}.png");
            if (file == _framePath)
                return _sprite;
            try
            {
                byte[] bytes = File.ReadAllBytes(file);
                bool newSize = !_texture || _texture.width != clip.width || _texture.height != clip.height
                    || _pivotY != clip.pivotY;
                if (newSize)
                {
                    Dispose();
                    _texture = new Texture2D(clip.width, clip.height, TextureFormat.RGBA32, false)
                    {
                        name = "Hades reference frame",
                        filterMode = FilterMode.Bilinear,
                        wrapMode = TextureWrapMode.Clamp
                    };
                    _pivotY = clip.pivotY;
                    _sprite = Sprite.Create(_texture, new Rect(0, 0, clip.width, clip.height),
                        new Vector2(.5f, _pivotY), 64f, 0, SpriteMeshType.FullRect);
                }
                if (!_texture.LoadImage(bytes))
                    throw new InvalidDataException($"无法读取原版帧 {file}");
                _sprite.name = clip.name;
                _framePath = file;
                return _sprite;
            }
            catch (Exception error) when (error is IOException or InvalidDataException)
            {
                Debug.LogWarning(error.Message);
                Dispose();
                _framePath = file;
                return null;
            }
        }

        public void Dispose()
        {
            if (_sprite)
                UnityEngine.Object.Destroy(_sprite);
            if (_texture)
                UnityEngine.Object.Destroy(_texture);
            _sprite = null;
            _texture = null;
            _framePath = null;
        }
    }
}
