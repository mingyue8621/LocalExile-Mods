# 扩展通货

给没专门仓库页的流放之路通货（公爵币、侦察报告、符文、预兆、纹身、重组器、反照之雾、夺宝附魔宝珠等）做的一个动态、可由模组扩展的虚拟仓库，也能收其它模组加的自定义通货。

- 在原生 LocalExile（`0.7.1-beta` 及更高）上独立运行，**不依赖任何其它模组**。
- 按账号与联赛存进 `AccountStash.ModuleData("expandedcurrencies.counts")`。
- 可选的 **LECE 原生界面**（`expandedcurrencies.Client.dll`），走 `HostRuleset`（`0xA0`），零 HTTP 端口、零轮询；没装 LECE 时还有完整的 **`/ec` 聊天指令兜底**。

## 游戏内界面（LECE）

打开**通货仓库**页，点右下角的**扩展**（或在 LECE 里绑定可选的「扩展通货：切换面板」快捷键）：

- **搜索、分类与持有筛选**：在「全部」「模组宝珠」「公爵币」「特殊」「报告」「符文」「预兆」「纹身」之间筛，切换「持有：开/关」，或按名字 / 描述搜索。
- **语言与搜索**：原生物品优先用 LECE 当前的表；缺名字或描述时分别回落到服务端文本。注册的模组通货保留自己的文本。搜索同时匹配本地化文本与服务端文本。非 ASCII 文本用 Ctrl+V。中文表与被识别的汉化补丁会把面板标签切成中文；其它语言保持英文控件。重开面板或点「同步」刷新表。
- **从面板取出**：
  - `左键`：取 1
  - `Shift+左键`：取 10
  - `Ctrl+左键`：取 20
  - `Ctrl+Shift+左键`：最多取 100（不超过该物品的堆叠上限）
- **存入面板**：
  - 对格子按 `右键`：从背包 / Wildwood 副背包存入 1 叠
  - 对格子按 `Shift+右键`：存入该通货的全部叠
  - 背包里对任意已注册通货按 `Shift+右键`（仓库开着时）：快速存入该通货的全部叠
  - 个人仓库里按 `Ctrl+左键` / `Ctrl+右键`（`quickStash` 开启时）：自动把已注册通货直接送进扩展通货
  - **全部存入**按钮：把背包与 Wildwood 副背包里所有匹配通货存进来（尊重 `keep`）

## 聊天指令（`/ec`）

装不装 LECE 都能用：

- `/ec` 或 `/ec status` —— 显示已存的种类、总数量与目录大小
- `/ec deposit` —— 把背包与 Wildwood 副背包里所有匹配的扩展通货存进来（仓库必须开着）
- `/ec list [筛选]` —— 列出已存的通货，可按名字或分类筛
- `/ec take <名字> [数量|stack]` —— 取出通货到背包（仓库必须开着）
- `/ec catalog [筛选]` —— 搜扩展通货支持的全部通货

## 设置

- `quickStash`（默认 `true`）：在个人仓库里对已注册通货按 `Ctrl+左键` / `Ctrl+右键` 时，直接送进扩展通货。
- `keep`（默认 `[]`）：「全部存入」时留在背包里的通货显示名。

## 从其它模组注册自定义通货

任何服务端模组都能注册自定义通货（与加载顺序无关）：通过 `AppDomain.CurrentDomain`，不需要编译期引用：

- `"localexile.expandedcurrencies.mods"`：`ConcurrentDictionary<string, List<(string MetadataId, string DisplayName, string Category, string Description, int SortOrder)>>`
- `"localexile.expandedcurrencies.register"`：`Action<string, string, string?, string?, string?, int>`（`modId, metadataId, displayName, category, description, sortOrder`）
- `"localexile.expandedcurrencies.unregister"`：`Action<string>`（`modId`）
- `"localexile.expandedcurrencies.tryDeposit"`：`Func<Player, InventoryItem, Task<bool>>`（给仓库「全部存入」类模组的软钩子）

## 兼容性

- LocalExile `0.7.1-beta` 及更高
- 可选 LECE 客户端 SDK `>=1.6.0 <2.0.0`（PoE `3.29.3d` / `3.29.3c`）

## 官方独立版（`1.0.1`）的差异

- 包含背包「全部存入」集成（`localexile.expandedcurrencies.tryDeposit`）。
- 地面物品直接自动入库的钩子（`localexile.expandedcurrencies.tryDepositItem`，EXile QoL 的自动入库在 `1.0.3` 用）**不在**这个官方独立版里（地面掉落仍可从背包用 `Ctrl+点击`、全部存入或 `/ec deposit` 存）。
