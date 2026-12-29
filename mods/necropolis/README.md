# 亡者之城打造与棺木

为 LocalExile 实现亡者之城联赛的核心「尸体打造」机制。

不用专门跑一趟墓地副本：所有棺木管理与打造都在一个干净的、POE 风格的 2D 界面里完成 —— 包含 64 格的停尸房墓地（带相邻/同行/同列连锁与实时的基底、词缀预览），以及一个自适应、支持多层标签筛选的棺木柜。打开方式：`/necro_morgue`、与 **殡葬人 Arimor** 对话、点藏身处里的 **亡者之城柜**，或点藏身处技能栏旁边的小棺木图标。

在设置里开启磁吸自动拾取后，装满的棺木会在可配置半径内自动拾起并直接存进棺木柜，同时弹一条简短的 HUD 提示 —— 它们再也不会像原版联赛那样把背包塞满。（Arimoor 的灯笼与全焰余烬**有意不做**，以保持确定性打造的焦点。）

> [!IMPORTANT]
> **安装、启用或停用本模组都需要重启服务器**：服务器启动时会执行 `sql/updates/world/` 里的 SQL 迁移。

## 功能

- **64 格停尸房墓地与打造结果预估**：把装满的棺木放进 14×7 的交互网格（64 格），有相邻、同行、同列的效果连锁，支持智能自动掩埋聚簇、实时 `Tier Rating`（`cuts up to T#`）、`Active Craft Modifiers`，以及按需用蒙特卡洛算法算词缀概率的**预估结果**。
- **拖拽放置与实时相邻预览**：直接从侧栏棺木柜把棺木拖到墓格上，实时高亮受影响的邻居/行/列，并显示绿色加成 `(+N)` / `(+N%)`。
- **快速放置（「涂」模式）**：选中一叠棺木，按住左键在空墓格上扫过，一格埋一具。
- **自适应棺木柜与自动删除**：全宽响应式网格，多层筛选（搜索、尸体类别、基底标签、词缀类型 `全部`/`更多`/`Tier Rating`/`更稀有`，以及 `更多标签` / `重置筛选`），支持批量删除，以及带标签/子标签规则与最低 `iLvl` 阈值的**按筛选自动删除**。
- **磁吸自动拾取**：在可配置半径内自动收集掉落的装满棺木，直接进棺木柜，并弹出可自定义的 HUD 提示（`+ 已收棺木：...`）。
- **随时进停尸房与 `Esc` 返回**：点技能栏旁的 HUD 棺木图标直接打开打造界面；任何时候按 `Esc` 都能干净地关掉弹窗并把焦点还给游戏。
- **藏身处整合**：与 **殡葬人 Arimor** 对话（`参观亡者之城` / `查看亡者之城尸体`）、点藏身处里的 **亡者之城柜**、用技能栏旁的小棺木控件，或执行 `/necro_morgue`（`/necro_morgue claim` 仍可用）。
- **奖励托盘**：持续保存打造产出的物品，支持裂解、分裂、镜像与额外复制这几种结果。
- **账号与联赛隔离**：墓地的所有布局、棺木柜内容、奖励托盘与自动删除筛选都按账号与联赛存在 `data/mods/necropolis/` 下。

打造时保留类词缀会被消耗，即使合成的保留概率达到 100%。独特 roll 成功会发放所选亡者之城系列对应的奖励。

## 聊天指令

- `/necro_morgue` —— 打开 2D 打造与棺木柜界面（LECE 没连上时改为打印一段聊天摘要）。
- `/necro_morgue claim` —— 把可领的打造奖励收进背包，LECE 停用时也能用。

## 设置

服务端默认值在 Waypoint 里设。游戏内的自动拾取与提示时长会按你的账号与联赛覆盖这些默认值。

| 设置 | 默认 | 说明 |
|---|---|---|
| `language` | `zh-CN` | 显示与回复语言：`zh-CN`（简体中文，本服默认）或 `en`（英文）。 |
| `coffin_drop_rate_multiplier` | `1.0` | 怪物掉落装满棺木的基础概率倍数（`0.1–5.0`，步进 `0.1`）。 |
| `boss_guaranteed_coffin` | `true` | 击杀地图或剧情 Boss 时至少掉一具装满的棺木。 |
| `auto_collect_coffins` | `true` | 半径内掉落的装满棺木自动拾起并直接进棺木柜。 |
| `auto_collect_radius` | `140` | 磁吸自动拾取半径（游戏单位，`50–300`，步进 `10`）。 |
| `toast_duration_sec` | `3.5` | 自动拾取提示显示秒数（`0.0–10.0`，步进 `0.5`；`0.0` 关闭）。 |
| `adjacency_effect_multiplier` | `1.0` | 墓地相邻、同行、同列加成的倍数（`0.5–2.0`，步进 `0.1`）。 |
| `show_hideout_widget` | `true` | 在藏身处技能栏左侧显示小棺木图标控件。 |
| `enableMonsterDrops` | `true` | 允许被击杀的怪物掉落带亡者之城打造词缀的装满棺木。 |
| `coffinDropChancePct` | `3.0` | 普通怪物掉落装满棺木的基础百分比概率（`0–100`，步进 `0.5`）。 |
| `debugLogging` | `false` | 把亡者之城目录加载与棺木掉落写进网关控制台。 |

