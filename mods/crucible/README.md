# 熔炉（Crucible）

把 **3.21 熔炉**联赛搬回来，作为可选联赛「熔炉」：带武器天赋树、区域内的熔炉装置、熔岩矿、火成/晶化晶簇、原初/元初遗迹，以及泰坦之熔炉。

## 功能

- **熔炉联赛**：在标准联赛之外新增「熔炉」联赛，不影响标准与其它联赛。
- **武器天赋树**：武器、盾牌与熔炉专属传奇上带 5 列分支三角树，通过 `Mods` 组件第 7 位记录（`GameEvents.ItemModsWire`）原生序列化，并持久化在 `Item.ContentData["crucible.tree"]` 里。
  - 已点亮的节点会应用本地/全局属性、武器面板 DPS、等级与属性需求、赋予技能与辅助、夺宝强度缩放（`GameEvents.ItemExtraMods`），以及赋予天赋树的显著天赋与核心天赋（`GameEvents.GrantedPassives`）。
  - 重铸石会取消最深的已点亮节点（`C→S 0x0116`），把点数退回到上一列的进度阈值。
  - 售卖加成节点（`SellBonus`，`Type = 2`）在卖给商人时额外给通货、晶簇、熔岩矿或指定传奇（`GameEvents.VendorRecipe`）。
  - 古代石等重铸（`GameEvents.CurrencyCrafted`）之后，只要结果还能带树，树就会保留。
  - 物品编辑器与 Path of Building 导入只写得出沿第 0 行的一条链（它们表达不了分支），服务端读出这类「裸链」时补成全树：1/2/3/（3 或 4）/1 个节点，链上的词条各落在它自己的 `WeaponPassiveSkills.NodeSpawnLocation` 允许的列，其余槽位按同规则随机取词条，经验直接给到解锁第 5 列的档位；同一件物品每次重新读取都会重新随机（同一次登录内保持稳定）。
- **区域内的熔炉装置**：区域会随机出现「熔炉」房间（`map_crucible_league`），带熔炉装置、裂缝臂、熔岩池、静止冻结的怪物（`crucible_frozen`）、层数合并、突围战斗、完成特效（`CrucibleCompletePlayer` / `CrucibleCompletePlayerLevelUp`），完成后结算熔炉经验。
- **原生熔炉弹窗恢复（LECE 1.2.3+ 可选客户端插件）**：装了 LocalExile Client Extender（LECE）时，`crucible.Client.dll` 会在 3.29.3c/d 上恢复完整的 3.21 熔炉弹窗，不装的原版客户端不受影响：
  - 武器选择页（已装备的两套武器、熔炉专属传奇头，以及第 0 页 `MainInventory` 的格子）与返回按钮。
  - 可交互的天赋树分支选择，以及弹窗内原生长按引导（不必再占动作栏的 `crucible_channel`）。
  - 要让「预判长按」（Predictive click-and-hold）稳定生效，熔炉服务端模组与它的客户端插件都得升到 **1.3.2 或更新**：旧插件靠两次技能施放之间的计时判断，会提前松手。
  - 引导过程中的潜在经验预览条与节点填充高光。
  - 揭示或点亮节点时高亮背包里的对应物品（`CrucibleRulesListener::OnCompleted`）。
  - 在熔炉弹窗里直接用鼠标键盘点重铸石取消节点（`C→S 0x0116` 确认框）。
  - 没装 LECE 的原版客户端照旧可用：自动选择目标，走动作栏的 `crucible_channel`。
- **熔岩矿**：把存下的熔炉经验直接注入可用装备（`GameEvents.CurrencyUse`），包括希内科拉之锁的预见预览。
- **晶簇与泰坦之熔炉**：右键「火成晶簇」/「晶化晶簇」掷出「原初遗迹」/「元初遗迹」，在地图装置里开启普通或终局泰坦之熔炉，打熔炉怪群，并在合成台把两把武器/盾牌的树合成（`C→S 0x0299` → `S→C 0x029a`）。

## 设置

在 `settings.json` 里配置：

- `experienceMultiplier`（默认 `1`，范围 `0.1–100`）：熔炉完成时获得的武器树经验倍率。
- `geodeDropRate`（默认 `1`，范围 `0–100`）：地图（区域等级 68 以上）中每只熔炉怪物掉落火成/晶化晶簇的几率倍率，同时受物品数量影响；设为 0 则不通过该途径掉落（不影响商人奖励）。
- `language`（默认 `zh-Hans`，可选 `en` / `zh-Hans`）：`/crucible` 聊天回复、提示、晶簇开启错误与地图开启拒绝的语言；只接受这两个值，其它值会被记录并回退默认值。

## 兼容性

需要 LocalExile `0.7.3-beta` 或更高版本（`0.10.0-beta` 已在 `mod.json` 中标为支持）。使用 `#1718` 的通用模组物品钩子 `ItemModsWire`、`ItemExtraMods`、`GrantedPassives`、`CurrencyUse`、`CurrencyCrafted`、`MapDevice.MapArea.IsUniqueMapArea`；掉落使用 `GameEvents.Drops`（`DropRoll.Made`/`Changes`）与游戏的 `LootModifiersOf`（`0.7.2-beta` 没有）。

原生熔炉弹窗需要 LECE `1.2.3` 及以上；没装或版本不够时会自动退回原版客户端的交互方式。

由于这个模组会新增「熔炉」联赛，安装、启用或禁用它都需要重启 LocalExile 服务端。

## 语言

`/crucible` 的聊天回复、提示、晶簇开启错误与地图开启拒绝默认简体中文（本服默认 `zh-Hans`，可选 `en`），只接受这两个值；其它标记会被 `ModSettings` 记录并回退到默认值。注册的 `/crucible` 用法提示行始终英文。拒绝使用熔岩矿由客户端自己的错误提示显示并跟随客户端语言，服务端控制台日志保持英文；原始物品名称与编号、日志与「Crucible Sell Bonus」奖励标签保持英文。客户端界面不受此设置影响，跟随游戏客户端自身语言。
