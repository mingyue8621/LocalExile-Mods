# 游戏内浮层（`overlay`）

给 LocalExile 做的双端 Dear ImGui + ImPlot 游戏内浮层，以及共享的**模组标签页中枢**，由 **LocalExile-ClientExtender
（LECE）1.6.0+** 驱动，支持 DirectX 12（Windows）与 Vulkan（Linux/Proton）。

没有改装的客户端收不到任何自定义浮层封包，但仍然可以在聊天栏用 `/overlay` 看一份区域与坐标的简要摘要。

连接通知会显示当前连接的 LocalExile 网关。打开 **Status**（状态）可看服务端构建、服务端观察到的网络模式、PoE 版本、LECE SDK 与浮层版本。打包发布版会显示其版本号；playtest 启动器可以带上修订号与本地改动；没有打版本戳的本地构建会显示 `development build`（开发构建）。在服务端观察到对应模式的专用消息之前，网络模式保持未确认；旧版服务端浮层永远不会上报该信息。

## 快捷键

- **`Insert`** —— 开关浮层窗口（只有浮层需要鼠标/键盘时游戏输入才暂停；按住的键会干净地释放）
- **`Home`** —— 抓取一份快照包（`snapshots/<时间戳>/screen.png`、`state.txt`、`log.txt`）
- **`Ctrl+P`** —— 搜索页面与命令；服务端不接受你使用的命令会连同原因一起列出
- **`Ctrl+F`** —— 聚焦当前页的过滤框；该页没有过滤框时聚焦页面列表
- **`Ctrl+PageUp` / `Ctrl+PageDown`** —— 切换带标签页页面的标签；没有标签时切换侧栏页面
- **`Escape`** —— 关闭面板或取消快捷键抓取

## 页面

- **PLAY（游戏）：** `Status`（状态）、`Player`（玩家，含 `Overview` 概览、带 3 秒变动高亮的 `Stats` 属性、`Actions` 动作、`Quest Flags` 任务标记）、`Entities`（实体）
- **MODS（模组）：** 共享的模组标签页中枢 —— 任何调用 `context.Game.Overlay.RegisterTab(...)` 的 LECE 1.6.0+ 模组都会自动出现在这里，不需要引用本模组；没有模组注册时该组隐藏
- **DEBUG（调试）：** `Debug`（`Help` 从 `Program.CommandUsages()` 自动生成的可搜索表单，含 `gm-commands`；`Console` 带历史与 Tab 补全；`World` 世界；`Character` 角色）、`Minimap`（小地图：分块压缩的服务端可行走网格，拖动平移、滚轮缩放、右键传送）、`Sync`（客户端与服务端坐标漂移图）
- **RESEARCH（研究）：** `Packets`（S→C 操作码计数，笔记存到 `packet_notes.tsv`）、`Capture checklist`（抓包清单：内置样例 + `checklists/*.json`，可绑定的穿透快捷键、`markers.jsonl`，浮层隐藏时显示一条紧凑的穿透 HUD 条）、`Timing`（帧毫秒、每帧服务端耗时、每秒封包图）
- **页脚：** `Log`（日志：原生与管理端环形缓冲合并）、`Settings`（设置：UI 缩放、不透明背景、清单 HUD，以及当前使用的服务端权限与文件位置）

侧栏分组可以折叠。浮层会在 `overlay-settings.json` 与 `imgui.ini` 中记住打开的页面、各页标签、折叠的分组与面板大小。

暂时不可用的页面或按钮仍会显示并说明原因：没有服务端浮层、连接仍在建立、服务端停止响应、服务端浮层太旧、服务端设置里被关闭，或账号不在白名单里。`Entities` 与 `Minimap` 会在列表或地图上方说明传送为何被关闭。服务端会自己检查每一次请求；浮层绝不会把被拒绝的命令改从聊天栏发出。

### 玩家 → 概览

把客户端显示的数值与服务端最近上报的数值并排比较，并显示服务端数值的年龄。差异要持续一秒后才会标出，因为服务端的数值总是稍微滞后，而且预测模式会在服务端回应前先移动角色。输入行覆盖鼠标按键、默认技能键与移动键；打字时隐藏按键。

### 玩家 → 动作

按时间倒序列出你自己角色的动作，最多保留最近 5,000 行。

| 显示内容 | 来源 |
|---|---|
| 精确的开始、结束与「从未开始」行 | 客户端自身，需 LECE 具备玩家动作事件且为 PoE 3.29.3d |
| 开始与结束行，且列表上方注有「Client: looked at once per frame」 | 其它构建上逐帧采样。极短的动作可能漏掉，无法得知结束方式，也看不到被拒绝或从未开始的请求 |
| 服务端列 | 服务端半边的记录：收到过哪些请求、发出了哪些开始；按双方共用的动作编号匹配 |

