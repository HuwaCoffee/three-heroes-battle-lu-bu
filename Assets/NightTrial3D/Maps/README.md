# 渡夜 3D 高度图样例

`BelShirVestigeLE_Heightmap.png` 取自《星际争霸 II》天梯图包中的 `BelShirVestigeLE.SC2Map`，用于内部白盒试玩。贴图来自 `t3SyncCliffLevel`（CLIF），是 `144×160` 的 8 位单通道 PNG，顶部朝北。 [Blizzard/s2client-proto 地图包](https://github.com/Blizzard/s2client-proto#map-packs)

灰度 `0 / 85 / 170 / 255` 对应深渊、4 米低地、8 米中台地和 12 米高台地。两段坡道各有 6 个中间灰度。默认使用 1 次平滑和 `40°` 通行上限，可从中央的 `(90, 100)` 走到南北两侧的二矿和主矿。

在项目根目录运行提取脚本。Python 3 环境需要 Pillow。

```powershell
python Tools/extract_sc2_heightmap.py "path/to/BelShirVestigeLE.SC2Map" "Assets/NightTrial3D/Maps/BelShirVestigeLE_Heightmap.png"
```

默认读取 CLIF，档案里缺少该记录时自动回退到 `t3SyncHeightMap`。传 `--source height` 可直接提取原生 SMAP 高度平面。

## 试玩坡道

在 `NightTrial3D` 点 Play，用 Enter 进入街口，W 向北、S 向南。北侧通往主矿的窄坡在地形 XZ 约 `(60, 161)`，南侧约 `(120, 39)`。沿缓坡绕行可爬到高台，贴着陡崖斜走会沿边缘滑动。

## 换成自制高度图

1. 把自制灰度 PNG 放进 `Assets/NightTrial3D/Maps/`。约定黑色是地形底部、白色是最高点、图像顶部是北方 `+Z`。需要连接台地的斜坡请绘制连续的灰度过渡。
2. 在 Unity 选择 **渡夜 3D → 从高度图重建地形**，首次执行会创建 `Assets/NightTrial3D/NightTerrainConfig.asset`。
3. 将自制图拖入配置的 **Heightmap Texture**，按米调整 **Terrain Size** 和锚点，按需要调整坡角、最低通行高度和平滑次数。坡度由实际地形高差和水平距离决定，两个方向的尺寸都会影响通行。
4. 再执行一次重建。地形数据、四个地表层和材质位于 `Assets/NightTrial3D/Terrain/`。场景中的地形控制器需要绑定 Terrain、TerrainCollider 和同一份地形配置。
