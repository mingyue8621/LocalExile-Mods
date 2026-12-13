# GM 命令

原本是 LocalExile `Commands` 模块的那批开发与测试聊天命令：传送、物品、怪物、角色进度、测试命中、协议探测，以及剧情
驱动的 `/state`。GGG 的服务器一条都没有，所以 LocalExile 只留了 `/oos` 与 `/passives`，而 `/reload` 与 `/lastpackets`
是网关自己的。游戏里 `/commands`（单查一条用 `/com <名字>`）会列出所有命令和用法。

这个模组像模块那样直接用服务端和 Game 模块，并在 `depends` 里写了 `Game`：Game 模块重载它就跟着重载。

| 分组 | 命令 |
|---|---|
| 移动 | `/tp`、`/goto`、`/tour`（配合 `live.ps1 -Walkmaps`）、`/pos` |
| 怪物与 NPC | `/spawn_mob`、`/mobs`、`/despawn`、`/kill`、`/mob_mods`、`/mob_tp`、`/mob_move`、`/mob_walk`、`/entity`、`/anim`、`/ai`、`/statue`、`/npc`、`/npcs`、`/npc_place`、`/npc_face` |
| 物品 | `/item`、`/item_give`（启动器的物品制作器）、`/item_tab`、`/gem`、`/gem_xp`、`/adorned`、`/unique_jewel`、`/radius_jewel`、`/impossible_escape`、`/timeless`、`/voices`、`/cluster_jewel`、`/corrupt`、`/item_mod`、`/item_max`、`/item_mods`、`/roll`、`/base_defence`、`/item_state`、`/rarity`、`/sockets` |
| 角色 | `/set_level`、`/add_xp`、`/gold`、`/add_passive_points`、`/add_refund_points`、`/add_passive`、`/reset_passives`、`/ascendancy`、`/descendancy`、`/ascendancy_points`、`/reset_ascendancy`、`/atlas_points`、`/waypoints`、`/quest_flag`、`/league_flag`、`/trials`、`/quest_preset` |
| 属性 | `/stat`、`/set_stat`、`/set_speed`、`/set_aoe`、`/god`、`/charges`、`/auras`、`/resistances`、`/crit`、`/block`、`/accuracy`、`/defences`、`/suppression` |
| 测试命中 | `/hit`、`/spellhit`、`/blockhit`、`/blind`、`/heal`、`/death_screen`、`/block_luck`、`/suppression_luck` |
| 区域与物件 | `/stash_place`、`/guild_stash_place`、`/stash_add`、`/stash`、`/wp_place`、`/wp_state`、`/transition`、`/map_portal`、`/portal_rotation`、`/cosmetic`、`/hideout_keys`、`/atlas`、`/atlas_tree`、`/lab_layout` |
| 升华试炼调参 | `/trial_spike_hit`、`/trial_spike_step`、`/trial_spike_anim`、`/trial_roomba_damage`、`/trial_saw_damage`、`/trial_dart_poison`、`/trial_lava` |
| 协议 | `/raw`、`/ui` |
| 剧情驱动 | `/state`、`/kill`、`/quest_preset`（LocalExile 的 `scripts/dev/campaign/`） |

**实体演练。** `/entity [id] <动作>` 对任意怪物执行一件事。`skills` 按客户端显示的 GrantedEffects Id 列出该施法者自己的
技能，`skill <名字>` 只播其中一条的动画片段（服务端不结算命中），`skill 0x1a2b` 直接发原始 0x1ab 片段，`kill` 走正常死亡
路径杀掉它（经验、掉落与任务进度，首领跳过一个阶段），`life <百分比>` 移动它的生命，`anim <序号> [速度]` 播一个动画，
`list` 按从近到远显示周围有什么。不给 id 就用最近的活怪，回复里会点名；id（十六进制）可以放在动作前面也可以跟在后面。
先 `/ai off` 可以让脚本战斗不要自己打下去。

**不支持的类型。** `/npc <名字或行号> [角度]` 只列出服务端写不进的组件，并单独报告缺失的 NPC 或状态机数据。
`/npc`、`/npc_place` 与 `/npc_face` 请用有限的角度。

1.8.2 起，`/item` 与 `/gem` 会解释某种类型为什么造不出来，并且不动背包。
能量之刃需要一件原物，所以这些命令在 LocalExile v0.7.3-beta 及更早的版本上也会拒绝单独造一把刃。

**满 roll。** `/item <名字> max` 给出一件 roll 到极致的物品（`/item Mageblood max`、`/item Vaal Regalia rare max`），
`/item_max` 对鼠标上的物品做同样的事。每一条固定词缀与明文词缀的数值都在它的区间顶端（传奇有自己区间的就用它自己的），
护甲还会拿到最高底子防御 roll。魔法或稀有物品上，每条词缀还会变成物品等级允许的最好阶位；至于它有哪些词缀，仍然是
roll 出来的。`/item` 造出的物品是角色当前等级：低等级角色想要最好阶位，就先拿着它，`/roll rare 86`，再 `/item_max`。
需要选定东西的数值会保留（无时珠宝的种子、禁断之帽的辅助宝石）。「最好的值」就是数字最大的那个；对越少越好的东西
则是数字最小的：承受伤害、消耗、药剂充能消耗、需求、角色身上的异常与诅咒。这由属性名判断；其他值就用
`/item_mod set <词缀> <数值>`。

