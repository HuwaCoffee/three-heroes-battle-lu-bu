using UnityEngine;

namespace NightTrial.World3D
{
    internal sealed partial class NightPilgrimModel
    {
        private void BuildBardBody(Material wool, Material seaming, Material lining, Material leather, Material skin)
        {
            var mustard = Paint("Bard mustard wool", new Color32(202, 141, 49, 255));
            var moss = Paint("Bard moss felt", new Color32(69, 92, 55, 255));
            var chestnut = Paint("Bard chestnut curls", new Color32(105, 63, 40, 255));
            var auburn = Paint("Bard curl highlights", new Color32(149, 88, 51, 255));

            Piece("Bard tailored doublet", _chest, _cloth, new(0f, .039f, 0f), new(.596f, .478f, .340f), wool);
            Piece("Bard collar", _chest, _rounded, new(0f, .265f, 0f), new(.285f, .123f, .263f), lining);
            Piece("Bard neck", _chest, _rounded, new(0f, .310f, .012f), new(.177f, .121f, .162f), skin);
            Piece("Bard front strap", _chest, _block, new(-.025f, .012f, .157f), new(.068f, .531f, .049f), leather,
                new(0f, 0f, 37f));
            Piece("Bard back strap", _chest, _block, new(-.014f, .007f, -.162f), new(.068f, .528f, .056f), leather,
                new(0f, 0f, 37f));
            Piece("Bard strap buckle", _chest, _block, new(-.062f, .055f, .185f), new(.082f, .064f, .027f), seaming,
                new(0f, 0f, 37f));
            for (int button = 0; button < 3; button++)
                Piece("Bard doublet button", _chest, _rounded, new(.021f, .144f - button * .087f, .169f),
                    new(.034f, .032f, .020f), seaming);

            FacetedPanel("Bard mustard shoulder cape", _chest, mustard, new(.218f, .157f, .198f), .024f,
                new(-.052f, .273f, .113f), new(-.049f, .211f, .195f), new(.096f, .131f, .207f),
                new(.351f, .055f, .109f), new(.390f, .126f, .067f), new(.276f, .241f, .004f),
                new(.057f, .302f, .009f));
            var capeBack = Joint("Bard rear shoulder cape", _chest);
            capeBack.localRotation = Quaternion.Euler(0f, 180f, 0f);
            FacetedPanel("Bard rear shoulder cape", capeBack, mustard, new(-.187f, .173f, .176f), .023f,
                new(-.276f, .241f, -.004f), new(-.390f, .126f, -.067f), new(-.349f, .065f, .145f),
                new(-.174f, .091f, .195f), new(.047f, .193f, .115f), new(.052f, .266f, .074f),
                new(-.057f, .302f, -.009f));
            Piece("Bard leaf clasp", _chest, _blade, new(-.015f, .216f, .209f), new(.067f, .118f, .028f), seaming,
                new(0f, 0f, -71f));

            BuildBardCoatTail(_rightCoat, wool, seaming);
            BuildBardCoatTail(_leftCoat, wool, seaming);
            Piece("Bard leather songbook pouch", _hips, _block, new(.197f, .008f, -.195f), new(.205f, .276f, .121f), leather,
                new(0f, -16f, -12f));
            Piece("Bard songbook pages", _hips, _block, new(.185f, .094f, -.217f), new(.179f, .103f, .076f), seaming,
                new(0f, -16f, -12f));

            Piece("Bard face", _head, _rounded, new(0f, .061f, .018f), new(.311f, .375f, .328f), skin);
            Piece("Bard nose", _head, _block, new(0f, .056f, .172f), new(.061f, .074f, .076f), skin,
                new(11f, 0f, 0f));
            Piece("Bard hair mass", _head, _rounded, new(0f, .144f, -.057f), new(.354f, .305f, .310f), chestnut);
            foreach (float side in new[] { -1f, 1f })
            {
                Piece("Bard ear", _head, _rounded, new(side * .141f, .044f, .026f), new(.070f, .089f, .083f), skin);
                Piece("Bard cheek curl", _head, _rounded, new(side * .135f, .111f, .089f),
                    new(.087f, .149f, .104f), chestnut, new(9f, 0f, side * 18f));
                Piece("Bard crown curl", _head, _rounded, new(side * .079f, .191f, .132f),
                    new(.101f, .109f, .090f), auburn, new(18f, 0f, side * 25f));
                Piece("Bard eye", _head, _block, new(side * .060f, .080f, .165f),
                    new(.049f, .019f, .021f), chestnut, new(0f, side * 19f, side * 8f));
                Piece("Bard eyebrow", _head, _block, new(side * .061f, .111f, .161f),
                    new(.062f, .017f, .019f), chestnut, new(0f, side * 20f, side * 12f));
                Piece("Bard smile corner", _head, _block, new(side * .036f, -.030f, .166f),
                    new(.043f, .014f, .015f), chestnut, new(0f, side * 14f, side * 23f));
            }
            Piece("Bard smile", _head, _block, new(0f, -.037f, .171f), new(.060f, .017f, .015f), chestnut);
            var felt = Loft("Bard soft slouch cap", 9, 14f, new(-.5f, .81f, .83f), new(-.18f, 1f, 1f),
                new(.16f, 1.1f, .91f), new(.47f, .72f, .71f));
            Piece("Bard forest-green cap", _head, felt, new(-.033f, .252f, -.015f),
                new(.413f, .157f, .365f), moss, new(-9f, 0f, -13f));
            Piece("Bard cap brim", _head, _cloth, new(-.011f, .220f, .104f),
                new(.305f, .045f, .205f), moss, new(-11f, 0f, -13f));
            FacetedPanel("Bard short ochre feather", _head, seaming, new(-.187f, .302f, .076f), .010f,
                new(-.250f, .363f, .072f), new(-.210f, .271f, .077f), new(-.151f, .235f, .090f),
                new(-.174f, .311f, .088f));
        }

