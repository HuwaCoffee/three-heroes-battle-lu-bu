using System;
using UnityEngine;
using static NightTrial.NightCanvas;
using static NightTrial.NightGeometry;

namespace NightTrial
{
    internal static class NightActorArt
    {
        internal static void Draw(NightCanvas canvas, NightActor actor, double time, NightTrialSettings settings, double size = 1)
        {
            var enemy = actor as NightEnemy;
            var player = actor as NightPlayer;
            Draw(canvas, actor.Position, actor.Facing, time, size, enemy != null, actor.Hp <= 0,
                actor.Moving, actor.Flash > 0, false, player?.Action ?? default, settings,
                enemy?.Mode ?? NightEnemyMode.Intro, enemy?.Frame ?? 0, enemy?.Reaction ?? default, player?.FlightHeight ?? 0);
        }

        internal static void DrawTrail(NightCanvas canvas, NightTrail trail, double time, NightTrialSettings settings) =>
            Draw(canvas, trail.Position, trail.Facing, time, 1, false, false, false, false, true,
                default, settings, NightEnemyMode.Intro, 0, default);

        private static void Draw(NightCanvas canvas, NightPoint position, double facing, double time, double size, bool enemy,
            bool dead, bool moving, bool flash, bool trail, NightActionState action, NightTrialSettings settings,
            NightEnemyMode enemyMode, int enemyFrame, NightReaction reaction, double height = 0)
        {
            var at = Project(position, height);
            int side = ProjectDirection(facing).X >= 0 ? 1 : -1;
            bool dodging = trail || action.Kind is NightActionKind.Dash or NightActionKind.Skill;
            double stride = moving ? Math.Sin(time * 19) * (enemy ? 5 : 7) : 0;
            bool broken = enemy && enemyMode == NightEnemyMode.Broken;
            bool warning = enemy && enemyMode == NightEnemyMode.Telegraph;
            var attack = settings.Attack(action.Kind);
            bool active = attack != null && action.Frame > action.Windup && action.Frame <= action.Windup + attack.Active;
            var impulse = reaction.Left > 0 ? ProjectDirection(reaction.Angle) : default;
            double strength = reaction.Left > 0 ? RecoilStrength(reaction.Kind) * Math.Pow((double)reaction.Left / reaction.Length, 1.45) : 0;
            double scale = size * (enemy ? 1.29 : 1.10);

            if (!trail)
            {
                canvas.FloorDisc(position, (enemy ? 36 : 23) * size, 0x100c14b0,
                    broken ? 0xffbf746eu : enemy ? 0xbb6d5761u : 0xc8be8473u, 1.5);
                if (warning)
                    canvas.Glow(at.X, at.Y - 48 * size, 54 * size, 0xdc633352);
            }

            canvas.Save();
            canvas.Translate(at.X, at.Y);
            canvas.Scale(side * scale, scale);
            if (dead && enemy)
            {
                canvas.Scale(1, .27);
                canvas.Opacity *= .60f;
            }
            double recoil = impulse.X * strength * side;
            DrawBoots(canvas, enemy, dodging ? 9 : active ? 6 : stride, recoil * .24, broken);
            canvas.Translate(recoil * .39, (broken ? 19 : 0) + (dodging ? 4 : 0) +
                impulse.Y * strength * .32 + Math.Sin(time * 4 + position.X * .04));
            canvas.SkewX(-recoil * .018 - (dodging ? .19 : active ? .10 : 0));
            if (broken)
                canvas.Rotate(.13);

            if (enemy)
                DrawGatekeeper(canvas, strength, flash);
            else
                DrawPilgrim(canvas, time, stride * .66 + (dodging ? 8 : 0), stride * .43 + (active ? 5 : 0),
                    Math.Sin(facing) < -.73, flash);

            var pose = WeaponPose(action, side, time, enemyMode, enemyFrame, attack);
            DrawWeapon(canvas, pose.angle, pose.extension, enemy, flash);
            canvas.Restore();
            if (!broken)
                return;

            var mark = Project(position, 23);
            canvas.Line(mark.X - 12, mark.Y - 2, mark.X - 19, mark.Y - 12, 0xffae746e, 2);
            canvas.Line(mark.X + 13, mark.Y, mark.X + 20, mark.Y - 10, 0xffae746e, 2);
        }

