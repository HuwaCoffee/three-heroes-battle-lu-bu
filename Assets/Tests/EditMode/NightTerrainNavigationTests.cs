using System;
using System.Collections.Generic;
using NightTrial.World3D;
using NUnit.Framework;
using UnityEngine;

public sealed class NightTerrainNavigationTests
{
    private const float SlopeLimit = 36f;
    private const float AbyssHeight = 1.5f;
    private const float Tolerance = 0.001f;

    [Test]
    public void FlatTerrainAllowsMovementBeyondTheOriginalArena()
    {
        var size = new Vector3(180f, 12f, 200f);
        var grid = CreateGrid(181, 201, size, (_, _) => 4f);
        var start = new Vector3(90f, 4f, 100f);

        Vector3 landed = grid.ResolveWorldMove(start, new Vector3(30f, 0f, 20f));

        Assert.That(landed.x, Is.EqualTo(120f).Within(Tolerance));
        Assert.That(landed.z, Is.EqualTo(120f).Within(Tolerance));
        Assert.That(landed.y, Is.EqualTo(4f).Within(Tolerance));
    }

    [Test]
    public void GentleRampAllowsUphillMovementWithIncreasingHeight()
    {
        float grade = Mathf.Tan(22f * Mathf.Deg2Rad);
        var size = new Vector3(30f, 12f, 10f);
        var grid = CreateGrid(31, 11, size, (x, _) => 2f + Mathf.Clamp(x - 5f, 0f, 10f) * grade);
        var position = new Vector3(6f, grid.SampleHeight(6f, 5f), 5f);

        for (int step = 0; step < 4; step++)
        {
            Vector3 landed = grid.ResolveWorldMove(position, new Vector3(2f, 0f, 0f));

            Assert.That(landed.x, Is.EqualTo(position.x + 2f).Within(Tolerance));
            Assert.That(landed.y, Is.GreaterThan(position.y));
            position = landed;
        }

        Vector3 plateau = grid.ResolveWorldMove(position, new Vector3(3f, 0f, 0f));
        Assert.That(plateau.x, Is.EqualTo(17f).Within(Tolerance));
        Assert.That(plateau.y, Is.EqualTo(2f + 10f * grade).Within(Tolerance));
    }

    [Test]
    public void SteepCliffBlocksHeadOnMovement()
    {
        float grade = Mathf.Tan(65f * Mathf.Deg2Rad);
        var size = new Vector3(20f, 12f, 20f);
        var grid = CreateGrid(81, 81, size, (x, _) => 2f + Mathf.Clamp(x - 8f, 0f, 2f) * grade);
        var start = new Vector3(5f, 2f, 10f);

        Vector3 landed = grid.ResolveWorldMove(start, new Vector3(9f, 0f, 0f));

        Assert.That(grid.SampleSlopeAngle(9f, 10f), Is.EqualTo(65f).Within(Tolerance));
        Assert.That(landed.x, Is.InRange(7f, 8f));
        Assert.That(landed.z, Is.EqualTo(start.z).Within(Tolerance));
        Assert.That(grid.IsWalkable(landed.x, landed.z), Is.True);
    }

    [Test]
    public void ObliqueMovementSlidesAlongTheTangentOfADiagonalCliff()
    {
        float grade = Mathf.Tan(65f * Mathf.Deg2Rad);
        float diagonal = 1f / Mathf.Sqrt(2f);
        var size = new Vector3(20f, 12f, 20f);
        var grid = CreateGrid(81, 81, size, (x, z) =>
            2f + Mathf.Clamp((x + z) * diagonal - 10f, 0f, 2f) * grade);
        var start = new Vector3(6.5f, 2f, 6.5f);

        Vector3 landed = grid.ResolveWorldMove(start, new Vector3(6f, 0f, 1.5f));

        Assert.That(landed.x, Is.GreaterThan(8f));
        Assert.That(landed.z, Is.LessThan(start.z));
        Assert.That(grid.IsWalkable(landed.x, landed.z), Is.True);
    }

    [Test]
    public void LowGroundIsBlockedEvenWhenItsSlopeIsGentle()
    {
        var size = new Vector3(24f, 8f, 14f);
        var grid = CreateGrid(49, 29, size, (x, _) => 2.5f - Mathf.Clamp(x - 6f, 0f, 8f) * 0.25f);
        var start = new Vector3(4f, 2.5f, 7f);

        Vector3 landed = grid.ResolveWorldMove(start, new Vector3(14f, 0f, 0f));

        Assert.That(grid.SampleSlopeAngle(12f, 7f), Is.LessThan(SlopeLimit));
        Assert.That(landed.x, Is.InRange(8f, 10f));
        Assert.That(landed.y, Is.GreaterThanOrEqualTo(AbyssHeight));
        Assert.That(grid.IsWalkable(12f, 7f), Is.False);
    }

