# 弗雷西亚升华

「弗雷西亚遗存」的另类升华职业（3.25），以及弗雷西亚赛季。该赛季使用 Standard 的规则，外加这些职业与
[神像](../idols/)。

它原是 LocalExile 的 Legacy 模块 `PhreciaAscendancies` 与配套赛季 `Phrecia`，代码一致。流放之路 3.29 没有弗雷西亚
职业，所以它们现在住在这里。这些职业所用的引擎（护盾结界、狂暴、回补、链接技能等）仍留在 LocalExile 中，普通职业
与物品同样在用。

## 开启方式

先安装本模组与 [神像](../idols/)，然后重启服务端。弗雷西亚赛季随本模组一起提供（`Leagues/Phrecia/`），并同时列出二者：
缺少神像时该赛季不会加载，其角色会被列出但无法进入游戏。它是赛季模组（`"leagues": "listed"`），只在列出它的赛季中
运行；若要用于其它赛季，在 Waypoint 的「联赛」区对应赛季列表中勾选 **弗雷西亚升华**，或在你 LocalExile 的
`data/league-modules.json` 里加：

```json
{ "Standard": { "add": ["phreciaascendancies"] } }
```

原先列过旧模块（`Legacy/PhreciaAscendancies` 或 `PhreciaAscendancies`）的赛季会自动列出本模组：id 在任何情况下都相同。
弗雷西亚角色会保留其职业与进度：存档记录的是职业族，而非模块。

## 职业

每个职业在其对应开关未被设置时都是关闭的（在 Gateway 启动处设置），并且需要经过校验的 3.29.3b 合并天赋树，本模组
以只读方式检查它、绝不安装：

| 职业 | 开关 |
|---|---|
| 赌徒（Gambler） | `Game_VERIFIED_GAMBLER=1` |
| 古董商（Antiquarian） | `Game_VERIFIED_ANTIQUARIAN=1` |
| 贵族（Aristocrat） | `Game_VERIFIED_ARISTOCRAT=1` |
| 先祖统帅（Ancestral Commander） | `Game_VERIFIED_ANCESTRAL_COMMANDER=1` |
| 圣骑士（Paladin） | `Game_VERIFIED_PALADIN=1` |
| 多神论者（Polytheist） | `Game_VERIFIED_POLYTHEIST=1` |
| 冲浪者（Surfcaster） | `Game_VERIFIED_SURFCASTER=1` |
| 巨兽（Behemoth） | `Game_VERIFIED_BEHEMOTH=1` |
| 低语者（Whisperer） | `Game_VERIFIED_WHISPERER=1` |
| 先驱者（Harbinger） | `Game_VERIFIED_HARBINGER=1` |

其余弗雷西亚职业会在存档之前就被拒绝。各职业的检查清单与限制见 LocalExile 的
[Agents/docs/game/](https://github.com/LocalExile/LocalExile/tree/main/Agents/docs/game)（`ascendancies.md`、
`phrecia-modules.md` 以及每个职业一个文件）。

## LocalExile 版本

需要支持赛季模组的 LocalExile（[LocalExile #1588](https://github.com/LocalExile/LocalExile/pull/1588)）：兼容
LocalExile v0.7.0-beta、v0.7.1-beta，该赛季列出其 Ritual 与 Settlers 模块（1.0.0 版兼容 v0.6.1-beta）。若某个
LocalExile 仍带 Legacy 模块，则该模块运行、本模组等待（日志：「LocalExile has a module of that id」），并使用
LocalExile 自带的弗雷西亚赛季。

`tests/` 保留了它从 LocalExile 带来的测试；这些测试需要 LocalExile 的测试工程，目前在此处尚不能运行。