        private static double RecoilStrength(NightImpactKind kind) => kind switch
        {
            NightImpactKind.Light => 7,
            NightImpactKind.Finisher => 12,
            NightImpactKind.Heavy => 18,
            _ => 23
        };

        private static void DrawBoots(NightCanvas canvas, bool enemy, double stride, double recoil, bool broken)
        {
            const uint outline = 0x16171bff;
            uint leg = enemy ? 0x3b3239ffu : 0x334547ffu;
            uint plate = enemy ? 0x645050ffu : 0x607679ffu;
            int spread = enemy ? 15 : 10;
            for (int side = -1; side <= 1; side += 2)
            {
                double hip = side * spread * .62;
                double foot = side * (spread + stride) + recoil * (side == -1 ? 2.2 : .75);
                double knee = (hip + foot) * .52 + (broken ? side * 7 : 0);
                double lift = Math.Max(0, side * stride * .32);
                canvas.Polygon(leg, stackalloc Vector2[] { Point(hip - 5, -34), Point(hip + 6, -34), Point(knee + 5, -19),
                    Point(foot + 4, -6 - lift), Point(foot - 6, -5 - lift), Point(knee - 6, -19) }, outline, 1.7);
                canvas.Polygon(plate, stackalloc Vector2[] { Point(knee - 3, -17), Point(knee + 4, -18),
                    Point(foot + 4, -7 - lift), Point(foot - 3, -6 - lift) });
                canvas.Polygon(enemy ? 0x564746ffu : 0x526268ffu, stackalloc Vector2[] { Point(foot - 5, -9 - lift),
                    Point(foot + 4, -9 - lift), Point(foot + 9, -4 - lift), Point(foot + 8, -1 - lift), Point(foot - 6, -1 - lift) }, outline, 1.5);
                canvas.Line(foot - 4, -5 - lift, foot + 6, -5 - lift, enemy ? 0x98755effu : 0xa8b4a7ffu, 1.05);
            }
        }

        private static void DrawLantern(NightCanvas canvas, double time, double swing, bool turned)
        {
            double grip = turned ? -21 : -24;
            double x = grip + swing, y = -23 + Math.Abs(swing) * .3;
            canvas.Line(-14, -53, grip, -34, 0x617a76ff, 8);
            canvas.Line(grip, -35, x, y - 6, 0xa98b58ff, 1.8);
            canvas.Ellipse(x, y - 6, 3.1, 4, 0, 0xd6a365ff, 1.2);
            canvas.Glow(x, y + 1, 19, 0xffba535d);
            canvas.Polygon(0x5a4634ff, stackalloc Vector2[] { Point(x - 5, y - 6), Point(x + 5, y - 6), Point(x + 7, y - 1),
                Point(x + 5, y + 8), Point(x - 5, y + 8), Point(x - 7, y - 1) }, 0x261b22ff, 1.6);
            canvas.Polygon(0xc4793fff, stackalloc Vector2[] { Point(x - 4, y - 3), Point(x + 4, y - 3), Point(x + 5, y),
                Point(x + 3, y + 6), Point(x - 3, y + 6), Point(x - 5, y) });
            canvas.Polygon(0xffdf8bff, stackalloc Vector2[] { Point(x - 2, y + 5), Point(x - 2, y),
                Point(x + Math.Sin(time * 11) * .7, y - 4), Point(x + 3, y + 1), Point(x + 2, y + 5) });
            canvas.Line(x - 5, y - 4, x + 5, y - 4, 0xe4a65dff);
            canvas.Line(x - 5, y + 7, x + 6, y + 7, 0xb98b56ff);
        }

