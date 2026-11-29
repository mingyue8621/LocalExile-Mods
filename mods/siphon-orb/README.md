# 虹吸宝珠

新增两种自制工艺通货——**虹吸宝珠**与**充能虹吸宝珠**——带原生重组台风格的词缀选择界面：从一件魔法或稀有物品上挑走一条词缀，再赋到另一件物品上。

## 用法

1. 空白的**虹吸宝珠**来自世界自然掉落的通货池（在 `settings.json` 里可调，默认从 45 级区域开始出现），也可以用 `/siphon give [1..20]` 直接拿。
2. **右键虹吸宝珠 → 左键点击**背包或仓库里任意一件未腐化、未复制的已鉴定魔法或稀有物品。
3. 弹出原生重组台风格的 **`SiphonPicker.ui`** 窗口，列出该物品上所有固定词缀（按流放之路的格式显示数值）。选一条非破碎词缀并点**虹吸词缀**：服务端把这条词缀从来源物品上移除、消耗 1 颗空白宝珠，并在背包里生成一颗常驻的**充能虹吸宝珠**（`堆叠数 = 1`），原生悬浮提示里直接显示偷到的词缀（存在 `characters.db` 里）。
4. **右键充能虹吸宝珠 → 左键点击**第二件魔法或稀有物品。**`SiphonPicker.ui`** 会以**赋值**模式打开，把存着的词缀显示在目标物品的固定词缀上方，并自动锁住破碎词缀、重复词缀组，以及会超出前缀/后缀上限的栏位。选一条能放的词缀并点**替换词缀**即可赋上去（默认保留原始 roll 数值），同时消耗掉这颗充能宝珠。

## LECE 客户端插件与可组合的 `.datpatch.json`

本模组为 LECE（LocalExile Client Extender，`sdkVersionRange: ">=1.2.3 <2.0.0"`，完全不申请 `rawAccess`）的**双半身**模组：

- **装了 LECE（`Client/` → `siphon-orb.Client.dll` + `client-assets/`）：**
  - `client-assets/patches/siphon-orb.datpatch.json` 通过 Waypoint 的 `DatPatchMerger` 干净地追加 `ItemVisualIdentity`、`BaseItemTypes`、`CurrencyItems` 行，不会覆盖任何原版通货行，并可与其它 `.datpatch.json` 模组并存。
  - `client-assets/Metadata/Items/Currency/Mods/siphon-orb/*.it` 与 `client-assets/Metadata/UI/Mods/siphon-orb/SiphonPicker.ui` 提供物品定义与重组台风格的词缀选择窗口。
  - `siphon-orb.Client.dll` 在加载时用纯 C# 为两种宝珠现算 78×78 的 PoE 3.29 DX10 RGBA8 `.dds` + `.dds.header` 图标（走 `IFileOverlayService.RegisterVirtualFile`），并通过 `HostRuleset 0xA0`（`channel: "siphon-orb"`）驱动 `SiphonPicker.ui`。
- **没装 LECE 客户端插件（`nativeClient.required = false`）：**
  - 客户端缺少选择器插件时，服务端退回编号式的聊天提示（`/siphon pick <1..N>` 与 `/siphon cancel`）。注意：要在客户端里看到并右键这些追加的自制通货，需要启用 Waypoint 的 `.datpatch.json` 合并（`Client/Mods/.merged-cache/`）并装 LECE。

## 聊天指令

| 指令 | 作用 |
|---|---|
| `/siphon` 或 `/siphon help` | 显示虹吸宝珠的用法 |
| `/siphon give [1..20]` | 把空白虹吸宝珠放进主背包（默认按 `defaultGrantCount` 给） |
| `/siphon pick <1..N>` | 聊天备用：在当前「虹吸」或「赋值」提示里选第 `1..N` 条词缀 |
| `/siphon cancel` | 取消当前的虹吸或赋值提示，不消耗任何宝珠 |

## 设置

可在 Waypoint 里改，或编辑 `data/mods/siphon-orb.json`：

| 设置 | 默认 | 说明 |
|---|---|---|
| `defaultGrantCount` | `5` | `/siphon give` 不写数量时给出多少颗空白虹吸宝珠（`1`–`20`） |
| `allowCrossSlotReplacement` | `true` | 允许存着的前缀替换后缀（或反之），前提是目标物品仍在前缀/后缀上限之内 |
| `preserveExactRolledValues` | `true` | 赋值时保留从来源物品偷来的精确数值；关闭则在词缀的档位区间内重 roll |
| `enableNaturalDrops` | `true` | 把空白虹吸宝珠注册进本服的自然通货掉落池（`DropDataProvider.Default.RegisterOverlay`） |
| `dropWeight` | `25` | 自然掉落在通货池里的相对权重（`0.01`–`100000`） |
| `minAreaLevel` | `45` | 自然掉落的最低区域/怪物等级（`1`–`100`） |
| `maxAreaLevel` | `0` | 可选的等级上限（含，`0` 表示不限） |
| `sources` | `MonsterKill`、`Container`、`Strongbox`、`BossBonus`、`MapCurrency` | 允许自然掉落的来源 |
| `monsterRarity` | `Normal`、`Magic`、`Rare`、`Unique`、`Boss` | 允许掉落的怪物稀有度与首领类型 |

## 兼容性

适用于 LocalExile **0.7.1-beta** 或更高（用 `ItemCatalog.RegisterOverlay` 与 `DropDataProvider.Default.RegisterOverlay` 做运行时覆盖，不改动 SQLite）。要用自制通货的外观、悬浮提示与原生重组台风格选择界面，请通过 Waypoint 安装并启用 LECE **1.2.3** 或更高。
