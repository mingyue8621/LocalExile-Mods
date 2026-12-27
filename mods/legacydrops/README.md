# 旧版掉落（Legacy Drops）

LocalExile 的可选模组：让游戏默认掉落保持 3.29 原样，同时把按所有者设定的旧版与自定义掉落规则改为按需启用。它只改变运行时的注册与事件，因此停用或重载模组会移除所有规则，不会在世界数据库里留下任何记录。

1.0.4 需要 LocalExile 0.11.0-beta（使用 LocalExile PR #2697 新增的带随机数生成器的 `DropRoll.AddTransform` 重载）。模组使用击杀对应的随机序列决定增加哪些首领额外掉落；掉落预览使用自己的随机序列。

## 规则

- **退环境 / 旧版首领传奇：** 超级阿兹里的阿兹里之镜（Uber Atziri，2% 概率，映射方式与阿兹里的倒影相同），以及 2026-12-19 传奇审计中退环境/已禁用掉落的那些首领分配（Ancient Waystones、Blood Sacrifice、Brittle Barrier、Combustibles、Corrupted Energy、From Dust、Hair Trigger、Hungry Abyss、Martial Artistry、Mutated Growth、Sacrificial Harvest、Spirited Response、Unstable Payload、Vaal Sentencing、Weight of Sin、Endless Misery、Bisco's Collar、Broadstroke、El'Abin's Visage、Spine of the First Claimant、The Ascetic、The Geomantic Gyre、The Peregrine、The Redblade、Hotfooted、Bloodboil、Iron Heart、Worldcarver）。
- **内容替代：** 深层（Delve）的 Primordial Might、Primordial Harmony 与 Primordial Eminence 改由水晶之王奥尔（Aul, the Crystal King）掉落（不模拟深层城市宝箱）；蜃景的复原硬币传奇改由法鲁丁指挥官里丹（Ridan）掉落（Fleshrender、Skysunder），以及哭泣之黑的萨蕾什（Saresh, of the Weeping Black）掉落（Solerai's Radiance、Khatal's Weeping、Khatal's Geyser、The Bane of Hope、The Flame of Hope、The Desecrated Chalice、The Sacred Chalice）。
- **航运特别掉落：** 20 级及以上完成恩加卡努（Ngakanu）、特奥努伊（Te Onui）与莫蒂阿罗（Moti Aro）的港口配额时，获得「荣誉联盟」（Honoured Alliance）与「战士的故事」（Warrior's Tale）；53 级及以上的卡尔古尔航运获得「塞尔的名作」（Serle's Masterwork）。
- **枯萎宝箱：** 腐烂军团（Rotting Legion）只会从枯萎地图或被枯萎腐化地图里的奖励宝箱掉落（普通地图不会）。
- **品质通货权重：** 怪物击杀时，护甲片与磨刀石的通货掉落权重减半。

## 启用

在 Waypoint 里启用，或使用 `/mod_enable legacydrops`（用 `/mod_disable legacydrops` 回到原版状态）。无需重启；停用模组时规则注册会被释放。
