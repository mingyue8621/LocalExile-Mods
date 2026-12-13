# 林谷之心

来自流放之路 3.13 的「林谷之心」（3.14 移除了它）：极少数情况下，地图的圣林里没有作物，取而代之的是奥沙比的遭遇战——
林谷中心的一棵灵魂之树。奖励采用奥沙比 3.29 的版本，而非 3.13 的；也没有林谷种子祭坛（血统为 3.29 版本）。

它原是 LocalExile 的 Legacy 模块 `HarvestHeartOfTheGrove`，代码一致。流放之路 3.29 没有「林谷之心」，所以它现在住在这里。
同名的 3.29 舆图天赋，以及经由「圣洁之花」触发的奥沙比，都是 LocalExile 自带内容，不需要本模组。

## 开启方式

它是赛季模组（`"leagues": "listed"`）：只在列出它的赛季中运行，而默认没有任何赛季列出它。安装后，在 Waypoint
的「联赛」区勾选某个赛季列表里的 **林谷之心**，或在你 LocalExile 的 `data/league-modules.json` 里加：

```json
{ "Standard": { "add": ["harvestheartofthegrove"] } }
```

然后重启服务端：服务端在启动时读取各赛季列出的模组。

原先列过旧模块（`Legacy/Content/HarvestHeartOfTheGrove` 或 `HarvestHeartOfTheGrove`）的赛季会自动列出本模组：id 在任何情况下
都相同。下方设置也会随之迁移，从 `data/modules/HarvestHeartOfTheGrove.json` 移到 `data/mods/harvestheartofthegrove.json`，
在首次启动时完成。

| 设置 | 默认 | |
|---|---|---|
| `chancePercent` | 2 | 地图的圣林成为「林谷之心」的百分比概率，在 `map_harvest_chance_for_oshabi_+%` 之前结算（3.13 称其「极为罕见」但未公布概率） |

## LocalExile 版本

需要支持赛季模组的 LocalExile（[LocalExile #1588](https://github.com/LocalExile/LocalExile/pull/1588)）：兼容
LocalExile v0.6.1-beta、v0.7.0-beta、v0.7.1-beta。若某个 LocalExile 仍带 Legacy 模块，则该模块运行、本模组等待
（日志：「LocalExile has a module of that id」）。
