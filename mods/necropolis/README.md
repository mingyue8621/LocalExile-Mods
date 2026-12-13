# 亡者之城打造与棺木

为 LocalExile 实现亡者之城（Necropolis）赛季的核心尸体打造机制。

不必再跑一个独立的坟场实例：所有棺木管理与打造都在一个干净的、PoE 风格的 2D 界面里完成——含 64 格太平间坟场
（有相邻链与实时基座/词缀预览）和自适应棺木柜网格（多层标签筛选）。打开方式：`/necro_morgue`、与**殡葬人阿里莫尔**
对话、在藏身处点击**亡者之城柜**，或藏身处技能栏旁的紧凑棺木图标。

在设置里开启磁吸自动拾取后，装满的棺木会在可配置的半径内被自动拾取并直接存入棺木柜，同时弹一条简短的 HUD 提示——
它们不会再像原赛季那样把背包塞满。*（阿里莫尔的提灯与全焰余烬被有意略去，以便专注在确定性打造上。）*

> [!IMPORTANT]
> **安装、启用或停用本模组都需要重启服务端**，因为它在服务端启动时会执行 `sql/updates/world/` 里的 SQL 迁移。

## 功能

- **64 格太平间坟场与预估打造结果：** 把装满的棺木放进可交互的 14×7 坟场网格（64 格），享受相邻、同行、同列效果链、
  智能自动埋葬聚类、实时 `Tier Rating`（`cuts up to T#`）、`Active Craft Modifiers`，以及按需运行的蒙特卡洛词缀概率
  **Estimate Result**。
- **拖放与实时相邻预览：** 直接从太平间打造侧栏把棺木拖到坟场格子上，实时高亮受影响的相邻/同行/同列，并实时显示绿色
  加成 `(+N)` / `(+N%)`。
- **快速埋葬（「涂抹」模式）：** 选中一叠棺木，按住鼠标左键划过空的坟场格子，即可每格快速埋入一件。
- **自适应棺木柜与自动删除：** 全宽响应式网格，支持多层筛选（搜索、尸体类别、基座标签、词缀类型
  `All`/`More`/`Tier Rating`/`Scarcer`，以及 `More Tags` / `Reset Filters`）、批量删除，以及按标签/子标签规则与最低
  `iLvl` 阈值生效的**自动删除被筛出的棺木**。
- **磁吸自动拾取：** 在可配置半径内自动收集掉落的装满的棺木并直接进棺木柜，同时显示可自定义的 HUD 提示
  （`+ Coffin Stored: ...`）。
- **太平间快捷入口与 `Esc` 导航：** 点击技能栏旁的 HUD 棺木图标直接打开太平间打造，任何时候按 `Esc` 都能干净地关闭
  模态窗口并把焦点交回游戏。
- **藏身处集成：** 与**殡葬人阿里莫尔**对话（`Visit Necropolis` / `View Necropolis Corpses`）、点击藏身处设施
  **亡者之城柜**、使用技能栏旁的紧凑棺木控件，或执行 `/necro_morgue`。
- **奖励盘：** 持久保存的打造产物输出，支持分裂、拆分、镜像与额外复制这几种结果。
- **账号与赛季隔离：** 所有太平间坟场布局、棺木柜库存、奖励盘与自动删除筛选都按账号和赛季存放在
  `data/mods/necropolis/` 下。

保留类词缀在打造时一定被消耗，即使合并后的保留概率达到 100%。传奇掷出成功时，给予所选亡者之城家族对应的奖励。

## 聊天命令

- `/necro_morgue` —— 打开 2D 太平间打造与棺木柜界面（未连接 LECE 时改为在聊天栏打印摘要）。
- `/necro_morgue claim` —— 把已完成的打造奖励领取到背包，LECE 停用时同样可用。

## 设置

Waypoint 设置的是服务端默认值。游戏内的自动拾取与提示时长控件会按你的账号与赛季覆盖这些默认值。

