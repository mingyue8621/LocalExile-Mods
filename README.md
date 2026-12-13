# Important Notice
LocalExile is not an official Grinding Gear Games product, and it is not affiliated with or endorsed by Path of Exile or
Grinding Gear Games. LocalExile does not in any case sponsor nor support illegal public servers. If you use this project
to run an illegal public server and not for testing and learning it is your own personal choice.

This project is for fun and education only. It is intended for local gameplay with no internet, much like MMO solutions
(TrinityCore, AzerothCore, MaNGOS).

[Join Discord](https://discord.gg/pd2Fd5M6Hd)

# LocalExile-Mods
Official mods for [LocalExile](https://github.com/LocalExile/LocalExile), the local server for the Path of Exile
**3.29.3b** client. Every mod here is maintained with the project, and contributors and new contributors are welcome to
add their own or improve one by pull request.

A mod is a folder with a `mod.json` and either C# scripts (`.cs` files), which the LocalExile Gateway compiles when it
loads them, or a C# project, whose built `.dll` is published in the mod's releases. Most mods run in every league; one
that is a league's own content runs only in the leagues that list it, and may bring that league with it.

## To install a mod
Use **Waypoint**, LocalExile's launcher. Its Browse panel lists this repository's mods and installs one with a click:
from its release, or from its source when it has none. Its Mods panel turns them on and off and edits their settings.
Mods are not only here: anyone can keep mods in their own repository with the same layout and a `mods.json` index, publish
their own releases, and add it to Waypoint's Browse panel by its URL. Waypoint also installs a mod folder from your disk.

By hand, without Waypoint:
1. Put the mod's folder into the `Mods/Binaries/` folder of your LocalExile (the extracted release, or a checkout), so it
   becomes `Mods/Binaries/<id>/`. For a script mod that is `mods/<id>/` from this repository; for a project mod, the
   contents of its release zip.
2. Start the game as usual with `LocalExile.exe` (or `live.ps1` in a checkout). A Gateway that is already running loads the
   mod by itself within a second; a mod that brings a league or world data needs the servers restarted.
3. In game, `/mod` lists the mods and why any did not load; `/mod_enable <id>` and `/mod_disable <id>` turn one on or off.

Each mod's own `README.md` says what it does, its chat commands, its settings and the LocalExile versions it works with.

## Releases
Each mod is released on its own, from the tag `<id>-v<version>` (for example `gm-commands-v1.0.0`), with the asset
`<id>-<version>.zip`: the folder that goes into `Mods/Binaries/<id>/`. The release notes say which LocalExile versions it
works with. The maintainers publish the releases of the mods in this repository.

## Mods

<!-- mods-table:start -->
| Mod | What it does |
|---|---|
| [afflictionrelics](mods/afflictionrelics/) | Brings back Affliction's That Which Was Taken and Wildwood charms as natural drops (charm sockets come with the Wildwood Primalist). |
| [autoidentify](mods/autoidentify/) | Magic, rare and unique items drop already identified; pick which rarities in the settings. |
| [backpack](mods/backpack/) | An optional native 20-slot extra backpack for every character class. |
| [cosmeticdrops](mods/cosmeticdrops/) | Locks microtransactions and hideouts until you earn them from kills and strongboxes across bosses, league encounters, and map tilesets (with configurable copies per unlock and /cosmetics tracking). |
| [crucible](mods/crucible/) | 把 3.21 熔炉联赛搬回来：区域内引导熔炉装置点亮武器与盾牌的天赋树，售卖加成奖励、晶簇与遗迹，以及泰坦之熔炉的合成台。另带可选 LECE 客户端插件，恢复原生熔炉弹窗、分支选择、经验预览条、长按引导、完成高亮与奥术洗点。 (a league's mod) |
| [currencyaura](mods/currencyaura/) | 像金币一样自动拾取你身边的通货，命运卡、圣甲虫与裂片可选，还能设一个延迟，让你先看到掉落落地。半径可调，也能设永不拾取名单；装备、药剂和宝石永远留在地上。 |
| [currencyloot](mods/currencyloot/) | 控制每次击杀掉什么通货：逐项设定数量、对哪些怪物生效，以及是否保留服务端自己的掉落。 |
| [currencystack](mods/currencystack/) | 把每一种通货的堆叠上限提到 9999（可逐项调整），以后改数值只改这里的配置，不用再动服务端数据。 |
| [deathrecap](mods/deathrecap/) | A Path of Exile 2 style Death Summary for PoE1: after you die, see how much damage you took and how fast, each damage type taken and mitigated with paired DoTs, numbered scrollable attackers, active ailments and debuffs, and the killing blow. Alt+D toggles the panel (LECE); /recap prints it in chat. Lightweight and tested on a live client for performance checks. |
| [deposit](mods/deposit/) | 站在仓库旁用 /deposit，一次把背包里的通货、碎片、命运卡、精华、宝石和药剂送进对应的特殊仓库页。可以选填哪些页、留哪些物品；装备永远留在背包里。 |
| [dynamicweather](mods/dynamicweather/) | Adds configurable per-area chances for time-of-day lighting, global .env weather, and optional .ao particle weather layers with indoor/outdoor, biome, and hot/cold vibe coherence. |
| [endlessstrand](mods/endlessstrand/) | A league with no campaign: one map from level 1 to 100, picks that stack until you die, Pacts, a Forge, Endless runs and Prestige. (a league's mod) |
| [equipmentfusion](mods/equipmentfusion/) | 为非武器装备自动套用皮肤转移来源的属性，并单独计算它自己的防御值。 |
| [excitingitems](mods/excitingitems/) | 魔法、稀有、传奇掉落都有小概率带上这些效果：把某件传奇的词缀当成额外固定词缀、把已有词缀强化到原值的 1.1~2 倍、或者比本该有的多给一条词缀并破碎住它所在的半边（前缀或后缀）。三种效果可以同时落在一件物品上。 |
| [expandedcurrencies](mods/expandedcurrencies/) | Adds a dynamic, mod-extensible Expanded Currencies stash panel for unspecialized vanilla currencies and custom mod orbs with quick-stash routing, optional LECE native UI, and /ec chat fallback. |
| [fastcampaign](mods/fastcampaign/) | A faster campaign: 5x kill experience, +50% movement speed, and /fast lists the commands that skip ahead. |
| [forbiddencrafting](mods/forbiddencrafting/) | Crafting currencies that move, empower and add modifiers, among them unique items' modifiers, Necropolis, runesmithing and Scourge modifiers, and a Forbidden Orb of Siphoning beside Siphon Orb. |
| [globalchat](mods/globalchat/) | Talk to other LocalExile players: global, trade and whisper chat go through the LocalExile global chat server. |
| [gm-commands](mods/gm-commands/) | The development and testing chat commands: teleport, items, monsters, experience, quest flags, test hits and protocol probes. |
| [gm-web](mods/gm-web/) | 在本机 http://127.0.0.1:6111/ 提供 GM 命令页面（只允许本机访问）：在浏览器里点一条命令，游戏内直接执行。每轮第一条指令前会先给存档拍一张快照；搜索除了区域、怪物、物品，也支持宝石与珠宝。 |
| [gm-web-plus](mods/gm-web-plus/) | 在本机 http://127.0.0.1:6111/ 打开的 GM 命令面板（只允许本机访问）：第一条命令执行前先给存档拍一张快照，面板有 144 张双卡片，也能随时用 /fuse 手动快照。 |
| [harvestheartofthegrove](mods/harvestheartofthegrove/) | 3.13 的圣林之心：地图的圣林里偶尔不是作物，而是奥沙比的遭遇战。 (a league's mod) |
| [idols](mods/idols/) | 先祖菲西亚的神像：躺在神像仓里的物品带着地图词缀，会作用于你打开的每一张地图。另带可选 LECE 32 格神像棋盘。 (a league's mod) |
| [itemquantity](mods/itemquantity/) | 10 times as many item drops from every kill. |
| [itemrarity](mods/itemrarity/) | Magic, rare and unique equipment each drop more often, with a multiplier of its own. |
| [liveeconomy](mods/liveeconomy/) | Faustus's Currency Exchange as a live market: the official Path of Exile leagues' prices, a spread, depth, and orders that fill with time. |
| [lootfilter](mods/lootfilter/) | 自带剑心（七档）、一乐（八档，小结巴音效）、文子（六档，物价版）三套物品过滤器，都已换算成本服 3.29 的客户端数据（3.30 专属的「Fated 命运装备」条件块已剔除，老版类名与通配写法已按 3.29 展开，客户端认不出的隐藏/退役物品也剔掉了——比如空类下的 Growing Wombgift、Hidden Items 类下的 Random XXX Idol，留着会让整份过滤器读取失败）。只把文件装进客户端的过滤器目录，不替角色选档、不写客户端配置：用哪一档由玩家在「选项 → 游戏 → 物品过滤器」里自己定，客户端记住，下次上线还是那一档。 |
| [loottools](mods/loottools/) | 结合物品过滤器的整套拾取工具：掉落磁吸、范围拾取、地面掉落原子合并、物品过滤器快速重载，可选 LECE 悬浮窗与快捷键，另有 /loottools 聊天指令备用。 |
| [lootweights](mods/lootweights/) | 调整掉落数量、稀有度、金币、地图、物品种类、地图里的命运卡与圣甲虫，以及单种通货、命运卡和圣甲虫的权重。 |
| [mapdrop](mods/mapdrop/) | 控制每次击杀掉多少地图：按怪物稀有度给概率，掉落与当前地图同阶（或固定阶数），首领必掉。 |
| [mercenaries326](mods/mercenaries326/) | 把特拉斯的佣兵带给所有职业：永久佣兵、含胸甲在内的全部传奇装备位、到达泥沼地后可选的全区域生成，以及默认开启、可逐项关闭的圣辉加成。 |
| [minionsrebuffed](mods/minionsrebuffed/) | Boosts minion stats and Raise Spectre levels, restores Minion Damage Support bonuses, grants on-kill effects for owned kills and adds /spectre for normally restricted corpses. |
| [namesmith](mods/namesmith/) | Gives rare drops and rare monsters rich thematic generated names (customizable in names.json) and lets you custom-name any item on your cursor with /rename. |
| [nessadevelopmenttabs](mods/nessadevelopmenttabs/) | 在列出这个模组的联赛里，奈莎会卖觉醒宝石、卓越宝石、地图、起源地图与传奇地图。 (a league's mod) |
| [overlay](mods/overlay/) | Dear ImGui and ImPlot in-game overlay and shared Mod-Tab Hub powered by LECE 1.5.0+ (DX12 and Vulkan). Includes live Status, Player, Entities, Mod Tabs, Console, Help command forms, World/Travel, Character tools, interactive server walkable Minimap with right-click teleport, Sync drift and Timing charts, Packet counters, Capture Checklist with click-through HUD strip, Log, and Settings. Insert toggles; /overlay prints a chat summary without LECE. |
| [petloot](mods/petloot/) | Worn pets collect selected currency with per-character filters and an immediate pause switch. |
| [phreciaascendancies](mods/phreciaascendancies/) | 先祖菲西亚的替换升华职业与菲西亚联赛（同时还需要神像模组）。 (a league's mod) |
| [playerbots](mods/playerbots/) | Server-driven characters that play the campaign, visit the towns and can join a party, so a server feels lived in (a league's mod) |
| [playertitle](mods/playertitle/) | 在自己头顶显示称号，进游戏按角色的升华自动配：没升华是「初入江湖」，21 个升华分支各有专属称号，升华满 4 次升格为「剑光寒十九州」。位置、大小、透明度都能调，也能手选或游戏里 /title 换。角色进入游戏后才显示，退回角色选择界面自动收起。本地透明覆盖层实现：不写客户端文件、不注入进程，只有自己看得见。游戏要用窗口化或无边框窗口。 |
| [pob](mods/pob/) | Preview and import a character build through a configured external PoB converter（提示已汉化） |
| [prestige](mods/prestige/) | 找娜瓦莉让角色退隐安享，换一项永久加成或一笔金币，再带着已开通的传送点和《生平之书》重开新的一生。 (a league's mod) |
| [qol](mods/qol/) | Quality-of-life actions with LECE in-game buttons and /qol chat commands: smart Deposit All (special tabs, affinities, named tabs, Chart Locker), stash-open leftmost/Shift-Currency tab defaults & auto-collapsed tab list, inventory/stash sort, Identify All (inventory, stash tab, and filter-shown ground loot via F4), Vendor Tab, 3-to-1 Map Upgrade, filter-aware Bring Loot (F5), Auto-Collect Gold, Auto-Remove Hidden Loot, Auto-Stash Currency/Fragments/Scarabs, scroll-free portal keybind, /qol recipes (unlock all Crafting Bench recipes), native pickup price popups (with Live Economy), Unique Copies overflow, and optional requirement toggles. |
| [siphon-orb](mods/siphon-orb/) | 新增「虹吸宝珠」与「充能虹吸宝珠」两种自制通货：带原生重组台风格的词缀选择界面（也可用 /siphon 指令），从一件魔法或稀有物品上偷走一条固定词缀，再赋到另一件物品上。 |
| [skip-campaign](mods/skip-campaign/) | 在创建角色界面加入可选的「跳过剧情」开关（需 LECE，原 NativeMods），并提供 /skipcampaign 备用指令，让符合条件的角色直接进入卡鲁海岸开局，同时补齐剧情任务标记、天赋点书、奇塔弗惩罚、传送点、洗点与升华试炼。 |
| [sockets](mods/sockets/) | 手动决定掉落装备的孔数与连接：孔数、几连都能设成区间随机或固定值，还能选只保底、只封顶，以及孔的颜色。 |
| [spectremanager](mods/spectremanager/) | Remembers every spectre you raise, corpse-item spectres included, and lets you summon corpses with /spectres or manage your spectres from a window (Alt+L, needs LECE). |
| [stashqol](mods/stashqol/) | 仓库与背包的便捷操作：一键存入、一键卖店、12×5 背包整理、地图三合一升阶、枯萎油液级联、正则洗点、Ctrl+Shift+右键批量堆叠、PoB 天赋自动分配，以及自定义仓库亲和。可选 LECE 原生界面，也可用 /stashqol 指令。 |
| [statecontrol](mods/statecontrol/) | 一组 /scon 开头的聊天命令，用于测试和练习：具名存档与载入角色、整组角色和仓库（/scon save_character、load_character、saveall_characters、loadall_characters、save_stash、load_stash、undo_stash、list、delete），设置等级（/scon level），解锁万神殿（/scon pantheon），角色改名（/scon rename_character），管理仓库页（/scon clear_stash、fill_stash、add_tab、remove_tab、organise_stash），以及一键生成每个升华的 100 级角色（/scon make_characters）。 |
| [survivors](mods/survivors/) | 幸存者联赛：在怪潮里活下来，技能自动施放，每次升级都能挑一项强化。 (a league's mod) |
| [thirdringslot](mods/thirdringslot/) | 给每个角色开放第三个戒指位，也就是「无形之手」升华天赋原本给出的那个属性。 |
| [toptieronly](mods/toptieronly/) | Forces currency-crafted and/or ground-dropped modifiers to roll the highest tier allowed by the item's Item Level, grants independent perfect numeric rolls for Currency, Ground Loot, Crafting Bench, Uniques, Implicits, and Sacred Orb / Ground Base Item Defence Percentile, and excludes Maps. |
| [trainingdummy](mods/trainingdummy/) | 回藏身处时脚边会立一扇「训练场」的门，点进去四档木桩（普通/魔法/稀有/传奇）已经分四组摆好，打完点旁边的门回藏身处；聊天窗口每两秒报 DPS、累计伤害与命中次数，也支持 /dummy 命令。 |
| [vaalgemmax](mods/vaalgemmax/) | Applies customizable guaranteed outcomes (Max Level +1, 23% Quality, Vaal variant) when corrupting a Skill Gem with a Vaal Orb. |
| [waypoint-tools](mods/waypoint-tools/) | Lets Waypoint's tools reach the game without the client control bridge: the item crafter gives its items through it. |
| [we](mods/we/) | 用你指定的光环词缀做出一颗守望之眼或崇高愿景：独特外观与名字、满滚动，命令 /we 与 /sv。 |
| [zoom](mods/zoom/) | A wider view in normal play: the camera stands further back, and /zoom sets how far. |
<!-- mods-table:end -->

## Contributing
People and AI agents are both welcome. Start with [AGENTS.md](AGENTS.md): how a mod is laid out, the rules, and how to
open a pull request. How mods work (hooks, settings, reloading) is in LocalExile's
[mod guide](https://github.com/LocalExile/LocalExile/blob/main/Agents/docs/dev/modding.md).
