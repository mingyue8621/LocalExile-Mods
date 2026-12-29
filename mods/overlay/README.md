# 游戏内浮层（`overlay`）

给 LocalExile 做的双端 Dear ImGui + ImPlot 游戏内浮层，以及共享的**模组标签页中枢**，由 **LocalExile-ClientExtender
（LECE）1.6.0+** 驱动，支持 DirectX 12（Windows）与 Vulkan（Linux/Proton）。

没有改装的客户端收不到任何自定义浮层封包，但仍然可以在聊天栏用 `/overlay` 看一份区域与坐标的简要摘要。

## 快捷键

- **`Insert`** —— 开关浮层窗口（只有浮层需要鼠标/键盘时游戏输入才暂停；按住的键会干净地释放）
- **`Home`** —— 抓取一份快照包（`snapshots/<时间戳>/screen.png`、`state.txt`、`log.txt`）
- **`Ctrl+P`** —— 快速页/命令面板
- **`Ctrl+F`** —— 聚焦当前页的过滤框
- **`Ctrl+PageUp` / `Ctrl+PageDown`** —— 在侧栏各页之间切换
- **`Escape`** —— 关闭面板或取消快捷键抓取

## 页面

- **PLAY（游戏）：** `Status`（状态）、`Player`（玩家，含 `Overview` 概览、带 3 秒变动高亮的 `Stats` 属性、`Quest Flags` 任务标记）、`Entities`（实体）
- **MODS（模组）：** 共享的模组标签页中枢 —— 任何调用 `context.Game.Overlay.RegisterTab(...)` 的 LECE 1.6.0+ 模组都会自动出现在这里，不需要引用本模组
- **DEBUG（调试）：** `Console`（控制台，上下键翻历史、Tab 补全）、`Help`（从 `Program.CommandUsages()` 自动生成的可搜索表单，含 `gm-commands`）、`World / Travel`（世界/传送）、`Character`（角色）、`Minimap`（小地图：分块压缩的服务端可行走网格，拖动平移、滚轮缩放、右键传送）
- **RESEARCH（研究）：** `Sync`（客户端与服务端坐标漂移图）、`Timing`（帧毫秒、服务端 tick 毫秒、每秒钟封包图）、`Packets`（S→C 操作码计数，笔记存到 `packet_notes.tsv`）、`Capture checklist`（抓包清单：内置样例 + `checklists/*.json`，可绑定的穿透快捷键、`markers.jsonl`，浮层隐藏时显示一条紧凑的穿透 HUD 条）
- **页脚：** `Log`（日志：原生与管理端环形缓冲合并）、`Settings`（设置：自动/手动 UI 缩放、不透明背景开关，存到 `overlay-settings.json` 与 `imgui.ini`）

## 服务端权限（`settings.json`）

通过启动器改，或改 `data/mods/overlay.json`：

- `allowGmActions`（默认 `true`）
- `allowWorldTravel`（默认 `true`）
- `allowCharacterEdits`（默认 `true`）
- `allowMinimapTeleport`（默认 `true`）
- `allowPacketCounters`（默认 `true`）
- `syncIntervalMs`（`50..5000`，默认 `200`）
- `allowedAccounts`（可选，逗号分隔的白名单；留空 = 单机本地玩时允许所有账号）
- `language`（默认 `zh-Hans`，可选 `en` / `zh-Hans`；只接受这两个值，其它值会被拒绝并回退默认值）

## 可选的回环测试控制

这个模组**不开**任何 socket。用 `LECE_CTL_PORT=<端口>` 启动客户端时，是 LECE 自己起一个带认证的 `127.0.0.1` JSON
控制服务，并通过 `IOverlayService.RegisterControlAction` 把 `results`、`packets`、`drift`、`navigate` 与 `cmd`
这些动作转给本模组。

- 向 `/action/cmd` 发 POST，内容 `{"command":"/overlay"}`。进入队列的命令返回 `{"queued":true,"requestId":1,"command":"/overlay","via":"overlay_bridge"}`；
  拿这个 ID 去 `/results`（最近 40 条）里对服务端的 `ok` 结果。`chat_fallback` 条目是 `"status":"sent"` 且 `"ok":null`，
  因为聊天渠道本身不给回执。发送失败返回 `queued: false`。切换区域时连接可能在回复到达前就断开。
- `/action/packets` 请求重新计数，并返回带 `receivedUtc` 与 `ageMs` 的最新缓存快照。异步回复需要再轮询一次。
  首份快照之前 `available` 为 false、`ageMs` 为 null。
- `/action/drift` 只在两处位置都静止 200 毫秒后才取样。解读最后一次取样前先看 `stationary`。切换区域，
  或 POST `{"reset":true}`，都会重置历史与峰值。
- 隐藏的抓包清单 HUD 默认关闭。在设置里或清单页开启。

## 语言

服务端设置默认简体中文（本服 `zh-Hans`，可选 `en`），只接受这两个值；作用于 `/overlay` 聊天回复与桥接命令消息（空命令或被拦截、未知命令、无输出提示、错误行与截断标记）。注册的 `/overlay` 用法提示始终英文。世界/角色动作回执、封包说明、小地图标记标签与日志保持英文。

游戏内浮层窗口独立跟随游戏客户端检测到的语言，其它语言回退英文。客户端报告简体中文（或本地化通货名称可判断为简体中文且不含繁体/假名/谚文）时，内置标签页、侧栏、HUD 条与提示切换为简体中文；第三方模组标签页使用各自的字体与文字。
