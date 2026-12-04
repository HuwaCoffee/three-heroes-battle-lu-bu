using System;
using QFramework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace NightTrial
{
    [DefaultExecutionOrder(20)]
    public sealed class NightTrialController : MonoBehaviour, IController
    {
        private const double StepDuration = 1.0 / NightGeometry.StepsPerSecond;
        private const double MaxFrameDelta = .066;

        [SerializeField] private NightTrialSettings settings;
        [SerializeField] private NightTrialPresentation presentation;
        [SerializeField] private UIDocument document;
        [SerializeField] private AudioSource audioSource;

        private NightTrialSystem _trial;
        private NightInterface _view;
        private NightInputRouter _input;
        private IUnRegister _soundSubscription;
        private double _accumulator, _firstFrameTime;
        private bool _soundEnabled = true;

        public IArchitecture GetArchitecture() => GameArchitecture.Interface;

        private void OnEnable()
        {
            if (!settings || !presentation || !presentation.IsReady || !document || !document.panelSettings || !document.visualTreeAsset || !audioSource)
            {
                Debug.LogError("渡夜试玩场景缺少参数、表现资源、界面或音效引用。", this);
                enabled = false;
                return;
            }
            var root = document.rootVisualElement;
            root.Clear();
            document.visualTreeAsset.CloneTree(root);
            var content = root.Q("night-trial");
            if (content == null)
            {
                Debug.LogError("渡夜试玩场景缺少 night-trial 界面根节点。", this);
                enabled = false;
                return;
            }

            _trial = this.GetSystem<NightTrialSystem>();
            _trial.Initialize(settings);
            _trial.Feedback.ReduceMotion = PrefersReducedMotion();
            _soundSubscription = this.RegisterEvent<NightSoundEvent>(evt => Play(evt.Sound));
            _view = new NightInterface(content, _trial, presentation, DispatchControl, DispatchMenu);
            _input = new NightInputRouter(_trial, _view, DispatchControl, DispatchAttack, DispatchMenu);
            _view.SetSound(_soundEnabled);
            _view.Refresh();
            _firstFrameTime = Time.unscaledTimeAsDouble;
            _accumulator = StepDuration;
        }

        private void Update()
        {
            if (_view == null)
                return;
            _input.Poll(PollArenaPointer());
            _accumulator += Math.Min(Time.unscaledDeltaTime, MaxFrameDelta);
            while (_accumulator >= StepDuration)
            {
                _trial.Step();
                _accumulator -= StepDuration;
            }
            _view.Refresh();
            _view.Arena.Repaint(Time.unscaledTimeAsDouble - _firstFrameTime);
        }

        private bool PollArenaPointer()
        {
            var mouse = Mouse.current;
            if (mouse != null && _view.TryPointAtArena(mouse.position.ReadValue(), out var point))
            {
                _trial.SetPointer(point);
                return true;
            }
            _trial.LeavePointer();
            return false;
        }

        private void OnDisable()
        {
            _soundSubscription?.UnRegister();
            _soundSubscription = null;
            _view?.Dispose();
            _view = null;
            _input = null;
            _trial?.ClearInput();
            _trial?.LeavePointer();
            if (audioSource)
                audioSource.Stop();
        }

        private void OnApplicationFocus(bool focus)
        {
            if (focus || _view == null)
                return;
            _trial.ClearInput();
            if (_trial.State.Phase == NightPhase.Fight && _trial.MenuKind == NightMenuKind.None && !_trial.HelpOpen)
                DispatchControl(NightControl.Pause);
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

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "SystemParametersInfoW")]
        private static extern bool SystemParametersInfo(uint action, uint parameter, out int value, uint flags);
#endif

        private static bool PrefersReducedMotion()
        {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            const uint getClientAreaAnimation = 0x1042;
            return SystemParametersInfo(getClientAreaAnimation, 0, out int enabled, 0) && enabled == 0;
#else
            return false;
#endif
        }
    }
}
