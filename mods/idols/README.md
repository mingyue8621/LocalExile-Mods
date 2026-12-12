# 神像

先祖菲西亚的神像（3.25）：带地图词缀的物品，只要躺在神像仓里，就会作用于你打开的每一张地图，而且不会被消耗。
地图里的怪物会掉，41 件传奇神像同样会掉，浮士德也会赌出来。

- **装了可选的 LECE 客户端半身（`idols.Client.dll`）：** 解锁完整的 **32 格菲西亚神像棋盘**（6×6 网格，四个角锁住），
  自动存在 `characters.db` 的 `MapRelics1`（背包行 89）里。真神像会在背包与 32 格棋盘之间原子搬动，悬浮提示显示它们真实的
  词缀，另有一个按钮可以从原版 4×5 侧栏一键迁移过来。
- **原版 3.29.3 客户端（自动回退）：** 3.29.3 客户端有神像的数据但没有神像面板，所以原版客户端继续用舆图界面左侧
  地图仪的储存格（`MapDeviceStorage1`，行 62，4×5 = 20 格）。词缀与 `UniqueMapRelicLimits` 会同时作用于**行 62 与行 89**。

它原本是 LocalExile 的 Legacy 模块 `Idols`。流放之路 3.29 没有神像，所以现在住在这里。详细行为与客户端显示见 LocalExile 的
[Agents/docs/game/idols.md](https://github.com/LocalExile/LocalExile/blob/main/Agents/docs/game/idols.md)。

## 怎么开启

它是联赛模组（`"leagues": "listed"`）：只在列出它的联赛里运行。模组
[phreciaascendancies](../phreciaascendancies/) 的菲西亚联赛列了它；玩菲西亚就把两个都装上。换别的联赛，可以在 Waypoint 的
联赛页面里给它勾上**神像**，或者在自己的 LocalExile 的 `data/league-modules.json` 里加：

```json
{ "Standard": { "add": ["idols"] } }
```

然后重启服务端：它是在启动时读「哪些联赛列了某个模组」的。

原本列了旧模块（`Legacy/Idols` 或 `Idols`）的联赛会自动列上这个模组：id 是一样的。下面的设置也会跟着搬，
第一次启动时从 `data/modules/Idols.json` 移到 `data/mods/idols.json`。

| 设置 | 默认 | 说明 |
|---|---|---|
| `enableAtlasTree` | 关 | 关着时跟先祖菲西亚一样：神像替代舆图天赋树，客户端会把它藏起来；开着则天赋树照常可用 |
| `dropRate` | 1 | 地图怪物掉神像的频率倍数；填 0 就完全不掉 |

## 指令与操作

| 指令 / 快捷键 | 作用 |
|---|---|
| `/idols` | 连上 LECE 时打开 32 格菲西亚神像棋盘；原版客户端则打印已放置的神像数量与当前生效的地图词缀汇总 |
| `/idols status` | 打印 32 格棋盘（行 89）与 4×5 侧栏（行 62）各自的放置数量、生效地图词缀汇总，以及 LECE 连接状态 |
| `/idols migrate` | 把神像从原版 4×5 舆图侧栏（行 62）搬进 32 格神像棋盘的合法空位（行 89） |
| `/idols unmigrate` | 把神像从 32 格棋盘（行 89）搬回 4×5 舆图侧栏（行 62），能放几个放几个 |
| `Alt+I` / 悬浮窗**神像棋盘**按钮 | 开关 32 格菲西亚神像棋盘（只在 `idols` 生效的联赛里显示） |

## 传奇神像

`sql/updates/world/` 会把 41 件传奇神像加进世界库，并标记成不会作为普通传奇掉落：只有本模组会掉它们。这个文件是
LocalExile 自己的，原样搬过来了。已经有它的库不会再跑一遍：更新器按文件内容识别，只改名它的记录。

传奇神像的上限（`UniqueMapRelicLimits`）按行 62 与行 89 合并计算。

## LocalExile 版本

需要一个支持联赛模组的 LocalExile（[LocalExile #1588](https://github.com/LocalExile/LocalExile/pull/1588)）：适用
LocalExile v0.7.0-beta 与 v0.7.1-beta（1.0.0 版是 v0.6.1-beta）。可选的 LECE 客户端半身要求
`LocalExile.Client.Sdk` `>=1.2.3 <2.0.0`（3.29.3c / 3.29.3d）。只要 LocalExile 里还有那个 Legacy 模块，就是那个模块在跑，
本模组会等着（提示「LocalExile has a module of that id」）。

`tests/` 是它从 LocalExile 带过来的测试；需要 LocalExile 的测试工程，在这里还跑不起来。
