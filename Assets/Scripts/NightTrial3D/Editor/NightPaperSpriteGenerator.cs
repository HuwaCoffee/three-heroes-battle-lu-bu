using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NightTrial.World3D.Editor
{
    internal static class NightPaperSpriteGenerator
    {
        private const string Folder = "Assets/NightTrial3D/Sprites";
        private const uint Ink = 0x171c24ff;
        private static readonly Vector2 _feet = new(.5f, .04f);
        private static readonly Vector2 _center = new(.5f, .5f);

        internal static (Sprite Pilgrim, Sprite Gatekeeper, Sprite Flame, Sprite Orb, Sprite Weapon,
            Sprite Medicine, Sprite Shadow, Sprite Spark) EnsureAllSprites()
        {
            if (!AssetDatabase.IsValidFolder(Folder))
                AssetDatabase.CreateFolder("Assets/NightTrial3D", "Sprites");

            return (
                Ensure("Pilgrim_Paper", 384, _feet, DrawPilgrim),
                Ensure("Gatekeeper_Paper", 384, _feet, DrawGatekeeper),
                Ensure("Brazier_Flame", 256, new Vector2(.5f, .13f), DrawFlame),
                Ensure("Loot_Orb", 256, _center, DrawOrb),
                Ensure("Loot_Weapon", 256, _center, DrawWeapon),
                Ensure("Loot_Medicine", 256, _center, DrawMedicine),
                Ensure("Ground_Shadow", 256, _center, DrawShadow),
                Ensure("Hit_Spark", 256, _center, DrawSpark));
        }

        private static Sprite Ensure(string name, int resolution, Vector2 pivot, Action<Paper> paint)
        {
            string assetPath = $"{Folder}/{name}.png";
            if (!File.Exists(assetPath))
            {
                var paper = new Paper(resolution);
                paint(paper);
                var texture = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
                try
                {
                    texture.SetPixels32(paper.Finish());
                    texture.Apply();
                    File.WriteAllBytes(assetPath, texture.EncodeToPNG());
                }
                finally
                {
                    Object.DestroyImmediate(texture);
                }
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
            }

            var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            if (importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single ||
                !importer.alphaIsTransparency || importer.mipmapEnabled || importer.filterMode != FilterMode.Bilinear ||
                importer.wrapMode != TextureWrapMode.Clamp || importer.textureCompression != TextureImporterCompression.Uncompressed ||
                settings.spritePixelsPerUnit != 100f || settings.spritePivot != pivot ||
                settings.spriteAlignment != (int)SpriteAlignment.Custom || settings.spriteMeshType != SpriteMeshType.FullRect ||
                settings.spriteGenerateFallbackPhysicsShape)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.ReadTextureSettings(settings);
                settings.spritePixelsPerUnit = 100f;
                settings.spriteAlignment = (int)SpriteAlignment.Custom;
                settings.spritePivot = pivot;
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteGenerateFallbackPhysicsShape = false;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath)
                ?? throw new InvalidOperationException($"无法导入渡夜纸片 Sprite {assetPath}");
        }

        private static void DrawPilgrim(Paper p)
        {
            p.Shape(0x374b54ff, (111,169), (83,154), (64,126), (52,105), (23,86), (53,89), (35,64), (67,76),
                (55,51), (88,65), (118,91), (144,140));
            p.Fill(0x526f73ff, (107,160), (86,150), (70,121), (44,85), (72,103), (58,78), (95,98), (118,146));
            p.Line(2, 0x89a098ff, (100,157), (78,133), (66,113), (44,94));
            p.Line(2, 0x273843ff, (79,91), (93,113), (97,132));

            p.Shape(0x253640ff, (117,100), (142,89), (151,58), (145,33), (156,19), (154,12),
                (128,12), (122,22), (124,53), (110,70));
            p.Shape(0x45555dff, (107,105), (132,91), (127,72), (114,50), (112,28), (119,19),
                (115,11), (88,11), (86,20), (92,31), (91,53), (98,78));
            p.Fill(0x202834ff, (94,29), (109,29), (116,19), (113,14), (89,14), (89,20));
            p.Line(3, 0x81918aff, (103,65), (100,43), (102,34));
            p.Line(2, 0xb98c55ff, (91,21), (106,22), (112,19));
            p.Line(2, 0x657a7aff, (126,22), (139,21), (150,18));

            p.Shape(0x344953ff, (112,165), (143,166), (160,150), (153,126), (159,86), (144,70),
                (119,77), (114,94), (101,79), (85,87), (100,121), (95,148));
            p.Fill(0x5b7778ff, (112,157), (135,160), (139,136), (121,115), (113,84), (103,91), (107,128));
            p.Fill(0x233740ff, (141,151), (154,143), (149,127), (154,91), (145,78), (135,97), (130,124));
            p.Line(2, 0x89a095ff, (106,87), (117,113), (134,140));
            p.Shape(0x615045ff, (100,116), (150,128), (152,118), (99,106));
            p.Shape(0xceaa70ff, (120,120), (132,123), (134,114), (122,110));
            p.Fill(0x4e4240ff, (124,117), (130,119), (131,115), (124,113));
            p.Line(2, 0xd1b278ff, (106,113), (114,115));
            p.Line(2, 0xb79463ff, (137,121), (143,123));

            p.Shape(0x393d48ff, (102,154), (115,139), (105,121), (84,113), (80,116), (76,128), (92,139));
            p.Shape(0xa67346ff, (108,161), (118,154), (116,144), (103,138), (88,143), (91,153));
            p.Fill(0xe0b476ff, (101,157), (111,158), (113,151), (96,145), (93,150));
            p.Line(2, 0xffd48aff, (96,151), (102,155), (110,155));
            p.Shape(0x9d7451ff, (86,126), (93,120), (86,111), (73,112), (70,118), (77,124));
            p.Radial(76, 94, 37, 39, 0xffad4a61);
            p.Line(4, Ink, (62,104), (60,113), (73,118), (83,111), (83,105));
            p.Line(2, 0xc48b58ff, (62,105), (62,113), (73,116), (81,110), (81,105));
            p.Shape(0x96734fff, (61,107), (82,107), (88,80), (78,73), (65,74), (56,81));
            p.Shape(0xf8bb6bff, (65,102), (78,102), (83,81), (73,78), (61,83));
            p.Fill(0xffedadff, (68,84), (66,91), (73,100), (72,91), (78,95), (80,85), (73,81));
            p.Line(2, 0x523b37ff, (64,106), (68,77));
            p.Line(2, 0x523b37ff, (78,105), (75,76));

            p.Shape(0x586c70ff, (145,159), (161,154), (173,132), (187,133), (193,123),
                (181,116), (167,117), (153,128), (142,139));
            p.Shape(0xb1804aff, (145,160), (162,158), (167,151), (165,143), (152,140), (139,151));
            p.Fill(0xe3b77bff, (145,156), (160,155), (162,151), (150,146), (143,150));
            p.Line(2.3f, 0xdcb173ff, (159,137), (169,127), (179,127));
            DrawBlade(p, false);
            p.Shape(0xba8b5fff, (181,132), (191,136), (197,133), (197,125), (189,120), (182,124));
            p.Line(2, 0xe7b983ff, (184,130), (192,132));

            p.Shape(0x46646cff, (103,157), (95,182), (99,209), (115,227), (130,236), (149,228),
                (159,214), (168,200), (158,194), (157,176), (148,162), (128,155));
            p.Fill(0x6d8584ff, (102,205), (118,225), (130,231), (147,225), (154,215), (131,218),
                (117,207), (104,183));
            p.Fill(0x283d46ff, (106,184), (115,202), (126,213), (146,214), (163,200), (149,194),
                (151,171), (136,160), (117,166));
            p.Shape(0xb38769ff, (130,201), (149,198), (153,192), (158,186), (152,182), (152,175),
                (140,168), (129,177), (124,187));
            p.Fill(0xd1a783ff, (135,195), (149,195), (152,188), (146,181), (135,185));
            p.Line(2, 0x283039ff, (139,191), (150,192));
            p.Line(1.8f, 0xffdb9fff, (147,188), (151,189));
            p.Shape(0x4c6d72ff, (115,178), (134,170), (152,175), (151,164), (136,155), (114,156), (102,165));
            p.Line(2, 0x9eb4a6ff, (104,213), (117,224), (131,228), (143,224));
            p.Line(2, 0x829e92ff, (111,170), (126,163), (138,165));
            p.Line(2, 0xc3a577ff, (117,159), (119,164));
            p.Line(2, 0xc3a577ff, (124,157), (125,162));
        }

        private static void DrawGatekeeper(Paper p)
        {
            p.Shape(0x401f2cff, (101,174), (76,162), (47,122), (36,74), (21,46), (47,51), (42,32),
                (68,43), (80,36), (113,74), (142,148));
            p.Fill(0x732f3cff, (96,164), (76,151), (51,113), (40,65), (33,52), (59,76), (74,101), (110,142));
            p.Line(3, 0x9e4b4bff, (74,148), (60,124), (52,101), (42,71));

            p.Shape(0x352e38ff, (129,94), (157,96), (172,66), (166,37), (178,25), (180,12),
                (147,11), (137,18), (140,51), (125,66));
            p.Shape(0x46404aff, (92,104), (131,90), (126,68), (113,49), (111,24), (105,12), (73,11),
                (72,20), (85,31), (79,60));
            p.Shape(0x73303eff, (86,69), (101,79), (118,72), (117,60), (105,43), (84,46));
            p.Fill(0xa05d50ff, (88,66), (101,72), (113,68), (105,54), (93,52));
            p.Shape(0x542b37ff, (142,66), (153,76), (168,71), (170,58), (159,42), (140,48));
            p.Line(3, 0xc18663ff, (90,45), (103,42), (111,48));
            p.Line(2.5f, 0x95634fff, (148,37), (160,38), (166,45));
            p.Line(2.5f, 0x896758ff, (74,18), (92,21), (105,20));
            p.Line(2.5f, 0x896758ff, (145,17), (161,20), (175,17));

            p.Shape(0x38313bff, (100,174), (146,188), (169,159), (156,120), (164,95), (154,76), (133,82),
                (122,72), (96,84), (75,83), (92,113), (82,144));
            p.Shape(0x632e39ff, (101,171), (129,177), (155,167), (157,150), (148,125), (132,112), (106,126), (91,151));
            p.Fill(0x9b5050ff, (97,154), (111,169), (131,169), (151,159), (139,153), (119,155), (111,145));
            p.Fill(0x422633ff, (96,146), (117,141), (138,143), (152,152), (145,132), (131,122), (112,128));
            p.Line(3, 0xc1825dff, (98,155), (112,166), (133,168), (150,160));
            p.Line(2.5f, 0xa75b4bff, (106,132), (129,124), (146,134));
            for (int i = 0; i < 3; i++)
                p.Shape(i % 2 == 0 ? 0x61313dffu : 0x703643ffu, (95,123 - 9 * i), (122,114 - 9 * i),
                    (155,124 - 9 * i), (154,116 - 9 * i), (123,107 - 9 * i), (94,116 - 9 * i));
            p.Shape(0x9b6248ff, (123,108), (136,100), (130,89), (118,96));
            p.Fill(0xe1a873ff, (124,104), (132,100), (128,95), (122,98));

            p.Shape(0x4f3441ff, (93,159), (107,145), (89,123), (80,106), (61,108), (56,124), (68,147));
            p.Shape(0x753a45ff, (85,182), (102,174), (110,160), (99,145), (81,143), (55,150), (55,166), (70,174));
            p.Fill(0xac6261ff, (61,163), (83,175), (96,169), (102,160), (88,162), (70,151), (58,154));
            p.Line(3, 0xe19c6fff, (57,162), (83,175), (96,170), (103,160));
            p.Line(5, 0x322631ff, (62,150), (81,156), (91,164));
            p.Shape(0x6d3b48ff, (65,135), (83,128), (87,120), (77,106), (62,108), (56,115));
            p.Line(2, 0xc58164ff, (60,124), (77,119), (82,122));
            p.Shape(0x40313dff, (62,114), (77,108), (77,100), (71,91), (60,95), (55,103));

            p.Shape(0x4a333fff, (147,175), (174,174), (188,147), (198,140), (201,127), (183,118),
                (169,132), (154,133));
            p.Shape(0x7c3b45ff, (159,183), (181,186), (193,171), (200,162), (188,148), (169,145),
                (149,152), (146,169));
            p.Fill(0xac5956ff, (153,170), (177,183), (188,171), (192,163), (176,165), (164,155), (151,155));
            p.Line(3, 0xe49b6aff, (151,170), (176,182), (186,177), (196,163));
            p.Line(3, 0xb67b63ff, (172,142), (178,135), (189,135));
            DrawBlade(p, true);
            p.Shape(0x52414aff, (188,140), (201,141), (208,136), (207,125), (196,120), (188,127));
            p.Line(3, 0xbc7e60ff, (191,136), (202,136));

            p.Shape(0x8f6156ff, (117,191), (101,201), (94,221), (95,242), (105,227), (111,217), (125,209));
            p.Shape(0x9c6e5aff, (147,209), (161,218), (173,241), (177,227), (169,205), (155,190));
            p.Fill(0xd7a57cff, (99,229), (104,223), (110,214), (104,214));
            p.Fill(0xdfaa7dff, (173,234), (170,219), (158,205), (162,216));
            p.Line(2, 0x60444aff, (105,221), (111,211), (118,208));
            p.Line(2, 0x60444aff, (173,221), (166,209), (160,205));
            p.Shape(0x513440ff, (112,198), (119,216), (138,223), (157,210), (166,190),
                (162,176), (147,161), (132,162), (121,177));
            p.Fill(0x936064ff, (116,198), (123,213), (136,219), (153,212), (153,203), (134,205), (125,192));
            p.Fill(0x28232eff, (127,195), (138,200), (157,199), (162,192), (157,177), (146,173), (132,180));
            p.Shape(0x815259ff, (126,183), (139,179), (162,187), (162,176), (150,165), (133,168));
            p.Line(3.6f, 0xfa914dff, (132,188), (142,187), (156,191), (161,195));
            p.Line(1.8f, 0xffd470ff, (144,189), (156,193));
            p.Line(2, 0xe9a271ff, (132,171), (145,169), (154,175));
            p.Line(2, 0x452d3aff, (137,174), (137,168));
            p.Line(2, 0x452d3aff, (145,175), (146,168));
            p.Line(2, 0xa87460ff, (120,205), (126,213), (139,216));
        }

        private static void DrawBlade(Paper p, bool heavy)
        {
            if (heavy)
            {
                p.Shape(0x4d434cff, (199,138), (185,130), (165,101), (166,92), (174,93), (201,122));
                p.Shape(0x9c6550ff, (183,148), (189,155), (213,132), (209,125), (201,127));
                p.Shape(0x555661ff, (192,151), (201,183), (232,218), (250,219), (246,191), (212,140), (204,138));
                p.Fill(0x9f9692ff, (197,153), (207,180), (234,213), (245,215), (240,196), (218,168), (207,148));
                p.Fill(0xd5b9a0ff, (213,145), (228,166), (246,191), (249,216), (241,195), (218,168));
                p.Line(3, 0x433d4cff, (199,157), (222,185), (240,204));
                p.Line(2, 0xbd7658ff, (185,151), (204,133), (210,131));
            }
            else
            {
                p.Shape(0x493d42ff, (187,130), (191,123), (165,96), (156,97), (155,104), (180,129));
                p.Shape(0xbd915bff, (179,144), (184,150), (202,134), (199,128), (194,129));
                p.Shape(0x72858aff, (189,147), (202,173), (240,213), (251,217), (248,203), (212,152), (199,138));
                p.Fill(0xc2d0caff, (195,148), (209,170), (246,211), (244,204), (213,161), (201,143));
                p.Line(2, 0x425a64ff, (199,151), (219,176), (244,206));
                p.Line(2, 0xebdfb8ff, (203,144), (221,165), (244,198));
                p.Line(2, 0xe4b97dff, (183,144), (195,133));
                p.Line(2, 0x95745bff, (162,101), (173,111), (184,124));
            }
        }

        private static void DrawFlame(Paper p)
        {
            p.Radial(127, 100, 115, 100, 0xff8a3550);
            p.Fill(0xe7582fed, (103,29), (81,43), (71,61), (76,80), (66,104), (94,92), (94,122),
                (117,151), (117,181), (144,150), (150,123), (170,139), (165,105), (185,86), (179,57), (156,35));
            p.Fill(0xf99b47ff, (104,37), (91,51), (85,69), (95,57), (108,83), (109,112), (133,148),
                (132,115), (150,105), (153,121), (160,91), (172,74), (158,47), (134,34));
            p.Fill(0xffd77dff, (108,40), (101,56), (111,74), (117,61), (123,94), (138,110), (138,82),
                (150,67), (157,79), (153,55), (133,39));
            p.Fill(0xfff0b6ff, (117,41), (113,57), (124,72), (127,92), (132,71), (144,55), (134,42));
            p.Fill(0xffb666dd, (87,136), (94,153), (98,148), (94,137));
            p.Fill(0xffc974bb, (160,155), (166,173), (171,164), (168,155));
        }

        private static void DrawOrb(Paper p)
        {
            p.Radial(128, 128, 97, 107, 0x9bdcf87d);
            p.Ellipse(128, 128, 58, 68, 0x294358da);
            p.Line(5, 0xbde7ebf5, (128,203), (179,177), (194,123), (175,75), (127,52), (81,75), (62,125),
                (80,178), (128,203));
            p.Shape(0x96dcf2ff, (128,189), (170,127), (128,62), (84,128));
            p.Fill(0xe7fff7ff, (128,185), (149,130), (128,109), (89,128));
            p.Fill(0x50749bff, (128,109), (165,127), (129,67));
            p.Fill(0x73adc9ff, (89,126), (128,108), (126,70));
            p.Line(3, 0xfff7d6ff, (128,185), (149,130), (128,110));
        }

        private static void DrawWeapon(Paper p)
        {
            p.Shape(0x6d5552ff, (53,58), (63,47), (113,87), (115,101), (105,108));
            p.Shape(0xc49663ff, (84,114), (94,126), (131,93), (126,82), (114,85));
            p.Shape(0x7f9daaff, (102,118), (130,153), (185,201), (219,215), (209,190), (168,145), (120,100));
            p.Fill(0xc5e0e1ff, (111,118), (143,150), (214,211), (203,191), (163,148), (121,106));
            p.Line(4, 0x496679ff, (119,120), (167,168), (210,208));
            p.Line(4, 0xf0d6a0ff, (93,120), (124,89));
            p.Line(3, 0xd19a60ff, (56,59), (100,98));
        }

        private static void DrawMedicine(Paper p)
        {
            p.Radial(128, 109, 79, 85, 0xffa0785c);
            p.Shape(0x886050ff, (106,179), (105,204), (150,204), (151,177));
            p.Fill(0xbf9167ff, (110,200), (143,200), (147,187), (111,184));
            p.Shape(0xc47563ff, (100,179), (157,179), (157,158), (174,139), (181,83),
                (166,59), (135,49), (101,53), (76,69), (75,105), (83,138), (101,157));
            p.Fill(0xf29e77ff, (81,103), (98,120), (123,109), (149,119), (173,110), (175,83), (163,64), (130,56), (101,61), (84,74));
            p.Fill(0x9c574eff, (112,64), (148,66), (169,84), (173,110), (174,82), (162,66), (136,58));
            p.Line(4, 0xffdab2ff, (106,152), (91,132), (87,107));
            p.Line(4, 0xffdab2ff, (100,82), (97,72), (114,67));
            p.Shape(0xf6c993ff, (127,133), (149,110), (128,87), (106,108));
            p.Line(3, 0xa66255ff, (117,109), (137,109));
            p.Line(3, 0xa66255ff, (127,99), (127,120));
            p.Line(4, 0xe8b587ff, (101,172), (155,172));
        }

        private static void DrawShadow(Paper p) => p.Radial(128, 128, 119, 84, 0x0a111adb);

        private static void DrawSpark(Paper p)
        {
            p.Radial(128, 128, 105, 104, 0xffffff74);
            p.Fill(0xffffffe0, (128,226), (144,145), (221,128), (143,111), (128,28),
                (111,111), (32,128), (111,144));
            p.Fill(0xffffffad, (185,185), (141,129), (174,79), (128,114), (79,79),
                (111,127), (82,177), (127,143));
        }

        private sealed class Paper
        {
            private const int DesignSize = 256;
            private const int Supersample = 2;
            private readonly int _resolution, _size;
            private readonly float _scale;
            private readonly Color32[] _pixels;

            internal Paper(int resolution)
            {
                _resolution = resolution;
                _size = resolution * Supersample;
                _scale = _size / (float)DesignSize;
                _pixels = new Color32[_size * _size];
            }

            internal void Shape(uint color, params (float x, float y)[] points)
            {
                Fill(color, points);
                var ink = ColorOf(Ink);
                for (int i = 0; i < points.Length; i++)
                    Stroke(points[i], points[(i + 1) % points.Length], 2.7f, ink);
            }

            internal void Fill(uint rgba, params (float x, float y)[] points)
            {
                var color = ColorOf(rgba);
                float minY = points[0].y, maxY = minY;
                foreach (var point in points)
                {
                    minY = Mathf.Min(minY, point.y);
                    maxY = Mathf.Max(maxY, point.y);
                }
                var cuts = new float[points.Length];
                for (int y = Pixel(minY); y <= Pixel(maxY); y++)
                {
                    float row = (y + .5f) / _scale;
                    int count = 0;
                    for (int i = 0; i < points.Length; i++)
                    {
                        var a = points[i];
                        var b = points[(i + 1) % points.Length];
                        if ((a.y <= row) != (b.y <= row))
                            cuts[count++] = a.x + (b.x - a.x) * ((row - a.y) / (b.y - a.y));
                    }
                    Array.Sort(cuts, 0, count);
                    for (int i = 0; i + 1 < count; i += 2)
                        for (int x = Pixel(cuts[i]); x <= Pixel(cuts[i + 1]); x++)
                            Blend(x, y, color);
                }
            }

            internal void Line(float width, uint rgba, params (float x, float y)[] points)
            {
                var color = ColorOf(rgba);
                for (int i = 1; i < points.Length; i++)
                    Stroke(points[i - 1], points[i], width, color);
            }

            private void Stroke((float x, float y) a, (float x, float y) b, float width, Color32 color)
            {
                float radius = width * .5f;
                var delta = new Vector2(b.x - a.x, b.y - a.y);
                if (delta.sqrMagnitude < .001f)
                    return;
                int endX = Pixel(Mathf.Max(a.x, b.x) + radius);
                int endY = Pixel(Mathf.Max(a.y, b.y) + radius);
                for (int y = Pixel(Mathf.Min(a.y, b.y) - radius); y <= endY; y++)
                for (int x = Pixel(Mathf.Min(a.x, b.x) - radius); x <= endX; x++)
                {
                    var from = new Vector2((x + .5f) / _scale - a.x, (y + .5f) / _scale - a.y);
                    float t = Mathf.Clamp01(Vector2.Dot(delta, from) / delta.sqrMagnitude);
                    if ((from - delta * t).sqrMagnitude <= radius * radius)
                        Blend(x, y, color);
                }
            }

            internal void Ellipse(float x, float y, float rx, float ry, uint color) => PaintEllipse(x, y, rx, ry, color, false);
            internal void Radial(float x, float y, float rx, float ry, uint color) => PaintEllipse(x, y, rx, ry, color, true);

            private void PaintEllipse(float cx, float cy, float rx, float ry, uint rgba, bool radial)
            {
                var ink = ColorOf(rgba);
                int endX = Pixel(cx + rx), endY = Pixel(cy + ry);
                for (int y = Pixel(cy - ry); y <= endY; y++)
                for (int x = Pixel(cx - rx); x <= endX; x++)
                {
                    float dx = ((x + .5f) / _scale - cx) / rx;
                    float dy = ((y + .5f) / _scale - cy) / ry;
                    float squaredDistance = dx * dx + dy * dy;
                    if (squaredDistance >= 1f)
                        continue;
                    var color = ink;
                    if (radial)
                        color.a = (byte)(ink.a * (1f - squaredDistance) * (1f - squaredDistance));
                    Blend(x, y, color);
                }
            }

            private int Pixel(float value) => Mathf.Clamp(Mathf.FloorToInt(value * _scale), 0, _size - 1);

            private void Blend(int x, int y, Color32 ink)
            {
                int at = y * _size + x;
                Color32 under = _pixels[at];
                if (ink.a == 255 || under.a == 0)
                {
                    _pixels[at] = ink;
                    return;
                }
                int remaining = under.a * (255 - ink.a) / 255;
                int alpha = ink.a + remaining;
                _pixels[at] = new Color32((byte)((ink.r * ink.a + under.r * remaining) / alpha),
                    (byte)((ink.g * ink.a + under.g * remaining) / alpha), (byte)((ink.b * ink.a + under.b * remaining) / alpha), (byte)alpha);
            }

            internal Color32[] Finish()
            {
                var result = new Color32[_resolution * _resolution];
                for (int y = 0; y < _resolution; y++)
                for (int x = 0; x < _resolution; x++)
                {
                    int r = 0, g = 0, b = 0, alpha = 0;
                    for (int dy = 0; dy < Supersample; dy++)
                    for (int dx = 0; dx < Supersample; dx++)
                    {
                        Color32 sample = _pixels[(y * Supersample + dy) * _size + x * Supersample + dx];
                        r += sample.r * sample.a;
                        g += sample.g * sample.a;
                        b += sample.b * sample.a;
                        alpha += sample.a;
                    }
                    if (alpha != 0)
                        result[y * _resolution + x] = new Color32((byte)(r / alpha), (byte)(g / alpha),
                            (byte)(b / alpha), (byte)((alpha + 2) / (Supersample * Supersample)));
                }
                return result;
            }

            private static Color32 ColorOf(uint rgba) => new((byte)(rgba >> 24), (byte)(rgba >> 16), (byte)(rgba >> 8), (byte)rgba);
        }
    }
}