        private static void DrawPilgrim(NightCanvas canvas, double time, double flutter, double lantern, bool turned, bool flash)
        {
            const uint outline = 0x18252bff;
            canvas.Polygon(0x344954ff, stackalloc Vector2[] { Point(-15,-58), Point(-25-flutter*.32,-46), Point(-24-flutter,-24),
                Point(-35-flutter,-7), Point(-20,-12), Point(-13,-8), Point(-8,-24), Point(-1,-47) }, outline, 1.7);
            canvas.Polygon(0x526b71ff, stackalloc Vector2[] { Point(-19,-53), Point(-27-flutter,-27), Point(-29-flutter,-10),
                Point(-21,-14), Point(-16,-22), Point(-10,-46) });
            canvas.Line(-26-flutter,-17,-28-flutter,-11,0x9f956bff,1.1);
            canvas.Polygon(0x3c5d60ff, stackalloc Vector2[] { Point(-14,-47), Point(13,-47), Point(16,-27), Point(21,-12), Point(8,-15),
                Point(4,-9), Point(-2,-16), Point(-9,-12), Point(-15,-17) }, outline, 1.6);
            canvas.Polygon(0x6f8b83ff, stackalloc Vector2[] { Point(-6,-45), Point(9,-44), Point(14,-20), Point(8,-15), Point(3,-21), Point(-3,-16) });
            canvas.Polygon(flash ? 0xcddab7ffu : 0x527577ffu, stackalloc Vector2[] { Point(-17,-58), Point(-7,-68), Point(8,-65),
                Point(19,-54), Point(13,-34), Point(-11,-32) }, outline, 1.7);
            canvas.Polygon(0x77918aff, stackalloc Vector2[] { Point(-13,-58), Point(-8,-66), Point(5,-64), Point(8,-43), Point(2,-36), Point(-9,-41) });
            canvas.Polygon(0xd2b58aff, stackalloc Vector2[] { Point(4,-63), Point(12,-63), Point(21,-56), Point(11,-44), Point(2,-49) }, outline, 1.15);
            canvas.Polygon(0xebd2a1ff, stackalloc Vector2[] { Point(7,-61), Point(15,-60), Point(17,-56), Point(10,-50) });
            canvas.Line(6,-60,10,-51,0xfff0bcff,1.2);
            canvas.Line(-12,-38,12,-38,0x2a3031ff,3);
            canvas.Polygon(0xcc9d5aff, stackalloc Vector2[] { Point(-1,-40), Point(4,-40), Point(5,-36), Point(0,-34), Point(-3,-37) }, 0x47362dff, .9);
            canvas.Polygon(0x4c6b70ff, stackalloc Vector2[] { Point(-13,-65), Point(-16,-76), Point(-6,-88), Point(4,-89), Point(16,-80),
                Point(14,-69), Point(7,-64), Point(-4,-64) }, outline, 1.6);
            canvas.Polygon(0x879d94ff, stackalloc Vector2[] { Point(-14,-75), Point(-7,-86), Point(3,-89), Point(14,-80), Point(5,-83),
                Point(-4,-79), Point(-7,-67) });
            canvas.Polygon(turned ? 0x394e53ffu : 0x19272dffu, stackalloc Vector2[] { Point(2,-81), Point(13,-80), Point(14,-73),
                Point(9,-66), Point(0,-70), Point(-3,-75) });
            if (!turned)
            {
                canvas.Polygon(0xc79f75ff, stackalloc Vector2[] { Point(7,-78), Point(12,-77), Point(14,-73), Point(11,-70), Point(7,-71) });
                canvas.Line(8,-76,12,-76,0xffeabaff,1.15);
            }
            canvas.Line(-13,-65,6,-65,flash ? 0xe5f1ccffu : 0x8da99dffu,1.05);
            DrawLantern(canvas, time, lantern, turned);
        }

