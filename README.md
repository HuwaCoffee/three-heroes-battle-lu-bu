# Three Heroes Battle Lü Bu（渡夜 3D 原型）

一款俯视角动作肉鸽（Action Roguelike）独立游戏项目。玩家在同一局开放大世界中自主规划路线、沿高低台地与斜坡探索遭遇点、在快节奏近战博弈中攒火种与破韧，并获取武器与锻体成长。

- **动作战斗与局内成长**：参考《哈迪斯》，强调普攻连段、冲刺斩、完美闪避攒火种与带火种重击清弹幕。
- **开放地图与遭遇节奏**：参考《黑夜君临》，基于高度图构建多层级 3D 地形（高地、中台地、低地与斜坡/悬崖通路）。
- **美术表现**：3D 地形搭配三名低模角色和掌闸人纸片原型。大剑、匕首、法杖的三段普攻、重击和冲刺后攻击由 60 Hz 战斗状态驱动。

---

## 场景截图

### 玩家与 Boss 战斗的中心场景（`NightTrial3D.unity`）

巡灯人与掌闸人在中央石板街口对峙，周围布置静态火盆与迎战门，地面实时绘制贴合 3D 地形的预警扇形与斩击弧，顶部与底部为透明叠加的 UI Toolkit HUD：

![街口原型的战斗场景](docs/images/combat-center.png)

这张街口截图拍摄于巡灯人加入低模之前。

### 3D 地形全景总览（`180m × 200m` 样例地形）

全图包含低地中央盆地（4m，中心亮光处即当前战斗广场）、中层扩展台地（8m）、南北两座高地主台（12m）以及连通三层台地的平滑斜坡与阻挡通行的陡峭悬崖：

![3D 地形全景总览](docs/images/terrain-overview.png)

> 图中当前使用的占位高度图提取自 `Blizzard/s2client-proto` 的 `BelShirVestigeLE.SC2Map`，仅作内部白盒原型与地形探索验证；正式版本将替换为自制高度图（换图流程见下文）。

---

## 技术栈与工程结构

- **引擎与管线**：Unity `6000.3.18f1`、URP `17.3.0`、Unity Terrain、New Input System、UI Toolkit
- **业务架构**：[QFramework](Assets/QFramework/Framework/Scripts/QFramework.cs)（统一注册入口位于 [GameArchitecture.cs](Assets/Scripts/GameArchitecture.cs)）
  - **Model / System / Command**：承担局内状态、60Hz 固定步长战斗判定、装备词缀与奖励结算，保持纯 C# 可单测。
  - **Controller（场景静态对象）**：`NightTrial3D.unity` 中直接摆放 `World_Terrain`、`Main Camera`、`ArenaStage`、`Player`、`Gatekeeper`、`WorldEffects` 等静态对象，由各自 `IController` 负责贴地同步、角色朝向与动作反馈、鼠标 3D 射线瞄准与特效渲染。

```text
├── Assets/
│   ├── Scenes/
│   │   ├── NightTrial3D.unity          # 3D 地形与三名可选低模（当前主验证入口）
│   │   └── NightTrial.unity            # 原版 2D 街口试玩移植场景（保留作手感对照）
│   ├── Scripts/
│   │   ├── GameArchitecture.cs         # QFramework 架构注册入口
│   │   ├── NightTrial/                 # 战斗规则、装备成长、HUD 与 INightArenaSpace 抽象
│   │   └── NightTrial3D/               # 地形导航、3D 角色表现与场景生成工具
│   ├── NightTrial/                     # 试玩数值配置、音效与 UI Toolkit 资源
│   ├── NightTrial3D/                   # 高度图 PNG、TerrainData、分层材质与 2D 纸片人 Sprite
│   └── Tests/EditMode/                 # 原版战斗回归、地形坡度/悬崖导航与 3D 场地测试
├── Tools/
│   └── extract_sc2_heightmap.py        # 从 .SC2Map 提取 CLIF/SMAP 灰度高度图工具
├── docs/images/                        # 项目文档与游戏内实机截图
└── AGENTS.md                           # 项目协作约定与开发规范
```

---

## 快速开始与操作说明

1. 使用 **Unity `6000.3.18f1`** 打开工程。
2. 打开场景 `Assets/Scenes/NightTrial3D.unity` 并点击 **Play**。
3. 用鼠标或方向键选择巡灯猎手、盗贼、烟术师或骑士，按 **Enter** 或点“进入街口”。
4. 右手组预装角色擅长的武器，左手组放了另外两把灰色武器。滚轮向下切到左组，继续向下可换另一把，向上换回右组。武器可以跨职业使用。

| 操作 | 键鼠 | 手柄（Xbox / PlayStation） |
| --- | --- | --- |
| 移动 / 瞄准 | `WASD` / 鼠标指向地面或敌人 | 左摇杆 / 右摇杆 |
| 普攻 / 重击 | 左键 / `Ctrl` + 左键 | `RB`、`RT` / `R1`、`R2` |
| 闪避 / 跳跃 | `空格` / `左 Shift` | `B`、`A` / `○`、`×` |
| 技艺 | `E` | 按住 `Y` + `LT` / `△` + `L2` |
| 绝招 | `R` | 按住 `Y` + `RT` / `△` + `R2` |
| 小圆盾弹反 | `Q` | `LT` / `L2` |
| 喝药 / 交互 | `1` / `F` | `X`、`Y` / `□`、`△` |
| 切换左组 / 右组武器 | 滚轮下 / 上 | 十字键左 / 右 |
| 主菜单 | `Esc` | Menu / Options |