    [Test]
    public void SingleFrameDashCannotTunnelThroughAOneSampleRidge()
    {
        var size = new Vector3(12f, 8f, 4f);
        var grid = CreateGrid(97, 9, size, (x, _) => x == 6f ? 4f : 2f);
        var start = new Vector3(2f, 2f, 2f);
        var dash = new Vector3(8f, 0f, 0f);
        const float footprintRadius = 0.05f;

        Vector3 landed = grid.ResolveWorldMove(start, dash, footprintRadius);

        Assert.That(grid.IsWalkable(start.x + dash.x, start.z, footprintRadius), Is.True);
        Assert.That(landed.x, Is.InRange(5f, 6f - Tolerance));
        Assert.That(grid.IsWalkable(landed.x, landed.z, footprintRadius), Is.True);
    }

    [Test]
    public void NearestWalkableSearchRecoversFromAnAbyss()
    {
        var size = new Vector3(14f, 8f, 10f);
        var grid = CreateGrid(29, 21, size, (x, _) => 0.5f + Mathf.Clamp(x - 5f, 0f, 4f) * 0.45f);
        var preferred = new Vector3(6f, 0f, 5f);

        bool found = grid.TryFindNearestWalkable(preferred, 4f, out Vector3 recovered);

        Assert.That(found, Is.True);
        Assert.That(grid.IsWalkable(recovered.x, recovered.z), Is.True);
        Assert.That(recovered.x, Is.EqualTo(8.25f).Within(Tolerance));
        Assert.That(recovered.y, Is.EqualTo(grid.SampleHeight(recovered.x, recovered.z)).Within(Tolerance));
    }

    [Test]
    public void MoveRecoversAnUnwalkableStartEvenWithZeroDisplacement()
    {
        var size = new Vector3(10f, 8f, 10f);
        var grid = CreateGrid(11, 11, size, (_, _) => 3f);
        var outside = new Vector3(-0.2f, 0f, 5f);

        Vector3 recovered = grid.ResolveWorldMove(outside, Vector3.zero);

        Assert.That(grid.IsWalkable(recovered.x, recovered.z), Is.True);
        Assert.That(recovered.x, Is.EqualTo(0.55f).Within(Tolerance));
        Assert.That(recovered.y, Is.EqualTo(3f).Within(Tolerance));
    }

    [Test]
    public void FootprintCannotExtendOutsideTerrainBounds()
    {
        var size = new Vector3(8f, 4f, 8f);
        var grid = CreateGrid(9, 9, size, (_, _) => 3f);

        Assert.That(grid.IsWalkable(0.2f, 4f, 0f), Is.True);
        Assert.That(grid.IsWalkable(0.2f, 4f, 0.35f), Is.False);
    }

    [Test]
    public void GrayscaleSamplingKeepsUnityBottomRowInTheSouth()
    {
        var pixels = new[] { Gray(0), Gray(64), Gray(128), Gray(255) };

        float[,] heights = NightHeightGrid.SampleGrayscaleHeights(pixels, 2, 2, 3, 0);

        Assert.That(heights[0, 0], Is.Zero);
        Assert.That(heights[0, 2], Is.EqualTo(64f / 255f).Within(Tolerance));
        Assert.That(heights[2, 0], Is.EqualTo(128f / 255f).Within(Tolerance));
        Assert.That(heights[2, 2], Is.EqualTo(1f));
        Assert.That(heights[1, 1], Is.EqualTo((64f + 128f + 255f) / (4f * 255f)).Within(Tolerance));
    }

    [Test]
    public void HeightAndNormalAccountForTerrainOriginAndNonSquareSpacing()
    {
        var size = new Vector3(20f, 10f, 5f);
        var origin = new Vector3(40f, 5f, -20f);
        var grid = CreateGrid(11, 11, size, (x, z) => 2f + 0.15f * x + 0.3f * z, origin);
        var expectedNormal = new Vector3(-0.15f, 1f, -0.3f).normalized;

        float height = grid.SampleHeight(49.5f, -18.5f);
        Vector3 normal = grid.SampleNormal(49.5f, -18.5f);

        Assert.That(height, Is.EqualTo(5f + 2f + 0.15f * 9.5f + 0.3f * 1.5f).Within(Tolerance));
        Assert.That(Vector3.Distance(normal, expectedNormal), Is.LessThan(Tolerance));
    }

