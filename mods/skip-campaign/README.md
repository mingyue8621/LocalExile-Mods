# 跳过剧情

在流放之路 3.29 的角色创建界面加一个**跳过剧情**开关（默认不勾选），新角色可直接出生在终局等级、位于**卡鲁海岸**，
并自动应用剧情任务标记、天赋技能书、奇塔弗抗性罚值、传送点、洗点、迷宫升华试炼以及初始金币。

## 可选的 LECE 客户端插件

这是一个面向 LECE（原 NativeMods，即 LocalExile Client Extender）的**双端模组**（`nativeClient.required = false`，
不需要任何 `rawAccess`）：

- **配合 LECE 1.2.4 或更高版本（`Client/` -> `skip-campaign.Client.dll` + `client-assets/`）：**
  - 直接把**跳过剧情**复选框注入每个赛季选择卡片（经 `ScreenSlot.LeagueCardModes` 的 `LeagueOverlay`）与创建角色栏
    （`ScreenSlot.CreateCharacterBar`）。它们表现一致，都作用于正在创建的角色，无论它属于哪个赛季。
  - 勾选时给发出的 `C→S 0x12`（`CreateCharacter.S78`）打上 `|nm:skip_campaign=1` 标记；创建成功后复位复选框，创建
    失败（例如名字已被占用）则保留勾选状态。
  - 让新角色按配置等级直接出生在卡鲁海岸，并置 `SuppressStartKit = true`（不再闪一下暮光海滩）；首次登录时应用全部
    一次性进度，并弹出绿色的 **Campaign Skipped** HUD 提示。
- **不装 LECE（原版客户端）：**
  - 服务端模组开箱即用，`/skipcampaign apply` 提供完全相同的一次性进度并传送到卡鲁海岸。

## 注意事项

- 勾选**跳过剧情**创建的角色**没有任何物品**：没有初始武器、宝石、药剂或卷轴。`/skipcampaign apply` 则保留角色原有
  物品不动。
- 通过 Waypoint 导入 PoB 时，新授予的任务天赋点会顶替已有的额外天赋点（顶替数量以新授予的点数为限）。存档里导入点与
  手动点是合并计算的，所以只保留超出新授予数的那部分；没有导入过 PoB 的角色，手动加的点全部保留。
- 初始金币发放到赛季共享仓库，**每个被跳过的角色各发一次**，所以玩家可以不断开新角色重复领取。共享服务器上请把
  `startingGold` 设为 `0`。
- 只发放升华点数，升华职业仍需在迷宫中选定。`grantAscendancyTrials` 同时会完成升华试炼，因此迷宫可直接进入。
- 跳过被拒绝时（已禁用，或该赛季没有已通关角色），角色按正常流程开始，并在聊天栏说明原因。
- 当 LocalExile 使用链接的 Client 目录时，Waypoint 不会安装带客户端部分的模组。

## 聊天命令

| 命令 | 作用 |
|---|---|
| `/skipcampaign` 或 `/skipcampaign status` | 显示当前设置、本角色是否已跳过剧情、以及 LECE 客户端插件是否已连接 |
| `/skipcampaign apply` | 原版客户端兜底：对当前角色应用配置好的跳过剧情进度（遵守 `enabled` 与 `requireLeagueCompletion`），并传送到起始城镇 |

## 设置

可在 Waypoint 或 `data/mods/skip-campaign.json` 中修改：

| 设置 | 默认 | 说明 |
|---|---|---|
| `enabled` | `true` | 是否在角色创建与 `/skipcampaign apply` 时启用跳过剧情 |
| `requireLeagueCompletion` | `false` | 要求同一赛季（遵守 SSF 与硬核死亡隔离）中至少有一个存活角色等级达到或超过 68 级，或已在卡鲁海岸 |
| `startingAreaId` | `2_11_endgame_town` | 首次登录前指定的起始城镇 `WorldAreas` Id（卡鲁海岸）；非城镇的 Id 会被忽略并改用默认值 |
| `startingLevel` | `68` | 起始角色等级（`1`–`100`） |
| `grantCampaignPassiveBooks` | `true` | 发放第 1–10 章全部技能书任务标记（`+23` 天赋点；盗贼任务保持未选，仍可自选） |
| `grantAscendancyTrials` | `true` | 首次登录时完成普通、残酷、无情三档升华试炼，并发放对应迷宫的升华点（`6` 点） |
| `startingGold` | `50000` | 每个被跳过角色首次登录时计入赛季共享仓库的金币（`0`–`10000000`） |
| `refundPoints` | `20` | 首次登录时发放的最低洗点数量（`0`–`255`） |

## 兼容性

兼容 LocalExile **0.7.0-beta** 与 **0.7.1-beta**（需要
[LocalExile PR #1620](https://github.com/LocalExile/LocalExile/pull/1620) 合入的 `GameEvents.CharacterCreated` 与
`IPlayerWorld` 进度钩子）。要启用客户端内的创建角色复选框，请在 [Waypoint](https://github.com/LocalExile/Waypoint/pull/54)
中开启 LECE（原 NativeMods）。
