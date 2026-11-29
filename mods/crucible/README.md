# 熔炉（Crucible）

把 **3.21 熔炉**联赛搬回来，作为可选联赛「熔炉」：带武器天赋树、区域内的熔炉装置、熔岩矿、火成/晶化晶簇、原初/元初遗迹，以及泰坦之熔炉。

## 功能

- **熔炉联赛**：在标准联赛之外新增「熔炉」联赛，不影响标准与其它联赛。
- **武器天赋树**：武器、盾牌与熔炉专属传奇上带 5 列分支三角树，通过 `Mods` 组件第 7 位记录（`GameEvents.ItemModsWire`）原生序列化，并持久化在 `Item.ContentData["crucible.tree"]` 里。
  - 已点亮的节点会应用本地/全局属性、武器面板 DPS、等级与属性需求、赋予技能与辅助、夺宝强度缩放（`GameEvents.ItemExtraMods`），以及赋予天赋树的显著天赋与核心天赋（`GameEvents.GrantedPassives`）。
  - 重铸石会取消最深的已点亮节点（`C→S 0x0116`），把点数退回到上一列的进度阈值。
  - 售卖加成节点（`SellBonus`，`Type = 2`）在卖给商人时额外给通货、晶簇、熔岩矿或指定传奇（`GameEvents.VendorRecipe`）。
  - 古代石等重铸（`GameEvents.CurrencyCrafted`）之后，只要结果还能带树，树就会保留。
- **区域内的熔炉装置**：区域会随机出现「熔炉」房间（`map_crucible_league`），带熔炉装置、裂缝臂、熔岩池、静止冻结的怪物（`crucible_frozen`）、层数合并、突围战斗，完成后结算经验。
- **熔岩矿**：把存下的熔炉经验直接注入可用装备（`GameEvents.CurrencyUse`），包括希内科拉之锁的预见预览。
- **晶簇与泰坦之熔炉**：右键「火成晶簇」/「晶化晶簇」掷出「原初遗迹」/「元初遗迹」，在地图装置里开启普通或终局泰坦之熔炉，打熔炉怪群，并在合成台把两把武器/盾牌的树合成（`C→S 0x0299` → `S→C 0x029a`）。

## 设置

在 `settings.json` 里配置：

- `experienceMultiplier`（默认 `1`）：熔炉完成时获得的武器树经验倍率。
- `geodeDropRate`（默认 `1`）：地图熔炉完成后掉落火成/晶化晶簇的几率倍率。

## 兼容性

需要 LocalExile `0.7.1-beta` 或更高版本（含 `#1718` 带来的通用模组物品钩子：`ItemModsWire`、`ItemExtraMods`、`GrantedPassives`、`CurrencyUse`、`CurrencyCrafted`）。

由于这个模组会新增「熔炉」联赛，安装、启用或禁用它都需要重启 LocalExile 服务端。
