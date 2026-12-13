# POB

LocalExile 可选的 Path of Building 导入前端。它是一个普通的全局模组：`IMod`、`mod.json`、宿主管理的设置与热重载。
它用公开 SDK 与网关的 `GameEvents`；不出现在服务端模块、联赛列表和常规服务端发布版里。

1.0.8 适用 LocalExile **0.6.0-beta**、**0.6.1-beta**、**0.7.0-beta** 与 **0.7.1-beta**（与 1.0.5 同一份代码，1.0.5 因 `Player`
需要 0.6.0-beta）；1.0.2-1.0.4 适用 **0.4.3-beta** 到 **0.5.2-beta**；转换器契约自 1.0.2 起没变。`Converter/` 里的严格转换器源码
需要 **0.5.2-beta** 或更新，那是第一个带原生物品属性与游戏侧导入校验的版本（LocalExile/LocalExile#1013）：更旧的服务端会
拒绝它准备好的配置。

## BD 库（中文）

`BD库.md` / `BD库.html`：从腾讯《流放之路》英雄榜 S29 抓的七个职业各一份头名 BD，已存成 inbox 里的分享码，
游戏里 `/pob file <职业>.txt` 直接导入。每份写了等级、升华、榜单排名、来源玩家、天赋点分布、关键天赋、
技能组和装备概览。HTML 版是深色金边卡片，浏览器直接打开即可。

## 导入助手（中文）

`POB导入助手.py` 与 `POB导入功能部署与使用说明.md` 随模组一起装在 `Mods/Binaries/pob/` 里，是运营者用的图形界面助手：

- `POB导入助手.py`：Windows 桌面程序（Python 3.10+，只用标准库 tkinter / sqlite3，无需 pip 装包）。按账号浏览或跨账号搜索角色，
  粘贴 poe.ninja 角色页链接、poe.ninja JSON 或 `eNrt…` 开头的 PoB 代码，调用服务器上的
  `Tools/PobImport/PobImport.exe` 转换后写入 `data/pob-import/inbox/`，进游戏 `/pob file <文件名>` 预览确认即可。
  它只读 `characters.db` / `auth.db` 来选角色，另外提供「重置该账号密码」（按服务器同款 PBKDF2 写回 `auth.db`，
  重置前备份到 `data/auth-backup/`）。
- `POB导入功能部署与使用说明.md`：服务端要准备什么（转换器路径、`settings.json`、收件箱约束）、玩家的完整操作流程与排障。

助手不是导入流程的必需件：`/pob file` 只读服务器收件箱，运营者手工放文件同样能用；助手只是把「转换 + 写入收件箱」做成一步。
它是运营者本机运行的工具，不进服务端进程，也不改存档。

## 安装与命令

用启动器安装，或者带 `-p:LocalExileRoot=<源码目录>` 构建 `Pob.csproj`，把产物放进 `Mods/Binaries/pob/`。

- `/pob <配置码>`：用配置好的外部转换器准备一份配置。
- `/pob file build.txt`：从运营者管理的 `data/pob-import/inbox/` 读一段更长的配置码。
- `/pob file build.json`：从那个收件箱读原生转换器输入快照，或者一份已准备好的 version-1 结果。已准备好的结果不需要转换器程序。
- `/pob confirm` 或普通聊天里打 `Y`：在五分钟内接受当前预览。三秒倒计时之后，服务端关掉旧会话、收尾它的写入者，再原子地
  替换配置。之后重新进角色。
- `/pob cancel` 或普通聊天里打 `N`：取消。私聊永远不会被当成确认。新的请求、重载或禁用也会让没被接受的预览作废。
- `/mod_disable pob`、`/mod_enable pob`、`/mod_reload pob`：宿主的标准生命周期命令。

原生聊天栏仍然把输入限制在 512 个 UTF-16 单元。收件箱文件名只能是简单的叶子名，限定 .txt/.json；文件上限 2 MiB,
符号链接文件会被拒绝。收件箱由服务端运营者管理，不是上传接口。

## 设置

在 `settings.json` 里声明设置；个人覆盖存在 `data/mods/pob.json`，由启动器或宿主管理。改设置会重载模组。

- `converterExecutable`：单独安装的可信转换器程序的路径。默认留空；这时裸配置码转换会报配置错误。
- `converterArguments`：给那个程序的固定参数数组。玩家输入是走标准输入的 JSON，永远不会变成命令或 shell 参数。

原来的模块用户可以把选好的转换器设置从 `data/modules/pob.json` 抄到模组覆盖里，抄之前先核对一遍。没有隐式迁移，也不
自带转换器。校验、角色归属、确认过期、准入排除与原子替换仍然由服务端负责。

