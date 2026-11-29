# 拾取工具

为 LocalExile 上的流放之路 3.29 提供结合物品过滤器的**掉落磁吸**、**范围拾取**、原子级**地面掉落合并**，以及**物品过滤器**快速重载。

## 功能

1. **掉落磁吸（`Alt+M` / 悬浮窗按钮 / `/loottools magnet`）**
   - 装了 LECE 时，会读取游戏真实的本地 `.filter`（走 `game.World.GetWorldItems(filterVisibleOnly: true, ...)`），只把过滤器里可见的地面实体 ID 发给服务端。
   - 服务端会核对会话资格、归属与可见性、锁步准入，半径强制上限（`<= 80` 格）、单批上限（`<= 64`），并跳过任务物品与教学/起手武器相关的掉落。
   - 物品用原子操作搬到身边可走的地格（`Ground.Take` → `Ground.Add(..., justDropped: false)` + `SendWorldRemoval` + `SendGroundItem(..., justDropped: false)`），**不用 `0x01B7` 传送**，既不会留下残影标签，也不会脱同步。
2. **范围拾取（`Alt+G` / 悬浮窗按钮 / `/loottools pickup`）**
   - 捡金币（`PickUpGold`）、可堆叠物（`TakeGroundStack`，剩余数量用 `SendGroundItem` 同步）与不可堆叠物到主背包（开了扩展背包时也放进去），带 `KeepOnGroundIfNotSaved`，背包更新用合并后的 `0x00BF`。
   - 大件放不下时会继续尝试更小的或可堆叠的物品；每次触发最多只发一次 `InventoryFull`（`0x0117`）。
3. **原子级地面掉落合并（`Alt+R` / 悬浮窗按钮 / `/loottools merge`，另有可选的自动合并）**
   - 按严格物品标识与归属把附近可合并的地面堆叠分组（私有物品不会被并进公共堆，不同归属之间也不合并）。
   - 先把一组里每一堆都原子占住再求和，并发拾取也不会刷物品；随后只重新下发合并后的最小堆（`justDropped: false`）。
   - 支持节流的 `AreaTick` 自动合并（`/loottools automerge [on|off]` 或面板勾选）。
4. **物品过滤器快速重载与状态（`Alt+F` / `LootToolsPanel.ui`）**
   - 按需通过 `game.ItemFilter.Reload()` 重载当前本地 `.filter`，并在拾取工具面板（`Alt+L`）里显示生效的过滤器文件名、当前区域、附近过滤器可见的地面物品数量。

## 可选的 LECE 客户端插件

本模组为 LECE（LocalExile Client Extender）**双半身**模组（`nativeClient.required = false`，完全不申请 `rawAccess`）：

- **装了 LECE 1.2.3 或更高（`Client/` → `loottools.Client.dll` + `client-assets/`）：**
  - 在 `ScreenSlot.HudTopRight` 加上紧凑的**磁吸**、**拾取**、**合并**、**过滤器**、**拾取工具**按钮，并加载原生 `LootToolsPanel.ui` 设置与状态面板。
  - 注册统一的快捷键（在聊天框或文本输入框里打字时会自动忽略）：

| 快捷键 | 作用 |
|---|---|
| `Alt+M` | 把附近过滤器可见的地面物品吸过来（掉落磁吸） |
| `Alt+G` | 捡起范围内过滤器可见的地面物品（范围拾取） |
| `Alt+R` | 合并附近可合并的地面堆叠（地面掉落合并） |
| `Alt+F` | 重载当前本地 `.filter` 文件 |
| `Alt+L` | 开关拾取工具的设置与状态面板 |

- **没装 LECE（原版客户端）：**
  - 服务端半身照常可用，用 `/loottools` 聊天指令完成按半径磁吸、范围拾取、地面堆叠合并与自动合并。

## 聊天指令

| 指令 | 作用 |
|---|---|
| `/loottools magnet [半径]` | 把附近合格的地面物品（最多 `maxBatchSize` 件）搬到身边可走的地格 |
| `/loottools pickup [半径]` | 捡起范围内合格的金币、可堆叠与不可堆叠物品 |
| `/loottools merge [半径]` | 原子合并范围内可合并的地面堆叠 |
| `/loottools automerge [on\|off]` | 开关或设置按区域心跳的自动地面堆叠合并 |
| `/loottools status` | 显示当前的各半径、单批上限、自动合并状态，以及 LECE 客户端插件是否连上 |
| `/loottools help` | 列出可用的 `/loottools` 指令 |

## 设置

可在 Waypoint 里改，或编辑 `data/mods/loottools.json`：

| 设置 | 默认 | 说明 |
|---|---|---|
| `magnetRadius` | `60` | 掉落磁吸最大半径，单位格（`5`–`80`） |
| `pickupRadius` | `50` | 范围拾取最大半径，单位格（`5`–`80`） |
| `mergeRadius` | `60` | 地面掉落合并最大半径，单位格（`5`–`80`） |
| `maxBatchSize` | `64` | 每次触发最多处理的地面物品数量，服务端强制上限（`1`–`64`） |
| `autoMergeEnabled` | `false` | 按节流的区域心跳自动合并附近可合并的地面堆叠 |
| `autoMergeIntervalSeconds` | `1.0` | 两次自动合并之间至少间隔的秒数（`0.5`–`10.0`） |
| `scopeMergeToFilter` | `false` | 开启后，LECE 里的手动合并只处理当前物品过滤器可见的可堆叠物品 |

## 兼容性

适用于 LocalExile **0.7.1-beta**（服务端无需任何改动）。要用过滤器感知的磁吸/拾取、悬浮窗按钮、快捷键与过滤器快速重载，请启用 LECE（`LocalExile.Client.Sdk >=1.2.3 <2.0.0`）。
