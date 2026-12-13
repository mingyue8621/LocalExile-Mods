# 体验优化

> **需要：** LocalExile `0.7.2-beta` 或更新。  
> **推荐配套模组：** **状态控制（State Control）** —— 在聊天栏执行 `/scon organise_stash confirm`（或 `/scon organize_stash confirm`），
> 它会建好 9 个预先整理过的仓库文件夹与命名过的四格页（`Dump`、`Armour`、`Weapons`、`Jewellery`、`Unique Copies`、
> `Currency & Crafting`、`Mapping`、`Gems`、`Flasks & Cards`、`Projects`），这样 QoL 的**全部存入**就能按额外的页亲和自动给每种
> 物品分好类。*（随时可以用 `/scon undo_stash` 撤回。）*  
> **也能配合：** **实时经济（Live Economy）**（提供拾取时的实时价格弹窗）。  
> **游戏内界面：** 含可选的 LECE 客户端模组（`Client/`、`qol.Client.dll`、`LocalExile.Client.Sdk >=1.2.3 <2.0.0`）。开着 LECE 时，
> 启动器会把它装进 `Client\Mods\qol`。每个动作也都能用 `/qol` 聊天命令做。

## 命令、按钮与默认按键

| 命令 | 按钮（LECE） | 默认键 | 作用 |
|---|---|---|---|
| `/qol deposit` | **全部存入**（仓库开着） | `F7` | 把背包存进仓库：图表柜、专属页、亲和页、命名页，最后是当前打开的页 |
| `/qol sort` | **整理**（背包开着） | `F6` | 把 12×5 的背包紧凑地排整齐 |
| `/qol sorttab` | **整理本页**（仓库开着） | | 整理当前可见的普通、高级或四格仓库页 |
| `/qol id` | **鉴定**（背包开着） | | 鉴定背包里所有未鉴定物品 *（别名：`/qol idinv`、`/qol identify`）* |
| `/qol idtab` | **鉴定本页**（仓库开着） | | 鉴定当前可见仓库页里所有未鉴定物品 *（别名：`/qol identifytab`）* |
| `/qol idground` | **鉴定掉落**（HUD） | `F4` | 鉴定这个区域地面上所有过滤器显示出来的未鉴定物品 *（别名：`/qol idloot`、`/qol identifyground`）* |
| `/qol vendor` | **交易本页**（仓库开着） | | 卖掉当前可见网格仓库页里的每一件物品（要按第二次确认） |
| `/qol maps` | **升级地图**（地图页） | | 在地图仓库页里把普通/魔法/稀有地图 3 合 1 升级 |
| `/qol loot` | **拾取**（HUD） | `F5` | 把附近被当前过滤器显示出来的物品（以及金币）拉到脚下 |
| `/qol portal` | | PoE 自己的传送门键 | 直接开一个回城传送门，不需要也不消耗传送卷轴 |
| `/qol recipes` | | | 立刻解锁当前联赛的全部工艺台配方 *（别名：`/qol crafts`、`/qol unlockrecipes`、`/qol unlock`）* |
| `/qol autogold [on\|off]` | | | 切换「金币不落地自动收取」（金币直接进仓库，并用原生弹窗提示） |
| `/qol autohide [on\|off]` | | | 切换自动清除被当前过滤器隐藏的地面物品（金币、任务物品、玩家自己丢的永不清除） |
| `/qol autostash [on\|off]` | | | 切换自动拾取并存入掉落的通货、碎片、圣甲虫、精华、化石、油、催化剂、破片、裂隙石、命运卡、孵化器与宝库钥匙到对应仓库页 |
| `/qol prices [on\|off]` | **价格** *（可选 HUD）* | `F8` | 切换拾取通货时的价格弹窗（由实时经济提供） |
| `/qol status` | | | 在聊天栏打印当前 QoL 状态与各开关 |
| *（仅客户端）* | | `F9` | 隐藏或显示 QoL 的 HUD 按钮 |

## 功能

- **智能全部存入：** 按优先级依次分派物品：
  1. 万焰 **图表柜**（图表与死者的硫磺，可在 `deposit` 下开关）
  2. **专属页**（通货、碎片、精华、地图、传奇、命运卡、矿坑、菌潮、迷乱、终极挑战、药剂、宝石、裂隙）
  3. 有匹配 **仓库亲和** 的页
  4. **按物品类别命名** 的页（例如 `Boots`、`Gloves`、`Helmets`、`Body Armour`、`Shields`、`Wands`、`Axes`、`Bows`、`Weapons`、
     `Armour`、`Jewellery`、`Rings`、`Amulets`、`Belts`、`Jewels`、`Flasks`、`Gems`，或者像 `Boots / Gloves` 这样的组合名）
  5. **当前打开的网格页**（`deposit.shownTabLast`）
  - `deposit.keep` 里的物品（默认：`Portal Scroll`、`Scroll of Wisdom`）永远留在背包。
  - **小技巧 —— 一条命令建好分类文件夹：** 装**状态控制**，在聊天栏执行 `/scon organise_stash confirm`。它会自动建好 9 个
    整理过的文件夹，带命名四格页与为 QoL 全部存入量身配的亲和（`/scon undo_stash` 随时能恢复你原来的布局）。
