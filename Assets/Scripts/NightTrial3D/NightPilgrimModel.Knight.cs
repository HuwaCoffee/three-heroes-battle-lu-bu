using UnityEngine;

namespace NightTrial.World3D
{
    internal sealed partial class NightPilgrimModel
    {
        private void BuildKnightBody(Material wool, Material binding, Material lining, Material scarf,
            Material leather, Material brass)
        {
            var plate = Paint("Knight forged steel", new Color32(114, 135, 148, 255), .46f);
            var edge = Paint("Knight polished steel", new Color32(168, 185, 192, 255), .42f);

            BuildKnightHelmet(plate, edge, scarf);
            Piece("Knight arming coat", _chest, _cloth, new(0f, .035f, 0f), new(.62f, .48f, .35f), wool);
            FacetedPanel("Knight ridged breastplate", _chest, plate, new(0f, .069f, .228f), .038f,
                new(-.153f, .22f, .128f), new(-.27f, .158f, .095f), new(-.224f, -.025f, .15f),
                new(-.085f, -.112f, .159f), new(.032f, -.148f, .166f), new(.225f, -.002f, .149f),
                new(.269f, .151f, .098f), new(.157f, .22f, .129f));
            Piece("Knight breastplate ridge", _chest, _block, new(.015f, .007f, .219f),
                new(.031f, .18f, .030f), edge, new(-12f, 0f, 7f));
            Piece("Knight girdle", _chest, _block, new(0f, -.195f, .023f), new(.50f, .086f, .32f), leather);
            Piece("Knight girdle rivet", _chest, _rounded, new(.12f, -.195f, .17f), new(.047f, .047f, .03f), brass);

            Piece("Knight narrow shoulder plate", _chest, _cloth, new(.278f, .17f, .003f),
                new(.285f, .135f, .295f), plate, new(0f, 0f, 21f));
            for (int lame = 0; lame < 3; lame++)
            {
                var shoulder = new Vector3(-.290f - .048f * lame, .206f - .061f * lame, .011f);
                var size = new Vector3(.305f - .043f * lame, .122f, .359f - .052f * lame);
                Piece("Knight overlapping shoulder lame", _chest, _cloth, shoulder, size,
                    lame == 0 ? edge : plate, new(0f, 0f, -26f));
            }

            Piece("Knight wrapped collar", _chest, _rounded, new(0f, .273f, .021f), new(.438f, .145f, .395f), scarf);
            FacetedPanel("Knight draped front scarf", _chest, scarf, new(-.038f, .247f, .202f), .04f,
                new(-.218f, .271f, .084f), new(-.15f, .198f, .163f), new(-.027f, .179f, .205f),
                new(.104f, .224f, .171f), new(.154f, .267f, .12f), new(.072f, .316f, .145f),
                new(-.109f, .312f, .152f));
            var back = Joint("Knight scarf fall", _chest);
            back.localRotation = Quaternion.Euler(0f, 180f, 0f);
            FacetedPanel("Knight scarf fall", back, scarf, new(.066f, .030f, .220f), .035f,
                new(-.106f, .261f, .112f), new(-.092f, -.137f, .171f), new(-.036f, -.186f, .192f),
                new(.114f, -.267f, .20f), new(.165f, -.191f, .197f), new(.214f, .209f, .123f),
                new(.093f, .295f, .154f));

            KnightSkirtPanel(_rightCoat, wool, binding, lining, .037f);
            KnightSkirtPanel(_leftCoat, wool, binding, lining, -.027f);
        }

        private void BuildKnightHelmet(Material plate, Material edge, Material interior)
        {
            var shell = Loft("Knight helmet shell", 10, 18f, new(-.46f, .88f, .92f), new(-.05f, 1f, 1f),
                new(.29f, .83f, .85f), new(.5f, .39f, .48f));
            Piece("Knight fitted helmet shell", _head, shell, new(0f, .087f, -.020f),
                new(.367f, .405f, .358f), plate);
            Piece("Knight nape plate", _head, _cloth, new(0f, -.065f, -.079f), new(.332f, .123f, .263f), plate,
                new(-12f, 0f, 0f));
            Piece("Knight visor opening", _head, _block, new(0f, .087f, .148f), new(.309f, .074f, .081f), interior);

            FacetedPanel("Knight angular brow", _head, edge, new(0f, .145f, .196f), .026f,
                new(-.153f, .152f, .108f), new(-.155f, .106f, .161f), new(0f, .098f, .204f),
                new(.155f, .106f, .161f), new(.153f, .152f, .108f), new(0f, .182f, .166f));
            FacetedPanel("Knight hinged visor", _head, plate, new(0f, -.010f, .21f), .034f,
                new(-.16f, .073f, .151f), new(-.142f, -.073f, .124f), new(0f, -.117f, .173f),
                new(.142f, -.073f, .124f), new(.16f, .073f, .151f), new(0f, .055f, .214f));
            foreach (float side in new[] { -1f, 1f })
            {
                Piece("Knight visor pivot", _head, _rounded, new(side * .17f, .083f, .094f),
                    new(.038f, .048f, .047f), edge);
            }
        }

