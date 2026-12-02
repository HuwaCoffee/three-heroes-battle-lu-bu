using System;
using System.Collections.Generic;

namespace NightTrial
{
    internal enum NightSound
    {
        Light, Heavy, Slash, Hit, Hard, Break, Dash, Dodge, Warn, Fan, Hurt, Reward, Pickup, Swap, Art, Heal
    }

    internal readonly struct NightSoundEvent
    {
        internal NightSound Sound { get; }
        internal NightSoundEvent(NightSound sound) => Sound = sound;
    }

    internal sealed class NightFeedback
    {
        internal readonly List<NightArc> Arcs = new();
        internal readonly List<NightRing> Rings = new();
        internal readonly List<NightParticle> Particles = new();
        internal readonly List<NightLabel> Labels = new();
        internal readonly List<NightTrail> Trails = new();
        internal readonly List<NightImpact> Impacts = new();

        private readonly NightRandom _random = new(122723);
        private readonly Action<NightSound> _playSound;

        internal bool ReduceMotion { get; set; }
        internal string BannerText => _bannerTime > 0 ? _banner : "";
        internal string ToastText => _toastTime > 0 ? _toast : "";
        internal double Shake { get; private set; }
        internal double ScreenFlash { get; private set; }

        private string _banner = "", _toast = "";
        private int _bannerTime, _toastTime;

        internal NightFeedback(Action<NightSound> playSound) => _playSound = playSound;

        internal void ClearRound()
        {
            Arcs.Clear();
            Rings.Clear();
            Particles.Clear();
            Labels.Clear();
            Trails.Clear();
            Impacts.Clear();
            Shake = 0;
        }

        internal void ClearRun()
        {
            ClearRound();
            ScreenFlash = 0;
            _bannerTime = _toastTime = 0;
        }

        internal void Play(NightSound sound) => _playSound(sound);

        internal void Banner(string text, int duration = 55)
        {
            _banner = text;
            _bannerTime = duration;
        }

        internal void Toast(string text, int duration = 105)
        {
            _toast = text;
            _toastTime = duration;
        }

        internal void Kick(double shake, double flash = 0)
        {
            double multiplier = ReduceMotion ? .18 : 1;
            Shake = Math.Max(Shake, shake * multiplier);
            ScreenFlash = Math.Max(ScreenFlash, flash * multiplier);
        }

        internal void Burst(NightPoint position, double height, uint color, int count, double speed = 1)
        {
            for (int i = 0; i < count; i++)
            {
                double angle = _random.Next() * Math.PI * 2;
                double velocity = (1 + _random.Next() * 7) * speed;
                int life = 11 + (int)(_random.Next() * 15);
                Particles.Add(new NightParticle
                {
                    Position = position,
                    Height = height,
                    Velocity = NightPoint.Unit(angle) * velocity,
                    Rise = _random.Next() * 5 * speed,
                    Ttl = life,
                    Life = life,
                    Color = color,
                    Size = 1 + _random.Next() * 2
                });
            }
        }

        internal void Ring(NightPoint position, double radius, uint color, double width, int life) =>
            Rings.Add(new NightRing { Position = position, Radius = radius, Color = color, Width = width, Ttl = life, Life = life });

        internal void Arc(NightPoint position, double radius, double angle, double halfArc, uint color, bool thick = false, int life = 13) =>
            Arcs.Add(new NightArc
            {
                Position = position, Radius = radius, Start = angle - halfArc, End = angle + halfArc,
                Color = color, Thick = thick, Ttl = life, Life = life
            });

        internal void Number(NightActor actor, string text, uint color, bool big = false)
        {
            Labels.Add(new NightLabel
            {
                Position = actor.Position + new NightPoint((_random.Next() - .5) * 18, 0),
                Height = actor is NightEnemy ? 140 : 100,
                Text = text, Color = color, Big = big, Ttl = 34
            });
        }

        internal void Trail(NightPlayer player) =>
            Trails.Add(new NightTrail { Position = player.Position, Facing = player.Facing, Ttl = 13 });

        internal void Impact(NightPoint position, double angle, NightImpactKind kind, int life) =>
            Impacts.Add(new NightImpact { Position = position, Angle = angle, Kind = kind, Ttl = life, Life = life });

        internal void Step()
        {
            Shake *= .76;
            ScreenFlash *= .74;
            if (_bannerTime > 0)
                _bannerTime--;
            if (_toastTime > 0)
                _toastTime--;

            Advance(Arcs);
            Advance(Rings);
            Advance(Particles);
            Advance(Labels);
            Advance(Trails);
            Advance(Impacts);
        }

        private static void Advance<T>(List<T> entries) where T : struct, INightEffect
        {
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                T effect = entries[i];
                if (effect.Step())
                    entries[i] = effect;
                else
                    entries.RemoveAt(i);
            }
        }
    }

    internal interface INightEffect { bool Step(); }

    internal struct NightArc : INightEffect
    {
        internal NightPoint Position;
        internal double Radius, Start, End;
        internal uint Color;
        internal int Ttl, Life;
        internal bool Thick;

        public bool Step() => --Ttl > 0;
    }

    internal struct NightRing : INightEffect
    {
        internal NightPoint Position;
        internal double Radius, Width;
        internal uint Color;
        internal int Ttl, Life;

        public bool Step() => --Ttl > 0;
    }

    internal struct NightParticle : INightEffect
    {
        internal NightPoint Position, Velocity;
        internal double Height, Rise, Size;
        internal uint Color;
        internal int Ttl, Life;

        public bool Step()
        {
            if (--Ttl <= 0)
                return false;
            Position += Velocity;
            Height += Rise;
            Velocity *= .93;
            Rise -= .36;
            return true;
        }
    }

    internal struct NightLabel : INightEffect
    {
        internal NightPoint Position;
        internal double Height;
        internal string Text;
        internal uint Color;
        internal int Ttl;
        internal bool Big;

        public bool Step()
        {
            Height += .58;
            return --Ttl > 0;
        }
    }

    internal struct NightTrail : INightEffect
    {
        internal NightPoint Position;
        internal double Facing;
        internal int Ttl;

        public bool Step() => --Ttl > 0;
    }

    internal struct NightImpact : INightEffect
    {
        internal NightPoint Position;
        internal double Angle;
        internal NightImpactKind Kind;
        internal int Ttl, Life;

        public bool Step() => --Ttl > 0;
    }
}
