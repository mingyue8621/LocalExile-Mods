# 仓库体验优化

一整套仓库与背包的便捷操作：**一键存入**、**一键卖店**、**12×5 背包整理**、**地图三合一升阶**、**枯萎油液级联升阶**、**洗到匹配正则**、**`Ctrl+Shift+右键` 批量堆叠使用**、**升级时自动分配 PoB 天赋**，以及**自定义仓库亲和**。装了 LECE 有客户端内的按钮与对话框，没装则用 `/stashqol` 聊天指令。

## 功能

1. **一键存入**（`ScreenSlot.InventoryToolbar` / `/stashqol deposit [页]`）——把主背包里合格物品按自定义或原版仓库亲和送到对应页，没有匹配页就退到当前页（或第一个非公开页），并跳过任务物品与正在挂售的物品。
2. **一键卖店**（`ScreenSlot.StashHeader` / `/stashqol vendor <页> [confirm]`）——两步确认；拒绝公开/挂售中、文件夹、隐藏、上级地图/传奇页，以及镶了宝石或做了皮肤转移的物品；先用 `GameEvents.QuoteVendor` 报价，再原子成交。
3. **背包整理**（`ScreenSlot.InventoryToolbar` / `/stashqol sort`）——确定性的 12×5 二维装箱排序（面积 → 高度 → 宽度 → 物品类别 → 底材名 → 稀有度 → 堆叠数），一次性原子提交；交易或卖店窗口开着时拒绝执行。
4. **地图三合一升阶**（`ScreenSlot.MapTabBar` / `/stashqol maps [页] [阶]`）——在仓库地图页里按 `MapUpgrade_BaseItemTypesKey` 把 0 组普通地图三合一，跳过传奇、已复制、枯萎以及（默认）已腐化的地图。
5. **枯萎油液级联升阶**（`ScreenSlot.BlightTabBar` / `/stashqol oils [页] [止阶]`）——沿 13 级线性油液链（`Clear Oil` → `Golden Oil`）级联三合一，跳过特殊油液与涂膏输入栏，并遵守 5000 的堆叠上限。
6. **洗到匹配正则**（`RegexRoller.ui`）——通过 `IHoverService` 抓取悬停的物品与通货，在服务端做有上限的洗点（可配置硬上限 + 50 毫秒正则超时），并保护已装备、已复制、已腐化、Hinekora's Lock 与公开页里的物品。
7. **`Ctrl+Shift+右键` 批量堆叠使用**（`IInputService` + `IHoverService`）——在非文本输入时拦截游戏原生的右键：批量开叠放卡组（直接进背包，满了就停）、从背包或非公开仓库页批量用后悔石/重置石，或者批量套用指向性通货直到完成或到上限。
8. **PoB 天赋自动分配**（`PobImport.ui`）——通过 `IClipboardService` 粘贴 PoB 导出码（Base64/zlib）、XML 天赋树或节点列表，立刻点出相连的前沿天赋（每次调用单独处理专精选择），并在 `GameEvents.LevelUp` 时自动分配新得的点，配悬浮窗提示。
9. **自定义仓库亲和**（`IStashAffinityService` + `settings.json` / `/stashqol affinity`）——可选的装备/物品类别亲和路由（例如 `Helmets=4`、`Rings=5`），服务端的一键存入与 LECE 的 `Ctrl+点击` 都会遵守。

## 可选的 LECE 客户端插件

本模组为 LECE（LocalExile Client Extender）**双半身**模组，`nativeClient.required = false`、`rawAccess = false`：

- **装了 LECE 1.2.3 或更高（`Client/` → `stashqol.Client.dll` + `client-assets/`）：**
  - 在 `ScreenSlot.InventoryToolbar` 加上**一键存入**、**整理**、**洗点**、**PoB 导入**按钮。
  - 在 `ScreenSlot.StashHeader` 加上**一键卖店**，`ScreenSlot.MapTabBar` 加上**三合一升阶**，`ScreenSlot.BlightTabBar` 加上**油液升阶**。
  - 加载原生 `RegexRoller.ui` 与 `PobImport.ui` 对话框，启用 `Ctrl+Shift+右键` 批量堆叠使用，通过 `IStashAffinityService` 注册 `Ctrl+点击` 仓库亲和，并显示悬浮窗提示。
- **没装 LECE（原版客户端）：**
  - 服务端半身照常可用，用 `/stashqol` 聊天指令做一键存入、整理、一键卖店、地图升阶、油液升阶与自定义亲和。

## 聊天指令

| 指令 | 作用 |
|---|---|
| `/stashqol` 或 `/stashqol help` | 显示指令用法 |
| `/stashqol status` | 显示当前设置、PoB 计划状态、自定义亲和条数，以及 LECE 客户端插件是否连上 |
| `/stashqol deposit [页]` | 把主背包里合格物品存到亲和页，或存到指定的备用页序号 |
| `/stashqol sort` | 对 12×5 主背包做确定性的排序装箱 |
| `/stashqol vendor <页> [confirm]` | 卖掉个人仓库第 `<页>` 里合格的物品（开启确认时需要二次确认） |
| `/stashqol maps [页] [阶]` | 在仓库地图页把 0 组普通地图三合一（不写页号则自动找第一个地图页） |
| `/stashqol oils [页] [止阶]` | 在枯萎仓库页里级联三合一油液（不写页号则自动找第一个枯萎页） |
| `/stashqol affinity [list \| add <匹配> <页> \| remove <匹配> \| clear]` | 查看或修改一键存入与 LECE `Ctrl+点击` 用的自定义仓库亲和 |

## 设置

可在 Waypoint 里改，或编辑 `data/mods/stashqol.json`：

| 设置 | 默认 | 说明 |
|---|---|---|
| `maxRegexRolls` | `500` | 单次「洗到匹配正则」最多洗多少下（`1`–`2000`） |
| `vendorAllRequiresConfirmation` | `true` | 卖整页之前需要确认点击或重复一次指令 |
| `bulkUseMaxActions` | `200` | 每次 `Ctrl+Shift+右键` 批量堆叠最多执行多少下（`1`–`500`） |
| `pobAutoApplyOnLevelUp` | `true` | 角色升级时自动点出计划里相连的天赋点 |
| `upgradeCorruptedMaps` | `false` | 关闭时，地图仓三合一升阶会跳过已腐化的地图 |
| `customAffinityRoutes` | `[]` | `匹配=页序号` 列表（如 `Helmets=4`、`Rings=5`、`Metadata/Items/Armours/Boots/=6`） |

## 兼容性

适用于 LocalExile **0.7.1-beta**（客户端为 PoE `3.29.3d` 与 `3.29.3c` 时可选用 LECE SDK `>=1.2.3 <2.0.0`）。
