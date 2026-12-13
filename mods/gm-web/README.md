# GM 网页工具

把 [gm-commands](../gm-commands/) 的命令做成一个网页，在 http://127.0.0.1:6111/ 上提供：点一条命令，它就在游戏里执行，
不用在客户端聊天栏里打字。只限本机——页面只绑在 127.0.0.1，而且请求体不是斜杠命令的一律拒绝。来自别的站点的请求
（`Host` 或 `Origin` 不同）也拒绝，所以浏览器里开着的网页没法在游戏里执行命令。

- 页签里的搜索覆盖命令能解析的一切，每行一个按钮：`/goto` 能找到的区域、`/spawn_mob` 能造的怪物、`/item` 能给的每种
  底子与传奇、`/gem` 能给的每种宝石（带等级与品质输入框），以及珠宝命令能造的每一种珠宝——`/unique_jewel`、
  `/radius_jewel`、`/timeless`，以及 `/cluster_jewel` 的三种尺寸，每行都带着能造出它的那条命令。`GET /names` 用服务端
  自己的目录表来建这些表，内容是英文——不从客户端读任何东西。
- 「区域内传送」页签列出当前区域里的目标——怪物、NPC、出口、传送点、可交互物件——跟游戏里 `/tp list` 显示的是同一批，
  点一下就传送（`GET /tp`）。
- 常用命令的快捷按钮（治疗、击杀、升华点、传送点……），还有一个命令栏，能跑任意斜杠命令。页头显示谁在游戏里
  （`GET /online`）。

## 点一条命令是怎么跑的

和在客户端聊天栏里打一样：走在线玩家的连接，用聊天那条路构建的同一张命令表（`Program.Commands`），并且受帧门控。
它的回复进游戏内聊天栏，所以在游戏里能看到结果。没人在游戏里时 `/run` 回 503。

## 保险丝：命令之前先快照

一条命令出问题——在错的物品上 `/roll`、给错的角色 `/set_level`——只有在它之前的存档还在时才撤得回来。所以一轮里的
第一条命令会先快照：

- 用 SQLite 自己的在线备份 API，把 `data/characters.db` 与 `data/auth.db` 拷进 `data/gm-backups/<yyyyMMdd-HHmmss-fffZ>/`
  （UTC），所以服务端一边写，拷贝也是一致的。服务端会先把内存里的进度落盘，所以拷到的是「现在」，而不是玩家进区域
  那会儿。大小与数据库一样。旁边有个 `manifest.json`，记着时间戳、拍的时间与包含的文件。
- 一张快照为后面 `fuseMinutes`（默认 10）内的所有命令服务，所以连跑二十条命令只写一个文件夹而不是二十个。页头显示
  当前生效的是哪张快照、还剩多久；点一下可以立刻拍一张。
- 保留最旧的 `keep` 张（默认 12），其余删掉。别的什么都不删：把某张快照的文件夹改名成别的，那就是你自己的了。
- 快照失败不会挡住命令：失败会记日志，命令照跑，所以磁盘满了也锁不住面板。设置里的 `fuse` 关掉就整个不启用；
  `POST /fuse` 无论如何都能按需拍一张。

要回到某张快照：停掉所有服务端（网关和 Auth 都占着文件），把 `data/` 下存在的 `characters.db-wal`、`characters.db-shm`、
`auth.db-wal`、`auth.db-shm` 删掉，再把 `data/gm-backups/<时间戳>/` 里的 `characters.db` 与 `auth.db` 拷回 `data/`。
不要省掉删除那一步：SQLite 会把旧的 `-wal` 重放到恢复后的数据库里，把它弄坏。快照只含存档——客户端自己的文件不动。

## 接口

| 请求 | 答复 |
|---|---|
| `GET /` 或 `/index.html` | 页面（`gm.html`） |
| `GET /online` | 游戏里角色的名字，没有就空 |
| `GET /names` | 搜索表：`{area, mob, item, gem, jewel}`，每行是 `[cn, hans, en, id, command]`，宝石那行还带它的最高等级 |
| `GET /tp` | 当前区域的传送目标 |
| `GET /ping` | `{ok, version, port, mod, game, fuse:{on, strict, stamp, age, window, bytes, where}}` —— `age` 与 `window` 按秒 |
| `POST /fuse` | 现在就拍一张：`{ok, stamp, bytes, seconds, where}` |
| `POST /run` | 把请求体当斜杠命令执行：`{ok, ran, fuse, fuseError, stamp, game}`，`fuse` 是 `off`、`fresh`、`reused`、`failed` 之一 |

## 设置

`settings.json`，可以在启动器的模组页改，也可以手改 `data/mods/gm-web.json`：

| 设置 | 默认 | 作用 |
|---|---|---|
| `port` | `6111` | 页面绑的本机回环端口；换一个就能在这一个旁边再跑第二个页面 |
| `fuse` | `true` | 一轮里的第一条命令之前先给存档拍快照 |
| `fuseMinutes` | `10` | 一张快照为它后面的命令服务多久；`0` 表示每条命令前都拍 |
| `keep` | `12` | 保留几张快照，超过就把最旧的删掉 |

## 页面

`gm.html` 跟模组一起发布。LocalExile 目录里放一个 `gm.html` 会顶替它，所以一个服可以带自己的页面——别的语言、别的
按钮——不用动模组。
