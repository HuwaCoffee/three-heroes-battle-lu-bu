#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine.UIElements;

namespace NightTrial.World3D
{
    internal sealed class NightDebugView : IDisposable
    {
        private readonly NightTrialSystem _trial;
        private readonly Action _changed;
        private readonly VisualElement _overlay;
        private readonly Button _entry, _restart;
        private readonly TextField _seed;
        private readonly Label _status;
        private NightRun _shownRun;
        private readonly Dictionary<NightDebugAction, Button> _actions = new();
        private readonly Dictionary<int, Button> _speeds = new();
        internal bool IsOpen { get; private set; }

        internal NightDebugView(VisualElement root, NightTrialSystem trial, Action changed)
        {
            _trial = trial;
            _changed = changed;
            _entry = new Button(Toggle) { name = "debug-toggle", text = "F8  调试" };
            _entry.AddToClassList("debug-entry");
            _overlay = new VisualElement { name = "debug-overlay" };
            _overlay.AddToClassList("debug-overlay");

            var panel = new VisualElement();
            panel.AddToClassList("debug-panel");
            _overlay.Add(panel);
            var header = new VisualElement();
            header.AddToClassList("debug-header");
            header.Add(new Label("出征调试") { name = "debug-title" });
            var close = new Button(Toggle) { text = "关闭 · F8" };
            close.AddToClassList("compact");
            header.Add(close);
            panel.Add(header);

            _status = new Label { name = "debug-status" };
            _status.AddToClassList("debug-status");
            panel.Add(_status);
            var body = new ScrollView(ScrollViewMode.Vertical);
            body.AddToClassList("debug-body");
            panel.Add(body);
            var settings = new VisualElement();
            settings.AddToClassList("debug-settings");
            body.Add(settings);
            var speeds = new VisualElement();
            speeds.AddToClassList("debug-settings-speed");
            settings.Add(speeds);
            var speedActions = Group(speeds, "模拟速度");
            foreach (int speed in new[] { 1, 2, 4, 8 })
            {
                _speeds.Add(speed, AddButton(speedActions, $"debug-speed-{speed}", $"×{speed}", () =>
                {
                    if (_trial.MenuKind == NightMenuKind.Pause)
                        _trial.CloseDebugPause();
                    _trial.SetDebugSpeed(speed);
                    SetOpen(false);
                    _changed();
                }));
            }

            var replay = new VisualElement();
            replay.AddToClassList("debug-settings-replay");
            settings.Add(replay);
            var seedOptions = Group(replay, "复盘种子");
            _seed = new TextField { name = "debug-seed" };
            _seed.AddToClassList("debug-seed");
            _seed.tooltip = "输入 0 至 4294967295 的十进制整数";
            seedOptions.Add(_seed);
            _restart = AddButton(seedOptions, "debug-restart", "按种子重开本局", Restart);
            _restart.tooltip = "从第一天开始，保留英雄、目标和出征遗物";
            _seed.RegisterValueChangedCallback(evt => _restart.SetEnabled(TryReadSeed(evt.newValue, out _)));

            var route = Group(body, "推进出征");
            AddAction(route, "next", "下一阶段", NightDebugAction.Forward);
            AddAction(route, "night-one", "第一夜", NightDebugAction.FirstNight);
            AddAction(route, "day-two", "第二天", NightDebugAction.SecondDay);
            AddAction(route, "night-two", "第二夜", NightDebugAction.SecondNight);
            AddAction(route, "final", "最终战", NightDebugAction.FinalBattle);
            AddAction(route, "clear", "清当前首领", NightDebugAction.ClearEncounter);

            var resources = Group(body, "成长与奖励");
            AddAction(resources, "level", "提升 1 级", NightDebugAction.Level);
            AddAction(resources, "max-level", "升至满级", NightDebugAction.MaxLevel);
            AddAction(resources, "experience", "经验 +500", NightDebugAction.Experience);
            AddAction(resources, "refill", "补满资源与药品", NightDebugAction.Refill);
            AddAction(resources, "art", "E / R 就绪", NightDebugAction.Art);
            AddAction(resources, "reward", "掉落紫色奖励", NightDebugAction.Reward);

            var combat = Group(body, "战斗与死亡");
            AddAction(combat, "immortal", "无敌", NightDebugAction.Immortal);
            AddAction(combat, "aim", "最近敌人辅助瞄准", NightDebugAction.Aim);
            AddAction(combat, "defeat", "触发一次倒地", NightDebugAction.Defeat);
            var note = new Label("面板打开时暂停出征。使用调试操作后，本局不结算巡灯印记。");
            note.AddToClassList("debug-note");
            body.Add(note);

            root.Add(_entry);
            root.Add(_overlay);
            Refresh();
        }