| 设置 | 默认 | 说明 |
|---|---|---|
| `coffin_drop_rate_multiplier` | `1.0` | 怪物掉落装满棺木基础概率的倍率（`0.1–5.0`，步长 `0.1`）。 |
| `boss_guaranteed_coffin` | `true` | 击杀地图首领或剧情首领时保证至少掉落一件装满的棺木。 |
| `auto_collect_coffins` | `true` | 自动拾取半径内掉落的装满棺木，直接存入棺木柜。 |
| `auto_collect_radius` | `140` | 磁吸自动拾取的半径（游戏单位，`50–300`，步长 `10`）。 |
| `toast_duration_sec` | `3.5` | 自动拾取提示弹窗的持续秒数（`0.0–10.0`，步长 `0.5`；`0.0` 即关闭）。 |
| `adjacency_effect_multiplier` | `1.0` | 坟场相邻、同行、同列加成的倍率（`0.5–2.0`，步长 `0.1`）。 |
| `show_hideout_widget` | `true` | 在藏身处技能栏左侧显示紧凑的亡者之城棺木图标控件。 |
| `enableMonsterDrops` | `true` | 允许被击杀的怪物掉落带亡者之城打造词缀的装满的棺木。 |
| `coffinDropChancePct` | `3.0` | 普通怪物掉落装满棺木的基础百分比概率（`0–100`，步长 `0.5`）。 |
| `debugLogging` | `false` | 把亡者之城目录加载与棺木掉落写进 Gateway 控制台。 |

模组的柜子与游戏原生柜子是分开的。把原生棺木放进柜子前，先移到背包里。

## 安装

> **需要重启服务端：** 本模组在 `sql/updates/world/` 里带世界库迁移，因此**安装、启用或停用 `necropolis` 都需要重启
> 服务端**，让数据库更新器在启动时干净地跑完。

### 通过 Waypoint
1. 在 Waypoint 的**浏览**面板里加入本模组仓库地址（或从磁盘安装 `necropolis-1.0.7.zip`）。
2. 在**模组**页启用 **亡者之城打造与棺木**。
3. **重启服务端**，让 `sql/updates/world/` 的迁移在启动时应用。

### 手动安装
1. 把 `necropolis-1.0.7.zip` 解压到 LocalExile 目录下的 `Mods/Binaries/necropolis/`（让 `mod.json`、`necropolis.dll`、
   `necropolis.Client.dll`、`settings.json`、`icon.png`、`README.md` 与 `sql/` 都位于 `Mods/Binaries/necropolis/` 内）。
2. **重启 LocalExile（`LocalExile.exe`）**，让 Gateway 加载模组并应用 `sql/updates/world/` 迁移。
3. 要游戏内的 2D 界面，请在 Waypoint 中确保已启用 **LECE（NativeMods）**（`sdkVersionRange: >=1.6.0 <2.0.0`，
   客户端版本 `3.29.3c` / `3.29.3d`）。

### 客户端界面排障（手动配置客户端）
Waypoint 偶尔只安装服务端文件而跳过客户端文件夹。如果游戏内的 2D 太平间/柜子界面打不开：
- **从 Release / Binaries：** 把 `LocalExile/Mods/Binaries/necropolis/`（或 `necropolis-1.0.7.zip`）里的
  `necropolis.Client.dll` 复制到 `LocalExile/Client/Mods/necropolis/`，最终路径为
  `LocalExile/Client/Mods/necropolis/necropolis.Client.dll`。
- **从源码：** 执行
  `dotnet build mods/necropolis/Client/necropolis.Client.csproj -c Release -p:NativeModsRoot=<LECE 路径> -p:LocalExileRoot=<LocalExile 路径>`
  （或把编译出的 `necropolis.Client.dll` 复制到 `LocalExile/Client/Mods/necropolis/`）。

## 兼容性

- **LocalExile：** `0.7.4-beta`（需要 [LocalExile #2236](https://github.com/LocalExile/LocalExile/pull/2236) 的原生
  装满棺木序列化）
- **客户端版本：** `3.29.3c`、`3.29.3d`
- **LECE SDK：** `>=1.6.0 <2.0.0`（可选；停用时优雅降级）
