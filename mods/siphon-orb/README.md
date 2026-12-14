# 虹吸宝珠

新增两种自制打造通货——**虹吸宝珠**与**充能虹吸宝珠**——配原生重组台风格的词缀选择界面，可以把一件魔法或稀有物品上指定的显式词缀「偷」下来，再赋到另一件物品上。

## 用法

1. 从世界自然掉落获取空的**虹吸宝珠**（在 `settings.json` 里可配，默认从区域等级 45 开始掉），或用 `/siphon give [1..20]`。自然掉落与 `/siphon give` 都有门槛：只有在连上必需的 LECE `siphon-orb` 客户端插件时，虹吸宝珠才会掉落或生成。
2. **右键虹吸宝珠 → 左键**背包、已解锁的扩展背包或打开且允许的个人仓库页里一件未腐化、未镜像、已鉴定的魔法或稀有物品。
3. 原生重组台风格的 **`SiphonPicker.ui`** 弹窗会干净地出现在背包左侧（不挡源物品），列出该物品上的每条显式词缀，带真实的词缀阶级与格式化后的流放之路属性文本。默认什么都不选——挑一个可用词缀，看清后果与宝珠消耗预览，再点**虹吸词缀**（或按 **Escape** / **取消**放弃，不消耗宝珠）。服务端会原子地把该词缀从源物品上移除（清掉 Hinekora's Lock 的预见状态），消耗 1 颗空宝珠，并把一颗持久的**充能虹吸宝珠**（`堆叠数 = 1`）放进主背包，悬停提示里显示偷到的词缀。
4. **右键充能虹吸宝珠 → 左键**一件兼容的魔法或稀有物品。**`SiphonPicker.ui`** 以**赋加**模式打开，把存着的词缀显示在目标物品显式词缀的上方，并自动锁住：裂解词缀、同一词缀组、以及会超出该物品前缀/后缀上限的槽位。默认情况下，赋加要求存着的词缀与目标物品的类别/域/标签兼容（可用 `allowCrossClassImbue` 放开）。挑一个可用槽位点**替换词缀**，词缀就赋上去，充能宝珠被消耗。
5. **Shift 连做**：拿着**空虹吸宝珠**时按住 **Shift**，会自动找下一叠可用的空宝珠（先是同一个打开的非公开仓库页，再是随身背包，最后是其它打开的非公开仓库页）。**充能虹吸宝珠刻意不支持** Shift 连做，因为每颗充能宝珠存的是不同词缀——请右键你要用的那一颗。

### 打造限制

只能搬移显式前缀与后缀。裂解、仍在纱幕中与受保护的词缀锁住不动；合成基底的自带词缀留在基底上。之前虹吸过的物品只要还剩可用词缀，就能再次使用。结果必须遵守词缀组、前缀与后缀上限、工艺词缀上限以及物品等级要求。开启 `allowCrossClassImbue` 会绕过常规的类别、域与标签校验，包括势力要求。

移动或更换任何一件物品（包括那叠宝珠）都会让选择失效，改动之后要重新打开选择界面。保存之前，服务端会把两件物品再校验一遍，然后把打造结果与通货变动一起写入。

## LECE 客户端插件与可组合的 `.datpatch.json`

这是**必须装 LECE 的双半边模组**（`nativeClient.required: true`，`sdkVersionRange: ">=1.6.11 <2.0.0"`，不需要 `rawAccess`）：

- `client-assets/patches/siphon-orb.datpatch.json` 通过 Waypoint 的 `DatPatchMerger` 追加 `ItemVisualIdentity`、`BaseItemTypes`、`CurrencyItems` 行，不覆盖任何原生通货行，并用运行时动态行解析（`IContentRegistry.TryResolveRow`）与其它 `.datpatch.json` 模组共存。
- `client-assets/Metadata/Items/Currency/Mods/siphon-orb/*.it` 与 `client-assets/Metadata/UI/Mods/siphon-orb/SiphonPicker.ui` 提供物品定义与原生 1120×1120 VU 的重组台风格词缀选择窗口。
- `siphon-orb.Client.dll` 在加载时用纯 C# 为两种宝珠生成 78×78 的 POE 3.29 DX10 RGBA8 `.dds` + `.dds.header` 图标（走 `IFileOverlayService.RegisterVirtualFile`），并通过 `HostRuleset 0xA0`（`channel: "siphon-orb"`）驱动 `SiphonPicker.ui`，借助共享的 `GatewayBridgeBus` 协调，所以 `/mod_reload siphon-orb` 不会打断客户端就绪状态。

