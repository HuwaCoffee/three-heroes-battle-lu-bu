using System;

namespace NightTrial
{
    internal sealed partial class NightCombat
    {
        private const double AirTerrainClearance = 12;
        private const double NearbyLandingDistance = 40;

        private void BeginJump(NightPlayer player, NightPoint? horizontalVelocity = null,
            double? grappleHeight = null, NightPoint? grappleOrigin = null)
        {
            double ground = ArenaSpace.GroundHeight(player.Position);
            player.Air = new NightAirMotion
            {
                Height = Math.Max(ground, grappleHeight ?? ground),
                VerticalSpeed = _settings.JumpGravity * _settings.JumpDuration * .5,
                HorizontalVelocity = horizontalVelocity ?? default,
                GrappleOrigin = grappleOrigin ?? (horizontalVelocity.HasValue ? player.Position : null)
            };
            _grappleLandingJumpFramesLeft = 0;
            _input.Consume(NightInputAction.Jump);
        }

        private void StepAirMotion(NightPlayer player)
        {
            ref var air = ref player.Air;
            if (air.Height is not { } height)
                return;

            double gravity = _settings.JumpGravity;
            double nextHeight = height + air.VerticalSpeed - gravity * .5;
            air.VerticalSpeed -= gravity;

            if (air.HorizontalVelocity.Length > MoveThreshold)
            {
                double retention = _settings.GrappleJumpVelocityRetention;
                var steer = _input.Move * WalkSpeed * (1 - retention);
                air.HorizontalVelocity = TryMoveInGrappleAir(player, air.HorizontalVelocity, Math.Min(height, nextHeight))
                    ? air.HorizontalVelocity * retention + steer
                    : default;
            }

            if (nextHeight > ArenaSpace.GroundHeight(player.Position))
                air.Height = nextHeight;
            else
                PlacePlayerOnGround();
        }

        private bool TryMoveInGrappleAir(NightPlayer player, NightPoint delta, double height)
        {
            var from = player.Position;
            var to = from + delta;
            if (!ArenaSpace.IsBulletInside(to) || !ArenaSpace.IsProjectilePathClear(from, to, height + AirTerrainClearance))
                return false;

            player.Position = to;
            return true;
        }

        internal void PlacePlayerOnGround()
        {
            var player = Player;
            var grappleOrigin = player.ActionKind == NightActionKind.GrapplePull ? player.Action.Start : player.Air.GrappleOrigin;
            if (grappleOrigin is { } origin)
            {
                var ground = ArenaSpace.ClampDropPosition(player.Position);
                player.Position = NightPoint.Distance(ground, player.Position) <= NearbyLandingDistance ? ground : origin;
            }
            player.Air = default;
            _grappleLandingJumpFramesLeft = 0;
        }
    }
}
