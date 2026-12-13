# 启动器工具接口

让 [Waypoint](https://github.com/LocalExile/Waypoint) 的工具不必经过客户端控制桥就能接进游戏，所以在 LocalExile
正式发布版上也能用。启动器的物品制作器就是通过它把物品送进游戏的：不用 Frida、不用 Python，物品多长也没有限制。

它不添加聊天命令，本身也不改游戏里的任何东西。它只做 Waypoint 要求的事，而且只针对本服上的某个角色，并在那个
角色的聊天栏说一声（`Waypoint: Added Dire Abyss Iron Ring`）。

## Waypoint 怎么跟它说话

靠 LocalExile 目录里的文件（解压后的发布版，或者一份源码检出）；网络上没有任何监听。

- `data/waypoint-tools/loaded.json`：模组加载时写入，卸载时删掉。
  `{"protocol": 1, "version": "1.0.0", "pid": <网关进程号>, "started": "<那个进程启动的时间，UTC>",
  "actions": ["item_give"]}`。如果文件里的 `pid` 不是正在跑的网关，那是某个已经停掉的进程留下的。
  它标出正在跑游戏的那个网关：这个目录里第一个加载模组的那个，只要它还在跑。只被问话的网关
  （`GameServer.Gateway commands` 或 `values`，就像启动器的控制台启动时会做的那样）也会加载模组，但在标出的那个
  还跑着的时候，它不碰这个文件和请求。标出的网关没有卸载就结束了的话，另一个会在四分之一秒内接过来。
- `data/waypoint-tools/requests/<id>.json`：一个请求，一个 JSON 对象。先写成 `<id>.tmp` 再改名，这样模组永远不会
  读到一半的内容。`<id>` 由调用方给（一个 GUID）。
  `{"action": "item_give", "character": "<名字>", "item": <物品>}`。不给 `character`（或给 `""`）就发给游戏里那唯一
  一个角色；游戏里有好几个角色时会回一句 `Several characters are in game (…): name one`。
  `item` 的格式就是 LocalExile 的
  [物品制作器钩子](https://github.com/LocalExile/LocalExile/blob/main/Agents/docs/dev/item-crafter.md)，模组用网关自己的
  `ItemCrafter.Build` 来构造：一个对象，或者一个数组（按顺序逐个给）。
- `data/waypoint-tools/replies/<id>.json`：答复，在请求被删掉之前写下。
  `{"protocol": 1, "id": "<id>", "ok": true, "message": "Added Dire Abyss Iron Ring"}`。调用方读完就删。

请求会在那个角色连接的下一个 tick 执行（角色在区域内且没暂停时大约每秒 4 次），所以它在连接自己的任务里改背包、
发给客户端，和聊天命令一样。角色在上一次连接 tick 的 2 秒内算「在游戏里」。等角色超过 30 秒的请求会回
`<name> is not in game`（没指定角色时是 `No character is in game`）；读不出来的请求会连原因一起回。模组卸载时留下
的请求会保留，下次加载时读它。

## 设置

无。

## 适用版本

1.0.7：LocalExile v0.6.1-beta、v0.7.0-beta 与 v0.7.1-beta（与 1.0.5 同一份代码）。
1.0.6：LocalExile v0.6.1-beta 与 v0.7.0-beta（与 1.0.5 同一份代码）。
1.0.5：LocalExile v0.6.1-beta（与 1.0.4 同一份代码，按 v0.6.1-beta 的聊天行构建）。
1.0.4：LocalExile v0.6.0-beta（`Player`、`GameEvents.AreaTick`）。
1.0.3：LocalExile v0.4.3-beta、v0.5.0-beta、v0.5.1-beta 与 v0.5.2-beta；它修好了「游戏已经在跑时才启动 Waypoint，
之后给物品会回模组没加载」。1.0.2：同样的版本（与 1.0.1 同一份代码）；1.0.0：v0.4.2-beta。它不需要别的模组：
像模块那样直接用服务端和 LocalExile 的 Game 模块，并在 `depends` 里写了 `Game`（那是模块，不是模组），所以会跟着它
一起重载。因此它需要 v0.4.0-beta 或更新（那是第一个让模组够到模块能力的版本）。
