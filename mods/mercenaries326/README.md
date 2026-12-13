# 3.26 佣兵

把流放之路 3.26 的「塔萨斯的佣兵」带给所有职业与升华，从 1 级起即可使用：

- **全职业永久佣兵：** 给每个角色授予 `can_have_active_mercenary_follower` 以及全部 7 条 `mercenary_can_use_unique_*`
  属性（戒指、项链、腰带、头盔、鞋子、手套、武器/盾牌/箭袋）。
- **传奇胸甲：** 允许永久佣兵装备传奇胸甲（默认开启，可在 `settings.json` 中配置）。
- **可选的全区生成：** 开启后，在角色抵达泥沼平原之后，于每个剧情战斗区域以及每张可容纳佣兵的地图生成佣兵遭遇
  （绝不出现在暮光海滩，也不会在抵达泥沼平原前出现在海岸/潮汐岛），强度按玩家等级缩放。Boss 场地、禁佣兵的地图
  与无情模式剧情不会生成。
- **光耀者加成，默认开启：** 每个角色从 1 级起即获得光耀者升华的加成，除非你关掉；各项可单独关闭。可独立开关：
  「高贵血脉」的 `-30%` 伤害惩罚（默认关闭，以对齐 3.26 原版）、「效忠誓约」、「金色荣耀」、「忠诚护卫」、
  「授勋骑士」、「传说武器」的每件传奇 `+8%` 更多伤害，以及全部 7 个光耀者小天赋（在光耀者角色身上不会重复叠加）。

## 可选的 LECE（原 NativeMods）客户端插件

这是一个**双端模组**（`nativeClient.required = false`）：

- **配合 LECE 1.2.3 或更高版本（`Client/` -> `mercenaries326.Client.dll`）：** 为所有职业解锁
  `EncounterMercenaryLoadout` 中原生的**雇佣**按钮，并在 `MercenaryLoadout` 中启用**传奇胸甲**的原生拖放 / Ctrl+点击
  装备。本服务端模组启用时插件自动生效；停用或卸载后立即恢复 3.29 客户端的原厂行为。
- **不装 LECE（原版客户端）：** 服务端机制全部开箱可用，两个客户端 UI 门禁由 `/merc326 hire` 与 `/merc326 equip`
  聊天命令兜底。

## 聊天命令

| 命令 | 作用 |
|---|---|
| `/merc326` 或 `/merc326 status` | 显示当前设置以及 LECE 客户端插件是否已连接 |
| `/merc326 hire [join\|reserve]` | 原版客户端兜底：对当前区域开放的佣兵遭遇发起永久雇佣决斗（默认 `join`，也可 `reserve`） |
| `/merc326 equip [1-3]` | 原版客户端兜底：把光标上或背包中已鉴定的传奇胸甲装备到已邀请（或指定 1–3 号位）的永久佣兵身上 |

## 设置

可在 Waypoint 或 `data/mods/mercenaries326.json` 中修改：

| 设置 | 默认 | 说明 |
|---|---|---|
| `allowUniqueBodyArmour` | `true` | 允许永久佣兵装备传奇胸甲 |
| `spawnInAllZones` | `false` | 抵达泥沼平原后，在每个剧情战斗区域与每张可容纳佣兵的地图生成佣兵，强度按玩家等级缩放 |
| `enableNobleBloodDamagePenalty` | `false` | 施加光耀者「高贵血脉」的 `-30%` 更少佣兵与召唤物伤害惩罚 |
| `enableOathOfFealty` | `true` | 链接技能消耗降低 50%、附着时间无限，且你链接的永久佣兵死亡时你不会死亡 |
| `enableGoldenGlory` | `true` | 加成型光照范围词缀作用于你永久佣兵的链接技能增益效果 |
| `enableLoyalBodyguard` | `true` | 受到的击中伤害先由最近的永久佣兵承担 20%（当其生命更高时）；伤害的 40% 回复为生命（当其生命更低时） |
| `enableBestowedKnighthood` | `true` | 永久佣兵的非诅咒光环效果 +50%，且击中时有 100% 概率嘲讽 |
| `enableLegendaryArmsDamageBonus` | `true` | 每件已装备传奇物品使佣兵与召唤物伤害 +8% 更多 |
| `enableLuminarySmallNodes` | `true` | 授予全部 7 个光耀者小天赋（+30% 佣兵与召唤物生命、+45% 佣兵与召唤物伤害、+20% 链接施法速度、+35% 光照范围） |

保存任一设置，或执行 `/mod_reload mercenaries326`，都会重载模组，这可能把你当前生效的佣兵送回待命池：回城重新邀请即可。
在下次切换区域之前，`/merc326 status` 会把 LECE 显示为原版客户端；插件本身仍在正常工作。

## 兼容性

1.1.1 版需要包含 [#1968](https://github.com/LocalExile/LocalExile/pull/1968) 的 LocalExile 构建。
LocalExile 0.7.4-beta 及更早版本缺少目标区域字段，测试请使用带该改动的主干构建。遭遇判定使用目标区域，即使玩家是从
藏身处开启地图也是如此。
