using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

// A separate preview scene. Sampling clips here never changes the open scene or the source prefab.
public sealed class TwilightPreview : EditorWindow
{
    private readonly string[][] _motions = {
        new[]{"idle_anim","run_anim","attack01_anim","attack_frost_arrow_anim","cast_multishot","cast2_silence_anim"},
        new[]{"dawnbreaker_idle_aggressive","dawnbreaker_run_aggressive","dawnbreaker_attack_overhead_right","dawnbreaker_attack_slice_right","dawnbreaker_fire_wreath_cast","dawnbreaker_fire_wreath","dawnbreaker_fire_wreath_recover","dawnbreaker_ultimate_cast","dawnbreaker_ultimate_landing"}
    };
    private readonly string[][] _labels = {
        new[]{"待机","跑步","拉弓","霜箭","多重箭","施法"},
        new[]{"待机","跑步","当头锤","横扫","旋转起手","旋转","收锤","起跳","落地"}
    };
    private int _role;
    private TwilightAppearance _skin;
    private PreviewCord _cord;
    private PreviewRenderUtility _view;
    private GameObject _actor;
    private Transform _root, _head;
    private SkinnedMeshRenderer[] _meshes;

    private AnimationClip _clip;
    private double _lastTime;
    private float _phase = .12f, _yaw = 181, _pitch = 10, _zoom = 1.08f, _offset;
    private bool _playing = true, _original;
    private int _index, _camera;
    private bool _logged;

    [MenuItem("Ash/弓手与重锤换皮预览")]
    public static void Open()
    {
        var window = GetWindow<TwilightPreview>(true, "渡夜  ·  弓手与重锤换皮预览", true);
        window.minSize = new Vector2(650, 480);
        var bounds = EditorGUIUtility.GetMainWindowPosition();
        float width = Mathf.Clamp(bounds.width * .64f, 600, 1020);
        float height = Mathf.Clamp(bounds.height * .82f, 480, 940);
        if (bounds.width > 200)
            window.position = new Rect(bounds.center.x-width/2, bounds.center.y-height/2, width, height);
        window.Show();
        window.Focus();
    }

    private void OnDisable()
    {
        _cord?.Dispose(); _cord=null;
        _view?.Cleanup();
        _view = null;
        _actor = null;
    }

    private void SetClip()
    {
        _clip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/LocalRoster/Resources/Cast/" + (_role==0?"drow/":"dawnbreaker/") + _motions[_role][_index] + ".anim");
        _lastTime = EditorApplication.timeSinceStartup;
    }

    private void Initialize()
    {
        _view = new PreviewRenderUtility();
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(_role==0?"Assets/Resources/Solstice.prefab":"Assets/Resources/Nightfall.prefab");
        _actor = (GameObject) _view.InstantiatePrefabInScene(prefab);
        _root = _actor.transform.Find(_role==0?"root":"pelvis");
        _head = _actor.GetComponentsInChildren<Transform>().First(t => t.name == "head");
        _meshes = _actor.GetComponentsInChildren<SkinnedMeshRenderer>();
        _skin = _actor.GetComponent<TwilightAppearance>();
        if (_role==0) _cord = new PreviewCord(_actor);
        _view.camera.clearFlags = CameraClearFlags.SolidColor;
        _view.camera.backgroundColor = new Color(.115f,.115f,.136f);
        _view.camera.orthographic = true;
        _view.camera.allowHDR = false;
        _view.camera.nearClipPlane = .05f;
        _view.camera.farClipPlane = 30;
        SetClip();
    }

    private void Update()
    {
        if (!_clip || !_playing) return;
        double now = EditorApplication.timeSinceStartup;
        if (now - _lastTime < 1.0/60) return;
        _phase = Mathf.Repeat(_phase + (float)Math.Min(.075, now-_lastTime)/_clip.length, 1);
        _lastTime = now;
        Repaint();
    }

    private void SetView(int camera)
    {
        _camera = camera;
        _offset = 0;
        _yaw = camera == 0 ? (_role==0 ? 183 : 178) : 165;
        _pitch = camera == 2 ? 48 : camera == 3 ? 8 : 10;
        _zoom = camera == 3 ? .59f : camera == 1 ? .46f : _index > 1 ? (_role==0 ? 1.24f : 1.98f) : (_role==0 ? 1.08f : 1.425f);
    }

