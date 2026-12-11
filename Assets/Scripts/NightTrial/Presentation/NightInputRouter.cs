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
            Key.W, Key.A, Key.S, Key.D, Key.F, Key.E, Key.R, Key.T, Key.Q, Key.Digit1, Key.Space, Key.LeftShift,
            Key.Enter, Key.Escape, Key.UpArrow, Key.DownArrow, Key.LeftArrow, Key.RightArrow
        };

        private readonly NightTrialSystem _trial;
        private readonly NightInterface _view;
        private readonly Action<NightControl> _control;
        private readonly Action<NightInputAction> _attack;
        private readonly Action<NightMenuAction, int> _menu;
        private readonly HashSet<Key> _down = new();
        private Gamepad _pad;
        private int _inputRevision;
        private bool _mouseLightHeld, _padArtHeld, _padLightHeld, _interactOnRelease;

        internal NightInputRouter(NightTrialSystem trial, NightInterface view, Action<NightControl> control,
            Action<NightInputAction> attack, Action<NightMenuAction, int> menu)
        {
            _trial = trial;
            _view = view;
            _control = control;
            _attack = attack;
            _menu = menu;
        }

        internal void Poll(bool pointerOverArena)
        {
            SyncClearedInput();
            bool hadMouseLight = _mouseLightHeld;
            var lightPad = _padLightHeld ? _pad : null;
            var keyboard = Keyboard.current;
            PollKeyboard(keyboard);
            PollGamepad();
            SyncClearedInput();
            PollMouse(pointerOverArena, keyboard?.ctrlKey.isPressed ?? false);
            _trial.SetArtHeld(_down.Contains(Key.R) || _padArtHeld);
            bool lightReleased = (hadMouseLight && Mouse.current?.leftButton.wasReleasedThisFrame == true) ||
                lightPad?.rightShoulder.wasReleasedThisFrame == true;
            _trial.SetReferenceLightInput(_mouseLightHeld || _padLightHeld, lightReleased);
        }

        internal void PollMapMovement()
        {
            var keyboard = Keyboard.current;
            var pad = Gamepad.current;
            _trial.SetKeyboard(keyboard == null ? default : ReadMovement(keyboard));
            _trial.SetSticks(pad == null ? default : new NightPoint(
                DeadZone(pad.leftStick.x.ReadUnprocessedValue()), -DeadZone(pad.leftStick.y.ReadUnprocessedValue())), default);
        }

        private static NightPoint ReadMovement(Keyboard keyboard) => new(
            (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
            (keyboard.sKey.isPressed ? 1 : 0) - (keyboard.wKey.isPressed ? 1 : 0));

        private void PollKeyboard(Keyboard keyboard)
        {
            if (keyboard == null)
            {
                _down.Clear();
                _trial.SetKeyboard(default);
                return;
            }

            bool systemModifier = keyboard.altKey.isPressed || keyboard.leftMetaKey.isPressed || keyboard.rightMetaKey.isPressed;
            bool controlHeld = keyboard.ctrlKey.isPressed;
            foreach (var key in Keys)
            {
                var button = keyboard[key];
                bool movement = key is Key.W or Key.A or Key.S or Key.D;
                if (button.wasPressedThisFrame && !systemModifier && (movement || !controlHeld))
                {
                    if (key == Key.R)
                        _down.Add(key);
                    Press(key);
                    SyncClearedInput();
                }
                if (!button.isPressed)
                    _down.Remove(key);
            }
            _trial.SetKeyboard(systemModifier ? default : ReadMovement(keyboard));
        }

        private void SyncClearedInput()
        {
            if (_trial.InputRevision == _inputRevision)
                return;
            _inputRevision = _trial.InputRevision;
            _down.Clear();
            _interactOnRelease = _padArtHeld = _padLightHeld = _mouseLightHeld = false;
        }

        private void PollMouse(bool pointerOverArena, bool controlHeld)
        {
            var mouse = Mouse.current;
            if (mouse == null || !_trial.InPlay || _trial.HelpOpen || _trial.MenuKind != NightMenuKind.None)
            {
                ClearMouseLight();
                return;
            }

            if (!pointerOverArena || !mouse.leftButton.isPressed)
                ClearMouseLight();
            else if (mouse.leftButton.wasPressedThisFrame)
            {
                ClearMouseLight();
                if (controlHeld)
                    _attack(NightInputAction.Heavy);
                else
                {
                    _mouseLightHeld = true;
                    _trial.SetPointerLight(true);
                }
            }
            if (pointerOverArena && mouse.rightButton.wasPressedThisFrame)
                _attack(NightInputAction.Heavy);

            float scroll = mouse.scroll.y.ReadValue();
            if (!controlHeld && scroll != 0f)
                _control(scroll < 0f ? NightControl.LeftGroup : NightControl.RightGroup);
        }

        private void ClearMouseLight()
        {
            if (!_mouseLightHeld)
                return;
            _mouseLightHeld = false;
            _trial.SetPointerLight(false);
        }

        private void PollGamepad()
        {
            var pads = Gamepad.all;
            var pad = pads.Count > 0 ? pads[0] : null;
            if (_pad != pad)
            {
                _pad = pad;
                _interactOnRelease = _padArtHeld = _padLightHeld = false;
            }
            if (pad == null)
            {
                _trial.SetSticks(default, default);
                return;
            }

            var move = new NightPoint(DeadZone(pad.leftStick.x.ReadUnprocessedValue()), -DeadZone(pad.leftStick.y.ReadUnprocessedValue()));
            var aim = new NightPoint(DeadZone(pad.rightStick.x.ReadUnprocessedValue()), -DeadZone(pad.rightStick.y.ReadUnprocessedValue()));
            _trial.SetSticks(move, aim);
            _padArtHeld &= pad.rightTrigger.isPressed;
            _padLightHeld &= pad.rightShoulder.isPressed;

            if (pad.startButton.wasPressedThisFrame)
            {
                Press(Key.Escape);
                return;
            }
            if (_trial.HelpOpen || !_trial.InPlay || _trial.MenuKind != NightMenuKind.None)
            {
                _interactOnRelease = false;
                PollGamepadMenu(pad);
                return;
            }

            bool modifier = pad.buttonNorth.isPressed;
            if (pad.buttonNorth.wasPressedThisFrame)
                _interactOnRelease = true;
            if (_trial.State.BoonExpedition && modifier && pad.rightShoulder.wasPressedThisFrame)
            {
                _interactOnRelease = false;
                _attack(NightInputAction.GodCall);
            }
            if (pad.leftTrigger.wasPressedThisFrame)
            {
                if (modifier)
                    _interactOnRelease = false;
                _attack(modifier ? NightInputAction.Skill : NightInputAction.Parry);
            }
            if (pad.rightTrigger.wasPressedThisFrame)
            {
                if (modifier)
                {
                    _interactOnRelease = false;
                    _padArtHeld = true;
                }
                _attack(modifier ? NightInputAction.Art : NightInputAction.Heavy);
            }
            if (pad.buttonSouth.wasPressedThisFrame)
                _attack(NightInputAction.Jump);
            if (pad.buttonEast.wasPressedThisFrame)
                _attack(NightInputAction.Dash);
            if (pad.buttonWest.wasPressedThisFrame)
                _attack(NightInputAction.Drink);
            if (!modifier)
            {
                if (pad.rightShoulder.wasPressedThisFrame)
                {
                    _padLightHeld = _trial.State.UsesReferenceWeapons;
                    _attack(NightInputAction.Light);
                }
                if (pad.dpad.left.wasPressedThisFrame)
                    _control(NightControl.LeftGroup);
                if (pad.dpad.right.wasPressedThisFrame)
                    _control(NightControl.RightGroup);
            }
            if (_interactOnRelease && pad.buttonNorth.wasReleasedThisFrame)
            {
                _interactOnRelease = false;
                _control(NightControl.Interact);
            }
        }

        private void PollGamepadMenu(Gamepad pad)
        {
            if (pad.buttonEast.wasPressedThisFrame)
            {
                Press(Key.Escape);
                return;
            }

            if (_trial.MenuKind == NightMenuKind.Bag && !_trial.HelpOpen)
            {
                if (pad.leftShoulder.wasPressedThisFrame)
                {
                    _menu(NightMenuAction.BagEquipment, -1);
                    return;
                }
                if (pad.rightShoulder.wasPressedThisFrame)
                {
                    _menu(NightMenuAction.BagStatus, -1);
                    return;
                }
            }
            if (pad.dpad.up.wasPressedThisFrame) Press(Key.UpArrow);
            if (pad.dpad.down.wasPressedThisFrame) Press(Key.DownArrow);
            if (pad.dpad.left.wasPressedThisFrame) Press(Key.LeftArrow);
            if (pad.dpad.right.wasPressedThisFrame) Press(Key.RightArrow);
            if (pad.buttonSouth.wasPressedThisFrame) Press(Key.Enter);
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
                    int current = (int)_trial.State.Role;
                    for (int step = 1; step < NightRoster.Count; step++)
                    {
                        int candidate = (current + offset * step + NightRoster.Count) % NightRoster.Count;
                        if (_trial.SelectRole((NightRole)candidate))
                            break;
                    }
                }
                return;
            }
            if (_trial.MenuKind != NightMenuKind.None)
            {
                switch (key)
                {
                    case Key.Escape: _menu(NightMenuAction.Back, -1); break;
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
                case Key.LeftShift: _attack(NightInputAction.Jump); break;
                case Key.Space: _attack(NightInputAction.Dash); break;
                case Key.E: _attack(NightInputAction.Skill); break;
                case Key.R: _attack(NightInputAction.Art); break;
                case Key.T: _attack(NightInputAction.GodCall); break;
                case Key.Q: _attack(NightInputAction.Parry); break;
                case Key.Digit1: _attack(NightInputAction.Drink); break;
                case Key.F: _control(NightControl.Interact); break;
                case Key.Escape: _control(NightControl.Pause); break;
            }
        }

        internal static bool IsGameKey(KeyCode key) => key is KeyCode.W or KeyCode.A or KeyCode.S or KeyCode.D
            or KeyCode.E or KeyCode.F or KeyCode.R or KeyCode.T or KeyCode.Q or KeyCode.Alpha1 or KeyCode.LeftShift
            or KeyCode.Space or KeyCode.Return or KeyCode.Escape
            or KeyCode.UpArrow or KeyCode.DownArrow or KeyCode.LeftArrow or KeyCode.RightArrow;

        private static bool IsSubmit(Key key) => key is Key.Enter or Key.F;
        private static float DeadZone(float value) => Math.Abs(value) > .18f ? value : 0;
    }
}
