using System;

namespace NightTrial
{
    public enum NightInputAction { Light, Heavy, Dash, Skill, Art, Drink, Parry, Jump, GodCall }

    internal sealed class NightInputBuffer
    {
        private const int BufferFrames = 7;
        private readonly int[] _actions = new int[Enum.GetValues(typeof(NightInputAction)).Length];

        internal NightPoint KeyboardMove;
        internal NightPoint StickMove;
        internal NightPoint StickAim;
        internal NightPoint Pointer;
        internal NightPoint PointerOnStage;
        internal bool PointerActive;
        internal bool UseWorldPointer;
        internal bool WorldPointerHoveringEnemy;
        internal bool PointerLight;
        internal bool ArtHeld;
        internal bool ReferenceLightHeld { get; private set; }
        internal bool ReferenceLightReleased { get; private set; }

        internal void SetReferenceLightInput(bool held, bool released)
        {
            ReferenceLightReleased |= ReferenceLightHeld && released && !held;
            ReferenceLightHeld = held;
        }

        internal NightPoint Move
        {
            get
            {
                var movement = KeyboardMove + StickMove;
                double length = movement.Length;
                return length > 1 ? movement * (1 / length) : movement;
            }
        }

        internal bool Light => Has(NightInputAction.Light) || PointerLight;
        internal bool Has(NightInputAction action) => _actions[(int)action] > 0;
        internal void Push(NightInputAction action) => _actions[(int)action] = BufferFrames;
        internal void Consume(NightInputAction action) => _actions[(int)action] = 0;

        internal void Clear()
        {
            Array.Clear(_actions, 0, _actions.Length);
            KeyboardMove = StickMove = StickAim = default;
            PointerLight = ArtHeld = ReferenceLightHeld = ReferenceLightReleased = false;
        }

        internal void Step()
        {
            ReferenceLightReleased = false;
            for (int i = 0; i < _actions.Length; i++)
                if (_actions[i] > 0)
                    _actions[i]--;
        }
    }
}
