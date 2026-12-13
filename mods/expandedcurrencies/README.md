# 扩展通货

给那些没有专属仓库页的 Path of Exile 通货（杜卡特金币、侦查报告、符文、预兆、纹身、重组器、映照之雾、夺宝附魔宝珠
等等），以及其他模组自造的通货，提供一个动态、可扩展的虚拟仓库。

- 在原版 LocalExile（`0.7.1-beta` 及以后）上独立可用，**不依赖其他模组**。
- 按账号与联赛保存在 `AccountStash.ModuleData("expandedcurrencies.counts")` 里。
- 可选 **LECE 原生界面**（`expandedcurrencies.Client.dll`），走 `HostRuleset`（`0xA0`），不开任何 HTTP 端口、不做轮询；
  没装 LECE 时有完整的 **`/ec` 聊天命令**兜底。

## 游戏内界面（LECE）

打开**通货仓库**页，点右下角的 **Expanded**（或者在 LECE 里绑可选的 `Expanded Currencies: toggle panel` 快捷键）：

- **搜索、类别与持有过滤：** 在 `All`、`Mod Orbs`、`Ducats`、`Special`、`Reports`、`Runes`、`Omens`、`Tattoos` 之间过滤，
  切换 `Held: On/Off`，或者按名字/说明搜索。
- **从面板取出：**
  - `左键`：取 1 个
  - `Shift+左键`：取 10 个
  - `Ctrl+左键`：取 20 个
  - `Ctrl+Shift+左键`：最多取 100 个（不超过该物品的堆叠上限）
- **存进面板：**
  - 在格子上 `右键`：从背包 / 荒野帆布包存 1 堆
  - 在格子上 `Shift+右键`：把该通货的所有堆都存进去
  - 仓库开着时，对背包里任意已登记通货 `Shift+右键`：快速存入该通货的所有堆
  - 个人仓库里 `Ctrl+左键` / `Ctrl+右键`（`quickStash` 打开时）：已登记的通货直接送进扩展通货
  - **全部存入**按钮：把背包与荒野帆布包里所有匹配的通货存进去（遵守 `keep`）。

## 聊天命令（`/ec`）

有没有 LECE 客户端插件都能用：

- `/ec` 或 `/ec status` —— 显示存了哪些种类、共多少件、目录条目数
- `/ec deposit` —— 把背包与荒野帆布包里所有匹配的扩展通货存进去（仓库必须开着）
- `/ec list [过滤]` —— 列出已存的通货，可按名字或类别过滤
- `/ec take <名字> [数量|stack]` —— 把通货取回背包（仓库必须开着）
- `/ec catalog [过滤]` —— 搜索扩展通货支持的全部通货

## 设置

- `quickStash`（默认 `true`）：个人仓库里对已登记通货 `Ctrl+左键` / `Ctrl+右键`，直接送进扩展通货。
- `keep`（默认 `[]`）：点「全部存入」时留在背包不存的通货显示名。

## 其他模组怎么登记自定义通货

任何服务端模组都能登记自定义通货（不管加载顺序），通过 `AppDomain.CurrentDomain` 就行，不需要编译期引用：

- `"localexile.expandedcurrencies.mods"`：`ConcurrentDictionary<string, List<(string MetadataId, string DisplayName, string Category, string Description, int SortOrder)>>`
- `"localexile.expandedcurrencies.register"`：`Action<string, string, string?, string?, string?, int>`（`modId, metadataId, displayName, category, description, sortOrder`）
- `"localexile.expandedcurrencies.unregister"`：`Action<string>`（`modId`）
- `"localexile.expandedcurrencies.tryDeposit"`：`Func<Player, InventoryItem, Task<bool>>`（给仓库「全部存入」类模组用的软钩子）

## 兼容性

- LocalExile `0.7.1-beta` 及以后
- 可选 LECE 客户端 SDK `>=1.2.3 <2.0.0`（PoE `3.29.3d` / `3.29.3c`）

## 官方独立版（`1.0.1`）的差异

- 包含背包「全部存入」的集成（`localexile.expandedcurrencies.tryDeposit`）。
- 直接对地面掉落自动入库的钩子（`localexile.expandedcurrencies.tryDepositItem`，EXile QoL 的 1.0.3 自动入库用它）在这个
  官方独立版里**没有**（地面掉落仍然可以先捡进背包，再用 `Ctrl+点击`、全部存入或 `/ec deposit` 存进去）。
