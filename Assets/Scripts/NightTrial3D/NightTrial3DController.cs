using System;
using System.Collections.Generic;
using QFramework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace NightTrial.World3D
{
    [DefaultExecutionOrder(20)]
    public sealed class NightTrial3DController : MonoBehaviour, IController
    {
        private const double StepDuration = 1.0 / NightGeometry.StepsPerSecond;
        private const double MaxFrameDelta = .066;

        [SerializeField] private NightTrialSettings settings;
        [SerializeField] private NightTrialPresentation presentation;
        [SerializeField] private UIDocument document;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private NightTerrainController terrain;
        [SerializeField] private NightCameraController cameraController;
        [SerializeField] private NightPlayerController playerController;
        [SerializeField] private NightEnemyController enemyController;
        [SerializeField] private NightGateController gateController;
        [SerializeField] private NightWorldFxController worldFxController;
        [SerializeField] private NightActorSpriteLibrary actorArt;

        private NightTrialSystem _trial;
        private NightTerrainArenaSpace _arena;
        private NightInterface _view;
        private NightInputRouter _input;
        private IUnRegister _soundSubscription;
        private NightExpeditionView _expeditionView;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private NightDebugView _debugView;
#endif
        private readonly List<NightEnemyController> _enemyViews = new();
        private NightRun _framedRun;
        private NightExpeditionStage? _framedStage;
        private int _framedRound;
        private double _accumulator;
        private bool _soundEnabled = true;

        public IArchitecture GetArchitecture() => GameArchitecture.Interface;

        private void OnEnable()
        {
            if (!settings || !presentation || !presentation.IsReady || !document || !document.panelSettings ||
                !document.visualTreeAsset || !audioSource || !terrain || terrain.Grid == null ||
                !cameraController || !cameraController.ViewCamera || !playerController || !playerController.IsReady ||
                !enemyController || !enemyController.IsReady || !gateController || !gateController.IsReady ||
                !worldFxController || !worldFxController.IsReady)
            {
                Debug.LogError("NightTrial3D 缺少场景、地形、界面或表现引用。", this);
                enabled = false;
                return;
            }

            var documentRoot = document.rootVisualElement;
            documentRoot.Clear();
            document.visualTreeAsset.CloneTree(documentRoot);
            var content = documentRoot.Q("night-trial");
            if (content == null)
            {
                Debug.LogError("NightTrial3D 的 UIDocument 缺少 night-trial 根节点。", this);
                enabled = false;
                return;
            }

            _trial = this.GetSystem<NightTrialSystem>();
            _arena = new NightTerrainArenaSpace(terrain, gateController.transform.position);
            Vector3 actorScale = Vector3.one * terrain.Config.CombatScale;
            playerController.transform.localScale = actorScale;
            enemyController.transform.localScale = actorScale;
            _trial.SetArenaSpace(_arena);
            _trial.SetExpeditionDefault(true);
            _trial.Initialize(settings, enableRoster: true,
                roleFilter: actorArt ? NightHeroSprites.SupportsRole : null,
                referenceWeaponsPreview: gameObject.scene.name == "NightTrial3DArtPreview");
            _enemyViews.Add(enemyController);
            var startLabel = content.Q<Button>("start").Q<Label>();
            if (startLabel != null)
                startLabel.text = "开始出征";
            _soundSubscription = this.RegisterEvent<NightSoundEvent>(evt => Play(evt.Sound));
            _view = new NightInterface(content, _trial, presentation, DispatchControl, DispatchMenu,
                includeCanvasArena: false);
            _view.SetSound(_soundEnabled);
            var hall = new Button(() => SceneManager.LoadScene(NightHallLaunch.HallScene)) { text = "前往巡灯堂" };
            hall.AddToClassList("compact");
            content.Q("title-content").Add(hall);
            _expeditionView = new NightExpeditionView(terrain, transform, content, ToggleExpeditionMap);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _debugView = new NightDebugView(content, _trial, RefreshAfterDebugAction);
#endif
            _view.Refresh();
            _input = new NightInputRouter(_trial, _view, DispatchControl, DispatchAttack, DispatchMenu);
            worldFxController.Attach(_view.WorldLabels);
            gateController.Place(_arena.GatePosition);
            _accumulator = StepDuration;
            if (NightHallLaunch.Pending is { } launch)
            {
                NightHallLaunch.Pending = null;
                _trial.BeginHallExpedition(launch);
                _view.Refresh();
            }
            DrawWorld();
        }

        private void Update()
        {
            if (_view == null)
                return;

            var keyboard = Keyboard.current;
            var map = _expeditionView.Map;
            if (map.IsOpen && !CanOpenExpeditionMap())
                SetExpeditionMap(false);

            bool mapKey = keyboard != null && (keyboard.mKey.wasPressedThisFrame ||
                (map.IsOpen && keyboard.escapeKey.wasPressedThisFrame)) ||
                Gamepad.current?.selectButton.wasPressedThisFrame == true;
            if (mapKey)
                ToggleExpeditionMap();

            double delta = Math.Min(Time.unscaledDeltaTime, MaxFrameDelta);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _debugView.Refresh();
            if (keyboard != null && (keyboard.f8Key.wasPressedThisFrame ||
                (_debugView.IsOpen && keyboard.escapeKey.wasPressedThisFrame)))
            {
                SetExpeditionMap(false);
                _debugView.Toggle();
                return;
            }
            if (_debugView.IsOpen)
                return;
            delta *= _trial.State.DebugSpeed;
#endif
            if (map.IsOpen)
                _input.PollMapMovement();
            else if (!mapKey)
                _input.Poll(PollWorldPointer());
            _accumulator += delta;
            while (_accumulator >= StepDuration)
            {
                _trial.Step();
                _accumulator -= StepDuration;
            }
            if (map.IsOpen && !CanOpenExpeditionMap())
                SetExpeditionMap(false);
            _view.Refresh(map.IsOpen);
        }

        private bool CanOpenExpeditionMap()
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (_debugView?.IsOpen == true)
                return false;
#endif
            return _trial.State.Expedition is { } expedition &&
                (_trial.State.Phase == NightPhase.Rest || expedition.Exploring && _trial.State.Phase == NightPhase.Fight) &&
                _trial.MenuKind == NightMenuKind.None && !_trial.HelpOpen;
        }

        private void ToggleExpeditionMap() => SetExpeditionMap(!_expeditionView.Map.IsOpen && CanOpenExpeditionMap());

        private void SetExpeditionMap(bool open)
        {
            if (open == _expeditionView.Map.IsOpen)
                return;
            _trial.ClearInput();
            _trial.LeavePointer();
            _expeditionView.Map.SetOpen(open);
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void RefreshAfterDebugAction()
        {
            _framedRun = null;
            _accumulator = 0;
            _view.Refresh();
        }
#endif

        private void LateUpdate()
        {
            if (_view != null)
                DrawWorld();
        }

        private void DrawWorld()
        {
            var run = _trial.State;
            float clock = Time.unscaledTime;
            float deltaTime = Time.unscaledDeltaTime;
            playerController.Sync(run, settings, _arena, clock, actorArt);
            var expedition = run.Expedition;
            SyncEnemies(run, clock);
            var stage = expedition?.Stage;
            bool showGate = expedition == null || stage == NightExpeditionStage.FinalGate;
            if (gateController.gameObject.activeSelf != showGate)
                gateController.gameObject.SetActive(showGate);
            if (showGate)
            {
                if (_framedRun != run || _framedStage != stage)
                    gateController.Place(expedition?.Gate ?? _arena.GatePosition);
                gateController.Sync(run, deltaTime, clock);
            }
            bool snapCamera = _framedRun != run || (_framedStage != stage &&
                stage is NightExpeditionStage.NightBoss or NightExpeditionStage.FinalGate or NightExpeditionStage.FinalBoss);
            if (expedition == null)
                snapCamera |= _framedRound != run.Round;
            var enemyPosition = run.Enemy == null ? enemyController.transform.position : terrain.LogicToWorld(run.Enemy.Position);
            cameraController.Follow(run, _trial.Feedback, playerController.GroundPosition,
                enemyPosition, snapCamera, deltaTime, clock);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _expeditionView.Refresh(run, cameraController.ViewCamera, CanOpenExpeditionMap(), _trial.DebugAimTarget);
#else
            _expeditionView.Refresh(run, cameraController.ViewCamera, CanOpenExpeditionMap());
#endif
            _framedStage = stage;
            _framedRun = run;
            _framedRound = run.Round;
            worldFxController.Render(run, _trial.Feedback, settings, clock, playerController.GrappleHand);
        }

        private void SyncEnemies(NightRun run, float clock)
        {
            var expedition = run.Expedition;
            int fieldCount = expedition?.Exploring == true ? run.FieldEnemies.Count : 0;
            bool nightBattle = expedition?.Stage is NightExpeditionStage.NightBoss or NightExpeditionStage.FinalBoss;
            int requiredViews = nightBattle ? run.Enemies.Count : fieldCount + 1;
            while (_enemyViews.Count < requiredViews)
            {
                var view = Instantiate(enemyController, enemyController.transform.parent);
                view.name = $"营地敌人 {_enemyViews.Count}";
                _enemyViews.Add(view);
            }

            for (int i = 0; i < _enemyViews.Count; i++)
            {
                var view = _enemyViews[i];
                NightEnemy enemy;
                if (nightBattle)
                    enemy = i < run.Enemies.Count ? run.Enemies[i] : null;
                else
                    enemy = i == 0 ? expedition == null ? run.Enemy : null :
                        i <= fieldCount ? run.FieldEnemies[i - 1] : null;
                bool show = enemy != null || (expedition == null && i == 0);
                if (view.gameObject.activeSelf != show)
                    view.gameObject.SetActive(show);
                if (show)
                    view.Sync(run, enemy, settings, _arena, clock, actorArt);
            }
        }

        private bool PollWorldPointer()
        {
            var mouse = Mouse.current;
            if (mouse == null || !_trial.InPlay || _trial.HelpOpen || _trial.MenuKind != NightMenuKind.None)
            {
                _trial.LeavePointer();
                return false;
            }

            Vector2 screen = mouse.position.ReadValue();
            if (!_view.CanPointAtWorld(screen) || !playerController.TryPointAtWorld(cameraController.ViewCamera,
                    _enemyViews, screen, out NightPoint aim, out bool hoveringEnemy))
            {
                _trial.LeavePointer();
                return false;
            }

            _trial.SetWorldPointer(aim, hoveringEnemy);
            return true;
        }

        private void OnApplicationFocus(bool focus)
        {
            if (focus || _view == null)
                return;
            SetExpeditionMap(false);
            _trial.LeavePointer();
            _trial.ClearInput();
            if ((_trial.State.Expedition != null ? _trial.InPlay : _trial.State.Phase == NightPhase.Fight) &&
                _trial.MenuKind == NightMenuKind.None && !_trial.HelpOpen)
                DispatchControl(NightControl.Pause);
        }

        private void OnDisable()
        {
            _soundSubscription?.UnRegister();
            _soundSubscription = null;
            if (worldFxController)
                worldFxController.Release();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _debugView?.Dispose();
            _debugView = null;
#endif
            _expeditionView?.Dispose();
            _expeditionView = null;
            for (int i = 1; i < _enemyViews.Count; i++)
            {
                if (!_enemyViews[i])
                    continue;
                if (Application.isPlaying)
                    Destroy(_enemyViews[i].gameObject);
                else
                    DestroyImmediate(_enemyViews[i].gameObject);
            }
            _enemyViews.Clear();
            _view?.Dispose();
            _view = null;
            _input = null;
            if (_trial != null)
            {
                _trial.LeavePointer();
                _trial.ClearInput();
                _trial.SetExpeditionDefault(false);
                _trial.SetArenaSpace(null);
            }
            _trial = null;
            _arena = null;
            _framedRun = null;
            if (audioSource)
                audioSource.Stop();
        }

        private void DispatchControl(NightControl control)
        {
            if (control == NightControl.Sound)
            {
                _soundEnabled = !_soundEnabled;
                _view.SetSound(_soundEnabled);
                if (_soundEnabled)
                    Play(NightSound.Pickup);
                return;
            }
            this.SendCommand(new NightTrialCommand(control));
            _view.Refresh();
        }

        private void DispatchAttack(NightInputAction action) => this.SendCommand(new NightTrialCommand(action));

        private void DispatchMenu(NightMenuAction action, int slot)
        {
            if (_trial.State.HallCampaign &&
                ((action == NightMenuAction.Home && _trial.MenuKind == NightMenuKind.Result) ||
                 (action == NightMenuAction.ConfirmEndRun && _trial.MenuKind == NightMenuKind.EndRun)))
            {
                SceneManager.LoadScene(NightHallLaunch.HallScene);
                return;
            }
            this.SendCommand(new NightTrialCommand(action, slot));
            _view.Refresh();
        }

        private void Play(NightSound sound)
        {
            if (_soundEnabled)
                audioSource.PlayOneShot(presentation.Sound(sound));
        }
    }
}