        private static void DrawGatekeeper(NightCanvas canvas, double recoil, bool flash)
        {
            const uint outline = 0x241a22ff;
            uint gleam = flash ? 0xffefc7ffu : 0xae7752ffu;
            canvas.Polygon(0x443138ff, stackalloc Vector2[] { Point(-22,-57), Point(8,-60), Point(22,-33), Point(27,-9), Point(17,-17),
                Point(11,-10), Point(5,-18), Point(-3,-12), Point(-8,-20), Point(-20,-13), Point(-24,-27) }, outline, 1.9);
            canvas.Polygon(0x713b39ff, stackalloc Vector2[] { Point(-15,-40), Point(14,-40), Point(14,-29), Point(19,-18), Point(5,-23),
                Point(1,-17), Point(-4,-27), Point(-13,-22) }, outline, 1.1);
            canvas.Polygon(flash ? 0xa98972ffu : 0x4b4148ffu, stackalloc Vector2[] { Point(-21,-61), Point(-9,-70), Point(12,-67),
                Point(23,-56), Point(18,-34), Point(-14,-31) }, outline, 2);
            canvas.Polygon(0x786465ff, stackalloc Vector2[] { Point(-15,-59), Point(-7,-67), Point(7,-64), Point(18,-55), Point(12,-43),
                Point(-3,-39), Point(-14,-45) }, outline, 1.15);
            canvas.Polygon(0x94807aff, stackalloc Vector2[] { Point(-12,-57), Point(-5,-63), Point(2,-59), Point(-3,-48), Point(-13,-49) });
            canvas.Polygon(0x615055ff, stackalloc Vector2[] { Point(3,-59), Point(13,-55), Point(13,-49), Point(5,-46), Point(-1,-47) });
            canvas.Line(-12,-43,12,-45,gleam,1.4);
            canvas.Line(-8,-36,14,-39,0x221923ff,2.6);
            canvas.Polygon(flash ? 0xc59b79ffu : 0x665557ffu, stackalloc Vector2[] { Point(-30-recoil*.2,-60), Point(-24,-67), Point(-11,-67),
                Point(-5,-58), Point(-13,-48), Point(-27,-48), Point(-34,-51) }, outline, 1.7);
            canvas.Polygon(0x947165ff, stackalloc Vector2[] { Point(-29,-58), Point(-23,-65), Point(-12,-64), Point(-9,-59), Point(-19,-56), Point(-29,-54) });
            canvas.Line(-29,-52,-15,-54,gleam,1.3);
            canvas.Polygon(0x705759ff, stackalloc Vector2[] { Point(12,-67), Point(24,-68), Point(31,-61), Point(28,-51), Point(16,-47), Point(11,-53) }, outline, 1.8);
            canvas.Line(17,-64,25,-64,gleam,1.25);
            canvas.Polygon(0x4d3c45ff, stackalloc Vector2[] { Point(-28,-49), Point(-16,-49), Point(-15,-37), Point(-22-recoil*.3,-27),
                Point(-29-recoil*.3,-30), Point(-31,-41) }, outline, 1.5);
            canvas.Line(-28-recoil*.24,-35,-21,-34,gleam,1.1);
            canvas.Polygon(0x655155ff, stackalloc Vector2[] { Point(-12,-65), Point(-15,-82), Point(-10,-89), Point(-14,-98), Point(-3,-93),
                Point(5,-94), Point(14,-101), Point(13,-91), Point(20,-83), Point(17,-73), Point(10,-65), Point(-3,-62) }, outline, 2);
            canvas.Polygon(0xa27860ff, stackalloc Vector2[] { Point(-12,-82), Point(-5,-91), Point(13,-94), Point(15,-86), Point(6,-81), Point(-3,-82) });
            canvas.Polygon(0x30252dff, stackalloc Vector2[] { Point(0,-82), Point(14,-85), Point(17,-80), Point(12,-71), Point(7,-69), Point(4,-75) });
            canvas.Line(1,-79,13,-82,flash ? 0xfff5b9ffu : 0xffab64ffu,2);
            canvas.Line(12,-77,10,-72,0xcf764dff,1.1);
            canvas.Line(-12,-66,9,-64,gleam,1.05);
        }

