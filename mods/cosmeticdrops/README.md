# 外观掉落

> **兼容性：** LocalExile `0.7.2-beta` 以上（用 `GameEvents.OwnedCosmetics`、`OwnedHideouts`、`Drops` 与 `ChestDrops`；
> 完全不需要改客户端）

把 PoE 的 **6,520 件微交易与 93 个藏身处**变成可以定点刷的成长解锁：直接靠击杀怪物与开保险箱挣出来。

## 怎么运作

- **一开始全是锁着的：** 账号初始只有原版免费的藏身处摆设、藏身处 NPC/台子、剧情藏身处，以及隐形增益/药剂效果。
  没用到、没编进目录的 `[DNT]` 外观仍然是锁着的。关掉模组会把一切还回来（你穿着的选择仍然保存着）。
- **定点刷取（`target` / `hybrid`）：** 每件外观与藏身处都属于一个主题来源 —— 巅峰首领（希鲁斯、塑界者、长老、玛文、
  灼焰使者、吞噬者、阿兹里、奇塔弗）、联赛怪物（迷乱、军团、裂隙、丰收、夺宝……）、保险箱，或者 15 种地图地形组之一
  （整套护甲会待在一起）。在那些地方杀怪，就能在游戏里当场解锁该来源里你还没有的外观。
- **随机解锁（`box` / `hybrid`）：** 击杀与保险箱还会 roll 一个概率，随机解锁任意一件你还没有的外观或藏身处，
  按商店价格加权（越稀有、越贵的掉得越少）。
- **每次解锁的份数可配：** 默认给轻量的份数（每次解锁 1 份，宠物/武器效果 2 份，隐形效果 5 份，藏身处装饰每次掉 1–5 个
  最多叠到 127；都可以在设置里调到 127）。
- **按账号保存：** 存在 `data/mods/cosmeticdrops/saves/<账号>.json`。

## 命令（`/cosmetics`）

| 命令 | 说明 |
| --- | --- |
| `/cosmetics` | 显示你解锁了多少外观与藏身处 |
| `/cosmetics where <名字>` | 查某件外观或藏身处从哪个首领、联赛或地图地形组掉 |
| `/cosmetics sources` | 列出所有掉落来源及各自的外观数 |
| `/cosmetics source <id>` | 显示某个来源里已解锁与还缺的外观 |
| `/cosmetics missing [来源]` | 显示当前地图地形组（或指定来源）里你还缺什么 |
| `/cosmetics owned [过滤]` | 搜索你已经解锁的外观 |
| `/cosmetics give <名字\|all>` | *（测试）* 按名字解锁一件外观/藏身处，或全部（别名 `/cosmetics unlock`） |
| `/cosmetics roll [n]` | *（测试）* 做 `n` 次按价格加权的随机外观解锁，1–20（别名 `/cosmetics cache [n]`） |
| `/cosmetics lock <名字\|all>` | *（测试）* 重新锁上一件外观/藏身处（或全部） |

## 设置

所有模式（`hybrid`、`target`、`box`）、掉落概率、按来源的倍数、自定义来源挪动、份数、提示开关，都能在启动器的模组面板
（`settings.json`）里配。

## 官方 LocalExile 版里没有 / 被停用的功能

相比 EX-citing 构建版，需要自定义 ContentPatch 或只在 EX-citing 里才有的东西，在这个官方 LocalExile 发布版里
**被停用 / 没有包含**：

- **实物封印外观与外观缓存掉落物**（`target.sealedItem`、`target.sealedNote`、`/cosmetics sealed <名字>`、自定义物品图标/ContentPatch）
  —— *已停用 / 未包含（外观改为在击杀或开箱时直接解锁；`/cosmetics roll [n]` 代替了缓存掉落）*
- **挑战奖励图与挑战完成横幅**（`content/cosmeticnotices.json`、`notices.rewardToast`、`notices.banner`）
  —— *已停用 / 未包含（改用聊天栏 + 游戏自带的新外观提示）*
- **QoL 浮层弹窗与自定义解锁音效**（`unlock.wav`、`notices.overlay`、`notices.sound`）—— *已停用 / 未包含*
- **身体光环集成** —— *未包含（只在 EX-citing 构建版）*
- **更轻的默认份数：** 每件解锁外观默认 `1` 份（宠物/武器效果 `2` 份，隐形效果 `5` 份，藏身处装饰每次掉 `1–5` 个最多叠到
  `127`，不可堆叠外观 `1` 份），而不是 EX-citing 上的 `2` / `100`；都可以在设置里调到 `127`。