模组自带的柜子与游戏原生的柜子互不相通：原生棺木要先拿进背包，才能存进模组柜子。

## 语言

`language` 设置决定模组的显示与回复语言，本服默认 `zh-CN`（简体中文），可选 `en`：

- `zh-CN`（默认）—— 简体中文：服务端聊天回复、提示、亡者之城打造属性文字，以及 LECE 客户端插件绘制的所有窗口、提示与通知。
- `en` —— 原始英文文本。

服务端会随每次停尸房状态发送所选语言；LECE 客户端插件切换文字，并在中文启用时加载游戏自带中文字体（`Art/2DArt/Fonts/hkyt.ttf`）。若字体不可用，客户端显示回退英文并通知服务端发送英文字段。LECE 仍可选：没有客户端插件时聊天与命令回复仍跟随设置，但 2D 界面不会打开。部分提示中的怪物种类标识保持游戏 id；LECE 宿主标签标题因其字体无法接收模组字体而保持英文，标签内容与模组绘制的状态提示使用中文。所有中文文案都内置在模组 DLL 中，运行时不读取游戏数据转储或其它模组文件。

## 安装

> **必须重启服务器**：本模组带 `sql/updates/world/` 里的世界库迁移，**安装、启用或停用 `necropolis` 都要重启服务器**，让数据库更新器在启动时干净地跑完。

### 通过 Waypoint
1. 在 Waypoint 的**浏览**面板里加入模组仓库地址（或从磁盘装 `necropolis-1.4.12.zip`）。
2. 在**模组**页启用**亡者之城打造与棺木**。
3. **重启服务器**，让 `sql/updates/world/` 的迁移在启动时应用。

### 手工安装
1. 把 `necropolis-1.4.12.zip` 解压到 LocalExile 目录的 `Mods/Binaries/necropolis/`（让 `mod.json`、`necropolis.dll`、`necropolis.Client.dll`、`settings.json`、`icon.png`、`README.md` 与 `sql/` 都在 `Mods/Binaries/necropolis/` 里）。
2. **重启 LocalExile（`LocalExile.exe`）**，让网关加载模组并应用 `sql/updates/world/` 迁移。
3. 要用 2D 游戏内界面，确认 Waypoint 里启用了 **LECE（原 NativeMods）**（`sdkVersionRange: >=1.6.0 <2.0.0`，客户端 `3.29.3c` / `3.29.3d`）。

### 客户端界面排查（手工装客户端）
Waypoint 偶尔只装服务端文件、漏掉客户端文件夹。如果游戏里打不开 2D 停尸房/柜子界面：
- **从发行包/成品目录**：把 `necropolis.Client.dll` 从 `LocalExile/Mods/Binaries/necropolis/`（或 `necropolis-1.4.12.zip`）复制到 `LocalExile/Client/Mods/necropolis/`，最终路径是 `LocalExile/Client/Mods/necropolis/necropolis.Client.dll`。
- **从源码**：执行 `dotnet build mods/necropolis/Client/necropolis.Client.csproj -c Release -p:NativeModsRoot=<LECE 路径> -p:LocalExileRoot=<LocalExile 路径>`（或把编译出的 `necropolis.Client.dll` 复制到 `LocalExile/Client/Mods/necropolis/`）。

## 兼容性

- **LocalExile：** `0.8.0-beta`、`0.9.0-beta`、`0.9.1-beta` 与 `0.10.0-beta`（需要 [LocalExile #2236](https://github.com/LocalExile/LocalExile/pull/2236) 的原生装满棺木序列化）
- **客户端：** `3.29.3c`、`3.29.3d`
- **LECE SDK：** `>=1.6.0 <2.0.0`（可选；停用时优雅降级）
- **服务端与客户端半边：** 请安装同一 1.4.12 版本的双方文件。较旧的服务端半边不会在状态快照上写入协议版本，客户端会拒绝这些旧快照并显示更新提示。
