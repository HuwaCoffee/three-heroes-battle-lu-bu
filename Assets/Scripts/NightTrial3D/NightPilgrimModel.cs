using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NightTrial.World3D
{
    internal sealed partial class NightPilgrimModel : IDisposable
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
        private readonly List<Mesh> _meshes = new();
        private readonly List<(Material Material, Color Color)> _palette = new();
        private readonly Material _surface;
        private readonly Mesh _block, _cloth, _rounded, _blade;
        private readonly Transform _root, _body, _hips, _chest, _head, _rightCoat, _leftCoat, _sword;
        private readonly Limb _rightArm, _leftArm, _rightLeg, _leftLeg;
        private readonly Transform[] _weapons = new Transform[NightRoster.WeaponCount];
        private readonly Transform _buckler, _lute;
        private NightWeaponKind? _visibleWeapon;
        private float _lastFlash = -1f;

        internal NightRole Role { get; }
        internal Vector3 LeftHandWorld => _leftArm.End.position;
        private Material _wandGem;
        private NightElement _wandElement;
        internal void SetVisible(bool visible) => _root.gameObject.SetActive(visible);

        internal NightPilgrimModel(Transform parent, Material surface, NightRole role)
        {
            _surface = surface;
            Role = role;
            _root = Joint(NightRoster.Name(role) + " · 低模", parent);
            _root.localScale = role switch
            {
                NightRole.Rogue => new Vector3(.81f, .93f, .85f),
                NightRole.SmokeMage => new Vector3(.91f, 1.04f, .92f),
                NightRole.Bard => new Vector3(.92f, 1f, .94f),
                _ => new Vector3(1.06f, 1f, 1f)
            };
            _body = Joint("Body", _root);
            _hips = Joint("Hips", _body);
            _chest = Joint("Chest", _hips, new Vector3(0f, .35f, .015f));
            _head = Joint("Hood", _chest, new Vector3(0f, .34f, .015f));
            _rightCoat = Joint("Right Coat", _hips, new Vector3(.15f, .03f, -.015f));
            _leftCoat = Joint("Left Coat", _hips, new Vector3(-.15f, .03f, -.015f));

            _block = Loft("Beveled plate", 4, 45f, new(-.5f, .82f, .82f), new(-.35f, 1f, 1f),
                new(.35f, 1f, 1f), new(.5f, .82f, .82f));
            _cloth = Loft("Cloth taper", 6, 30f, new(-.5f, .70f, .82f), new(.30f, 1f, 1f), new(.5f, .77f, .87f));
            _rounded = Loft("Faceted round", 7, 0f, new(-.5f, .53f, .56f), new(-.26f, .95f, .95f),
                new(.20f, 1f, 1f), new(.5f, .52f, .58f));
            _blade = Loft("Beveled blade", 6, 30f, new(-.5f, .82f, .92f), new(.23f, .68f, 1f),
                new(.42f, .43f, .72f), new(.5f, .025f, .08f));

            var colors = role switch
            {
                NightRole.Knight => (new Color32(54, 74, 121, 255), new Color32(149, 133, 99, 255), new Color32(29, 40, 65, 255)),
                NightRole.Rogue => (new Color32(56, 69, 65, 255), new Color32(128, 152, 92, 255), new Color32(38, 48, 48, 255)),
                NightRole.SmokeMage => (new Color32(83, 69, 90, 255), new Color32(177, 136, 139, 255), new Color32(53, 43, 58, 255)),
                NightRole.Bard => (new Color32(41, 83, 89, 255), new Color32(195, 148, 76, 255), new Color32(44, 62, 63, 255)),
                _ => (new Color32(82, 88, 99, 255), new Color32(171, 123, 84, 255), new Color32(57, 61, 71, 255))
            };
            var coat = Paint("Outer coat", colors.Item1);
            var coatEdge = Paint("Trim", colors.Item2);
            var hood = Paint("Inner coat", colors.Item3);
            var dark = Paint("Charcoal cloth", new Color32(34, 42, 46, 255));
            var leather = Paint("Leather", new Color32(81, 61, 49, 255));
            var bronze = Paint("Warm brass", new Color32(174, 117, 64, 255), .35f);
            var steel = Paint("Iron edge", new Color32(177, 209, 205, 255), .40f);
            var skin = Paint("Ochre", new Color32(180, 128, 93, 255));

            Piece("Tunic", _hips, _cloth, new(0f, .12f, 0f), new(.54f, .34f, .32f), hood);
            Piece("Belt", _hips, _block, new(0f, .11f, 0f), new(.56f, .09f, .34f), leather);
            Piece("Buckle", _hips, _block, new(.02f, .11f, .173f), new(.11f, .08f, .036f), bronze);
            if (role != NightRole.Bard)
                Piece("Tools", _hips, _block, new(.27f, .08f, -.058f), new(.13f, .18f, .17f), leather, new(0f, 0f, -14f));

            if (role == NightRole.Knight)
            {
                BuildKnightBody(coat, coatEdge, hood, dark, leather, bronze);
            }
            else if (role == NightRole.Bard)
            {
                BuildBardBody(coat, coatEdge, hood, leather, skin);
            }
            else
            {
                CoatTail(_rightCoat, coat, coatEdge, 11f);
                CoatTail(_leftCoat, hood, coatEdge, -11f);
                Piece("Wrapped chest", _chest, _cloth, new(0f, .035f, 0f), new(.65f, .48f, .34f), coat);
                Piece("Cross strap", _chest, _block, new(-.028f, .045f, .181f), new(.085f, .45f, .055f), leather, new(0f, 0f, 34f));
                Piece("Neck", _chest, _rounded, new(0f, .278f, 0f), new(.24f, .21f, .22f), skin);
                BuildSilhouette(coat, coatEdge, hood, dark, bronze, steel, skin);
            }

            if (role == NightRole.Bard)
            {
                var linen = Paint("Bard ivory linen", new Color32(212, 194, 159, 255));
                _rightArm = MakeBardArm("Right", linen, skin);
                _leftArm = MakeBardArm("Left", linen, skin);
            }
            else
            {
                _rightArm = MakeArm("Right", coat, leather, dark, coatEdge);
                _leftArm = MakeArm("Left", hood, leather, dark, bronze);
            }
            _rightLeg = MakeLeg("Right", dark, leather, coatEdge);
            _leftLeg = MakeLeg("Left", dark, leather, coatEdge);

            if (role == NightRole.Knight)
                BuildKnightLimbDetails(coatEdge, leather);

            _sword = Joint("Weapon socket", _body);
            BuildWeapons(leather, bronze, steel, hood);
            foreach (var weapon in _weapons)
                if (weapon)
                    weapon.gameObject.SetActive(false);
            _buckler = BuildBuckler(steel, hood, bronze);
            _lute = BuildBardLute(coatEdge);
        }

        private void BuildSilhouette(Material coat, Material trim, Material hood, Material dark,
            Material bronze, Material steel, Material skin)
        {
            if (Role == NightRole.Hunter)
            {
                Piece("Rounded helmet", _head, _rounded, new(0f, .065f, 0f), new(.41f, .42f, .39f), steel);
                Piece("Open brow", _head, _block, new(0f, .076f, .172f), new(.32f, .082f, .105f), dark);
                Piece("Jaw plate", _head, _cloth, new(0f, -.035f, .166f), new(.28f, .115f, .088f), steel);
                Piece("Helmet ridge", _head, _block, new(0f, .137f, .17f), new(.065f, .14f, .055f), bronze);
                Piece("Chest plate", _chest, _cloth, new(0f, .085f, .159f), new(.57f, .31f, .136f), steel);
                Piece("Right shoulder plate", _chest, _block, new(.301f, .113f, .012f), new(.29f, .20f, .29f), hood, new(0f, 0f, -22f));
                Piece("Left shoulder plate", _chest, _block, new(-.302f, .13f, .018f), new(.30f, .24f, .32f), hood, new(0f, 0f, 25f));
                Piece("Rust-red mantle", _chest, _cloth, new(-.12f, -.035f, -.198f), new(.52f, .52f, .09f), trim, new(12f, 0f, -12f));
                return;
            }

            if (Role == NightRole.Rogue)
            {
                var point = Loft("Pointed hood", 5, 18f, new(-.5f, .68f, .80f), new(-.33f, 1f, 1f),
                    new(.02f, .97f, .95f), new(.5f, .018f, .060f));
                Piece("Deep pointed hood", _head, point, new(0f, .10f, -.012f), new(.47f, .56f, .45f), hood, new(-19f, 0f, 0f));
                Piece("Shadowed hood", _head, _rounded, new(0f, .045f, .144f), new(.324f, .28f, .122f), dark);
                Piece("Eyes", _head, _block, new(0f, .071f, .199f), new(.21f, .058f, .056f), skin);
                Piece("Face wrap", _head, _block, new(0f, -.020f, .191f), new(.26f, .11f, .12f), dark);
                Piece("Green collar", _chest, _rounded, new(0f, .234f, .027f), new(.43f, .14f, .29f), trim);
                Piece("Asymmetric shoulder cape", _chest, _cloth, new(-.195f, -.01f, -.122f), new(.51f, .64f, .215f), coat, new(13f, -11f, -32f));
                Piece("Cape lining", _chest, _cloth, new(-.313f, -.137f, -.095f), new(.25f, .43f, .12f), trim, new(15f, -11f, -33f));
                Piece("Cape clasp", _chest, _block, new(-.12f, .14f, .201f), new(.105f, .065f, .033f), bronze, new(0f, 0f, 32f));
                return;
            }

            Piece("Face", _head, _rounded, new(0f, .050f, .03f), new(.30f, .39f, .31f), skin);
            Piece("Hair", _head, _rounded, new(0f, .181f, -.04f), new(.33f, .20f, .30f), dark);
            Piece("Topknot", _head, _rounded, new(.01f, .297f, -.091f), new(.14f, .13f, .14f), dark);
            Piece("Goatee", _head, _cloth, new(0f, -.082f, .139f), new(.107f, .145f, .07f), dark);
            Piece("Nose", _head, _block, new(0f, .059f, .174f), new(.063f, .075f, .078f), skin);
            for (int side = -1; side <= 1; side += 2)
            {
                Piece("Raised split collar", _chest, _cloth, new(side * .146f, .301f, -.063f),
                    new(.207f, .37f, .095f), trim, new(-15f, side * 28f, -side * 34f));
                Piece("Layered robe panel", _hips, _cloth, new(side * .13f, -.287f, -.117f),
                    new(.28f, .77f, .20f), side > 0 ? coat : hood, new(14f, 0f, side * 10f));
            }
            Piece("Layered mantle", _chest, _cloth, new(-.009f, .10f, -.143f), new(.75f, .4f, .163f), hood, new(-8f, 0f, 15f));
            Piece("Collar clasp", _chest, _rounded, new(-.14f, .128f, .204f), new(.09f, .10f, .044f), bronze);
        }

        private Transform BuildBuckler(Material steel, Material face, Material bronze)
        {
            var buckler = Joint("小圆盾", _leftArm.End, new Vector3(0f, 0f, .09f));
            bool knight = Role == NightRole.Knight;
            var disk = Loft("Buckler", knight ? 8 : 12, knight ? 22.5f : 0f,
                new(-.5f, .86f, .86f), new(-.18f, 1f, 1f), new(.5f, .93f, .93f));
            Piece("铁箍", buckler, disk, Vector3.zero, new(.49f, .10f, .49f), knight ? bronze : steel, new(90f, 0f, 0f));
            Piece("盾面", buckler, disk, new(0f, 0f, .05f), new(.41f, .06f, .41f), face, new(90f, 0f, 0f));
            Piece("盾脐", buckler, _rounded, new(0f, 0f, .11f), new(.16f, .16f, .11f), bronze);
            if (knight)
            {
                for (int i = 0; i < 4; i++)
                {
                    float angle = Mathf.PI * (.25f + i * .5f);
                    Vector3 point = new(.150f * Mathf.Cos(angle), .150f * Mathf.Sin(angle), .081f);
                    Piece("盾钉", buckler, _rounded, point, new(.036f, .036f, .021f), bronze);
                }
            }
            return buckler;
        }

        private void BuildWeapons(Material leather, Material bronze, Material steel, Material hood)
        {
            var sword = Joint(NightRoster.WeaponName(NightWeaponKind.Greatsword), _sword);
            _weapons[(int)NightWeaponKind.Greatsword] = sword;
            Piece("Wrapped grip", sword, _block, new(0f, 0f, -.09f), new(.10f, .09f, .44f), leather);
            Piece("Pommel", sword, _rounded, new(0f, 0f, -.31f), new(.12f, .11f, .083f), bronze);
            Piece("Guard", sword, _block, new(0f, 0f, .135f), new(.31f, .087f, .10f), bronze);
            Piece("Blade", sword, _blade, new(0f, 0f, .80f), new(.25f, 1.31f, .076f), steel, new(90f, 0f, 0f));
            Piece("Spine", sword, _blade, new(0f, .041f, .69f), new(.067f, 1.08f, .027f), hood, new(90f, 0f, 0f));

            var dagger = Joint(NightRoster.WeaponName(NightWeaponKind.Dagger), _sword);
            _weapons[(int)NightWeaponKind.Dagger] = dagger;
            Piece("Dagger grip", dagger, _block, new(0f, 0f, -.025f), new(.080f, .078f, .19f), leather);
            Piece("Dagger guard", dagger, _block, new(0f, 0f, .08f), new(.168f, .048f, .075f), bronze);
            Piece("Dagger blade", dagger, _blade, new(0f, 0f, .295f), new(.125f, .39f, .045f), steel, new(90f, 0f, 0f));

            var saber = Joint(NightRoster.WeaponName(NightWeaponKind.Blade), _sword);
            _weapons[(int)NightWeaponKind.Blade] = saber;
            Piece("Saber grip", saber, _block, new(0f, 0f, -.025f), new(.10f, .09f, .23f), leather);
            Piece("Saber guard", saber, _block, new(0f, 0f, .101f), new(.23f, .062f, .08f), bronze);
            Piece("Saber blade", saber, CurvedSaberBlade(), Vector3.zero, Vector3.one, steel, new(90f, 0f, 0f));

            var wand = Joint(NightRoster.WeaponName(NightWeaponKind.PlainStaff), _sword);
            _weapons[(int)NightWeaponKind.PlainStaff] = wand;
            var wood = Paint("Staff walnut", new Color32(91, 70, 56, 255));
            _wandGem = Paint("Staff focus", new Color32(163, 177, 195, 255));
            Piece("Short shaft", wand, _cloth, new(0f, 0f, .036f), new(.098f, .95f, .095f), wood, new(90f, 0f, 0f));
            Piece("Focus collar", wand, _block, new(0f, 0f, .44f), new(.136f, .12f, .09f), bronze);
            Piece("Faceted focus", wand, _rounded, new(0f, 0f, .55f), new(.145f, .19f, .145f), _wandGem, new(90f, 0f, 0f));

            var staff = Joint(NightRoster.WeaponName(NightWeaponKind.SmokeStaff), _sword);
            _weapons[(int)NightWeaponKind.SmokeStaff] = staff;
            Piece("Ashwood shaft", staff, _cloth, new(0f, 0f, -.12f), new(.09f, 1.45f, .09f), leather, new(90f, 0f, 0f));
            Piece("Copper binding", staff, _block, new(0f, 0f, .5f), new(.129f, .12f, .15f), bronze);
            var stone = Paint("Smoke stone", new Color32(126, 111, 152, 255));
            Piece("Smoke stone", staff, _rounded, new(0f, 0f, .79f), new(.102f, .102f, .102f), stone);
            const float radius = .169f;
            for (int i = 0; i < 6; i++)
            {
                float angle = (i + .5f) * Mathf.PI / 3f;
                Vector3 position = new(0f, Mathf.Cos(angle) * radius, .79f + Mathf.Sin(angle) * radius);
                Piece("Censer arch", staff, _block, position, new(.047f, .05f, .20f), bronze, new(angle * Mathf.Rad2Deg, 0f, 0f));
            }
        }

        private Mesh CurvedSaberBlade()
        {
            var blade = Loft("Curved saber blade", 4, 45f,
                new(.128f, .19f, .080f), new(.26f, .25f, .068f), new(.55f, .23f, .060f),
                new(.77f, .20f, .049f), new(.90f, .14f, .032f), new(1.02f, .003f, .003f));
            var vertices = blade.vertices;
            for (int i = 0; i < vertices.Length; i++)
            {
                float length = Mathf.InverseLerp(.128f, 1.02f, vertices[i].y);
                vertices[i].x += .21f * length * length;
            }
            blade.vertices = vertices;
            blade.RecalculateNormals();
            blade.RecalculateBounds();
            return blade;
        }

        internal void Apply(NightPilgrimPose pose, Vector3 facing, float flash, bool fallen, NightWeapon weapon,
            NightOffhand offhand, float? strum, bool concert)
        {
            bool playingInstrument = weapon.IsTravelLute || concert;
            NightWeaponKind? visibleWeapon = playingInstrument ? null : weapon.Kind;
            if (_visibleWeapon != visibleWeapon)
            {
                _visibleWeapon = visibleWeapon;
                for (int i = 0; i < _weapons.Length; i++)
                    if (_weapons[i])
                        _weapons[i].gameObject.SetActive((NightWeaponKind)i == visibleWeapon);
            }
            bool showLute = Role == NightRole.Bard || weapon.IsTravelLute;
            if (_lute.gameObject.activeSelf != showLute)
                _lute.gameObject.SetActive(showLute);
            bool hasShield = offhand == NightOffhand.Buckler && !concert;
            if (_buckler.gameObject.activeSelf != hasShield)
                _buckler.gameObject.SetActive(hasShield);
            _root.rotation = Quaternion.LookRotation(facing);
            _body.localRotation = fallen ? Quaternion.Euler(-8f, 0f, -72f) : Quaternion.identity;
            _body.localPosition = fallen ? new Vector3(.07f, .365f, -.12f) : Vector3.zero;
            _hips.localPosition = pose.Hips;
            _chest.localRotation = Quaternion.Euler(pose.ChestAngles);
            _head.localRotation = Quaternion.Euler(-pose.ChestAngles.x * .33f, -pose.ChestAngles.y * .32f, 0f);
            _rightCoat.localRotation = Quaternion.Euler(-pose.RightFoot.z * 49f, 0f, 8f);
            _leftCoat.localRotation = Quaternion.Euler(-pose.LeftFoot.z * 49f, 0f, -8f);

            Vector3 shoulderRight = InBody(_chest, new Vector3(.282f, .145f, .007f));
            Vector3 shoulderLeft = InBody(_chest, new Vector3(-.282f, .145f, .007f));
            var swordRotation = Quaternion.Euler(-pose.BladePitch, pose.BladeYaw, pose.BladeRoll);
            var leftRotation = Quaternion.Euler(new Vector3(-16f, -17f, 0f) + pose.OffhandAngles);
            bool playingLute = playingInstrument && !hasShield && !fallen && strum.HasValue;
            if (playingLute)
            {
                PlaceLute(_chest, new(.086f, -.085f, .282f), new(8f, 4f, 52f));
                pose.RightHand = InBody(_lute, new(.016f, .013f + strum.Value, .096f));
                pose.LeftHand = InBody(_lute, new(-.027f, .264f, .061f));
                swordRotation = Quaternion.Inverse(_body.rotation) * _lute.rotation;
                leftRotation = swordRotation;
            }
            _rightArm.Place(shoulderRight, pose.RightHand, new Vector3(1f, -.30f, -.17f), swordRotation);
            _sword.SetLocalPositionAndRotation(_rightArm.End.localPosition, swordRotation);
            _leftArm.Place(shoulderLeft, pose.LeftHand, new Vector3(-1f, -.30f, -.17f), leftRotation);
            if (_lute && !playingLute)
            {
                if (weapon.IsTravelLute)
                    PlaceLute(_sword, new(.006f, .015f, -.207f), new(90f, 90f, 0f));
                else
                    PlaceLute(_chest, new(-.064f, -.086f, -.246f), new(-7f, 180f, -32f));
            }
            _rightLeg.Place(pose.Hips + new Vector3(.13f, -.04f, 0f), pose.RightFoot, Vector3.forward,
                Quaternion.Euler(pose.RightBootAngle, 5f, 0f));
            _leftLeg.Place(pose.Hips + new Vector3(-.13f, -.04f, 0f), pose.LeftFoot, Vector3.forward,
                Quaternion.Euler(pose.LeftBootAngle, -5f, 0f));

            if (Mathf.Abs(_lastFlash - flash) > .001f || _wandElement != weapon.Element)
            {
                foreach (var (material, color) in _palette)
                    material.SetColor(BaseColor, Color.Lerp(color, new Color(1f, .54f, .40f), flash * .75f));
                _lastFlash = flash;
                _wandElement = weapon.Element;
                var focus = weapon.Element switch
                {
                    NightElement.Fire => new Color32(239, 132, 70, 255),
                    NightElement.Poison => new Color32(136, 182, 92, 255),
                    _ => new Color32(163, 177, 195, 255)
                };
                _wandGem.SetColor(BaseColor, Color.Lerp(focus, new Color(1f, .54f, .40f), flash * .75f));
            }
        }

        private Vector3 InBody(Transform joint, Vector3 point) => _body.InverseTransformPoint(joint.TransformPoint(point));

        private void CoatTail(Transform joint, Material fabric, Material trim, float roll)
        {
            Piece("Coat panel", joint, _cloth, new(0f, -.16f, -.069f), new(.29f, .46f, .26f), fabric,
                new(18f, 0f, roll));
            Piece("Coat hem", joint, _block, new(0f, -.327f, .015f), new(.195f, .055f, .043f), trim,
                new(18f, 0f, roll));
        }

        private Limb MakeArm(string side, Material sleeve, Material leather, Material glove, Material trim)
        {
            var arm = new Limb(_body, side + " arm", .34f, .34f);
            Piece("Sleeve", arm.Upper, _rounded, new(0f, .54f, 0f), new(.251f, 1.22f, .279f), sleeve);
            Piece("Forearm", arm.Lower, _cloth, new(0f, .5f, 0f), new(.177f, 1.06f, .178f), leather);
            Piece("Cuff", arm.Lower, _block, new(0f, .81f, 0f), new(.197f, .24f, .192f), trim);
            Piece("Glove", arm.End, _rounded, Vector3.zero, new(.135f, .145f, .155f), glove);
            return arm;
        }

        private Limb MakeLeg(string side, Material cloth, Material leather, Material trim)
        {
            var leg = new Limb(_body, side + " leg", .435f, .405f);
            Piece("Trousers", leg.Upper, _cloth, new(0f, .5f, 0f), new(.232f, 1.14f, .231f), cloth);
            Piece("Shin", leg.Lower, _block, new(0f, .53f, 0f), new(.185f, 1.1f, .192f), leather);
            Piece("Boot trim", leg.Lower, _block, new(0f, .31f, -.051f), new(.164f, .17f, .129f), trim);
            Piece("Boot", leg.End, _block, new(0f, -.066f, .069f), new(.198f, .164f, .345f), leather);
            return leg;
        }

        private Material Paint(string name, Color color, float metallic = .03f)
        {
            var material = new Material(_surface) { name = name };
            material.SetColor(BaseColor, color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", metallic > .2f ? .38f : .16f);
            _palette.Add((material, color));
            return material;
        }

        private static Transform Joint(string name, Transform parent, Vector3 position = default)
        {
            var joint = new GameObject(name).transform;
            joint.SetParent(parent, false);
            joint.localPosition = position;
            return joint;
        }

        private static void Piece(string name, Transform joint, Mesh mesh, Vector3 position, Vector3 scale,
            Material material, Vector3 rotation = default)
        {
            var part = Joint(name, joint, position);
            part.localRotation = Quaternion.Euler(rotation);
            part.localScale = scale;
            part.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            part.gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        private Mesh Loft(string name, int sides, float rotation, params Vector3[] rings)
        {
            var vertices = new List<Vector3>();
            var triangles = new List<int>();
            var profile = new Vector3[rings.Length, sides];
            for (int level = 0; level < rings.Length; level++)
            {
                for (int face = 0; face < sides; face++)
                {
                    float angle = (rotation + (360f * face / sides)) * Mathf.Deg2Rad;
                    var ring = rings[level];
                    profile[level, face] = new Vector3(Mathf.Cos(angle) * ring.y * .5f, ring.x,
                        Mathf.Sin(angle) * ring.z * .5f);
                }
            }

            for (int face = 0; face < sides; face++)
            {
                int next = (face + 1) % sides;
                for (int level = 1; level < rings.Length; level++)
                {
                    AddTriangle(profile[level - 1, face], profile[level, face], profile[level, next]);
                    AddTriangle(profile[level - 1, face], profile[level, next], profile[level - 1, next]);
                }
                AddTriangle(new Vector3(0f, rings[0].x, 0f), profile[0, face], profile[0, next]);
                int top = rings.Length - 1;
                AddTriangle(new Vector3(0f, rings[top].x, 0f), profile[top, next], profile[top, face]);
            }

            var mesh = new Mesh { name = name };
            mesh.SetVertices(vertices);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            _meshes.Add(mesh);
            return mesh;

            void AddTriangle(Vector3 a, Vector3 b, Vector3 c)
            {
                int first = vertices.Count;
                vertices.Add(a);
                vertices.Add(b);
                vertices.Add(c);
                triangles.Add(first);
                triangles.Add(first + 1);
                triangles.Add(first + 2);
            }
        }

        public void Dispose()
        {
            if (_root)
            {
                _root.gameObject.SetActive(false);
                Object.Destroy(_root.gameObject);
            }
            foreach (var mesh in _meshes)
                Object.Destroy(mesh);
            foreach (var (material, _) in _palette)
                Object.Destroy(material);
        }

        private readonly struct Limb
        {
            internal readonly Transform Upper, Lower, End;
            private readonly float _upperLength, _lowerLength;

            internal Limb(Transform parent, string name, float upperLength, float lowerLength)
            {
                Upper = Joint(name + " upper", parent);
                Lower = Joint(name + " lower", parent);
                End = Joint(name + " end", parent);
                _upperLength = upperLength;
                _lowerLength = lowerLength;
            }

            internal void Place(Vector3 start, Vector3 target, Vector3 bend, Quaternion endRotation)
            {
                var delta = target - start;
                var direction = delta.sqrMagnitude > .000001f ? delta.normalized : Vector3.down;
                float distance = Mathf.Clamp(delta.magnitude, Mathf.Abs(_upperLength - _lowerLength) + .005f,
                    _upperLength + _lowerLength - .005f);
                float along = (_upperLength * _upperLength - _lowerLength * _lowerLength + distance * distance) / (2f * distance);
                float rise = Mathf.Sqrt(Mathf.Max(0f, _upperLength * _upperLength - along * along));
                var perpendicular = Vector3.ProjectOnPlane(bend, direction);
                if (perpendicular.sqrMagnitude < .000001f)
                    perpendicular = Vector3.Cross(direction, Vector3.up);
                if (perpendicular.sqrMagnitude < .000001f)
                    perpendicular = Vector3.right;
                perpendicular.Normalize();
                var joint = start + direction * along + perpendicular * rise;
                var end = start + direction * distance;
                SetSegment(Upper, start, joint, _upperLength);
                SetSegment(Lower, joint, end, _lowerLength);
                End.SetLocalPositionAndRotation(end, endRotation);
            }

            private static void SetSegment(Transform segment, Vector3 start, Vector3 end, float length)
            {
                segment.SetLocalPositionAndRotation(start, Quaternion.FromToRotation(Vector3.up, end - start));
                segment.localScale = new Vector3(1f, length, 1f);
            }
        }
    }
}
