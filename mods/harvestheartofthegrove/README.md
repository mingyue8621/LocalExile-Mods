# 林谷之心

来自流放之路 3.13 的「林谷之心」（3.14 移除了它）：极少数情况下，一张地图的圣林里没有作物，取而代之的是 Oshabi 的遭遇——圣林中央长出一棵灵魂之树。奖励取 3.29 的 Oshabi 奖励而不是 3.13 的，也没有「林种祭坛」（血脉沿用 3.29）。

它原本是 LocalExile 的 Legacy 模块 `HarvestHeartOfTheGrove`，代码完全相同。流放之路 3.29 没有林谷之心，所以搬到这里。3.29 图鉴里同名的天赋点、以及通过「神圣之花」的 Oshabi 都在 LocalExile 本体里，不需要这个模组。

## 开启方式

这是联赛模组（`"leagues": "listed"`）：只在列出它的联赛里运行，而默认没有任何联赛列出它。装好后，在启动器的「联赛」页里勾上 **林谷之心**，或在自己的 LocalExile 里改 `data/league-modules.json`：

```json
{ "Standard": { "add": ["harvestheartofthegrove"] } }
```

然后重启服务器：服务器启动时才读取「哪些联赛列出了这个模组」。

列出旧模块（`Legacy/Content/HarvestHeartOfTheGrove` 或 `HarvestHeartOfTheGrove`）的联赛会自动列出这个模组：两者的 id 一样。下面的设置也随之迁移，首次启动时从 `data/modules/HarvestHeartOfTheGrove.json` 搬到 `data/mods/harvestheartofthegrove.json`。

| 设置 | 默认 | 说明 |
|---|---|---|
| `chancePercent` | 2 | 地图的圣林变成「林谷之心」的百分比概率（0–100），在 `map_harvest_chance_for_oshabi_+%` 之前判定（3.13 只说「极罕见」，没公布数值） |

按随包设置，无效或越界的覆盖值一律回落到 2%。改动只影响新生成的圣林；已经 roll 过的圣林在模组重载后保持原结果。

## LocalExile 版本

需要带联赛模组的 LocalExile（[LocalExile #1588](https://github.com/LocalExile/LocalExile/pull/1588)）：支持 v0.6.1-beta、v0.7.0-beta、v0.7.1-beta、v0.7.2-beta、v0.7.3-beta，也面向 v0.8.0-beta。若 LocalExile 里还带这个 Legacy 模块，就跑那个模块、本模组等待（日志 `LocalExile has a module of that id`）。
