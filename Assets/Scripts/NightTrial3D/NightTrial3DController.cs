using System;
using QFramework;
using UnityEngine;
using UnityEngine.InputSystem;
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

        private NightTrialSystem _trial;
        private NightTerrainArenaSpace _arena;
        private NightInterface _view;
        private NightInputRouter _input;
        private IUnRegister _soundSubscription;
        private NightRun _framedRun;
        private int _framedRound;
        private double _accumulator;
        private bool _pointerLightHeld;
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
            _trial.Initialize(settings, enableRoster: true);
            _soundSubscription = this.RegisterEvent<NightSoundEvent>(evt => Play(evt.Sound));
            _view = new NightInterface(content, _trial, presentation, DispatchControl, DispatchAttack, DispatchMenu,
                includeCanvasArena: false);
            _view.SetSound(_soundEnabled);
            _view.Refresh();
            _input = new NightInputRouter(_trial, _view, DispatchControl, DispatchAttack, DispatchMenu);
            worldFxController.Attach(_view.WorldLabels);
            gateController.Place(_arena.GatePosition);
            _accumulator = StepDuration;
            DrawWorld();
        }

        private void Update()
        {
            if (_view == null)
                return;

            PollWorldPointer();
            _input.Poll();
            _accumulator += Math.Min(Time.unscaledDeltaTime, MaxFrameDelta);
            while (_accumulator >= StepDuration)
            {
                _trial.Step();
                _accumulator -= StepDuration;
            }
            _view.Refresh();
        }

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
            playerController.Sync(run, settings, _arena, clock);
            enemyController.Sync(run, settings, _arena, clock);
            gateController.Sync(run, deltaTime, clock);
            bool snapCamera = _framedRun != run || _framedRound != run.Round;
            cameraController.Follow(run, _trial.Feedback, playerController.transform.position,
                enemyController.transform.position, snapCamera, deltaTime, clock);
            _framedRun = run;
            _framedRound = run.Round;
            worldFxController.Render(run, _trial.Feedback, settings, clock, playerController.GrappleHand);
        }

        private void PollWorldPointer()
        {
            var mouse = Mouse.current;
            if (mouse == null || !_trial.InPlay || _trial.HelpOpen || _trial.MenuKind != NightMenuKind.None)
            {
                ClearWorldPointer();
                return;
            }

            Vector2 screen = mouse.position.ReadValue();
            if (!_view.CanPointAtWorld(screen) || !playerController.TryPointAtWorld(cameraController.ViewCamera,
                    enemyController, screen, out NightPoint aim, out bool hoveringEnemy))
            {
                ClearWorldPointer();
                return;
            }

            _trial.SetWorldPointer(aim, hoveringEnemy);
            if (mouse.leftButton.wasPressedThisFrame)
            {
                _pointerLightHeld = true;
                _trial.SetPointerLight(true);
            }
            else if (_pointerLightHeld && !mouse.leftButton.isPressed)
            {
                _pointerLightHeld = false;
                _trial.SetPointerLight(false);
            }
            if (mouse.rightButton.wasPressedThisFrame)
                DispatchAttack(NightInputAction.Heavy);
        }

        private void ClearWorldPointer()
        {
            _pointerLightHeld = false;
            _trial.LeavePointer();
            _trial.SetPointerLight(false);
        }

        private void OnApplicationFocus(bool focus)
        {
            if (focus || _view == null)
                return;
            ClearWorldPointer();
            _trial.ClearInput();
            if (_trial.State.Phase == NightPhase.Fight && _trial.MenuKind == NightMenuKind.None && !_trial.HelpOpen)
                DispatchControl(NightControl.Pause);
        }

        private void OnDisable()
        {
            _soundSubscription?.UnRegister();
            _soundSubscription = null;
            if (worldFxController)
                worldFxController.Release();
            _view?.Dispose();
            _view = null;
            _input = null;
            if (_trial != null)
            {
                ClearWorldPointer();
                _trial.ClearInput();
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
