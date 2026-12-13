# 状态控制

> **需要：** LocalExile 0.7.0-beta 或更新版本（LocalExile #1170、#1172，`SetLevelAsync` 与 `SetQuestFlagsAsync`）。  
> **依赖：** 可独立运行。

用于测试与练习的聊天命令：保持角色与仓库原样，随便改动，再原样放回。此外还可以：把仓库各特殊页按上限填满、增删任意
类型的页、清空仓库，以及为每个升华生成一个 100 级角色。（原名 Save States，那时保存的状态现在仍可读取。）

所有命令都以 `/scon`（状态控制的专属短前缀）开头，因此不会与 LocalExile 内置的 `/state` 或其它模组的命令冲突。存档有名字：
一个由字母、数字、`_`、`-` 组成的词。不给名字时存档名为 `default`。用已存在的名字保存会覆盖该存档。

| 命令 | 作用 |
|---|---|
| `/scon save_character [name]` | 把当前角色的现状存为该名字：等级与经验、天赋、随身与身穿的每件物品、任务、传送点。 |
| `/scon load_character [name]` | 把该名字下的角色还原成当时的样子。若正是你当前所玩的角色，你会回到角色选择界面；若该角色正在其它客户端上游戏，则不动它。 |
| `/scon saveall_characters [name]` | 把账号下所有角色的现状作为一整套存为该名字。 |
| `/scon loadall_characters [name]` | 把该整套中的所有角色还原。若其中包含你的角色，你会回到角色选择界面。 |
| `/scon save_stash [name]` | 把本赛段仓库的每一页按现状存为该名字。 |
| `/scon load_stash [name]` | 把该名字下的仓库还原。 |
| `/scon level <1-100>` | 设置本角色等级。天赋点随之变化：升级即给点，降级会收回超出新总点数的最后分配的那些天赋。 |
| `/scon pantheon` | 解锁全部万神殿之神及其所有升级。 |
| `/scon rename_character <新名字>` | 重命名你所玩的角色（3–23 个字母、数字、`_` 或 `-`）。你会回到角色选择界面，角色已用新名字。其它模组以旧名字保存的记录（如「身体光环」的选择）不会跟随。 |
| `/scon undo_stash` | 把仓库还原到上一次 `load_stash`、`clear_stash`、`remove_tab` 或 `organise_stash` 之前的状态。 |
| `/scon list` | 列出已保存的存档名：角色、角色套装、仓库。 |
| `/scon delete character \| set \| stash <name>` | 删除一个存档。 |
| `/scon clear_stash confirm` | 清空本赛段仓库的每一页。页本身与金币保留。 |
| `/scon fill_stash [amount]` | 按各页的上限填满：把 `amount`（不写则用 `fillAmount` 设置）放入通货、碎片、精华、命运、夺宝、凋灵、狂欢各页的每个格子，并在药剂页放入每种药剂一瓶。传奇按掷出结果进入传奇页，同时进入它新增的两个传奇页 `Unique worst rolls` 与 `Unique best rolls`，其中每个数值取最低或最高：最高即数值最大，越低越好的项（承受伤害、消耗、需求）则取最小，与 gm-commands 的 `/item_max` 一致。宝石进入它新增的八个宝石页，按内容命名：`Red gems`、`Red gems 20/20`（20 级、20% 品质），绿、蓝、白同理。已存在的东西保留。地图、裂隙、最后通牒三页不动：LocalExile 目前还不能在其中显示物品。 |
| `/scon add_tab <type> [count] [name]` | 给本赛段仓库添加任意类型的页：`normal`、`premium`、`quad`、`currency`、`map`、`fragment`、`essence`、`divination`、`unique`、`delve`、`blight`、`ultimatum`、`delirium`、`flask`、`gem`、`breach`；一次 1–50 个，以 `name`（或类型名）命名，多个时带编号。`/scon add_tab list` 列出所有类型。文件夹在仓库内创建：页的设置 → 文件夹 → 新建文件夹。 |
| `/scon organise_stash confirm` | 整理成九个文件夹的清爽仓库：暂存（3 个四分页）、护甲、武器、首饰、传奇（`Unique Copies` 四分页放重复件）、通货与制作、地图、宝石、药剂与卡片、工程（3 个四分页 + 4 个高级页）。每页按所属文件夹命名与上色（文件夹本身没有颜色），特殊页获得其原生仓库亲和（装备页可再配合 `stashqol` 的可配置自定义亲和）。特殊页连同其中物品保留；普通页、高级页与四分页中的物品移入暂存页。加 `fresh`（`/scon organise_stash fresh confirm`）会先清空一切，物品也清。`/scon undo_stash` 可还原旧仓库。写作 `organize_stash` 亦可。 |
| `/scon remove_tab <name>` | 删除该名字的页及其中的物品。地图页或传奇页的分页随之删除；文件夹的页会移出该文件夹。`/scon undo_stash` 可还原。 |
| `/scon remove_tab all confirm` | 删除本赛段仓库的所有页及其中的物品，只留一个名为 `Stash` 的空高级页。`/scon undo_stash` 可还原。 |
| `/scon make_characters [campaign]` | 在账号下为每个升华生成一个 100 级角色（共 21 个，因此账号需要这么多空位），命名为 `<升华名>_100`，带本职业起始物品、剧情任务给予的天赋点，以及可自由分配的 8 点升华点。加 `campaign` 则它们站在剧情终点：游戏本体尾声初始状态的任务标记、全部传送点、位于卡鲁海岸。 |

状态保存在存档数据库中与存档并列，因此可跨重启保留。载入仓库只还原其页与页内物品：赛段金币、任务标记（所有角色共享
的试炼）以及其它模组的数据都保持现状。仓库的变化会立刻显现。在存档有名字之前保存的内容以 `default` 载入。

**载入你正在玩的角色。** 游戏中的角色无法被直接覆盖：其连接在结束时还会再存一次。因此载入它会先结束连接，并在那次
最后保存之后、LocalExile 的 `CharacterAtRest` 事件处写入状态，然后你再重新选择该角色。若最后那次保存失败，或连接
超过两分钟仍未结束，角色会保持原样，日志会说明：请再载入一次。

## 设置

| 设置 | 默认 | 作用 |
|---|---|---|
| `fillAmount` | 1000 | `/scon fill_stash` 在每个格子放入的物品数量。 |
| `questPassivePoints` | 24 | `/scon make_characters` 为剧情任务给予的天赋点（任务 22 点 + 击杀盗贼 2 点）。 |

兼容 LocalExile 0.7.0-beta 及更新版本（玩家与属性 id 核心、`SetLevelAsync`、`SetQuestFlagsAsync`）。它使用
`CharacterAtRest` 事件（[#1172](https://github.com/LocalExile/LocalExile/pull/1172)）与仓库页删除
（[#1170](https://github.com/LocalExile/LocalExile/pull/1170)），二者均已合入 LocalExile 主干。