    private void OnGUI()
    {
        if (_view == null) Initialize();
        using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar)) {
            int role = GUILayout.Toolbar(_role,new[]{"日冠弓手","黑羽重锤"},EditorStyles.toolbarButton,GUILayout.Width(151));
            if(role!=_role) {
                OnDisable(); _role=role; _phase=.12f; _index=0;
                Initialize(); SetView(0); Repaint();
            }
            _original = GUILayout.Toolbar(_original ? 1 : 0, new[]{"换皮", "原版"}, EditorStyles.toolbarButton, GUILayout.Width(92)) == 1;
            GUILayout.FlexibleSpace();
            int camera = GUILayout.Toolbar(_camera, new[]{"全身", "头冠", "俯视", "发型衣领"}, EditorStyles.toolbarButton, GUILayout.Width(218));
            if (camera != _camera) SetView(camera);
            if (GUILayout.Button("复位", EditorStyles.toolbarButton, GUILayout.Width(54))) SetView(_camera);
        }
        Rect stage = GUILayoutUtility.GetRect(10, 10000, 10, 10000, GUILayout.ExpandHeight(true));
        var e = Event.current;
        if (stage.Contains(e.mousePosition)) {
            if (e.type == EventType.ScrollWheel) {
                _zoom = Mathf.Clamp(_zoom * Mathf.Exp(e.delta.y*.048f), .16f, 3f);
                e.Use(); Repaint();
            }
            if (e.type == EventType.MouseDrag) {
                if (e.button == 0) {
                    _yaw -= e.delta.x*.55f;
                    _pitch = Mathf.Clamp(_pitch+e.delta.y*.4f, -18, 82);
                } else _offset += e.delta.y * (2*_zoom/stage.height);
                e.Use(); Repaint();
            }
        }
        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.F10) {
            _original = !_original;
            e.Use(); Repaint();
        }
        if (e.type == EventType.Repaint && stage.width > 8 && stage.height > 8) {
            _clip.SampleAnimation(_actor,_phase*_clip.length);
            if (_index == 1) _root.localPosition = new Vector3(_root.localPosition.x,_root.localPosition.y,0);
            _actor.transform.rotation = Quaternion.Euler(0,_yaw,0);
            _skin.Apply(_original);
            _cord?.Sample();
            var cam = _view.camera;
            var target = _camera == 1 ? _head.position + Vector3.up*.02f : new Vector3(_root.position.x*.75f, _role==0 ? .85f : 1.07f, _root.position.z*.85f);

            cam.orthographicSize = _zoom * Mathf.Max(1,stage.height/stage.width);
            cam.transform.rotation = Quaternion.Euler(_pitch,0,0);
            if (_camera == 3) target = _head.position - cam.transform.up * .108f - cam.transform.right * .065f;
            cam.transform.position = target + cam.transform.up*_offset - cam.transform.forward*12;
            _view.BeginPreview(stage,GUIStyle.none);
            _view.Render();
            GUI.DrawTexture(stage,_view.EndPreview(),ScaleMode.StretchToFill,false);
            if (!_logged) {
                _logged=true;
                Debug.Log("弓手与重锤预览已就绪  " + _clip.name + "  " + string.Join(", ",_meshes.Where(m=>m.enabled).Select(m=>m.name)));
            }
        }
        GUILayout.Label("  左键旋转     滚轮缩放     右键上下平移     F10 切换外观", EditorStyles.centeredGreyMiniLabel);
        using (new EditorGUILayout.HorizontalScope()) {
            if (GUILayout.Button(_playing ? "暂停" : "播放",GUILayout.Width(60))) {
                _playing=!_playing; _lastTime=EditorApplication.timeSinceStartup;
            }
            int index = EditorGUILayout.Popup(_index,_labels[_role],GUILayout.Width(107));
            if (index != _index) {
                _index=index; _phase=0; _playing=true; SetView(_camera); SetClip();
            }
            float value = GUILayout.HorizontalSlider(_phase,0,1);
            if (!Mathf.Approximately(value,_phase)) { _phase=value; _playing=false; Repaint(); }
            GUILayout.Label((_phase*_clip.length).ToString("0.00")+" / "+_clip.length.ToString("0.00")+" s",GUILayout.Width(96));
        }
        GUILayout.Space(5);
    }
}

public sealed class PreviewCord : IDisposable {
    readonly Transform _root, _a, _b, _n, _grip;
    readonly Mesh _mesh;
    readonly Material _mat;
    readonly Vector3[] _p = new Vector3[12];
    public PreviewCord(GameObject g) {
        _root=g.transform;
        var ts=g.GetComponentsInChildren<Transform>().ToDictionary(t=>t.name);
        _a=ts["Bow3_0_A_R"]; _b=ts["Bow2_0_A_L"]; _n=ts["attach_bone"]; _grip=ts["Bow1_0"];
        var go=new GameObject("Preview string",typeof(MeshFilter),typeof(MeshRenderer));
        go.transform.SetParent(_root,false);
        _mesh=new Mesh {hideFlags=HideFlags.HideAndDontSave}; _mesh.vertices=_p;
        _mesh.triangles=new[]{0,1,2,2,1,3,2,3,4,4,3,5,6,7,8,8,7,9,10,11,8};
        go.GetComponent<MeshFilter>().sharedMesh=_mesh;
        _mat=new Material(Resources.Load<Shader>("Bowstring")) {hideFlags=HideFlags.HideAndDontSave};
        go.GetComponent<MeshRenderer>().sharedMaterial=_mat;
    }
    public void Sample(){
        Vector3 Local(Transform t)=>_root.InverseTransformPoint(t.position);
        Vector3 a=Local(_a),b=Local(_b),n=Local(_n),d=Local(_grip)-n;
        var w=Vector3.Cross((a-b).normalized,d.normalized).normalized*.0024f;
        _p[0]=a+w;_p[1]=a-w;_p[2]=n+w;_p[3]=n-w;_p[4]=b+w;_p[5]=b-w;
        float draw=Mathf.SmoothStep(0,1,Mathf.Clamp01((d.magnitude-.245f)/.075f));
        var tip=n+d.normalized*.84f*draw;
        var side=(a-b).normalized*.004f*draw;
        _p[6]=n+side;_p[7]=n-side;_p[8]=tip+side;_p[9]=tip-side;_p[10]=tip+d.normalized*.075f*draw;_p[11]=tip-side*4;
        _mesh.vertices=_p;_mesh.RecalculateBounds();
    }
    public void Dispose(){
        UnityEngine.Object.DestroyImmediate(_mesh);
        UnityEngine.Object.DestroyImmediate(_mat);
    }
}
