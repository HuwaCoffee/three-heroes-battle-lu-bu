using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static NightTrial.NightCanvas;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    internal sealed class NightArenaView : VisualElement
    {
        private static readonly NightPoint[] Braziers =
        {
            new(-442, -236), new(442, -236), new(-458, 190), new(458, 190), new(-229, -268), new(229, -268)
        };
        private static readonly NightPlayer TitlePlayer = new() { Position = new NightPoint(90, 249), Facing = -.55 };
        private static readonly NightEnemy TitleEnemy = new() { Position = new NightPoint(242, 120), Facing = Math.PI * .77 };
        private static readonly uint[] TierColors = { 0xc0b1a9ff, 0x83bfffff, 0xbc91fcff, 0xffd171ff };

        private readonly NightTrialSystem _trial;
        private readonly NightTrialPresentation _assets;
        private readonly NightCanvas _canvas = new();
        private readonly VisualElement _drawing, _labelLayer, _vignette, _flash;
        private readonly List<(VisualElement group, Label outline, Label ink)> _labels = new();
        private Vector2 _origin, _shake;
        private float _scale;
        private double _time;
        private float _flashAlpha;

        internal NightArenaView(NightTrialSystem trial, NightTrialPresentation assets)
        {
            _trial = trial;
            _assets = assets;
            name = "arena";
            AddToClassList("full-screen");
            style.backgroundColor = ColorOf(0x151419ff);
            style.overflow = Overflow.Hidden;

            _drawing = Layer("arena-drawing");
            _labelLayer = Layer("arena-labels");
            _vignette = Layer("arena-vignette", false);
            _vignette.style.backgroundImage = assets.Vignette;
            _flash = Layer("arena-flash", false);
            _drawing.generateVisualContent += Draw;
            RegisterCallback<GeometryChangedEvent>(evt => Fit(evt.newRect.size));
        }

        private VisualElement Layer(string layerName, bool fill = true)
        {
            var layer = new VisualElement { name = layerName, pickingMode = PickingMode.Ignore };
            if (fill)
                layer.AddToClassList("full-screen");
            else
                layer.style.position = Position.Absolute;
            Add(layer);
            return layer;
        }

        private void Fit(Vector2 size)
        {
            _scale = Math.Min(size.x / Width, size.y / Height);
            _origin = (size - new Vector2(Width, Height) * _scale) * .5f;
            foreach (var item in new[] { _vignette, _flash })
            {
                item.style.left = _origin.x;
                item.style.top = _origin.y;
                item.style.width = Width * _scale;
                item.style.height = Height * _scale;
            }
        }

        internal bool TryStagePoint(Vector2 worldPoint, out NightPoint stagePoint)
        {
            if (_scale <= 0)
            {
                stagePoint = default;
                return false;
            }
            var screen = (this.WorldToLocal(worldPoint) - _origin) / _scale;
            stagePoint = new NightPoint(screen.x, screen.y);
            return true;
        }

        internal void Repaint(double time)
        {
            _time = time;
            double shake = _trial.Feedback.Shake;
            _shake = shake > .2 ? Point(shake * Math.Sin(time * 127), shake * Math.Cos(time * 146) * .58) : Vector2.zero;
            DrawFloatingLabels();

            float flash = (float)Math.Clamp(_trial.Feedback.ScreenFlash, 0, .19);
            if (!Mathf.Approximately(flash, _flashAlpha))
            {
                _flashAlpha = flash;
                _flash.style.backgroundColor = new Color(1, 191 / 255f, 135 / 255f, flash);
            }
            _drawing.MarkDirtyRepaint();
        }

        private void Draw(MeshGenerationContext context)
        {
            if (_scale <= 0)
                return;
            _canvas.Begin(context, _scale, _origin + _shake * _scale);
            _canvas.Texture(_assets.Backdrop, Width, Height);
            DrawLamps(_canvas, _time);
            var run = _trial.State;
            if (run.Phase == NightPhase.Title)
            {
                NightActorArt.Draw(_canvas, TitleEnemy, _time, _trial.Settings, 1.71);
                NightActorArt.Draw(_canvas, TitlePlayer, _time, _trial.Settings, 1.54);
            }
            else
                DrawCombat(run);
            _canvas.End();
        }

        private void DrawCombat(NightRun run)
        {
            var settings = _trial.Settings;
            var player = run.Player;
            var enemy = run.Enemy;
            var feedback = _trial.Feedback;
            if (player.ActionKind == NightActionKind.Art && player.ActionFrame < settings.ArtFirstSlash)
                DrawArtGuide(player, (double)player.ActionFrame / settings.ArtFirstSlash);
            if (enemy is { Hp: > 0, Mode: NightEnemyMode.Telegraph })
                DrawWarning(enemy, settings);

            if (run.Claimed && run.Phase == NightPhase.Rest)
                DrawGate(run.Nearby?.Kind == NightLootKind.Gate);
            foreach (var item in run.Drops)
                DrawLoot(item, item == run.Nearby);
            foreach (var trail in feedback.Trails)
            {
                _canvas.Opacity = trail.Ttl / 13f * .36f;
                NightActorArt.DrawTrail(_canvas, trail, _time, settings);
            }
            _canvas.Opacity = 1;

            if (enemy != null && enemy.Position.Y < player.Position.Y)
                NightActorArt.Draw(_canvas, enemy, _time, settings);
            NightActorArt.Draw(_canvas, player, _time, settings);
            if (enemy != null && enemy.Position.Y >= player.Position.Y)
                NightActorArt.Draw(_canvas, enemy, _time, settings);

            foreach (var bullet in run.Bullets)
                DrawBullet(bullet);
            DrawSmoke(run);
            DrawEffects(feedback);
        }

        private void DrawSmoke(NightRun run)
        {
            foreach (var shot in run.SmokeShots)
            {
                bool heavy = shot.Attack.Kind == NightActionKind.Heavy;
                int puffCount = heavy ? 9 : 5;
                for (int i = puffCount - 1; i >= 0; i--)
                {
                    var at = Project(shot.PuffCenter(i), 20 + i % 4 * 3 + shot.Radius * shot.Progress * .24);
                    double size = shot.Radius * (i == 0 ? 1 : .55 + i % 3 * .06);
                    _canvas.Glow(at.X, at.Y, size, WithAlpha(0xc0afdfff, shot.Opacity * (i == 0 ? .68 : .40)));
                }
            }
        }

        private static void DrawLamps(NightCanvas canvas, double time)
        {
            for (int i = 0; i < Braziers.Length; i++)
            {
                var point = Project(Braziers[i], 46);
                double x = point.X, y = point.Y;
                double sway = Math.Sin(time * 7 + i * 2) * 3;
                canvas.Glow(x, y - 6, 49 + Math.Sin(time * 5 + i) * 6, 0xef86475d);
                canvas.Polygon(0xee8443ff, stackalloc Vector2[] { Point(x-11,y), Point(x-8,y-12), Point(x+sway,y-27),
                    Point(x+sway+4,y-13), Point(x+11,y-5), Point(x+8,y+2) });
                canvas.Polygon(0xffe7a1ff, stackalloc Vector2[] { Point(x-5,y), Point(x-3,y-9), Point(x+sway,y-18),
                    Point(x+5,y-5), Point(x+4,y) });
            }

            for (int i = 0; i < 63; i++)
            {
                double x = (i * 139.7 + time * (8 + i % 7)) % Width;
                double y = 80 + (i * 93.7 - time * (10 + i % 5) + 120000) % 550;
                double shimmer = Math.Sin(i * 51 + time * .4);
                double alpha = (.09 + .38 * shimmer * shimmer) * (y < Height * .81 ? 1 : .4);
                int size = i % 6 == 0 ? 2 : 1;
                canvas.Rectangle(x, y, size, size, i % 4 == 0 ? WithAlpha(0xdc915aff, alpha) : WithAlpha(0xd8bc9cff, alpha * .49));
            }
        }

        private void DrawWarning(NightEnemy enemy, NightTrialSettings settings)
        {
            bool sweep = enemy.Intent == NightEnemyIntent.Sweep;
            double progress = Math.Clamp((double)enemy.Frame / (sweep ? settings.SweepWindup : settings.FanWindup), 0, 1);
            double alpha = Math.Round((.16 + .21 * progress) * 100) / 100;
            double angle = enemy.Facing;
            var at = enemy.Position;
            if (sweep)
            {
                _canvas.FloorSector(at, 155, angle - 1.36, angle + 1.36, WithAlpha(0xd64131ff, alpha), 0xff985dff, 2.5);
                if (progress > 0)
                    _canvas.FloorSector(at, 155 * progress, angle - 1.36, angle + 1.36, 0xf06e3740);
                _canvas.FloorArc(at, 146, angle - 1.28, angle + 1.28, 0xffbe81ff, 2);
            }
            else
            {
                _canvas.FloorSector(at, 250, angle - .54, angle + .54, WithAlpha(0xcf5240ff, alpha * .7), 0xd08662ff, 1.5);
                var start = Project(at);
                for (int i = -2; i <= 2; i++)
                {
                    var end = Project(at + NightPoint.Unit(angle + i * .25) * (205 + progress * 110));
                    _canvas.Line(start.X, start.Y, end.X, end.Y, i == 0 ? 0xf2a373b0u : 0xd0766578u, 1.5);
                }
            }
        }

        private void DrawLoot(NightLoot item, bool highlighted)
        {
            var center = Project(item.Position);
            double bob = Math.Sin(_time * 4 + item.Position.X) * 3;
            double x = center.X;
            uint color = TierColors[(int)item.Tier];
            uint rgb = color & 0xffffff00u;
            switch (item.Kind)
            {
                case NightLootKind.Orb:
                {
                    double y = center.Y - 26 + bob;
                    _canvas.Glow(x, y, 58, rgb | 0x67);
                    _canvas.FloorDisc(item.Position, 19, rgb | 0x19, rgb | 0x9a, 1.3);
                    _canvas.Ellipse(x, y, 12, 16, rgb | 0x29, color, 2);
                    Diamond(x, y, 6, 12, 10, color);
                    Diamond(x, y, 3, 6, 5, 0xfff3d5ff);
                    break;
                }
                case NightLootKind.Weapon:
                {
                    double y = center.Y - 7 + bob * .5;
                    _canvas.Glow(x, y, 29, rgb | 0x50);
                    _canvas.FloorDisc(item.Position, 16, 0, rgb | 0x67);
                    _canvas.Line(x - 10, y + 6, x + 9, y - 7, color, 3);
                    _canvas.Line(x - 8, y - 1, x - 4, y + 5, 0xf6d9a6ff, 2);
                    break;
                }
                case NightLootKind.Medicine:
                {
                    double y = center.Y - 11 + bob * .5;
                    _canvas.Glow(x, y, 29, 0xfb946a65);
                    _canvas.Polygon(0xec9266ff, stackalloc Vector2[] { Point(x-7,y+6), Point(x-8,y-1),
                        Point(x-4,y-7), Point(x+4,y-7), Point(x+8,y-1), Point(x+7,y+6) }, 0xffd1a0ff, 1.5);
                    break;
                }
            }
            if (highlighted)
                _canvas.FloorDisc(item.Position, 25, 0, 0xffe4aeff, 1.4);
        }

        private void DrawGate(bool highlighted)
        {
            var point = Project(GatePosition);
            _canvas.Glow(point.X, point.Y, 54, highlighted ? 0xf8bf7155u : 0xffd07525u);
            _canvas.FloorDisc(GatePosition, 26, 0xd9995924, 0xedb475ae, 2);
            Diamond(point.X, point.Y - 26 + Math.Sin(_time * 4) * 3, 7, 9, 9, 0xe3b677ff);
        }

        private void Diamond(double x, double y, double width, double top, double bottom, uint color) =>
            _canvas.Polygon(color, stackalloc Vector2[] { Point(x,y-top), Point(x+width,y), Point(x,y+bottom), Point(x-width,y) });

        private void DrawArtGuide(NightPlayer player, double progress)
        {
            var start = Project(player.Position);
            for (int direction = -1; direction <= 1; direction += 2)
            {
                var end = Project(player.Position + NightPoint.Unit(player.Action.Angle + direction * .20) * 320);
                var pulse = start + (end - start) * progress;
                _canvas.Line(start.X, start.Y, end.X, end.Y, 0xe9a25e63, 13);
                _canvas.Line(start.X, start.Y, pulse.X, pulse.Y, 0xffe4a0ff, 3);
            }
        }

        private void DrawBullet(NightBullet bullet)
        {
            var point = Project(bullet.Position, 22);
            var floor = Project(bullet.Position);
            var previous = Project(bullet.Position - bullet.Velocity * 4, 22);
            _canvas.Ellipse(floor.X, floor.Y, 9, 4, 0x120d18b5);
            _canvas.Glow(point.X, point.Y, 24, 0xe7665279);
            _canvas.Line(previous.X, previous.Y, point.X, point.Y, 0xd5675b83, 5);
            _canvas.Ellipse(point.X, point.Y, 8, 7, 0x46262cff, 0xffad8bff, 2);
            _canvas.Ellipse(point.X, point.Y, 4.4, 4.4, 0, 0xf98373ff);
        }

        private void DrawEffects(NightFeedback feedback)
        {
            foreach (var arc in feedback.Arcs)
                _canvas.Slash(arc);
            foreach (var ring in feedback.Rings)
            {
                double opacity = (double)ring.Ttl / ring.Life;
                _canvas.Opacity = (float)opacity;
                _canvas.FloorDisc(ring.Position, ring.Radius * (1.05 - opacity * .68), 0, ring.Color, ring.Width * opacity);
            }
            foreach (var particle in feedback.Particles)
            {
                var point = Project(particle.Position, particle.Height);
                _canvas.Opacity = (float)particle.Ttl / particle.Life;
                _canvas.Line(point.X, point.Y, point.X - particle.Velocity.X * .86, point.Y + particle.Rise, particle.Color, particle.Size);
            }
            _canvas.Opacity = 1;
            foreach (var impact in feedback.Impacts)
                DrawImpact(impact);
        }

        private void DrawImpact(NightImpact impact)
        {
            var point = Project(impact.Position, 62);
            var heading = ProjectDirection(impact.Angle);
            double life = (double)impact.Ttl / impact.Life;
            bool heavy = impact.Kind == NightImpactKind.Heavy;
            bool strong = heavy || impact.Kind == NightImpactKind.Finisher;
            double size = (heavy ? 25 : strong ? 19 : 13) * (1 + .48 * (1 - life));
            _canvas.Save();
            _canvas.Translate(point.X, point.Y);
            _canvas.Rotate(Math.Atan2(heading.Y, heading.X) + (heavy ? .19 : .32));
            _canvas.Opacity = (float)life * .9f;
            _canvas.Glow(0, 0, size * 1.62, heavy ? 0xff9c6d94u : 0xffce7c88u);
            _canvas.Polygon(heavy ? 0xffc482ffu : 0xffe5aaffu, stackalloc Vector2[] { Point(-size*.82,1), Point(-4,-4),
                Point(1,-size*.80), Point(6,-4), Point(size*1.27,-1), Point(5,4), Point(-1,size*.70), Point(-5,4) });
            _canvas.Polygon(0xfff9ddff, stackalloc Vector2[] { Point(-size*.4,0), Point(-3,-2), Point(1,-size*.32),
                Point(3,-2), Point(size*.8,0), Point(3,2), Point(-1,size*.32), Point(-3,2) });
            if (strong)
            {
                _canvas.Line(size*.68,-size*.33,size*1.39,-size*.75,0xffcd9dff,2);
                _canvas.Line(-size*.36,size*.36,-size*.69,size*.71,0xe9cddbff,1.7);
            }
            _canvas.Restore();
        }

        private static Label MakeNumberLabel()
        {
            var label = new Label { pickingMode = PickingMode.Ignore };
            label.AddToClassList("full-screen");
            label.AddToClassList("damage-number");
            return label;
        }

        private void DrawFloatingLabels()
        {
            var effects = _trial.Feedback.Labels;
            while (_labels.Count < effects.Count)
            {
                var group = new VisualElement { pickingMode = PickingMode.Ignore };
                group.style.position = Position.Absolute;
                var outline = MakeNumberLabel();
                outline.style.color = ColorOf(0x241821ff);
                var ink = MakeNumberLabel();
                group.Add(outline);
                group.Add(ink);
                _labelLayer.Add(group);
                _labels.Add((group, outline, ink));
            }
            for (int i = 0; i < _labels.Count; i++)
            {
                var (group, outline, ink) = _labels[i];
                group.style.display = i < effects.Count ? DisplayStyle.Flex : DisplayStyle.None;
                if (i >= effects.Count)
                    continue;
                var effect = effects[i];
                float size = (effect.Big ? 31 : 22) * _scale;
                var point = _origin + (Point(Project(effect.Position, effect.Height)) + _shake) * _scale;
                if (ink.text != effect.Text)
                    ink.text = outline.text = effect.Text;
                group.style.fontSize = size;
                ink.style.color = ColorOf(effect.Color);
                outline.style.unityTextOutlineWidth = 2 * _scale;
                group.style.opacity = Math.Min(effect.Ttl / 15f, 1);
                group.style.left = point.x - 100;
                group.style.top = point.y - size * 1.04f;
                group.style.width = 200;
                group.style.height = size * 1.22f;
            }
        }
    }
}
