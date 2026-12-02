using QFramework;

namespace NightTrial
{
    internal enum NightControl { Start, Pause, Bag, Advance, Interact, LeftGroup, RightGroup, Help, CloseHelp, Sound }

    internal sealed class NightTrialCommand : AbstractCommand
    {
        private readonly NightControl _control;
        private readonly NightInputAction? _attack;
        private readonly NightMenuAction? _menu;
        private readonly int _slot;

        internal NightTrialCommand(NightControl control) => _control = control;
        internal NightTrialCommand(NightInputAction attack) => _attack = attack;
        internal NightTrialCommand(NightMenuAction menu, int slot) { _menu = menu; _slot = slot; }

        protected override void OnExecute()
        {
            var trial = this.GetSystem<NightTrialSystem>();
            if (_attack.HasValue)
            {
                trial.PushAction(_attack.Value);
                return;
            }
            if (_menu.HasValue)
            {
                trial.MenuAction(_menu.Value, _slot);
                return;
            }

            switch (_control)
            {
                case NightControl.Start: trial.BeginRun(); break;
                case NightControl.Pause: trial.TogglePause(); break;
                case NightControl.Bag: trial.OpenBag(); break;
                case NightControl.Advance: trial.NextRound(); break;
                case NightControl.Interact: trial.Interact(); break;
                case NightControl.LeftGroup: trial.CycleWeapon(0); break;
                case NightControl.RightGroup: trial.CycleWeapon(1); break;
                case NightControl.Help: trial.SetHelp(!trial.HelpOpen); break;
                case NightControl.CloseHelp: trial.SetHelp(false); break;
            }
        }
    }
}