休整时可从主菜单或 HUD 打开装备栏。3D 场景的小圆盾可在主菜单装卸。冲刺中接普攻会打出冲刺斩，完美闪避攒火种，带火种的重击可以扫掉扇区内的弹幕。

---

骑士开局装备铁脊刀和小圆盾，致命伤可触发一次护命。小圆盾对准来招按 **Q**，成功时先举盾吃住攻击，再推盾弹开。横扫被打断并推退，弹丸先在盾前停一下再偏向外侧。骑士满能量时可按住 **R** 蓄力，松开或蓄满后向前爆轰，满蓄命中暂时降低敌人攻击力。

骑士按 **E** 射出钩索，钩头飞到锚点后停一拍让角色收绳发力，再飞向准星附近可落脚的位置。瞄准敌人会造成伤害，并按敌人重量结算牵引。最短和最远距离是 180 和 850 场地逻辑单位，手柄默认优先尝试 620。飞行中或到达落点后约 0.17 秒内按 **左 Shift**，可以沿原方向借力跳出去。普攻、重击和闪避也能取消钩索。平地跳跃与钩索跳的高度变化由角色表现，镜头跟随脚下地表。

## 高度图地形与美术替换指南

### 替换自定义高度图
1. 将自制灰度高度图 PNG（黑底白顶，图像上方朝北）放入 `Assets/NightTrial3D/Maps/`。
2. 选中 `Assets/NightTrial3D/NightTerrainConfig.asset`，在 Inspector 中替换 `Heightmap Texture`，并按需调整地形尺寸（`Terrain Size`）、最大通行坡角（`Max Walkable Slope Angle`）和最低通行高度（`Min Walkable Height`）。
3. 点击 Unity 顶部菜单 **`渡夜 3D → 从高度图重建地形`**，工具会原地更新 `TerrainData` 与坡度/高度分层材质，同时保留场景引用。

### 调整角色表现

- 角色和武器低模由 NightPilgrimModel.cs 在运行时生成。NightPilgrimMotion.cs 按手持武器采样不同的姿势。NightTrialSettings.asset 可调武器动作，以及轻击和重击烟团的持续时间、判定半径和伤害衰减。
- 选角界面展示职业和起始武器。生命力、集中力、耐力分别决定基础生命、蓝量和精力上限。装备详情显示当前角色的武器伤害补正以及首段普攻、重击的资源消耗。
- 法杖普攻释放较窄、漂得较远的烟团。重击释放漂得更慢、扩得更宽、持续更久的浓烟。两种烟团都会随着扩散降低伤害，每团只对掌闸人结算一次。完美闪避获得的火种可用于重击清除近处敌方弹幕。三个角色试玩期间共用回灯步和断街。
- 手柄左摇杆轻推时走，推到底时跑。键盘使用全幅移动输入。
- 掌闸人的立绘仍可通过场景里的 `SpriteRenderer` 替换。

### 调整普攻节奏

3D 职业模式的大剑和匕首保留首段前摇，延后后续普攻及第三刀后的接刀时机。以 60 逻辑帧每秒计算，长按空挥时，从第一刀起手到下一轮起手，大剑由 41 帧调到 68 帧，匕首由 30 帧调到 43 帧。这个节奏借鉴《哈迪斯》首击利落、后段有停顿的做法，帧数按《渡夜》实测调试。

大剑修改 `NightTrialSettings.asset` 中的 `lightOne`、`lightTwo`、`lightThree` 的 `rosterTiming`。匕首普攻初值在 `NightTrialSettings.cs` 的 `daggerLightOne`、`daggerLightTwo`、`daggerLightThree`。本地工作簿「普攻时序」记录 3D 普攻帧数及计算口径。Unity 的战斗资源导入脚本读取耗精、耗蓝与补正数据。普攻时序在 Unity 配置中维护。

### 调整精力、蓝量与武器补正

本地工作簿《渡夜_战斗资源配置.xlsx》的「原作逐级」页收录追踪者、女爵、隐士各 15 级的公开数据，每个角色的首行链接到对应版本的社区数据。三名角色以原作 1 级八维开局，蓝量和精力沿用该数据的换算关系。生命上限按街口的敌人伤害调整。武器属性权重沿用《渡夜》的设定，每招耗精、耗蓝和回精节奏由项目独立调试。

修改「开局角色」「武器动作」或「资源规则」后，可在「出招对照」查看各角色三连后还剩多少精力。从工程根目录运行以下命令，将数值写入 Unity 使用的 `Assets/Resources/NightCombatBalance.json`。

```sh
python Tools/import_combat_tables.py "本地配置目录/渡夜_战斗资源配置.xlsx"
```

---

## 测试与验证

工程包含完整的 EditMode 自动化测试（Unity Test Runner）：
- `NightTrialParityTests`：验证《渡夜》核心动作帧、火种重击清弹、词缀与奖励规则。
- `NightTerrainNavigationTests`：验证全图自由移动、真实样例高度图三层台地（4m / 8m / 12m）坡道连通、陡崖切线滑行、冲刺防穿崖与深渊阻挡。
- `NightTrial3DArenaTests`：验证 3D 地形接入战斗系统后的全图走位、高地战斗与掉落可达性。