- `Finished` 表示动画自然播完，并不代表技能命中；`Replaced`、`Interrupted` 与 `Stopped` 的动作仍可能命中。
- 按住按键会每秒发起 20 到 30 次新的行走，即使对着墙也一样；列表把整段行走显示为一次开始与一次结束。`Every step` 在客户端自行上报动作时显示所有步骤。
- `Instant` 行只来自服务端半边：像 Frostblink 这样的瞬发技能不占用客户端的动作槽。该行会说明服务端是实际使用了技能，还是只收到了请求（例如在冷却中）。
- `got it, no start` 不一定是拒绝；在预测模式下，服务端从不会告知你自己的客户端 Leap Slam、Whirling Blades 或 Shield Charge 的开始。
- 客户端自己拒绝按键时（例如法力不足）不会创建动作，也就不会列出任何内容。
- 在 Lockstep 下按键不携带动作编号，因此请求时间按技能与时间匹配，并标注 `~`。若同一技能在开始前请求了两次，以后一次为准。
- `Freeze` 暂停列表但继续记录；`Clear` 清空列表。
- 首次打开该页面时开始记录。页面上的「关闭后继续记录」决定关闭页面后是否继续。服务端半边只会在有浮层请求时记录，并在请求停止五秒后停止。

## 服务端权限（`settings.json`）

通过启动器改，或改 `data/mods/overlay.json`：

- `allowGmActions`（默认 `true`）
- `allowWorldTravel`（默认 `true`）
- `allowCharacterEdits`（默认 `true`）
- `allowMinimapTeleport`（默认 `true`）
- `allowPacketCounters`（默认 `true`）
- `allowActionTiming`（默认 `true`）：每位玩家可以看到服务端何时收到并开始执行自己角色的动作。它和封包计数都会查看服务端发出的每条消息；两者都关闭时，浮层一条也不看
- `syncIntervalMs`（`50..5000`，默认 `200`）
- `allowedAccounts`（可选，逗号分隔的白名单；留空 = 单机本地玩时允许所有账号）
- `language`（本服默认 `zh-Hans`，可选 `en` / `zh-Hans`；只接受这两个值，其它值会被拒绝）

## 可选的回环测试控制

这个模组**不开**任何 socket。用 `LECE_CTL_PORT=<端口>` 启动客户端时，是 LECE 自己起一个带认证的 `127.0.0.1` JSON
控制服务，并通过 `IOverlayService.RegisterControlAction` 把 `results`、`packets`、`drift`、`pages`、`navigate`、`actions` 与 `cmd`
这些动作转给本模组。

- 向 `/action/cmd` 发 POST，内容 `{"command":"/overlay"}`。进入队列的命令返回 `{"queued":true,"requestId":1,"command":"/overlay","via":"overlay_bridge"}`；
  拿这个 ID 去 `/results`（最近 40 条）里对服务端的 `ok` 结果。`chat_fallback` 条目是 `"status":"sent"` 且 `"ok":null`，
  因为聊天渠道本身不给回执。发送失败返回 `queued: false`。当浮层正在连接、已与服务端失去连接（隐藏时约十秒内可察觉；`syncIntervalMs` 大于 2000 时更晚）或不允许运行命令时，返回 `"error":"not_allowed"` 与 `reason`，且不发送任何内容。切换区域可能在回复到达前关闭连接。
- `/action/pages` 列出每个页面及其 `available`，不可用时给出 `reason`。向 `/action/navigate` POST `{"page":"player.actions"}` 即可跳转；旧的页面名仍然可用，未知名字返回 `unknown_page`。
- `/action/actions` 返回最新的动作行，请求体可带 `limit`、`record` 与 `clear`。`record` 会立即开始或停止记录（无论页面是否打开），并保持到下一次打开该页面为止——打开页面会重新开始记录并恢复「关闭后继续记录」的设置。改动该复选框也会结束这里发起的开始请求。
- `/action/packets` 请求重新计数，并返回带 `receivedUtc` 与 `ageMs` 的最新缓存快照。异步回复需要再轮询一次。首份快照之前 `available` 为 false、`ageMs` 为 null。
- `/action/drift` 只在两处位置都静止 200 毫秒后才取样。解读最后一次取样前先看 `stationary`。`serverAgeMs` 是服务端位置的年龄：浮层隐藏时最多约两秒，或在 `syncIntervalMs` 更大时取其值。`markers.jsonl` 与 `state.txt` 也会记录该信息。切换区域或 POST `{"reset":true}` 都会重置历史与峰值。
- 隐藏的抓包清单 HUD 默认关闭。在设置里或清单页开启。

## 语言

服务端设置默认简体中文（本服 `zh-Hans`，可选 `en`），只接受这两个值；作用于 `/overlay` 聊天回复与桥接命令消息（空命令或被拦截、未知命令、无输出提示、错误行与截断标记）。注册的 `/overlay` 用法提示始终英文。世界/角色动作回执、封包说明、小地图标记标签与日志保持英文。

游戏内浮层窗口独立跟随游戏客户端检测到的语言，其它语言回退英文。客户端报告简体中文（或本地化通货名称可判断为简体中文且不含繁体/假名/谚文）时，内置标签页、侧栏、HUD 条与提示切换为简体中文；第三方模组标签页使用各自的字体与文字。
