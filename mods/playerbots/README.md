# 玩家机器人

由服务端驱动的角色，让一个服看起来有人在玩：机器人会随着时间被创建、自己跑剧情、去玩家所在的城镇、能加入玩家的
队伍并肩作战，然后再离开。Path of Exile 本来没有这种东西，所以它是个模组。

它原来就是 LocalExile 的 Custom 模块 `PlayerBots`，代码是同一份；现在它存的东西放在 `data/mods/playerbots/`。

## 怎么打开

它是「按联赛启用」的模组（`"leagues": "listed"`）：只在列出了它的联赛里运行，而默认没有联赛列出它。装好之后，在
启动器的「联赛」区给某个联赛勾上 **Player bots**，或者在你自己 LocalExile 的 `data/league-modules.json` 里加：

```json
{ "Standard": { "add": ["playerbots"] } }
```

然后重启服务端：服务端只在启动时读「哪个联赛列出了哪个模组」。

如果某个联赛列的是旧模块（`Custom/PlayerBots` 或 `PlayerBots`），它列的就是这个模组：两种情况 id 一样。第一次启动时，
它的设置会从 `data/modules/PlayerBots.json` 搬到 `data/mods/playerbots.json`，机器人的状态会从
`Modules/Custom/PlayerBots/state/bots.json` 拷到 `data/mods/playerbots/bots.json`，所以机器人还是从原来那儿继续。

## 命令

- `/botinvite <机器人名字>`：把你看得见的一个机器人邀请进队伍（队伍面板的邀请框也行）。
- `/botleave`：跟着你的机器人离开，回去做自己的任务。

## 设置

| 设置 | 默认 | |
|---|---|---|
| `maxBots` | 100 | 全服最多多少个机器人 |
| `townBotsMode` | auto | `auto`（按 `maxBots` 成比例分配）、`custom`（用 `townBots`），或 `organic`（只按生命周期，不补充） |
| `townBots` | 2 到 5 | `custom` 模式下每个城镇的访客数（可调低也可提高，最多 25 且不超过 `maxBots`） |
| `persistenceMode` | cycling | `cycling`（终章后退场）或 `persistent`（1–100 级世界、终局卡鲁海岸、SQLite 恢复、不跨章节瞬移） |
| `firstSpawnSeconds` | 60 | 网关启动后多久创建第一个机器人 |
| `spawnIntervalSeconds` | 60 | 数量还没到上限时，多久新建一个 |
| `league` | Standard | 机器人角色所在的联赛 |
| `questMinutes` | 2 到 6 | 一个任务在你看不见的地方要花多久 |
| `townActivities` | 2 到 4 | 一次进城访问会去几个地方 |
| `idleSeconds` | 8 到 75 | 机器人在城镇每个地方站多久 |
| `deathChancePerQuest` | 0.15 | 死一次就让机器人重试这个任务 |
| `statusSeconds` | 10 | 多久重写一次状态文件与状态 |

## 机器人是什么

- **存盘数据库里的一个账号和一个角色**：账号 `<名字>_bot`，一个随机俄文或英文角色名，一个随机职业。进度（等级、最后
  所在城镇）写进角色记录。
- **城镇与队伍里看得见的一具身体。** 只要有玩家在城镇，访客机器人就会以真正的服务端驱动玩家身份出现在那里
  （LocalExile 的 `Program.DriveByServer`），穿着自己的装备摆城镇站姿，在仓库与 NPC 之间走动，离开时干净地消失。
  把一个城镇机器人邀进队伍，这具活的身体就直接变成队伍跟随者，走普通的战斗管线；离队或被踢，它会先走到最近的出口
  再消失。
- **装备**：游戏数据里真实的底子，按职业与等级选（武器按职业，护甲按职业属性，一条腰带）。进队的机器人还会带上连好的
  天赋与互相匹配的相连宝石。
- **路线**：`story-main.md`（主线，52 个任务）与 `story-side.md`（支线，30 个），一章一章来，主线优先；顺序用的是
  LocalExile 剧情驱动的那套（`scripts/dev/campaign/order.py`）。任务在你看不见的地方按 `questMinutes` 模拟；区域、击杀、
  死亡与换装都会记日志。
- **进城**：做完一个任务，可能是一次快访（从自己的传送门出来、交给 NPC、再走传送门离开），也可能是一次停留
  （在仓库与公会仓库附近，做几件事）。`auto` 或 `custom` 模式下，有玩家在的城镇会补到配置的数量（`persistent` 模式下
  只在 `maxBots` 还有空位、或者那个章节的机器人正在跑任务时才补：机器人从不换章节，所以它们全到了终局之后别的城镇
  就是空的）；`organic` 模式下，城镇完全随机器人自己的任务与地图循环自然起落。
- **结束**：`cycling` 模式（默认）下，做完全部 82 个任务就删掉角色与账号，好让新机器人接上。`persistent` 模式下，
  角色保留账号，从卡鲁海岸进入终局刷图一路到 100 级，从不跨章节瞬移，升级时保留主背包与经验，`bots.json` 丢了还能
  从 SQLite 自动恢复。

重启会让每个机器人从它原来那儿继续。机器人账号用一段标记代替密码哈希（`PlayerBots:`，真实的哈希里不会有这个）；
`cycling` 模式下，带标记但状态文件里没有的账号会被删掉，别的账号不管叫什么都不会删。请把
`data/mods/playerbots/bots.json` 和存档一起保管：没有它，`cycling` 模式下次启动就会把机器人删掉。从 `persistent`
改回 `cycling` 时，每个机器人的等级会被挪进它所在城镇的区间。读不出来的 `bots.json` 会原样留着，模组不启动。

## 文件

| 路径 | 是什么 |
|---|---|
| `data/mods/playerbots/logs/bots-<日期>.log` | 每个事件一行：`日期 时间 \| 账号 \| 角色 \| 做了什么`（错误也记） |
| `data/mods/playerbots/logs/status.txt` | 每个机器人、它的等级、章节与当前在做什么，每 `statusSeconds` 重写一次 |
| `data/mods/playerbots/bots.json` | 机器人重启用的状态 |

`tests/` 里是本地 Exile 带过来的机器人测试；它们需要 LocalExile 的测试工程，目前在这里还跑不起来。

## 还没做的

队伍战斗走普通玩家管线；屏幕外的任务、掉落与制作仍然是模拟的。交易、聊天，以及更高级的战术或升华加点还没做。

## LocalExile 版本

玩家机器人 1.3.1 支持 LocalExile v0.7.0-beta 到 v0.7.3-beta。在 v0.6.1-beta 上用 1.3.0。如果某个 LocalExile 还带着
Custom 模块，那个模块会跑，这个模组会等着（「LocalExile has a module of that id」）。
