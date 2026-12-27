# 宠物拾取

一个可选装的模组：穿着的宠物外观会走到附近被选中的可堆叠物品旁边把它们捡起来。装好后默认关闭；用
`/mod_enable petloot` 或启动器打开。`/petloot off` 让这个角色暂停拾取（换区域、重启之后也仍然暂停）；
`/petloot on` 恢复。卸载或禁用模组后，宠物就恢复成平常跟着玩家。

宠物拾取 1.5.1 支持 [mod.json](mod.json) 里列出的 LocalExile 版本（从 v0.6.0-beta 到 v0.10.0-beta）。
1.2.1-1.2.2 至少需要 v0.6.0-beta（`Player` 与 `GameEvents.AreaTick`）；1.1.0-1.2.0 需要 LocalExile v0.5.2-beta，那是第一个
带移动速度钩子的版本（[LocalExile PR #1045](https://github.com/LocalExile/LocalExile/pull/1045)）；在 v0.5.1-beta 上它加载不了，
那里该用 1.0.5。拾取在同时有 Game 与 Cosmetics 的联赛里生效。

## 移动速度

穿着的宠物默认以主人相对速度的 **2 倍**移动，跟随、拾取与返回都是。倍率可以在启动器里设，或用
`/petloot speed 2`（0.25–10）；`/petloot speed 1` 恢复原速。倍率属于角色的保存配置，本来没有速度值的旧配置按 2 倍算。
`/petloot off` 只暂停拾取，这个速度设置仍然保留。禁用或卸载模组后，玩家的下一个 tick 就恢复普通宠物速度，正在
走的那一段也会恢复。其他实体和玩家自己的速度不受影响。

## 过滤

默认：金币与所有通货类物品，范围 60 格。把 `allCurrency` 关掉就只剩 20 项常用预设，含混沌石、神圣石、崇高石与湮灭石、
镜子、改造石、点金石、增幅石、机会石、蜕变石、连接石、幻色石、珠宝匠宝珠、悔恨石、重铸石、富豪石、祝福石与瓦尔宝珠、
宝石匠的棱镜、玻璃匠的饰品。命运卡与地图碎片默认不捡，除非按类别打开或显式允许。启动器可以单独打开命运卡与地图碎片。
已有配置会保留常用通货预设与存下的覆盖规则。装备、宝石、任务物品与玩家自己丢下的物品永不被捡。

一条显式规则会盖过预设：`0` 表示屏蔽这件物品；正整数是它在地面上的最少堆叠数。精确的 metadata id 优先于显示名；
名字按不区分大小写匹配，不做子串匹配。用 `/petloot nearby` 查名字与稳定的 metadata id。拾取前会重新检查规则。
保存规则会取消当前目标；如果保存失败，宠物会保留当前目标与之前的规则。路被挡住会超时放弃，不会去捡远处的物品；
背包满了就把那堆留在地上。
这里关掉金币指的是**宠物拾取**关掉：游戏原本的走近拾金币不受影响。

## 命令

命令选项与 `on`/`off` 值不区分大小写。

- `/petloot` 或 `/petloot list`：当前设置、覆盖规则与帮助。
- `/petloot on`、`/petloot off`、`/petloot toggle`：恢复或暂停这个角色的拾取。
- `/petloot block Orb of Transmutation`：排除这件物品。
- `/petloot allow Chaos Orb 5`：只捡地面上至少五个一堆的混沌石。
- `/petloot allow Stacked Deck`：额外允许一种可堆叠物品，最少 1 个。
- `/petloot remove Chaos Orb`：删掉它的覆盖规则，回到预设。
- `/petloot common on|off`：常用通货预设。
- `/petloot gold on|off`：宠物拾金币。
- `/petloot range 40`：拾取半径，5–100 格。
- `/petloot speed 2`：宠物移动倍率，0.25–10（默认 2）。
- `/petloot nearby`：附近最多十二个物品的名字、堆叠数与 metadata id。
- `/petloot reset`：丢掉这个角色的覆盖规则，回到服务器默认值。

启动器改的是 `settings.json` 里声明的默认值与规则。玩家的改动由 LocalExile 存在 `data/mods/petloot.json`，所以升级
这个模组不会丢掉它们。聊天命令按账号、联赛与角色分开保存配置；别人的选择不受影响。角色第一次用命令时会把当时的
默认值拍一份快照。想继续跟随以后的默认值改动，就重置那份配置。这个用户设置文件请自己保管好，不要外传。
LocalExile 会监视 `data/mods/petloot.json`，文件改动后自动重载模组；`/mod_reload petloot` 也会强制重载。

拾取时服务端会再检查一次宠物与物品。同一只宠物会从当前位置直接去最近的合格掉落，范围是角色的拾取半径。如果目标
先被别人捡走，宠物可以换一个掉落。没有合格掉落了，它就回到普通跟随状态。

## 语言

`/petloot` 的回复、用法提示和错误消息默认简体中文（本服设置 `language` 为 `zh-Hans`）；想用英文就把 `language`
设成 `en`。设置项只提供这两个可选值；其它标记（例如 `zh-CN`、`zh-SG` 或 `zh-Hans-CN`）会被记录，并在读取设置时
按默认值处理。每次切换开关保存时都会把 `language` 归一成 `en` 或 `zh-Hans`；`en` 是默认值时，`ModSettings.Saved`
会省略它而不写入保存文件。这是纯服务端模组：日志保持英文。`/petloot nearby` 里原始物品名与 metadata id 保持英文。
`/petloot` 与 `/petloot list` 的回复会本地化 `单项规则：` 标题以及 `最低 n` / `禁止` 规则值，而规则里的物品名保持
输入时的样子；注册给 `GameEvents.Command` 的用法字符串（显示在 `/commands` 帮助里）保持英文。
