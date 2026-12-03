using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace NightTrial
{
    internal sealed class NightInputRouter
    {
        private static readonly Key[] Keys =
        {
            Key.W, Key.A, Key.S, Key.D, Key.E, Key.G, Key.H, Key.F, Key.R, Key.J, Key.K, Key.Q, Key.V, Key.B,
            Key.Space, Key.Enter, Key.Escape, Key.UpArrow, Key.DownArrow, Key.LeftArrow, Key.RightArrow, Key.Tab
        };

        private readonly NightTrialSystem _trial;
        private readonly NightInterface _view;
        private readonly Action<NightControl> _control;
        private readonly Action<NightInputAction> _attack;
        private readonly Action<NightMenuAction, int> _menu;
        private readonly HashSet<Key> _down = new();
        private int _inputRevision, _lastPadButtons;

        internal NightInputRouter(NightTrialSystem trial, NightInterface view, Action<NightControl> control,
            Action<NightInputAction> attack, Action<NightMenuAction, int> menu)
        {
            _trial = trial;
            _view = view;
            _control = control;
            _attack = attack;
            _menu = menu;
        }

        internal void Poll()
        {
            SyncClearedInput();
            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasReleasedThisFrame)
                _trial.SetPointerLight(false);
            PollKeyboard(Keyboard.current);
            PollGamepad();
            _trial.SetArtHeld(_down.Contains(Key.R) || (_lastPadButtons & (1 << 7)) != 0);
        }

        private void PollKeyboard(Keyboard keyboard)
        {
            if (keyboard == null)
            {
                _down.Clear();
                _trial.SetKeyboard(default, false);
                return;
            }

            bool modified = keyboard.altKey.isPressed || keyboard.ctrlKey.isPressed ||
                            keyboard.leftMetaKey.isPressed || keyboard.rightMetaKey.isPressed;
            foreach (var key in Keys)
            {
                var button = keyboard[key];
                if (button.wasPressedThisFrame && !modified)
                {
                    if (key is Key.W or Key.A or Key.S or Key.D or Key.J or Key.R)
                        _down.Add(key);
                    Press(key);
                    SyncClearedInput();
                }
                if (!button.isPressed)
                    _down.Remove(key);
            }
            _trial.SetKeyboard(new NightPoint(Axis(Key.D, Key.A), Axis(Key.S, Key.W)), _down.Contains(Key.J));
        }

        private int Axis(Key positive, Key negative) => (_down.Contains(positive) ? 1 : 0) - (_down.Contains(negative) ? 1 : 0);

        private void SyncClearedInput()
        {
            if (_trial.InputRevision == _inputRevision)
                return;
            _inputRevision = _trial.InputRevision;
            _down.Clear();
        }

        private void PollGamepad()
        {
            var pads = Gamepad.all;
            if (pads.Count == 0)
            {
                _trial.SetSticks(default, default);
                _lastPadButtons = 0;
                return;
            }
            var pad = pads[0];
            var move = new NightPoint(DeadZone(pad.leftStick.x.ReadUnprocessedValue()), -DeadZone(pad.leftStick.y.ReadUnprocessedValue()));
            var aim = new NightPoint(DeadZone(pad.rightStick.x.ReadUnprocessedValue()), -DeadZone(pad.rightStick.y.ReadUnprocessedValue()));
            _trial.SetSticks(move, aim);

            int mask = Bit(pad.buttonSouth.isPressed, 0) | Bit(pad.buttonEast.isPressed, 1) |
                       Bit(pad.buttonWest.isPressed, 2) | Bit(pad.buttonNorth.isPressed, 3) |
                       Bit(pad.leftShoulder.isPressed, 4) | Bit(pad.rightShoulder.isPressed, 5) |
                       Bit(pad.leftTrigger.isPressed, 6) |
                       Bit(pad.rightTrigger.isPressed, 7) | Bit(pad.selectButton.isPressed, 8) |
                       Bit(pad.startButton.isPressed, 9) | Bit(pad.dpad.up.isPressed, 12) |
                       Bit(pad.dpad.down.isPressed, 13) | Bit(pad.dpad.left.isPressed, 14) | Bit(pad.dpad.right.isPressed, 15);
            int pressed = mask & ~_lastPadButtons;
            _lastPadButtons = mask;
            bool dialog = _trial.MenuKind != NightMenuKind.None;

            if ((pressed & (1 << 0)) != 0) Press(Key.E);
            if ((pressed & (1 << 1)) != 0) Press(dialog ? Key.Escape : Key.Space);
            if ((pressed & (1 << 2)) != 0) Press(Key.J);
            if ((pressed & (1 << 3)) != 0) Press(Key.K);
            if ((pressed & (1 << 4)) != 0) Press(Key.Q);
            if ((pressed & (1 << 5)) != 0) Press(Key.F);
            if ((pressed & (1 << 6)) != 0) Press(Key.V);
            if ((pressed & (1 << 7)) != 0) Press(Key.R);
            if ((pressed & (1 << 8)) != 0) Press(Key.Tab);
            if ((pressed & (1 << 9)) != 0) Press(Key.Escape);
            if ((pressed & (1 << 12)) != 0) Press(Key.UpArrow);
            if ((pressed & (1 << 13)) != 0) Press(Key.DownArrow);
            bool choosingRole = _trial.State.Phase == NightPhase.Title && _trial.RosterEnabled;
            if ((pressed & (1 << 14)) != 0) Press(dialog || choosingRole ? Key.LeftArrow : Key.G);
            if ((pressed & (1 << 15)) != 0) Press(dialog || choosingRole ? Key.RightArrow : Key.H);
        }

        private void Press(Key key)
        {
            if (_trial.HelpOpen)
            {
                if (key == Key.Escape)
                    _control(NightControl.CloseHelp);
                return;
            }
            if (_trial.State.Phase == NightPhase.Title)
            {
                if (IsSubmit(key))
                    _control(NightControl.Start);
                else if (_trial.RosterEnabled && key is Key.LeftArrow or Key.RightArrow)
                {
                    int offset = key == Key.LeftArrow ? -1 : 1;
                    int role = ((int)_trial.State.Role + offset + NightRoster.Count) % NightRoster.Count;
                    _trial.SelectRole((NightRole)role);
                }
                return;
            }
            if (_trial.MenuKind != NightMenuKind.None)
            {
                switch (key)
                {
                    case Key.Escape: _menu(NightMenuAction.Back, -1); break;
                    case Key.Tab when _trial.MenuKind == NightMenuKind.Bag: _control(NightControl.Bag); break;
                    case Key.LeftArrow:
                    case Key.UpArrow: _view.FocusMenuItem(-1); break;
                    case Key.RightArrow:
                    case Key.DownArrow: _view.FocusMenuItem(1); break;
                    default:
                        if (IsSubmit(key))
                            _view.ActivateMenuItem();
                        break;
                }
                return;
            }

            switch (key)
            {
                case Key.J: _attack(NightInputAction.Light); break;
                case Key.K: _attack(NightInputAction.Heavy); break;
                case Key.Space: _attack(NightInputAction.Dash); break;
                case Key.F: _attack(NightInputAction.Skill); break;
                case Key.R: _attack(NightInputAction.Art); break;
                case Key.V: _attack(NightInputAction.Parry); break;
                case Key.B: _control(NightControl.Buckler); break;
                case Key.Q: _attack(NightInputAction.Drink); break;
                case Key.G: _control(NightControl.LeftGroup); break;
                case Key.H: _control(NightControl.RightGroup); break;
                case Key.E: _control(NightControl.Interact); break;
                case Key.Tab: _control(NightControl.Bag); break;
                case Key.Escape: _control(NightControl.Pause); break;
            }
        }

        internal static bool IsGameKey(KeyCode key) => key is KeyCode.W or KeyCode.A or KeyCode.S or KeyCode.D
            or KeyCode.E or KeyCode.G or KeyCode.H or KeyCode.F or KeyCode.R or KeyCode.J or KeyCode.K or KeyCode.Q
            or KeyCode.V or KeyCode.B
            or KeyCode.Space or KeyCode.Return or KeyCode.Escape
            or KeyCode.UpArrow or KeyCode.DownArrow or KeyCode.LeftArrow or KeyCode.RightArrow or KeyCode.Tab;

        private static bool IsSubmit(Key key) => key is Key.Enter or Key.E or Key.Space;
        private static int Bit(bool pressed, int index) => pressed ? 1 << index : 0;
        private static float DeadZone(float value) => Math.Abs(value) > .18f ? value : 0;
    }
}
