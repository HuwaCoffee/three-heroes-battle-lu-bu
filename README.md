# Three Heroes Battle Lü Bu（渡夜 3D 原型）

一款俯视角动作肉鸽（Action Roguelike）独立游戏项目。玩家在同一局开放大世界中自主规划路线、沿高低台地与斜坡探索遭遇点、在快节奏近战博弈中攒火种与破韧，并获取武器与锻体成长。

- **动作战斗与局内成长**：参考《哈迪斯》，强调普攻连段、冲刺斩、完美闪避攒火种与带火种重击清弹幕。
- **开放地图与遭遇节奏**：参考《黑夜君临》，基于高度图构建多层级 3D 地形（高地、中台地、低地与斜坡/悬崖通路）。
- **美术表现**：参考《饥荒》，采用 **3D 地形场景 + 2D 纸片人（Billboard Sprite）** 组合，兼顾空间纵深与轻量美术迭代。

---

## 游戏内当前截图

### 玩家与 Boss 战斗的中心场景（`NightTrial3D.unity`）

巡灯人与掌闸人在中央石板街口对峙，周围布置静态火盆与迎战门，地面实时绘制贴合 3D 地形的预警扇形与斩击弧，顶部与底部为透明叠加的 UI Toolkit HUD：

![玩家与 Boss 战斗的中心场景](docs/images/combat-center.png)

### 3D 地形全景总览（`180m × 200m` 样例地形）

全图包含低地中央盆地（4m，中心亮光处即当前战斗广场）、中层扩展台地（8m）、南北两座高地主台（12m）以及连通三层台地的平滑斜坡与阻挡通行的陡峭悬崖：

![3D 地形全景总览](docs/images/terrain-overview.png)

> 图中当前使用的占位高度图提取自 `Blizzard/s2client-proto` 的 `BelShirVestigeLE.SC2Map`，仅作内部白盒原型与地形探索验证；正式版本将替换为自制高度图（换图流程见下文）。

---

## 技术栈与工程结构

- **引擎与管线**：Unity `6000.3.18f1`、URP `17.3.0`、Unity Terrain、New Input System、UI Toolkit
- **业务架构**：[QFramework](Assets/QFramework/Framework/Scripts/QFramework.cs)（统一注册入口位于 [GameArchitecture.cs](Assets/Scripts/GameArchitecture.cs)）
  - **Model / System / Command**：承担局内状态、60Hz 固定步长战斗判定、装备词缀与奖励结算，保持纯 C# 可单测。
  - **Controller（场景静态对象）**：`NightTrial3D.unity` 中直接摆放 `World_Terrain`、`Main Camera`、`ArenaStage`、`Player`、`Gatekeeper`、`WorldEffects` 等静态对象，由各自 `IController` 负责贴地同步、纸片人朝向/动作反馈、鼠标 3D 射线瞄准与特效渲染。

```text
├── Assets/
│   ├── Scenes/
│   │   ├── NightTrial3D.unity          # 3D 地形 + 2D 纸片人可玩场景（当前主验证入口）
│   │   └── NightTrial.unity            # 原版 2D 街口试玩移植场景（保留作手感对照）
│   ├── Scripts/
│   │   ├── GameArchitecture.cs         # QFramework 架构注册入口
│   │   ├── NightTrial/                 # 战斗规则、装备成长、HUD 与 INightArenaSpace 抽象
│   │   └── NightTrial3D/               # 3D 地形导航、场景控制器、纸片人表现与 Editor 生成工具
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
3. 按 **Enter**（或点击“开始试玩”）进入战斗。

| 操作 | 键鼠绑定 | 说明 |
| --- | --- | --- |
| 移动 | `W / A / S / D` | 沿 3D 地形自由移动，可沿斜坡爬升至高台，遇陡崖自动贴边滑行 |
| 瞄准 | 鼠标指向地面 / 敌人 | 3D 摄像机射线落点瞄准 |
| 普攻 / 冲刺斩 | 鼠标左键 / `J` | 三段轻击；冲刺后接普攻可打出冲刺斩 |
| 重击 / 火种扫弹 | 鼠标右键 / `K` | 持有火种时重击可清除前方扇区内的飞行弹幕 |
| 冲刺 / 完美闪避 | `Space` | 精准时机闪避可攒下火种 |
| 技能 / 绝技 | `F` / `R` | 回灯步强化重击 / 满能量释放断街 |
| 喝药 / 交互 | `Q` / `E` | 回复生命 / 靠近奖励球、掉落物或迎战门交互 |
| 切换武器 / 背包 / 暂停 | `G`、`H` / `Tab` / `Esc` | 切换左右武器组、休整期整理背包、暂停菜单 |

---

## 高度图地形与美术替换指南

### 替换自定义高度图
1. 将自制灰度高度图 PNG（黑底白顶，图像上方朝北）放入 `Assets/NightTrial3D/Maps/`。
2. 选中 `Assets/NightTrial3D/NightTerrainConfig.asset`，在 Inspector 中替换 `Heightmap Texture`，并按需调整地形尺寸（`Terrain Size`）、最大通行坡角（`Max Walkable Slope Angle`）和最低通行高度（`Min Walkable Height`）。
3. 点击 Unity 顶部菜单 **`渡夜 3D → 从高度图重建地形`**，工具会原地更新 `TerrainData` 与坡度/高度分层材质，同时保留场景引用。

### 替换 2D 纸片人美术
- 选中场景中的 `Player/Visual` 或 `Gatekeeper/Visual`，直接替换 `SpriteRenderer` 的 `Sprite`，或覆盖 `Assets/NightTrial3D/Sprites/Pilgrim_Paper.png` / `Gatekeeper_Paper.png`。

---

## 测试与验证

工程包含完整的 EditMode 自动化测试（Unity Test Runner）：
- `NightTrialParityTests`：验证《渡夜》核心动作帧、火种重击清弹、词缀与奖励规则。
- `NightTerrainNavigationTests`：验证全图自由移动、真实样例高度图三层台地（4m / 8m / 12m）坡道连通、陡崖切线滑行、冲刺防穿崖与深渊阻挡。
- `NightTrial3DArenaTests`：验证 3D 地形接入战斗系统后的全图走位、高地战斗与掉落可达性。
