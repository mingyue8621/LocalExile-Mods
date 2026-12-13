# 全球聊天

和其他 LocalExile 玩家说话，不管对方跑的是哪个服。这个模组开着的时候，全局、交易与私聊都走 LocalExile 的全球聊天服务器。关掉就回到自己的本地聊天服务器，不用重启。本地聊天仍然只在同一区域内的玩家之间。

服务器连不上时，聊天栏会说一声，并且保持本地，一分钟后的区域切换时再试一次。聊天内容与角色名经过那台服务器时是明文传输的；它什么也不存。

## 设置

| 设置 | 默认 | 是什么 |
|---|---|---|
| 地址 | `localexile-chat.duckdns.org` | 聊天服务器的 IP 或主机名 |
| 端口 | `6113` | 它的端口 |

任何人都能为自己的小圈子跑一台聊天服务器（LocalExile 里的 `src/GameServer.Chat`），把它的地址填在这里。

## 聊天命令

无。

## LocalExile 版本

1.1.8 适用 LocalExile v0.4.3-beta、v0.5.0-beta、v0.5.1-beta、v0.5.2-beta、v0.6.0-beta、v0.6.1-beta、v0.7.0-beta 与 v0.7.1-beta（与 1.1.2 同一份代码）；1.1.1 适用 v0.4.2-beta；1.1.0 适用 v0.4.1-beta，是第一个用单钩子系统（`GameEvents`）的版本。它的 1.0.x 版本适用 v0.2.0-beta 到 v0.4.0-beta。需要带 Chat 模块（`ChatRoutes.Use`）的 LocalExile。