**星团珠宝。** `/cluster_jewel <small|medium|large> [天赋点数] [孔数] [主题] [词缀 ...]` 用服务端自己的生成器造一颗，
所以它就是游戏会做出来的那颗：`/cluster_jewel large 8 2 fire_damage AfflictionNotablePrismaticHeart__`。主题决定小天赋
给什么，用带下划线的名字（`fire_damage`、`flask_duration`、`life`）；写错了会列出这个尺寸可选的主题。不写就随机取该尺寸
的一个，跟 `/item Large Cluster Jewel` 一样；写 `none` 造一颗没有主题的，它的小天赋客户端会画成「虚无」。每个 `词缀`
都是一条词缀的 Mods Id：一个显著天赋，或者一条「同时给予」的。

**属性命令。** `/set_stat <属性> <数值>`、`/set_speed <百分比>` 与 `/set_aoe <百分比>` 会把数值当成一个增益加到区域内
角色身上（没有图标；角色面板里能看到该项属性）：其他来源照旧计入，换区域后这个增益就没了。`off` 把它撤掉。

**无敌模式。** `/god` 切换。`/god on` 与 `/god immune` 提升属性并打开服务端的伤害免疫。`/god stats` 只保留属性提升。
`/god off` 两个都撤。技能消耗仍然生效。在 LocalExile 到 v0.7.3-beta 为止，某些效果仍可能造成伤害，包括处决、地图命中
词缀与精华吸取。含 [LocalExile#2113](https://github.com/LocalExile/LocalExile/pull/2113) 的构建会挡住那些路径。
这个模式会跟着角色跨区域与重登，只要模组还加载着。禁用或重载模组（包括重载 Game 模块）会结束它。从 1.8.3 或更早
升级时，重启一次网关，把旧模组按名字存下的无敌模式清掉。

LocalExile 自己的开发脚本（剧情驱动、等级生成器的巡游循环、`client_control.py`）以及启动器的物品制作器都会发这些命令：
要让它们能用，就装这个模组。

`/item_tab` 填充（带孔、药剂与宝石页）在发布改动前会先刷新没加载的背包，包括留在客户端缓存里的页。已有物品会保留；
数量只加一次。

**仓库页。** `/stash_add <类型> [数量]` 加 1–10 页。每个仓库默认上限是 40 个可见页（`Game_STASH_TAB_CAP` 可以改）。
用 StashType 的行号，或下面这些名字。

- `normal`、`premium`、`quad`、`currency`、`essence`、`fragment`、`divination`、`delve`、`blight`、`ultimatum`、
  `delirium`、`flask` 与 `gem` 进个人仓库。要重进区域或重登才看得到。
- `merchant` 给商人商店加公开页。重新打开商店才看得到。独狼模式没有商店。
- `map`、`unique` 与 `breach` 一次补一页缺失的页。地图页是立刻创建的。
  用新的传奇或裂隙页之前先重启 LocalExile，让服务端能加载它的隐藏页。
  裂隙需要服务端和仓库里有之前那一页留下的 Wombgift 页。到 v0.7.3-beta 为止的发布版只有占位页，加不出可用的裂隙页。

别名包括 `trade`、`frag`、`fragments`、`div`、`divcard`、`cards`、`essences`、`flasks`、`gems`、`maps` 与 `uniques`。

**缺参数。** 缺少必需参数的命令会回自己的用法，而不是硬跑。从 1.8.5 起，光打 `/goto` 不会再让角色进异界的无名占位区域
（那会让客户端崩掉），光打 `/hideout_keys` 也不会再清掉藏身处钥匙。

适用：1.8.5 支持 LocalExile v0.6.1-beta、v0.7.0-beta、v0.7.1-beta、v0.7.2-beta 与 v0.7.3-beta。
1.7.2 适用 LocalExile v0.6.1-beta、v0.7.0-beta 与 v0.7.1-beta（满 roll 会保留禁断之焰/禁断之肉的显著天赋）。1.7.0 需要
LocalExile v0.6.1-beta（`/entity` 用 `MonsterActions`，LocalExile/LocalExile#1354）。1.6.1 需要 LocalExile v0.6.1-beta
（`AscendancyFamilies`，LocalExile/LocalExile#1578）。1.6.0 需要 LocalExile v0.6.0-beta（`Player`、`GameArea`、
`AreaStatBuffs`，LocalExile/LocalExile#1040）。
1.5.0、1.4.1 与 1.4.0 需要 LocalExile v0.5.2-beta（从 1.4.1 起 `/god` 与 `/set_aoe` 会通过 `RelightRighteousFire` 重新点燃
正在燃烧的正义之火，LocalExile/LocalExile#1070；`/cluster_jewel` 用它带的 `ClusterJewels`，LocalExile/LocalExile#948）。
1.3.0 需要 LocalExile v0.5.1-beta（`/stash_add` 用 LocalExile/LocalExile#891，而且服务端的怪物调用变了）。1.1.3 适用
v0.4.3-beta 与 v0.5.0-beta，不适用 v0.5.1-beta：在那里它的 `/spawn_mob` 会失败并断开连接。1.1.2 适用 v0.4.3-beta，那是第一个
带它读的客户端表 API 的版本（LocalExile/LocalExile#862）。从 v0.4.0-beta 起模组能够到模块的能力
（LocalExile/LocalExile#815）；v0.3.0-beta 及更早不行。
