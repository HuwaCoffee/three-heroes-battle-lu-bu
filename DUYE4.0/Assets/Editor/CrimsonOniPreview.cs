using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

// A separate preview scene. Sampling clips here never changes the open scene or the source prefab.
public sealed class CrimsonOniPreview : EditorWindow
{
    private static readonly string[] Motion = {
        "idle_aggressive", "run_run", "attack_anim", "attack2_anim", "attack_crit_anim",
        "attack_spin_cast", "attack_spin_anim", "attack_omni_cast", "omni_anim"
    };
    private static readonly string[] Labels = {
        "待机", "跑步", "斩击", "回斩", "原地跳劈", "风暴起手", "剑刃风暴", "无敌斩起手", "无敌斩"
    };
    private PreviewRenderUtility _view;
    private GameObject _actor;
    private Transform _root, _head;
    private SkinnedMeshRenderer[] _meshes;
    private SkinnedMeshRenderer _costume;
    private AnimationClip _clip;
    private double _lastTime;
    private float _phase = .12f, _yaw = 132, _pitch = 14, _zoom = 1.045f, _offset;
    private bool _playing = true, _original;
    private int _index, _camera;
    private bool _logged;

    [MenuItem("Ash/主宰换皮预览")]
    public static void Open()
    {
        var window = GetWindow<CrimsonOniPreview>(true, "渡夜  ·  主宰换皮预览", true);
        window.minSize = new Vector2(600, 480);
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
        _view?.Cleanup();
        _view = null;
        _actor = null;
    }

    private void SetClip()
    {
        _clip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Resources/Motions/" + Motion[_index] + ".anim");
        _lastTime = EditorApplication.timeSinceStartup;
    }

    private void Initialize()
    {
        _view = new PreviewRenderUtility();
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/CrimsonOni.prefab");
        _actor = (GameObject) _view.InstantiatePrefabInScene(prefab);
        _root = _actor.transform.Find("root");
        _head = _actor.GetComponentsInChildren<Transform>().First(t => t.name == "head");
        _meshes = _actor.GetComponentsInChildren<SkinnedMeshRenderer>();
        _costume = _meshes.Single(m=>m.enabled);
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
        _yaw = camera == 0 ? 137 : camera == 3 ? 139 : 160;
        _pitch = camera == 2 ? 48 : camera == 3 ? 8 : 14;
        _zoom = camera == 3 ? .59f : camera == 1 ? .46f : _index > 1 ? 1.50f : 1.045f;
    }

    private void OnGUI()
    {
        if (_view == null) Initialize();
        using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar)) {
            GUILayout.Label("主宰", EditorStyles.boldLabel, GUILayout.Width(42));
            _original = GUILayout.Toolbar(_original ? 1 : 0, new[]{"红衣鬼面", "原版"}, EditorStyles.toolbarButton, GUILayout.Width(152)) == 1;
            GUILayout.FlexibleSpace();
            int camera = GUILayout.Toolbar(_camera, new[]{"全身", "面具", "俯视", "发型衣领"}, EditorStyles.toolbarButton, GUILayout.Width(242));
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
            foreach (var mesh in _meshes)
                mesh.enabled = (mesh == _costume) != _original;
            var cam = _view.camera;
            var target = _camera == 1 ? _head.position + Vector3.up*.02f : new Vector3(_root.position.x*.4f, _index == 4 ? 1.13f : .86f, _root.position.z*.45f);

            cam.orthographicSize = _zoom * Mathf.Max(1,stage.height/stage.width);
            cam.transform.rotation = Quaternion.Euler(_pitch,0,0);
            if (_camera == 3) target = _head.position - cam.transform.up * .108f - cam.transform.right * .065f;
            cam.transform.position = target + cam.transform.up*_offset - cam.transform.forward*12;
            _view.BeginPreview(stage,GUIStyle.none);
            _view.Render();
            GUI.DrawTexture(stage,_view.EndPreview(),ScaleMode.StretchToFill,false);
            if (!_logged) {
                _logged=true;
                Debug.Log("主宰预览已就绪  " + _clip.name + "  " + string.Join(", ",_meshes.Where(m=>m.enabled).Select(m=>m.name)));
            }
        }
        GUILayout.Label("  左键旋转     滚轮缩放     右键上下平移     F10 切换外观", EditorStyles.centeredGreyMiniLabel);
        using (new EditorGUILayout.HorizontalScope()) {
            if (GUILayout.Button(_playing ? "暂停" : "播放",GUILayout.Width(60))) {
                _playing=!_playing; _lastTime=EditorApplication.timeSinceStartup;
            }
            int index = EditorGUILayout.Popup(_index,Labels,GUILayout.Width(107));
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