    [Test]
    public void BelShirVestigeRampsConnectTheBasinToBothHighGrounds()
    {
        var config = ScriptableObject.CreateInstance<NightTerrainConfig>();
        try
        {
            var grid = LoadBelShirVestige(config);
            Vector2 anchor = config.WorldOriginXZ;
            Assert.That(grid.SampleHeight(anchor.x, anchor.y), Is.EqualTo(4f).Within(.1f));
            Assert.That(grid.IsWalkable(anchor.x, anchor.y), Is.True);

            const float spacing = .35f;
            var frontier = new Queue<Vector2Int>();
            var visited = new HashSet<Vector2Int> { Vector2Int.zero };
            frontier.Enqueue(Vector2Int.zero);
            bool reachedMidNorth = false, reachedMidSouth = false, reachedNorth = false, reachedSouth = false;
            while (frontier.Count > 0 && !(reachedMidNorth && reachedMidSouth && reachedNorth && reachedSouth))
            {
                Vector2Int cell = frontier.Dequeue();
                Vector2 from = anchor + (Vector2)cell * spacing;
                float height = grid.SampleHeight(from.x, from.y);
                bool onMid = Mathf.Abs(height - 8f) < .1f;
                reachedMidNorth |= onMid && from.x is > 64f and < 85f && from.y is > 151f and < 172f;
                reachedMidSouth |= onMid && from.x is > 95f and < 116f && from.y is > 28f and < 49f;
                reachedNorth |= height > 11.9f && from.x is > 22f and < 50f && from.y is > 160f and < 176f;
                reachedSouth |= height > 11.9f && from.x is > 130f and < 158f && from.y is > 24f and < 40f;
                for (int z = -1; z <= 1; z++)
                for (int x = -1; x <= 1; x++)
                {
                    var direction = new Vector2Int(x, z);
                    Vector2Int next = cell + direction;
                    if (visited.Contains(next))
                        continue;
                    Vector2 destination = anchor + (Vector2)next * spacing;
                    if (!grid.IsWalkable(destination.x, destination.y))
                        continue;
                    var landed = grid.ResolveWorldMove(new Vector3(from.x, height, from.y),
                        new Vector3(x * spacing, 0f, z * spacing));
                    if ((new Vector2(landed.x, landed.z) - destination).sqrMagnitude > Tolerance * Tolerance)
                        continue;

                    visited.Add(next);
                    frontier.Enqueue(next);
                }
            }

            string reached = $"mid north/south: {reachedMidNorth}/{reachedMidSouth}, high north/south: {reachedNorth}/{reachedSouth}";
            TestContext.WriteLine($"Bel'Shir at {config.MaxWalkableSlopeAngle}°, {visited.Count} traversable nodes, {reached}");
            Assert.That(reachedMidNorth && reachedMidSouth && reachedNorth && reachedSouth, Is.True, reached);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(config);
        }
    }

    [Test]
    public void BelShirVestigeCliffSlidesAndAbyssStopsADash()
    {
        var config = ScriptableObject.CreateInstance<NightTerrainConfig>();
        try
        {
            var grid = LoadBelShirVestige(config);
            Vector3 cliffSlide = grid.ResolveWorldMove(new Vector3(67f, 8f, 170f), new Vector3(-14f, 0f, 4f));
            Vector3 abyssStop = grid.ResolveWorldMove(new Vector3(30f, 12f, 175f), new Vector3(-23f, 0f, 0f));

            Assert.That(grid.SampleSlopeAngle(59.8f, 170f), Is.GreaterThan(60f));
            Assert.That(cliffSlide.x, Is.InRange(57f, 64f));
            Assert.That(cliffSlide.z, Is.GreaterThan(172f));
            Assert.That(cliffSlide.y, Is.LessThan(9f));
            Assert.That(grid.IsWalkable(cliffSlide.x, cliffSlide.z), Is.True);
            Assert.That(grid.IsWalkable(7f, 175f), Is.False);
            Assert.That(grid.SampleHeight(7f, 175f), Is.LessThan(config.MinWalkableHeight));
            Assert.That(abyssStop.x, Is.GreaterThan(15f));
            Assert.That(grid.IsWalkable(abyssStop.x, abyssStop.z), Is.True);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(config);
        }
    }

    private static NightHeightGrid LoadBelShirVestige(NightTerrainConfig config)
    {
        const string path = "Assets/NightTrial3D/Maps/BelShirVestigeLE_Heightmap.png";
        var image = new Texture2D(2, 2, TextureFormat.RGBA32, false, true);
        try
        {
            Assert.That(image.LoadImage(System.IO.File.ReadAllBytes(path)), Is.True);
            Assert.That(image.width, Is.EqualTo(144));
            Assert.That(image.height, Is.EqualTo(160));
            float[,] heights = NightHeightGrid.SampleGrayscaleHeights(image.GetPixels32(), image.width,
                image.height, config.HeightmapResolution, config.SmoothPasses);
            return NightHeightGrid.FromNormalizedHeights(heights, Vector3.zero, config.TerrainSize,
                config.MaxWalkableSlopeAngle, config.MinWalkableHeight);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(image);
        }
    }

    private static NightHeightGrid CreateGrid(
        int columns, int rows, Vector3 size, Func<float, float, float> heightAt, Vector3 origin = default)
    {
        var heights = new float[rows, columns];
        for (int z = 0; z < rows; z++)
        {
            for (int x = 0; x < columns; x++)
            {
                float localX = x * size.x / (columns - 1);
                float localZ = z * size.z / (rows - 1);
                heights[z, x] = heightAt(localX, localZ) / size.y;
            }
        }

        return NightHeightGrid.FromNormalizedHeights(heights, origin, size, SlopeLimit, AbyssHeight);
    }

    private static Color32 Gray(byte value) => new Color32(value, value, value, 255);
}