## 转换器契约

程序从标准输入收一份 UTF-8 JSON 请求：

```json
{ "Version": 1, "Code": "<分享码>", "Name": "<当前角色>", "Data": "<服务端 data 绝对路径>", "Record": { "...": "当前原生角色记录" }, "SourceFile": null }
```

如果是原生输入快照，`SourceFile` 就是它在收件箱里通过校验的路径。转换器返回一份 UTF-8 JSON 文档：

```json
{ "Version": 1, "Record": { "...": "同一身份、想要的职业与等级" }, "Save": { "Inventories": {}, "Experience": 0, "Passives": [] }, "Summary": "预览文字", "Warnings": [] }
```

`Record` 与 `Save` 遵循 LocalExile 当前的原生角色/存档 JSON 结构。这套带版本号的传输并不承诺「面向另一个服务端存档结构
的转换器」也兼容。角色/账号 ID、名字与联赛不要改。服务端接受配置里的背包行 1-11、14、15、23 与 102；最多 1,024 件可
实体化的原生物品，等级 1-100，摘要最多 800 字符，最多 100 条警告、每条最多 800 字符。服务端在给出预览前会自己把整个
结果再校验一遍。

同一时间只有一个转换器进程，超时 90 秒，stdout 上限 8 Mi 字符，stderr 上限 8 Ki 字符。超时、卸载、输出格式错误、身份
不匹配或转换失败，都让旧配置原封不动。不向进程传任何账号凭据或可写存档库。这是运营者的可信软件，不是操作系统沙箱。

导入会替换职业、等级、经验、天赋/专精/纹身、主副升华、装备、备用武器、药剂、宝石与珠宝。它保留最新的任务/传送点进度、
其他背包、外观，以及与配置无关的模块状态。导出的强盗选择只更新它模块自己的任务奖励。旧的灵体光环/姿态/魔像意图与派生
生命等会被清掉；提交成功后服务端会让过期的背包写入者、宝石/装备身份退役。已经接受的导入即使在模组随后卸载时，也会在
服务端的管理下走完。

前端发布版不附带任何转换器程序、客户端改动、凭据或游戏资源。

## 严格转换器源码

1.0.4 修正了原生星团珠宝的主题索引。用更早的转换器导入的配置需要重新导入一次，才能修好存档里的星团珠宝；只升级前端
不会把已经存下的改掉。

`Converter/PobImport.csproj` 从源码构建那个独立的、运营者自行配置的 .NET 10 转换器。
它需要 LocalExile 0.5.2-beta 或更新（LocalExile/LocalExile#1013），才有原生物品属性与游戏侧导入校验。
前端发布版不会自动构建、安装或运行这个源码工程。

在本仓库根目录，给一份已有的 LocalExile 源码检出做构建是：

```powershell
dotnet build mods/pob/Converter/PobImport.csproj -c Release -p:LocalExileRoot=C:/LocalExile
```

`converterExecutable` 指向 Windows 上生成的 `PobImport.exe`，或者其他平台生成的 `PobImport` 可执行文件。转换器进程从
LocalExile 源码目录运行，带着它的 `data/client.db` 与只读的 `data/world.db`。它返回 version-1 的已准备配置；它永远不打开
角色存档库。这个独立转换器的上游来源署名与许可在 `Converter/NOTICE.txt` 与 `Converter/LICENSE`。

转换器保留原生词缀、物理宝石孔位、未激活宝石、势力、替代品质、无形、记忆丝缕、闪/残迹状态、等级需求、普通/星团天赋、
副升华、强盗意图与原生天赋覆盖。解析不了的物品/宝石/天赋数据会让准备失败，而不是产出一个残缺角色或换成满 roll。
原生属性与部分效果被保留，并不等于战斗完全一致。

PoB 文本有时会省略裸词缀 roll、宝石的物理位置或变换后的物品状态。
`/pob file build.json` 可以接受原始的 poe.ninja 原生快照（含它匹配的 `pob` 码），用来应付这些情况。可选的、由运营者维护的
`data/pob-import/source-index.json` 把完整分享码的 SHA-256 映射到那份快照的路径。可选的 `native-items.db` 为那些在多次
编辑导出中保留下来的物品提供精确的指纹。UID 相同但文本/roll 不同的物品，不会复用缓存里的原生 roll。快照、索引、客户端
表、游戏文件与个人配置都不随模组发布。已有的 `converterExecutable` 设置与裸码/文件/确认命令仍然有效。