        private void KnightSkirtPanel(Transform joint, Material wool, Material binding, Material lining, float slope)
        {
            FacetedPanel("Knight overlapping blue tabard", joint, wool, new(0f, -.185f, .218f), .023f,
                new(-.139f, .087f, .151f), new(-.134f, -.425f - slope, .197f),
                new(-.029f, -.466f - slope, .228f), new(.149f, -.414f + slope, .166f),
                new(.135f, -.039f, .141f), new(.094f, .083f, .164f));
            FacetedPanel("Knight applied hem binding", joint, binding, new(-.017f, -.419f - slope, .227f), .006f,
                new(-.126f, -.385f - slope, .201f), new(-.126f, -.411f - slope, .200f),
                new(-.029f, -.452f - slope, .236f), new(.130f, -.402f + slope, .175f),
                new(.129f, -.377f + slope, .179f), new(-.032f, -.426f - slope, .237f));
            var back = Joint("Knight rear tabard", joint);
            back.localRotation = Quaternion.Euler(0f, 180f, 0f);
            FacetedPanel("Knight layered rear tabard", back, lining, new(0f, -.16f, .184f), .025f,
                new(-.14f, .08f, .131f), new(-.135f, -.379f + slope, .183f),
                new(.041f, -.439f + slope, .202f), new(.135f, -.368f - slope, .169f),
                new(.115f, .077f, .127f));
        }

        private void BuildKnightLimbDetails(Material binding, Material leather)
        {
            var cuff = Paint("Knight bracer iron", new Color32(102, 116, 125, 255), .35f);
            foreach (Limb arm in new[] { _rightArm, _leftArm })
            {
                Piece("Knight fitted bracer", arm.Lower, _cloth, new(0f, .50f, -.054f),
                    new(.159f, .64f, .112f), cuff);
                Piece("Knight bracer strap", arm.Lower, _block, new(0f, .25f, 0f),
                    new(.186f, .111f, .19f), leather);
            }
            foreach (Limb leg in new[] { _rightLeg, _leftLeg })
            {
                Piece("Knight diagonal boot wrap", leg.Lower, _block, new(0f, .41f, -.027f),
                    new(.176f, .068f, .176f), binding, new(0f, 0f, 14f));
                Piece("Knight crossed boot wrap", leg.Lower, _block, new(0f, .65f, -.027f),
                    new(.172f, .066f, .176f), binding, new(0f, 0f, -14f));
            }
        }

        // The outline runs counterclockwise in joint-local XY. Two closed faces give the
        // armor and fabric thickness, and the center controls the ridge without extra geometry.
        private void FacetedPanel(string name, Transform joint, Material material, Vector3 center, float thickness,
            params Vector3[] outline)
        {
            int edgeCount = outline.Length;
            Vector3 depth = Vector3.back * thickness;
            var vertices = new Vector3[edgeCount * 12];
            var indices = new int[vertices.Length];
            int index = 0;

            for (int i = 0; i < edgeCount; i++)
            {
                Vector3 a = outline[i];
                Vector3 b = outline[(i + 1) % edgeCount];
                AddTriangle(center, a, b);
                AddTriangle(center + depth, b + depth, a + depth);
                AddTriangle(a, a + depth, b + depth);
                AddTriangle(a, b + depth, b);
            }

            var mesh = new Mesh { name = name, vertices = vertices, triangles = indices };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            _meshes.Add(mesh);
            Piece(name, joint, mesh, Vector3.zero, Vector3.one, material);

            void AddTriangle(Vector3 a, Vector3 b, Vector3 c)
            {
                vertices[index] = a;
                vertices[index + 1] = b;
                vertices[index + 2] = c;
                indices[index] = index;
                indices[index + 1] = index + 1;
                indices[index + 2] = index + 2;
                index += 3;
            }
        }
    }
}