        private static (double angle, double extension) WeaponPose(NightActionState action, int side, double time,
            NightEnemyMode enemyMode, int enemyFrame, NightAttackSpec attack)
        {
            if (attack != null)
            {
                int end = action.Windup + attack.Active;
                int reverse = action.Kind == NightActionKind.Light2 ? -1 : 1;
                bool windingUp = action.Frame <= action.Windup;
                double progress = windingUp ? 0 : Math.Clamp((action.Frame - action.Windup - .45) / attack.Active, 0, 1);
                double offset = (progress * 2 - 1) * attack.HalfArc * reverse;
                var aim = ProjectDirection(action.Angle + offset);
                double angle = Math.Atan2(aim.Y, aim.X * side);
                double wind = windingUp ? .77 * action.Frame / action.Windup : 0;
                double recovery = Math.Clamp((double)(action.Frame - end) / attack.Recovery, 0, 1);
                return (angle * (1 - recovery) - wind - .36 * recovery,
                    8 + Math.Sin(Math.PI * progress) * 12 + (action.Frame >= end ? 5 * (1 - recovery) : 0));
            }

            return enemyMode switch
            {
                NightEnemyMode.Telegraph => (-1.74 + Math.Min(enemyFrame / 44.0, .75), 14),
                NightEnemyMode.Recover => (.91 * Math.Max(.12, 1 - enemyFrame / 40.0), 15),
                NightEnemyMode.Broken => (1.12, 13),
                _ => (-.51 + Math.Sin(time * 5) * .055, 11)
            };
        }

        private static void DrawWeapon(NightCanvas canvas, double angle, double extension, bool enemy, bool flash)
        {
            double shoulderX = enemy ? 19 : 15, shoulderY = enemy ? -52 : -53;
            double handX = shoulderX + Math.Cos(angle) * extension;
            double handY = shoulderY + Math.Sin(angle) * extension * .78;
            double elbowX = (shoulderX + handX) * .5 + 3, elbowY = (shoulderY + handY) * .5 + 5;
            canvas.Line(shoulderX,shoulderY,elbowX,elbowY,enemy ? 0x57424affu : 0x617d79ffu,enemy ? 10 : 7);
            canvas.Line(elbowX,elbowY,handX,handY,enemy ? 0x886759ffu : 0xb4aa85ffu,enemy ? 8 : 6);
            canvas.Save();
            canvas.Translate(handX, handY);
            canvas.Rotate(angle);
            int length = enemy ? 51 : 59;
            canvas.Line(-6,0,10,0,enemy ? 0x302125ffu : 0x423a32ffu,5);
            canvas.Line(4,-7,10,6,enemy ? 0xe3995fffu : 0xdfb474ffu,2.6);
            canvas.Polygon(enemy ? (flash ? 0xdcc5a0ffu : 0x876f69ffu) : 0xa5b6aeffu,
                stackalloc Vector2[] { Point(10,-4), Point(length-13,-6), Point(length,-3), Point(length-7,3), Point(length-13,4), Point(10,3) },0x211c23ff,1.3);
            canvas.Polygon(enemy ? 0xbf937bffu : 0xe8e1bfffu,
                stackalloc Vector2[] { Point(10,-4), Point(length-13,-6), Point(length,-3), Point(length-11,-1), Point(10,0) });
            canvas.Line(13,1,length-10,1,enemy ? 0xdc8863ffu : 0x596d6dffu,1);
            canvas.Restore();
        }
    }
}