        private void BuildBardCoatTail(Transform root, Material wool, Material seaming)
        {
            FacetedPanel("Bard split coat tail", root, wool, new(0f, -.137f, .191f), .023f,
                new(-.134f, .072f, .130f), new(-.136f, -.310f, .132f), new(-.072f, -.375f, .181f),
                new(.132f, -.327f, .160f), new(.132f, .073f, .145f));
            Piece("Bard coat rear lining", root, _cloth, new(0f, -.135f, -.098f), new(.319f, .391f, .163f), wool);
            Piece("Bard coat hem piping", root, _block, new(.044f, -.344f, .169f), new(.213f, .020f, .017f), seaming,
                new(0f, 0f, 14f));
        }

        private Limb MakeBardArm(string side, Material linen, Material skin)
        {
            var arm = new Limb(_body, side + " arm", .34f, .34f);
            Piece("Bard linen sleeve", arm.Upper, _rounded, new(0f, .51f, 0f), new(.225f, 1.20f, .235f), linen);
            Piece("Bard rolled cuff", arm.Lower, _cloth, new(0f, .142f, 0f), new(.193f, .325f, .193f), linen);
            Piece("Bard bare forearm", arm.Lower, _rounded, new(0f, .57f, 0f), new(.142f, .928f, .151f), skin);
            Piece("Bard fretting hand", arm.End, _rounded, Vector3.zero, new(.104f, .128f, .105f), skin);
            return arm;
        }

        private Transform BuildBardLute(Material brass)
        {
            var lute = Joint(NightRoster.TravelLuteName, _chest);
            var soundboard = Paint("Lute honey spruce", new Color32(218, 160, 79, 255));
            var walnut = Paint("Lute walnut", new Color32(102, 63, 39, 255));
            var ebony = Paint("Lute dark details", new Color32(43, 32, 26, 255));
            var strings = Paint("Lute strings", new Color32(234, 218, 176, 255));

            var outline = new[]
            {
                new Vector3(-.084f, .088f, .039f), new Vector3(-.163f, -.045f, .035f),
                new Vector3(-.152f, -.139f, .035f), new Vector3(-.080f, -.206f, .039f),
                new Vector3(.079f, -.206f, .039f), new Vector3(.152f, -.139f, .035f),
                new Vector3(.162f, -.045f, .035f), new Vector3(.083f, .088f, .039f),
                new Vector3(0f, .158f, .041f),
            };
            FacetedPanel("Lute walnut bowl", lute, walnut, new(0f, -.066f, .042f), .116f, outline);
            var top = Joint("Lute soundboard", lute, new(0f, 0f, .0085f));
            top.localScale = new(.95f, .96f, 1f);
            FacetedPanel("Lute spruce face", top, soundboard, new(0f, -.069f, .048f), .012f, outline);

            var round = Loft("Lute sound hole disc", 10, 0f, new(-.5f, 1f, 1f), new(.5f, 1f, 1f));
            Piece("Lute rosette", lute, round, new(0f, -.026f, .055f), new(.116f, .009f, .116f), brass, new(90f, 0f, 0f));
            Piece("Lute sound hole", lute, round, new(0f, -.026f, .064f), new(.090f, .009f, .090f), ebony, new(90f, 0f, 0f));
            Piece("Lute bridge", lute, _block, new(0f, -.150f, .064f), new(.143f, .030f, .033f), walnut);
            Piece("Lute short fretboard", lute, _block, new(0f, .230f, .048f), new(.105f, .303f, .050f), ebony);
            Piece("Lute headstock", lute, _block, new(0f, .414f, .046f), new(.121f, .108f, .069f), walnut,
                new(-9f, 0f, 0f));
            for (int fret = 0; fret < 4; fret++)
                Piece("Lute fret", lute, _block, new(0f, .146f + fret * .047f, .069f), new(.103f, .010f, .006f), brass);
            for (int stringIndex = 0; stringIndex < 4; stringIndex++)
            {
                float x = (stringIndex - 1.5f) * .013f;
                float side = stringIndex % 2 == 0 ? -1f : 1f;
                Piece("Lute string", lute, _block, new(x, .125f, .076f), new(.006f, .551f, .006f), strings);
                Piece("Lute tuning peg", lute, _rounded, new(side * .064f, .393f + (stringIndex / 2) * .044f, .041f),
                    new(.037f, .024f, .022f), brass);
            }
            return lute;
        }

        private void PlaceLute(Transform joint, Vector3 position, Vector3 angles)
        {
            if (_lute.parent != joint)
                _lute.SetParent(joint, false);
            _lute.SetLocalPositionAndRotation(position, Quaternion.Euler(angles));
        }
    }
}