- **开仓库的默认行为（`stashOpen.*`，都能在设置里开关）：**
  - **默认最左页**（`stashOpen.defaultLeftmost`，默认开）：个人仓库总是开在最左边的可见页——遇到文件夹就打开最左文件夹里的
    第一页——而不是你上次看的那一页。
  - **按住 `Shift` 开通货页**（`stashOpen.shiftOpensCurrency`，默认开）：点仓库时按住 `Shift`，直接开到通货页（即使它
    在文件夹里）。
  - **页签列表默认收起**（`stashOpen.collapseTabList`，默认开，需 LECE）：打开仓库时自动收起 PoE 右上角的仓库页签抽屉，
    这样它不会挡住屏幕，直到你手动打开。
- **传奇副本溢出页（`uniqueCopies`）：** 已经在传奇仓库页里的重复传奇，会自动被转进一个名为 `Unique Copies` 的四格页
  （自动创建）。从传奇页取出一件传奇时，会自动从 `Unique Copies` 里补上那个格子。
- **背包与仓库页整理：** 按尺寸、类别与类型，把背包（`/qol sort`）或当前网格仓库页（`/qol sorttab`）装箱排整齐。
- **交易本页（`/qol vendor`）：** 一次把当前普通、高级或四格页里的东西全卖掉，带两次按下的确认保护（`vendorConfirm`，
  默认开）。
- **3 合 1 地图升级（`/qol maps`）：** 在地图仓库页里自动把符合条件的地图 3 合 1 升级（稀有度、腐化开关与最高阶都在
  `maps` 下配）。
- **按过滤器拾取（`/qol loot`）：** 从 `Documents\My Games\Path of Exile` 读你当前的 `.filter` 文件，把过滤器显示的掉落
  （以及金币）拉到脚下。
- **自动收金币（`loot.autoCollectGold`、`/qol autogold [on|off]`）：** 让金币不再掉在地上；击杀、箱子、保险箱与遭遇战产生的
  金币直接进仓库，并用原生金币弹窗提示。
- **自动清除隐藏掉落（`loot.autoRemoveHidden`、`/qol autohide [on|off]`）：** 自动清除被当前过滤器隐藏的地面物品（放过金币、
  任务物品、玩家自己丢的，以及可选的被隐藏传奇与技能/辅助宝石）。
- **自动存通货、碎片与圣甲虫（`loot.autoStashCurrency`、`/qol autostash [on|off]`）：** 自动拾取并存入通货类掉落（宝珠、卷轴、
  碎片、圣甲虫、精华、化石、共振器、油、催化剂、破片、裂隙石、迷乱宝珠、命运卡、孵化器、宝库钥匙）到对应仓库页，另有只
  存过滤器显示物品的模式。
- **免卷轴的传送门键（`freePortalKey`、`/qol portal`）：** 从 PoE 的 `production_Config.ini` 读你自己的**使用传送卷轴**键位，
  直接开门，不需要也不消耗传送卷轴。
- **解锁全部工艺台配方（`/qol recipes`）：** 解锁当前联赛的全部工艺台配方，并把标记实时同步给客户端。
- **拾取价格弹窗（`prices.*`）：** 用**实时经济**的浮士德汇率，以原生游戏内浮动弹窗显示物品价值（`1+` 混沌石）。
  每个角色的开关状态存在 `data/mods/qol/prices.json`。
- **可选的物品需求（`requirements.*`，默认全关）：** 可开关地忽略装备的物品等级或力量/敏捷/智力需求。

## 设置与客户端说明

- 每个功能与阈值都能在启动器的**模组**设置面板（`settings.json`）或 `data/mods/qol.json` 里配，玩着的时候热重载也没问题。
- 开着 **LECE** 时，`qol.Client.dll` 会在 HUD、背包与仓库面板里挂上轻量的、事件驱动的按钮（空闲时完全不逐帧轮询），
  绑定 PoE 的传送门键位，并在打开仓库时收起页签抽屉。没有 LECE 时，所有动作仍然可以用 `/qol` 聊天命令完成。

## 官方 LocalExile 版里没有 / 被停用的功能

相比 EX-citing 构建版，下面这些功能依赖 EX-citing 的 ContentPatch 或服务端钩子，在这个官方 LocalExile 发布版里
**被停用 / 没有包含**：

- **65,000 堆叠上限**（`stackSize` / `content/stacks.json` 的 ContentPatch）—— *已停用 / 未包含*
- **自定义宝珠弹窗图标与通货页 ContentPatch**（`content/popups.json`、`content/currencytab.json`）—— *已停用 / 未包含
  （默认用原生金币弹窗图标）*
- **武器手持规则绕过**（`requirements.anyHands`、`requirements.twoHandedOffHand`）—— *已停用 / 未包含（物品等级与力量/敏捷/智力
  需求的开关是有的；属性开关同时作用于装备与宝石）*
- **LECE 丰收制作面板（`Harvest.ui`）与替代品质宝石面板（`Gems.ui`）** —— *已停用 / 未包含*
- **跨模组提示转发（`toasts`）** —— *已停用 / 未包含*
- **地图装置的 `/qol open`（`openmap`）命令** —— *已停用 / 未包含*
