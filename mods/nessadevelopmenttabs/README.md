# 内莎的开发页

内莎出售觉醒宝石、卓越宝石、地图、起源者地图与传奇地图——只在列出本模组的赛季里。流放之路 3.29 没有这类商店：
LocalExile 的内莎卖的就是她在那儿卖的东西。这些页会跳过正常进度，本来就是为此而设。

它原是 LocalExile 的 Custom 模块 `NessaDevelopmentTabs`，代码一致。

## 开启方式

它是赛季模组（`"leagues": "listed"`）：只在列出它的赛季中运行，而默认没有任何赛季列出它。安装后，在 Waypoint
的「联赛」区勾选某个赛季列表里的 **内莎的开发页**，或在你 LocalExile 的 `data/league-modules.json` 里加：

```json
{ "Standard": { "add": ["nessadevelopmenttabs"] } }
```

然后重启服务端：服务端在启动时读取各赛季列出的模组。

原先列过旧模块（`Custom/NessaDevelopmentTabs` 或 `NessaDevelopmentTabs`）的赛季会自动列出本模组：id 在任何情况下都相同。
下方设置也会随之迁移，从 `data/modules/NessaDevelopmentTabs.json` 移到 `data/mods/nessadevelopmenttabs.json`，
在首次启动时完成。

| 设置 | 默认 | |
|---|---|---|
| `mode` | `add` | `add`＝把这些页接在她的进度页之后；`replace`＝用完整开发布局（含自定义配色页）替换掉进度页 |

本模组为它所在的赛季提供规则：Standard 的规则，外加这些页。一个赛季只能采用一个模块或模组提供的规则，所以它
不能和「无情」同处一个赛季。

## LocalExile 版本

需要支持赛季模组的 LocalExile（[LocalExile #1588](https://github.com/LocalExile/LocalExile/pull/1588)）：兼容
LocalExile v0.6.1-beta、v0.7.0-beta、v0.7.1-beta。若某个 LocalExile 仍带 Custom 模块，则该模块运行、本模组等待
（日志：「LocalExile has a module of that id」）。
