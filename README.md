# Important Notice
LocalExile is not an official Grinding Gear Games product, and it is not affiliated with or endorsed by Path of Exile or
Grinding Gear Games. LocalExile does not in any case sponsor nor support illegal public servers. If you use this project
to run an illegal public server and not for testing and learning it is your own personal choice.

This project is for fun and education only. It is intended for local gameplay with no internet, much like MMO solutions
(TrinityCore, AzerothCore, MaNGOS).

[Join Discord](https://discord.gg/pd2Fd5M6Hd)

# LocalExile-Mods
Official mods for [LocalExile](https://github.com/LocalExile/LocalExile), the local server for the Path of Exile
**3.29.3c** and **3.29.3d** clients. Every mod here is maintained with the project; pull requests that fix or improve
existing official mods are welcome.

**Building a new mod?** Host it in **your own public GitHub repository** and list it automatically in
[Waypoint](https://github.com/LocalExile/Waypoint) through LocalExile's mod discovery
([LocalExile/Archives](https://github.com/LocalExile/Archives)) — no pull request to this repository is needed.

A mod is a folder with a `mod.json` and either C# scripts (`.cs` files), which the LocalExile Gateway compiles when it
loads them, or a C# project, whose built `.dll` is published in the mod's releases (with an optional
[LocalExile Client Extender (LECE)](https://github.com/LocalExile/LocalExile-ClientExtender) client component). Most mods
run in every league; one that is a league's own content runs only in the leagues that list it, and may bring that league
with it.

## Publish your own mod

Keep new mods in your own public GitHub repository so you stay in full control of your code, releases, and updates.
LocalExile's mod discovery automatically indexes eligible repositories and lists them in Waypoint's **Browse** panel:

1. **Create a fresh public GitHub repository** (not a fork — discovery skips ordinary forks). Start from one of the
   starter downloads below for a single server mod, or follow the
   [Archives author guide](https://github.com/LocalExile/Archives/blob/main/catalogue/AUTHORS.md) for a custom single-mod
   (`mod.json`) or multi-mod collection (`mods.json`) layout. Discovery supports both server mods and dual-side
   [LECE](https://github.com/LocalExile/LocalExile-ClientExtender) mods (standalone client plugins and `RawAccess` stay
   outside community discovery).
2. **Build and test locally** against LocalExile (see the
   [mod guide](https://github.com/LocalExile/LocalExile/blob/main/Agents/docs/dev/modding.md)).
3. **Publish a stable GitHub release** tagged `<id>-v<version>` with `<id>-<version>.zip` attached (not a draft or
   prerelease). GitHub supplies the SHA-256 digest automatically; if needed, attach `<id>-<version>.zip.sha256`.
4. **Add the GitHub topic `localexile-mod`** under your repository's **About** settings.
   [LocalExile/Archives](https://github.com/LocalExile/Archives) scans tagged repositories automatically (about once an
   hour) and lists passing releases in Waypoint under **All mods** and **Community mods**. Remove the topic at any time
   to opt out.

### Optional starter downloads

Choose a starter for a single server mod, extract it, and open `START-HERE.txt`. Each includes a working example and a
GitHub workflow that checks your package and drafts releases:

| Starter | Best for |
| --- | --- |
| [Download Script Mod](https://github.com/LocalExile/LocalExile-Mods/releases/download/mod-starters/script-mod.zip) | Loose C# scripts compiled by the Gateway |
| [Download Server Mod](https://github.com/LocalExile/LocalExile-Mods/releases/download/mod-starters/server-mod.zip) | A compiled C# project that ships a DLL |

[Starter getting started](templates/README.md) · [Archives author guide](https://github.com/LocalExile/Archives/blob/main/catalogue/AUTHORS.md) · [SHA-256 checksums](https://github.com/LocalExile/LocalExile-Mods/releases/download/mod-starters/SHA256SUMS.txt)

If your LECE client DLL generates effects at runtime, see
[how to declare runtime assets](https://github.com/LocalExile/LocalExile-ClientExtender/blob/main/docs/guides/content-and-assets.md#effects-generated-by-a-client-dll)
in your mod's `nativeClient` block.

## To install a mod
Use **[Waypoint](https://github.com/LocalExile/Waypoint)**, LocalExile's launcher. Its **Browse** panel lists both
official mods from this repository and community mods discovered through
[LocalExile/Archives](https://github.com/LocalExile/Archives), and installs one with a click. Its **Mods** panel turns
them on and off and edits their settings. You can also add another repository by URL in Browse or install a mod folder
from your disk.

By hand, without Waypoint:
1. Put the mod's folder into the `Mods/Binaries/` folder of your LocalExile (the extracted release, or a checkout), so it
   becomes `Mods/Binaries/<id>/`. For a script mod that is `mods/<id>/` from this repository; for a project mod, the
   contents of its release zip.
2. Start the game as usual with `LocalExile.exe` (or `live.ps1` in a checkout). A Gateway that is already running loads the
   mod by itself within a second; a mod that brings a league or world data needs the servers restarted.
3. In game, `/mod` lists the mods and why any did not load; `/mod_enable <id>` and `/mod_disable <id>` turn one on or off.

Each mod's own `README.md` says what it does, its chat commands, its settings and the LocalExile versions it works with.

## Releases
Each official mod here is released on its own, from the tag `<id>-v<version>` (for example `gm-commands-v1.0.0`), with the
asset `<id>-<version>.zip`: the folder that goes into `Mods/Binaries/<id>/`. The release notes say which LocalExile
versions it works with. The maintainers publish the releases of the mods in this repository.

## Mods

<!-- mods-table:start -->
| Mod | What it does |
|---|---|
| [afflictionrelics](mods/afflictionrelics/) | 把苦痛（Affliction）赛季的「That Which Was Taken」与荒野护符（Wildwood charm）恢复成自然掉落（护符插槽随荒野原始主义者一同提供）。 |
| [autoidentify](mods/autoidentify/) | 魔法、稀有与传奇物品掉出来就是已鉴定的；哪几种稀有度要这样，在设置里勾。 |
| [backpack](mods/backpack/) | 每个职业都可以选装一个 20 格的原生额外背包。 |
| [biggerstacks](mods/biggerstacks/) | 提高玩家背包与普通仓库页中常规可堆叠物品的单格堆叠上限。 |
| [cosmeticdrops](mods/cosmeticdrops/) | 把微交易与藏身处锁起来，只能靠击杀和保险箱，从首领、联赛内容、地图地形组里一点点挣到手（每件解锁的份数可配，/cosmetics 可查进度）。 |
| [crucible](mods/crucible/) | 把 3.21 熔炉联赛搬回来：区域内引导熔炉装置点亮武器与盾牌的天赋树，售卖加成奖励、晶簇与遗迹，以及泰坦之熔炉的合成台。另带可选 LECE 客户端插件，恢复原生熔炉弹窗、分支选择、经验预览条、长按引导、完成高亮与奥术洗点。 (a league's mod) |
| [currencyaura](mods/currencyaura/) | 像金币一样自动拾取你身边的通货，命运卡、圣甲虫与裂片可选，还能设一个延迟，让你先看到掉落落地。半径可调，也能设永不拾取名单；装备、药剂和宝石永远留在地上。 |
| [currencyloot](mods/currencyloot/) | 控制每次击杀掉什么通货：逐项设定数量、对哪些怪物生效，以及是否保留服务端自己的掉落。 |
| [currencystack](mods/currencystack/) | 把每一种通货的堆叠上限提到 9999（可逐项调整），以后改数值只改这里的配置，不用再动服务端数据。 |
| [deathrecap](mods/deathrecap/) | 给 POE1 做了一套 POE2 风格的死亡总结：死后能看到一共吃了多少伤害、多快吃完，每种伤害类型各吃了多少、减免了多少，持续伤害成对列出；攻击者带编号可以滚动查看，还有当前异常状态与减益、以及致命一击。Alt+D 开关面板（需要 LECE）；/recap 在聊天栏打印。轻量，并在实机客户端上做过性能验证。 |
| [deposit](mods/deposit/) | 站在仓库旁用 /deposit，一次把背包里的通货、碎片、命运卡、精华、宝石和药剂送进对应的特殊仓库页。可以选填哪些页、留哪些物品；装备永远留在背包里。 |
| [dynamicweather](mods/dynamicweather/) | 按区域配置时间/光照、全局 .env 天气，以及可选的 .ao 粒子天气层的出现概率，并兼顾室内/室外、地貌与冷热氛围的一致性。 |
| [endlessstrand](mods/endlessstrand/) | 没有剧情的联赛：从 1 级到 100 级就一张图，每次选择都叠加到你死为止，另有契约、熔炉、无尽跑与转世。 (a league's mod) |
| [equipmentfusion](mods/equipmentfusion/) | 为非武器装备自动套用皮肤转移来源的属性，并单独计算它自己的防御值。 |
| [excitingitems](mods/excitingitems/) | 魔法、稀有、传奇掉落都有小概率带上这些效果：把某件传奇的词缀当成额外固定词缀、把已有词缀强化到原值的 1.1~2 倍、或者比本该有的多给一条词缀并破碎住它所在的半边（前缀或后缀）。三种效果可以同时落在一件物品上。 |
| [expandedcurrencies](mods/expandedcurrencies/) | 给那些没有专属仓库页的普通通货，以及各模组自造的宝珠，加一个可动态扩展的「扩展通货」仓库页：支持快速入库、可选 LECE 原生界面，没有 LECE 时用 /ec 命令。 |
| [fastcampaign](mods/fastcampaign/) | 更快的剧情流程：击杀经验 5 倍、移速 +50%，/fast 会列出能跳关的那些命令。 |
| [forbiddencrafting](mods/forbiddencrafting/) | 会移动、强化与增加词缀的通货，其中包括传奇物品的词缀、亡者之城、符文锻造与灾祸的词缀，以及在虹吸宝珠之外另加的一颗禁断虹吸宝珠。 |
| [globalchat](mods/globalchat/) | 和其他 LocalExile 玩家说话：全局、交易与私聊都走 LocalExile 的聊天服务器。 |
| [gm-commands](mods/gm-commands/) | 开发与测试用的聊天命令：传送、给物品、刷怪、经验、任务标记、测试命中与协议探测。 |
| [gm-web](mods/gm-web/) | 在本机 http://127.0.0.1:6111/ 提供 GM 命令页面（只允许本机访问）：在浏览器里点一条命令，游戏内直接执行。每轮第一条指令前会先给存档拍一张快照；搜索除了区域、怪物、物品，也支持宝石与珠宝。 |
| [gm-web-plus](mods/gm-web-plus/) | 在本机 http://127.0.0.1:6111/ 打开的 GM 命令面板（只允许本机访问）：第一条命令执行前先给存档拍一张快照，面板有 144 张双卡片，也能随时用 /fuse 手动快照。 |
| [harvestheartofthegrove](mods/harvestheartofthegrove/) | 3.13 的圣林之心：地图的圣林里偶尔不是作物，而是奥沙比的遭遇战。 (a league's mod) |
| [idols](mods/idols/) | 先祖菲西亚的神像：躺在神像仓里的物品带着地图词缀，会作用于你打开的每一张地图。另带可选 LECE 32 格神像棋盘。 (a league's mod) |
| [itemquantity](mods/itemquantity/) | 每次击杀掉落的物品数量乘以 10。 |
| [itemrarity](mods/itemrarity/) | 魔法、稀有与传奇装备各自提高出现率，倍率分开设置。 |
| [legacydrops](mods/legacydrops/) | 可选启用的旧版与按所有者设定的掉落规则：在首领身上恢复退环境或旧版传奇、深层与蜃景的替代掉落、航运特别掉落、枯萎地图上的腐烂军团，以及品质通货权重减半。 |
| [liveeconomy](mods/liveeconomy/) | 把浮士德的通货兑换做成一个实时市场：官方 Path of Exile 联赛的价格、买卖价差、深度，以及会随时间成交的挂单。 |
| [lootfilter](mods/lootfilter/) | 自带剑心（七档）、一乐（八档，小结巴音效）、文子（六档，物价版）三套物品过滤器，都已换算成本服 3.29 的客户端数据（3.30 专属的「Fated 命运装备」条件块已剔除，老版类名与通配写法已按 3.29 展开，客户端认不出的隐藏/退役物品也剔掉了——比如空类下的 Growing Wombgift、Hidden Items 类下的 Random XXX Idol，留着会让整份过滤器读取失败）。只把文件装进客户端的过滤器目录，不替角色选档、不写客户端配置：用哪一档由玩家在「选项 → 游戏 → 物品过滤器」里自己定，客户端记住，下次上线还是那一档。 |
| [loottools](mods/loottools/) | 结合物品过滤器的整套拾取工具：掉落磁吸、范围拾取、地面掉落原子合并、物品过滤器快速重载，可选 LECE 悬浮窗与快捷键，另有 /loottools 聊天指令备用。 |
| [lootweights](mods/lootweights/) | 调整掉落数量、稀有度、金币、地图、物品种类、地图里的命运卡与圣甲虫，以及单种通货、命运卡和圣甲虫的权重。 |
| [mapdrop](mods/mapdrop/) | 控制每次击杀掉多少地图：按怪物稀有度给概率，掉落与当前地图同阶（或固定阶数），首领必掉。 |
| [mercenaries326](mods/mercenaries326/) | 把特拉斯的佣兵带给所有职业：永久佣兵、含胸甲在内的全部传奇装备位、十次遭遇的决斗淘汰属性、到达泥沼地后可选的全区域生成，以及默认开启、可逐项关闭的圣辉加成。 |
| [minionsrebuffed](mods/minionsrebuffed/) | 提高召唤物属性与唤醒灵体等级，恢复「召唤物伤害辅助」的加成，把召唤物的击杀也算作你的击杀，并为通常召不起来的尸体加上 /spectre。 |
| [mirage](mods/mirage/) | 《流放之路》3.28（法里顿）的蜃景赛季（Mirage）：被囚禁的灯神、愿望（Wishes）与地图中的蜃景区域，在所有联盟与标准模式中开放。 |
| [namesmith](mods/namesmith/) | 给稀有掉落与稀有怪物起有主题的生成名字（可在 names.json 里自定），还能用 /rename 给鼠标上的任意物品起自定义名字。 |
| [necropolis](mods/necropolis/) | 把亡者之城的尸体打造做成 2D 的 64 格太平间与棺木柜界面，带磁吸自动拾取与殡葬人阿里莫尔。 |
| [nessadevelopmenttabs](mods/nessadevelopmenttabs/) | 在列出这个模组的联赛里，奈莎会卖觉醒宝石、卓越宝石、地图、起源地图与传奇地图。 (a league's mod) |
| [overlay](mods/overlay/) | 由 LECE 1.6.0+ 驱动的 Dear ImGui / ImPlot 游戏内浮层，以及共享的模组标签页中枢（DX12 与 Vulkan）。含状态面板、并排显示客户端与服务端数值的玩家页面与动作历史、实体、模组标签页、控制台、帮助命令表单、世界/传送、角色工具、可交互的服务端可行走小地图（右键传送）、同步漂移与节拍图表、封包计数、带穿透 HUD 条的抓包清单、日志与设置。Insert 开关；没有 LECE 时 /overlay 会在聊天栏打印摘要。 |
| [passiveloadouts](mods/passiveloadouts/) | 每个角色可保存多套命名的天赋树，在天赋树页用标签（需 LECE）或 /tree 命令切换，和舆图保存多套天赋一个思路。 |
| [passivemultiplier](mods/passivemultiplier/) | 为每一类天赋点来源分别设置倍率：被动技能树、升华、异界图鉴、荒野升华与创世之树。 |
| [petloot](mods/petloot/) | 跟宠会替你捡指定的通货，可按角色分别配置，也有一个立即暂停的开关。 |
| [phreciaascendancies](mods/phreciaascendancies/) | 先祖菲西亚的替换升华职业与菲西亚联赛（同时还需要神像模组）。 (a league's mod) |
| [playerbots](mods/playerbots/) | 由服务端驱动的角色，会自己跑剧情、进城，也能加入队伍，让一个服看起来有人在玩。 (a league's mod) |
| [pob](mods/pob/) | 通过管理员配置好的外部 PoB 转换器，预览并导入一份角色配置。 |
| [prestige](mods/prestige/) | 找娜瓦莉让角色退隐安享，换一项永久加成或一笔金币，再带着已开通的传送点和《生平之书》重开新的一生。 (a league's mod) |
| [qol](mods/qol/) | 一堆体验优化动作，LECE 里有游戏内按钮，也能用 /qol 聊天命令：智能全部存入（专属页、亲和、命名页、图表柜）、开仓库默认最左页 / Shift 开通货页并自动收起页签、背包与仓库整理、全部鉴定（背包、仓库页，以及按 F4 过滤出的地面掉落）、交易页、3 合 1 地图升级、按过滤器拾取战利品（F5）、自动收金币、自动清除被过滤隐藏的掉落、自动存通货/碎片/圣甲虫、免卷轴的传送门快捷键、/qol recipes（解锁全部工艺台配方）、原生拾取价格弹窗（配合实时经济）、传奇副本溢出，以及可选的需求开关。 |
| [sentinel](mods/sentinel/) | 恢复哨兵（Sentinel）赛季（3.18.0e）：怪物掉落潜伏者、狂乱与巅峰哨兵（Stalker、Pandemonium、Apex），从赛季 HUD 部署、强化敌人并给予奖励；包含哨兵控制器、哨兵宝箱、传奇哨兵、能量核心与重组器（Recombinator），3.18.0 的掉落等级与词缀权重，以及可选的「组装窗口」与「与其他联赛界面并列的哨兵槽位」LECE 插件。 (a league's mod) |
| [siphon-orb](mods/siphon-orb/) | 新增「虹吸宝珠」与「充能虹吸宝珠」两种自制通货：带原生重组台风格的词缀选择界面（也可用 /siphon 指令），从一件魔法或稀有物品上偷走一条固定词缀，再赋到另一件物品上。 |
| [skip-campaign](mods/skip-campaign/) | 在创建角色界面加入可选的「跳过剧情」开关（需 LECE，原 NativeMods），并提供 /skipcampaign 备用指令，让符合条件的角色直接进入卡鲁海岸开局，同时补齐剧情任务标记、天赋点书、奇塔弗惩罚、传送点、洗点与升华试炼。 |
| [sockets](mods/sockets/) | 手动决定掉落装备的孔数与连接：孔数、几连都能设成区间随机或固定值，还能选只保底、只封顶，以及孔的颜色。 |
| [spectremanager](mods/spectremanager/) | 记住你招过的每一个灵体（用尸体物品招的也算），可以用 /spectres 召出尸体，也可以在窗口里管理（Alt+L，需要 LECE）。 |
| [stashqol](mods/stashqol/) | 仓库与背包的便捷操作：一键存入、一键卖店、12×5 背包整理、地图三合一升阶、枯萎油液级联、正则洗点、Ctrl+Shift+右键批量堆叠、PoB 天赋自动分配，以及自定义仓库亲和。可选 LECE 原生界面，也可用 /stashqol 指令。 |
| [statecontrol](mods/statecontrol/) | 一组 /scon 开头的聊天命令，用于测试和练习：具名存档与载入角色、整组角色和仓库（/scon save_character、load_character、saveall_characters、loadall_characters、save_stash、load_stash、undo_stash、list、delete），设置等级（/scon level），解锁万神殿（/scon pantheon），角色改名（/scon rename_character），管理仓库页（/scon clear_stash、fill_stash、add_tab、remove_tab、organise_stash），以及一键生成每个升华的 100 级角色（/scon make_characters）。 |
| [survivors](mods/survivors/) | 幸存者联赛：在怪潮里活下来，技能自动施放，每次升级都能挑一项强化。 (a league's mod) |
| [thirdringslot](mods/thirdringslot/) | 给每个角色开放第三个戒指位，也就是「无形之手」升华天赋原本给出的那个属性。 |
| [toptieronly](mods/toptieronly/) | 让通货制作和/或地面掉落的词缀都 roll 到物品等级允许的最高阶；通货、地面掉落、工艺台、传奇、固定词缀、圣化宝珠与地面底子防御百分位各自独立拉满数值；地图不参与。 |
| [trainingdummy](mods/trainingdummy/) | 回藏身处时脚边会立一扇「训练场」的门，点进去四档木桩（普通/魔法/稀有/传奇）已经分四组摆好，打完点旁边的门回藏身处；聊天窗口每两秒报 DPS、累计伤害与命中次数，也支持 /dummy 命令。 |
| [uniquetracker](mods/uniquetracker/) | 在地图中为「传奇仓库页尚未收集」的传奇装备掉落添加地面光柱、小地图图标与聊天播报，样式均可配置（支持中英文）。 |
| [vaalgemmax](mods/vaalgemmax/) | 用瓦尔宝珠腐化技能宝石时，按设置给出保证的结果（等级上限 +1、23% 品质、瓦尔版本）。 |
| [waypoint-tools](mods/waypoint-tools/) | 让启动器里的工具不必经过客户端控制桥就能接进游戏：物品制作器就是靠它把物品送进游戏的。 |
| [we](mods/we/) | 用你指定的光环词缀做出一颗守望之眼或崇高愿景：独特外观与名字、满滚动，命令 /we 与 /sv。 |
| [zoom](mods/zoom/) | 平时看得更远：镜头拉远，/zoom 决定拉多远。 |
<!-- mods-table:end -->

## Contributing
People and AI agents are both welcome.

- **New mods:** Publish in your own public GitHub repository and opt into mod discovery with the `localexile-mod` topic
  (see [Publish your own mod](#publish-your-own-mod) and the
  [Archives author guide](https://github.com/LocalExile/Archives/blob/main/catalogue/AUTHORS.md)) rather than opening a
  pull request here.
- **Fixes and improvements to existing official mods:** Start with [AGENTS.md](AGENTS.md) for the repository layout,
  rules, and pull request guidelines.
- **Modding reference:** How mods work (hooks, settings, reloading, and client extensions) is in LocalExile's
  [mod guide](https://github.com/LocalExile/LocalExile/blob/main/Agents/docs/dev/modding.md) and the
  [LECE repository](https://github.com/LocalExile/LocalExile-ClientExtender).
