# we — 按你指定的词缀生成「看守之眼」与「崇高视界」

一个 LocalExile **脚本模组**。把本文件夹丢进 `Mods\Binaries\`，Gateway 加载时便会编译 `we.cs`；无需构建，也不涉及
.NET SDK。

游戏自带的物品生成器做不出这两件：它只掉传奇的外观和所选词缀，出来的宝石就变成普通棱彩宝石配随机光环词缀。本模组
直接构建物品，与传奇图鉴的做法一致——先基座、传奇外观、传奇名称，再三条固定词缀，最后把你点名的光环词缀按其数值
区间的上限补上。

## 命令

| 命令 | 作用 |
|---|---|
| `/we <词缀>[=值] <词缀>[=值] [词缀[=值]]` | 生成带 2–3 条光环词缀的「看守之眼」。物品等级 86，使用传奇图标与名称。所有词缀取区间上限；给某条加上 `=12` 可指定数值（一条词缀含多个数值时写作 `=60,90`）。三条固定词缀恒为 +(4-6)% 最大能量护盾、+(4-6)% 最大生命、+(4-6)% 最大魔力。 |
| `/we list` | 列出它支持的 87 条光环词缀 id |
| `/sv <光环>[=值]` | 生成对应光环的「崇高视界」（`/sv Zealotry` 即 `SublimeVisionZealotry`）。物品等级 84。数值默认取上限，除非你指定提高效果量：`/sv Zealotry=32`。 |
| `/sv list` | 列出它支持的 17 种光环 |

物品总是落在背包第一处空闲的 12×5 格，随后聊天栏会逐条列出每个词缀 id 与其掷出数值，写错立刻就能看出来。

典型用法：

```
/we GraceIncreasedMovementSpeed HatredColdPenetration ZealotryCastSpeed
/we GraceIncreasedMovementSpeed=12 HatredColdPenetration=25
/we HatredAddedColdDamage=60,90 ZealotryCastSpeed
/sv Zealotry
/sv Zealotry=32
```

回显形如（真实日志片段）：

```
Watcher's Eye: IncreasedEnergyShieldPercentUnique__2_ implicit: 136 6; MaximumLifeUnique__9 implicit: 126 6;
MaximumManaUnique__4 implicit: 130 6; GraceIncreasedMovementSpeed explicit: 7291 15; HatredColdPenetration explicit: 7302 15
Sublime Vision: SublimeVisionZealotry explicit: 16426 1, 16449 1, 15277 40
```

## 面板

`local-gm-web` 的面板带两张卡片会调用这些命令（`/we` 与 `/sv`），每种光环一个下拉框用于筛选词缀列表。没有本模组时，
卡片仍会显示，但命令不起作用。本模组不依赖该仓库——直接在聊天里手动输入 `/we` 与 `/sv` 一样可用。

## 兼容性

针对 LocalExile 0.6.1-beta 编写（客户端 3.29.3c / 3.29.3d）。`we.cs` 只引用脚本模组加载器所暴露的
`GameServer.Modding`、`GameServer.Core`、`GameServer.Gateway` 类型：`IMod`、`Program`、`GameEvents.Command`、
`ItemCatalog`、`PlayerInventories`、`UniqueJewelVisuals`。