## 安全卸载

> [!WARNING]
> **空虹吸宝珠与充能虹吸宝珠是用「模组启用期间注册的自定义物品类型哈希」存进角色库与仓库库的。** 如果还有角色或仓库页带着虹吸宝珠就停用或移除 `siphon-orb`，LocalExile 可能报 `UnknownSavedItemException` 而读不了那份存档。

停用或卸载 `siphon-orb` 之前，在每个持有虹吸宝珠的角色/联赛上执行内置清理：

1. `/siphon purge`（或 `/siphon uninstall-purge`）—— 扫描角色背包与可访问的联赛仓库（个人、商人、已授权的公会仓库），报告将删除多少空宝珠与充能宝珠。
2. `/siphon purge confirm` —— 30 秒内确认这次扫描。如果宝珠集合或任一叠发生变化，需要重新扫描。清理前先取消预留物品。用 `/siphon cancel` 中止。
3. 在其它带着虹吸宝珠的角色上重复，然后就可以干净地停用或移除模组了。

## 聊天指令

| 指令 | 作用 |
|---|---|
| `/siphon` 或 `/siphon help` | 显示虹吸宝珠用法。 |
| `/siphon give [1..20]` | 发放空虹吸宝珠到主背包（默认 `defaultGrantCount`；需要 LECE 客户端插件）。 |
| `/siphon pick <1..N>` | 在当前「偷取」或「赋加」提示里选中第 `1..N` 条词缀。 |
| `/siphon cancel` | 取消进行中的偷取/赋加提示或待确认的清理，不消耗也不删除任何东西。 |
| `/siphon purge` / `/siphon uninstall-purge` | 扫描角色背包与可访问仓库里的虹吸宝珠，并进入 30 秒删除确认。 |
| `/siphon purge confirm` | 从角色与可访问的联赛仓库里永久删掉所有空虹吸宝珠与充能虹吸宝珠，以便安全停用模组。 |

## 设置

可在 Waypoint 里改，或改 `data/mods/siphon-orb.json`：

| 设置 | 默认 | 说明 |
|---|---|---|
| `defaultGrantCount` | `5` | `/siphon give` 不带数量时发放的空宝珠数（`1`–`20`）。 |
| `allowCrossSlotReplacement` | `true` | 允许存着的前缀替换后缀（或反之），前提是目标物品仍在前缀/后缀上限之内。 |
| `allowCrossClassImbue` | `false` | 允许把存着的词缀赋到该词缀本来不会出现的物品类别/域/标签上（`false` 时只允许兼容的类别与域）。 |
| `preserveExactRolledValues` | `true` | 赋加时保留从源物品偷来的整数数值；`false` 时在该词缀的阶级范围内重 roll。 |
| `enableNaturalDrops` | `true` | 把空虹吸宝珠注册进 LocalExile 的自然通货掉落池（`DropDataProvider.Default.RegisterOverlay`）。 |
| `dropWeight` | `25` | 自然掉落的通货池相对权重（`0.01`–`100000`）。 |
| `minAreaLevel` | `45` | 自然掉落的最低区域/怪物等级（`1`–`100`）。 |
| `maxAreaLevel` | `0` | 可选的最大区域/怪物等级上限（`0` = 不限）。 |
| `sources` | `MonsterKill`、`Container`、`Strongbox`、`BossBonus`、`MapCurrency` | 允许的自然掉落来源。 |
| `monsterRarity` | `Normal`、`Magic`、`Rare`、`Unique`、`Boss` | 允许的怪物稀有度与 Boss 类型。 |

## 兼容性

面向 LocalExile **0.8.0-beta**，通过 Waypoint 需要 **LECE 1.x 系列 1.6.11 或更高**。上游的发布构建用工作流里有的 1.5.0 SDK 包编译；运行期要求是为了选择界面用到的原生 UI 与桥接功能。
