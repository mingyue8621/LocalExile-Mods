# GM 网页工具 Plus

一个 LocalExile 模组：在 **http://127.0.0.1:6111/** 提供 GM 命令面板，并且在执行任何东西之前先给存档拍快照。

它是一个**脚本模组**：一个 `.cs` 文件，由网关自己编译，不需要 .NET SDK、不需要构建步骤、不需要 LocalExile 源码树。
把文件夹拷进去重启就行，安装就这么多。它覆盖了 gm-web 的地面，并补上这套工具在游戏之外原本就有的三样东西：
保险丝、双语面板，以及给它们用的 `/ping` 状态。

## 为什么有它

[`gm-web`](https://github.com/LocalExile/LocalExile-Mods/tree/main/mods/gm-web) 已经在 `:6111` 上提供一个页面。
它的页面很会搜游戏自己的目录表。但它没有快照那一步，而且它的 `gm.html` 是编译进去的资源。

这个模组用脚本模组的方式做同样的事，于是拿到了 gm-web 在它那个位置拿不到的三样：

| | gm-web | gm-web-plus |
|---|---|---|
| 执行命令 | 帧门控下的 `Program.Commands(player)` | 一样 |
| 执行前快照 | — | **SQLite 备份，每 10 分钟一次** |
| `/fuse` 按需快照 | — | **有** |
| 面板 | 编译进 `gm.html` | **`panel.html` 就在 `mod.json` 旁边，你自己的文件** |
| 语言 | 57 个 i18n 键，多数写死中文 | **144 张卡片，中/英切换** |

没有任何模拟：不碰剪贴板、不模拟按键、不抢窗口焦点。命令跑在在线玩家的连接上，和在客户端聊天栏里打完全一样，
回复落在游戏内聊天栏。

## 安装

把整个文件夹拷到 `Mods/Binaries/gm-web-plus/`：

```
D:\LocalExile\Mods\Binaries\gm-web-plus\
  mod.json
  GmWebPlusMod.cs
  panel.html          ← 它提供的页面
  lx-backup.py        ← 保险丝，通过随包发布的 Python 调用
```

重启 LocalExile，或者如果它已经在跑就等热重载（约 0.4 秒）。日志会说：

```
[mods] gm-web-plus: 73 methods compiled in 4 ms
[mods] loaded gm-web-plus 1.0.0 (feature, 0 hook(s))
[mods] gm-web-plus: the GM page is at http://127.0.0.1:6111/  (fuse: snapshot before the first command, reused 10 min)
```

**先把 `gm-web` 关掉** —— 两个都绑 `:6111`。把它的 `mod.json` 改名成 `mod.json.disabled`，或者在
`Mods/Binaries/mod-state.txt` 里写 `gm-web off`。

## 接口

| 方法 | 路径 | 作用 |
|---|---|---|
| `GET` | `/` | 面板（`mod.json` 旁边的 `panel.html`，或者游戏目录里的 `gm.html` 来顶替） |
| `GET` | `/ping` | `{ok, version, port, mod, game, fuse:{on,stamp,age,window,bytes,where}}` |
| `GET` | `/fuse` | 现在就给存档拍快照，不执行任何东西 |
| `GET` | `/send?cmd=/pos` | 执行一条命令 |
| `POST` | `/run` | 同上，命令在请求体里 |

只限回环。`Host` 不是 `127.0.0.1:6111` 的请求属于 DNS 重绑定页面，回 403；带外部 `Origin` 的 `POST` 也一样。
没人在游戏里时，`/send` 回 503。

## 保险丝

`characters.db` 跑在 **WAL 模式**。服务端开着的时候，`characters.db-wal` 里是你最近几分钟的进度——写这份文档时是 4.7 MB。
直接 `Copy-Item characters.db` 得到的数据库能打开，但会悄悄地把这些全丢掉。

所以快照走 SQLite 自己的备份 API，在 `lx-backup.py` 里，用 LocalExile 本来就带的 Python
（`Tools\python\python.exe`）跑。一张快照复用 **10 分钟**，所以排二十条命令只写一个文件，不是二十个。

```
D:\LocalExile\data\gm-backups\20261128-134216\
  characters.db     1,789,952   （比在线文件大 32 KB：WAL 已经合进去）
  auth.db              24,576
  manifest.json          463   （source_bytes、bytes、integrity:"ok"）
```

快照失败**不会挡住命令**——它会以 `"fuse":"failed"` 返回，原因写进日志。面板上能看到它处在哪个状态。

服务端跑着的时候会拒绝恢复（退出码 3），因为网关关闭时会把内存里的状态写回去，盖掉恢复的数据。先关掉 LocalExile：

```powershell
cd D:\LocalExile\Mods\Binaries\gm-web-plus
Tools\python\python.exe lx-backup.py --db D:\LocalExile\data --list
Tools\python\python.exe lx-backup.py --db D:\LocalExile\data --restore 20261128-134216
```

## 面板

144 张卡片，对应 `GameServer.Gateway.exe commands` 报告的每条命令，分 12 组，右上角有中/英切换。可以保存快照、排队命令、
复制、发送。

它通过 `:6111` 跟这个模组说话，所以**没有单独的桥接进程，也没有要一直开着的 `.cmd`**。打开 `http://127.0.0.1:6111/`
面板就在那里。

面板从 `mod.json` 旁边的 `panel.html` 提供，所以换掉它不用动模组——这跟 gm-web 用游戏目录里 `gm.html` 的安排一样。
想用**另一个**面板就放那里；[gm-web](../gm-web/) 自己那个页面不行，因为它从 `/names` 与 `/tp` 建表，而这个模组不提供
那两个接口。

## 不用这个模组的同一个面板

`panel.html` 也能自己跑。在 [local-gm-web](https://github.com/jienile297-lang/local-gm-web) 里，同一个文件配着
`send-bridge.ps1` 发布，它在 `:17777` 上提供页面，并用剪贴板粘贴把命令打进游戏窗口，而不是在服务端执行。页面先问
`:6111`，再问 `:17777`，所以两个都装的玩家用的是模组，一个都没装的玩家就用「复制」。这个文件夹里没有任何东西依赖
那个仓库，反过来也一样。

## 设置

| 设置 | 默认 | 作用 |
|---|---|---|
| `port` | 6111 | 页面绑的本机回环端口。换一个就能跟 gm-web（默认占 6111）并肩跑，然后打开 `http://127.0.0.1:<端口>/`。 |
| `fuse` | true | 第一条命令执行前先给存档拍快照。`/fuse` 无论如何都能按需拍。 |
| `fuseMinutes` | 10 | 一张快照为它后面的命令服务多久，所以排二十条只写一个文件。`0` 表示每条命令前都拍。 |
| `keep` | 12 | 保留几张快照，旧的删掉。每份约 1.8 MB。 |

设置在模组加载时读取：改动要 `/mod_reload gm-web-plus`，改了 `port` 要重启服务端。

## 兼容性

按 LocalExile `0.6.1-beta`（`60fb08af`）构建并运行。它用 `Program.Commands`、`Program.InGame`、`player.Frames.Run` 与
`IModContext.Folder`，gm-web 1.0.0 用的也是这些，所以那个模组能挺过的改动它应该也能挺过。