        private static VisualElement Group(VisualElement parent, string title)
        {
            var label = new Label(title);
            label.AddToClassList("debug-group");
            parent.Add(label);
            var row = new VisualElement();
            row.AddToClassList("debug-options");
            parent.Add(row);
            return row;
        }

        private static Button AddButton(VisualElement parent, string name, string title, Action action)
        {
            var button = new Button(action) { name = name, text = title };
            button.AddToClassList("compact");
            parent.Add(button);
            return button;
        }

        private static bool TryReadSeed(string text, out uint seed) =>
            uint.TryParse(text?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out seed);

        private void Restart()
        {
            if (!TryReadSeed(_seed.value, out uint seed) || !_trial.RestartDebugExpedition(seed))
                return;
            SetOpen(false);
            _changed();
        }

        private void AddAction(VisualElement parent, string name, string title, NightDebugAction action)
        {
            _actions.Add(action, AddButton(parent, $"debug-{name}", title, () =>
            {
                _trial.ApplyDebugAction(action);
                _changed();
                Refresh();
            }));
        }

        internal void Toggle() => SetOpen(!IsOpen && _trial.DebugAvailable && !_trial.HelpOpen &&
            _trial.MenuKind is NightMenuKind.None or NightMenuKind.Pause);

        private void SetOpen(bool open)
        {
            IsOpen = open;
            _trial.ClearInput();
            _trial.LeavePointer();
            Refresh();
        }

        internal void Refresh()
        {
            bool available = _trial.DebugAvailable;
            if (!available || _trial.MenuKind is not (NightMenuKind.None or NightMenuKind.Pause))
                IsOpen = false;
            bool showEntry = available && !IsOpen && !_trial.HelpOpen &&
                _trial.MenuKind is NightMenuKind.None or NightMenuKind.Pause;
            _entry.style.display = showEntry ? DisplayStyle.Flex : DisplayStyle.None;
            _overlay.style.display = IsOpen ? DisplayStyle.Flex : DisplayStyle.None;
            if (!available)
                return;

            var run = _trial.State;
            var expedition = run.Expedition;
            _entry.text = run.DebugSpeed == 1 ? "F8  调试" : $"F8  调试 · ×{run.DebugSpeed}";
            if (!IsOpen)
                return;
            if (_shownRun != run)
            {
                _shownRun = run;
                _seed.SetValueWithoutNotify(expedition.Seed.ToString(CultureInfo.InvariantCulture));
                _restart.SetEnabled(true);
            }
            int stage = _trial.DebugStageIndex();
            string phase = stage switch
            {
                0 or 5 => "自由探索",
                1 or 6 => "初次收圈",
                2 or 7 => "圈内探索",
                3 or 8 => "末次收圈",
                4 or 9 => "夜间首领",
                10 => "暮潮之门",
                _ => "最终首领"
            };
            string build = run.BoonExpedition ? $"赐福选择 {run.Boons.Revision}" : $"等级 {run.Level}";
            _status.text = $"第 {expedition.Day} 天  /  {phase}     {build}     速度 ×{run.DebugSpeed}";
            foreach (var (speed, button) in _speeds)
                button.EnableInClassList("selected", speed == run.DebugSpeed);
            _actions[NightDebugAction.FirstNight].SetEnabled(stage < 4);
            _actions[NightDebugAction.SecondDay].SetEnabled(stage < 5);
            _actions[NightDebugAction.SecondNight].SetEnabled(stage < 9);
            _actions[NightDebugAction.FinalBattle].SetEnabled(stage < 11);
            _actions[NightDebugAction.ClearEncounter].SetEnabled(!expedition.Exploring && run.EncounterEnemies.Count > 0);
            var growth = run.BoonExpedition ? DisplayStyle.None : DisplayStyle.Flex;
            _actions[NightDebugAction.Level].style.display = growth;
            _actions[NightDebugAction.MaxLevel].style.display = growth;
            _actions[NightDebugAction.Experience].style.display = growth;
            _actions[NightDebugAction.Level].SetEnabled(run.Level < NightExpedition.MaxLevel);
            _actions[NightDebugAction.MaxLevel].SetEnabled(run.Level < NightExpedition.MaxLevel);
            _actions[NightDebugAction.Reward].text = run.BoonExpedition ? "掉落神明赐福" : "掉落紫色奖励";
            ToggleLabel(NightDebugAction.Immortal, "无敌", run.DebugImmortal);
            ToggleLabel(NightDebugAction.Aim, "最近敌人辅助瞄准", run.DebugAim);
        }

        private void ToggleLabel(NightDebugAction action, string title, bool active)
        {
            var button = _actions[action];
            button.text = $"{title} · {(active ? "开" : "关")}";
            button.EnableInClassList("selected", active);
        }

        public void Dispose()
        {
            _entry.RemoveFromHierarchy();
            _overlay.RemoveFromHierarchy();
        }
    }
}
#endif
