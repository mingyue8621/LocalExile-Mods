# POB 导入功能 · 服务端部署与使用说明

> 适用于 LocalExile 私服（3.29 客户端）。本文面向私服运营者：说明要让「POB 导入助手 + 游戏内 `/pob` 命令」完整工作，服务端需要准备、配置什么，以及分发后玩家的使用流程。

---

## 一、功能概览

把一份 Path of Building（PoB）配装完整落到服务器角色上，包含：**职业、等级、天赋盘、升华、装备、宝石、珠宝、万神殿**。流程：

1. 在「POB 导入助手」（Windows 桌面程序）里选中目标角色，粘贴 PoB 代码或 poe.ninja 角色链接；
2. 助手调用服务器自带的转换器，生成完整 build JSON 写入服务器收件箱；
3. 进游戏输入 `/pob file buildN.json` 预览，5 分钟内确认，服务器原子替换该角色 build 并踢下线，重新登录即生效。

角色名、仓库、任务进度保留，只替换 build 相关内容。

## 二、组成部件

| 部件 | 位置 | 作用 |
|---|---|---|
| **pob mod** | `Mods\Binaries\pob\`（服务器） | 提供 `/pob` 聊天命令、预览/确认流程、Y/N 聊天拦截；v1.0.8 |
| **外部转换器 PobImport.exe** | `Tools\PobImport\`（服务器） | 把 PoB 代码 / poe.ninja JSON 转成服务器格式的完整 build JSON；读服务器同一份 `world.db` / `client.db` 游戏数据 |
| **服务器 Modding SDK** | 服务器源码 `src\GameServer.Gateway\Modding\` | `CharacterBuildApi` / `CharacterBuildImports`（校验、备份、原子替换）；**上游 main 自带，无需自行开发** |
| **POB 导入助手** | `Mods\Binaries\pob\POB导入助手.py`（服务器，随 pob mod 一起装） | 图形界面：选账号/角色、粘贴输入、调用转换器、写入收件箱、账号查询与密码重置 |

数据流：助手 → 调用 `Tools\PobImport\PobImport.exe`（stdin/stdout JSON）→ 写 `data\pob-import\inbox\buildN.json` → 玩家游戏内 `/pob file buildN.json` → pob mod 调服务器 SDK 校验并暂存 → 确认后原子替换。

## 三、服务端准备（分发者需要做的）

> 以下均在**服务器所在机器**操作。服务器需要能编译运行（上游 LocalExile 仓库 + .NET 10 SDK）。

### 步骤 1：服务器版本要求

- 上游 main 即可（Modding SDK 的 build 导入接口是上游自带功能）。
- 客户端兼容：pob mod v1.0.8 声明兼容客户端 `0.6.0-beta / 0.6.1-beta / 0.7.0-beta / 0.7.1-beta`。
- 保证 `data\` 下已有：`characters.db`（角色）、`auth.db`（账号）、`world.db` 与 `client.db`（游戏数据表，转换器要读）。服务器正常跑过一次就有了。

### 步骤 2：安装 pob mod

方式一（推荐）：启动器 Waypoint 的模组浏览里安装 **POB**（装到 `Mods\Binaries\pob\`）。
方式二（手动）：把分发包里的 `pob` 文件夹整个放进 `Mods\Binaries\pob\`，包含：

```
Mods\Binaries\pob\
  pob.dll          mod 程序集
  mod.json         模块清单（v1.0.8）
  settings.json    设置项定义
  POB导入助手.py                     导入助手（随模组分发，见第四节）
  POB导入功能部署与使用说明.md        本文件
```

> **建议使用分发包里的汉化补丁版 pob**。上游原版有两个已知问题：
> ① 聊天提示全部硬编码**俄语**；
> ② Y/N 确认拦截按纯 ASCII 检查——聊天里带中文（频道名）或全角字符（中文输入法打的 `Ｙ`）会直接放行，`Y` 被当成普通聊天发出去，表现为「确认没反应」。
> 分发包的补丁版已改为：全中文提示 + 支持任意频道前缀与全角字符 + 无效 `/pob` 输入不再作废待确认的 build。若用上游原版，确认时请务必只用 `/pob confirm`。

### 步骤 3：部署外部转换器 PobImport.exe

转换器源码在 pob mod 的 `Converter\` 子目录，两种落地方式：

- **直接用分发包里的现成 exe**：复制到服务器 `Tools\PobImport\`，包含：

```
Tools\PobImport\
  PobImport.exe          主程序（framework-dependent，需要 .NET 10 运行时）
  PobImport.dll
  PobImport.runtimeconfig.json
  PobImport.deps.json
  Microsoft.Data.Sqlite.dll / SQLitePCLRaw.*.dll   SQLite 依赖
```

- **自行构建**：把 pob mod 整个源码放进服务器仓库的 `Mods\Source\pob\`，然后：

```powershell
cd D:\你的服务器\Mods\Source\pob\Converter
dotnet build PobImport.csproj -c Release
# 产物在 bin\Release\net10.0\，复制 exe 与全部 dll/json 到 Tools\PobImport\
```

> 转换器构建引用服务器仓库的若干源文件（`ClientTables.cs` 等），所以要么放在服务器仓库树内（`Mods\Source\pob\Converter`），要么保证能按 `Directory.Build.props` 找到 LocalExile 仓库。

**重要 — 天赋树版本的两种行为**（分发前确认你要给哪种）：

| 转换器版本 | 对 3.30 天赋树 build 的行为 |
|---|---|
| 旧版（2026-11-27 之前的产物） | **宽容**：自动把 3_30 选中的节点解析到服务器 3.29 数据，并发英文警告 |
| 最新源码（2026-11-29 之后构建） | **严格**：直接拒绝，提示 `The selected passive tree targets 3_30; this server requires 3_29` |

导入 poe.ninja 现役角色的 build 多为 3_30 树；若你的玩家主要导入这类 build，用旧版宽容行为体验更好。最新源码只接受在 PoB 里切到 3.29 天赋树的代码。

### 步骤 4：配置 pob mod 的转换器路径

编辑 `Mods\Binaries\pob\settings.json`，把 `converterExecutable` 的 `default` 填成转换器的**绝对路径**（或留空后在 Waypoint 模组设置界面里填）：

```json
"converterExecutable": {
  "type": "text",
  "default": "D:\\你的服务器\\Tools\\PobImport\\PobImport.exe",
  ...
}
```

不配置（留空）时，游戏内 `/pob <代码>` 会提示「未配置外部转换器」。`converterArguments` 一般留空，转换参数由 mod 通过 stdin 传递。

### 步骤 5：重启服务器加载 mod

- mod 的 DLL 在服务器启动时加载；更新 mod / 换 DLL 后需要**重启服务器**。
- 收件箱目录 `data\pob-import\inbox\` 不需要预建，首次使用时自动创建。

## 四、助手侧准备（分发对象机器）

1. 安装 **Python 3.10+**（用 3.12 开发；只依赖标准库 tkinter/sqlite3 等，无需 pip 装包）；
2. 双击运行 `Mods\Binaries\pob\POB导入助手.py`（装好 pob mod 就有了，不用另外下载）；
3. 顶部「服务器目录」填服务器根目录（含 `data\`、`Tools\` 的那层），点「刷新数据」；
4. 助手只读 `characters.db`（角色）与 `auth.db`（账号），**选中角色会显示所属账号**：
   - 账号名可一键复制；
   - 密码在服务器里是 PBKDF2 哈希存储，任何工具都还原不了明文——助手提供「重置该账号密码」（按服务器同款算法写回 `auth.db`），重置前自动把原账号记录备份到 `data\auth-backup\`。
   - ⚠ 重置密码请**停服时操作**：服务器运行中写 `auth.db` 可能被锁，或需要重启服务器才生效（助手检测到服务器在跑会提示）。

## 五、使用流程（最终玩家视角）

### 助手操作

1. 「按账号浏览」：账号列表输入过滤 → 选中账号 → 右侧角色列表（可再过滤）；或切「搜索全部角色」直接跨账号搜账号名/角色名；
2. 选中目标角色（信息栏确认账号无误）；
3. 粘贴输入（自动识别三种：poe.ninja 角色页链接 / poe.ninja JSON / `eNrt…` 开头的 PoB 代码），点「转换并写入收件箱」；
4. 结果区给出文件名与 build 摘要（职业/等级/天赋点/宝石数/装备明细）。

### 游戏内操作

```
/pob file buildN.json        ← N 以助手结果提示为准
```

- 服务器回：代码有效 + build 摘要 + 将替换哪些内容；
- **5 分钟内**输入 `Y`（任意频道、全半角均可——补丁版）或 `/pob confirm`（最稳妥）确认；
- 服务器 3 秒倒计时后踢下线，重新登录角色即完成；
- `N` 或 `/pob cancel` 取消；裸 `/pob` 显示用法，且**不会**作废已就绪的确认（补丁版行为）。

### 也可以不走收件箱（短代码）

PoB 代码本身不超过约 500 字符时，可以直接在聊天框输入 `/pob <代码>`。但客户端聊天框有 512 UTF-16 单位的输入上限，完整 PoB 代码远超此限，**完整导入请一律走 `/pob file`**。

## 六、服务端行为细节（排障用）

- **确认状态在内存**：预览后 5 分钟有效；服务器重启、角色重登都会使确认失效，需重新 `/pob file`。
- **收件箱文件约束**（mod 侧校验）：只接受 `data\pob-import\inbox\` 下的 `.txt` / `.json`，文件名不含路径分隔符，≤ 2 MB；`.json` 若含 `Version` 字段会被当作已是服务器格式的 build 直接用，否则当作含 `pob` 字段的包装（助手写的是前者）。
- **导入是原子事务**：确认后替换与存档在一个事务里完成，失败自动回滚；替换前服务器会把原角色存档写入元数据备份（`character-build-backup/<角色id>/<guid>`）。
- **同角色并发保护**：同一角色同时只能有一个导入会话；转换器同一时刻只跑一个（忙时提示稍后再试）。
- **转换器数据一致性**：转换过程中检测到 `world.db` / `client.db` 被改动会中止并要求重试（保证读到同一份数据版本）。

## 七、常见问题（FAQ）

| 现象 | 原因与处理 |
|---|---|
| `/pob` 提示「未配置外部转换器」 | `settings.json` 的 `converterExecutable` 没填或路径不对；填绝对路径后重启服务器 |
| 提示「转换器正忙」 | 上一次转换还没结束（ninja 抓取较慢），稍等几秒重试 |
| 提示「文件不存在、过大或是链接」 | 收件箱里没有这个文件名；看助手结果区的实际路径与文件名 |
| 预览后 `Y` 没反应 | 用 `/pob confirm`（最稳）。若你跑的是**上游原版 mod**，`Y` 在含中文的聊天文本下无法识别，需换汉化补丁版 |
| 提示「请先用 /pob 准备 build」 | 之前的确认已失效（超 5 分钟 / 重启过服务器 / 角色重登），重新 `/pob file` |
| 最新源码构建的转换器拒绝 3_30 树 | 在 PoB 里把天赋树切到 3.29 再导出；或改用旧版宽容转换器（见步骤 3 的说明） |
| poe.ninja 链接拉取失败 | Cloudflare 偶发拦截，助手会重试并回落本地缓存；或直接粘贴 PoB 代码（方式 C） |
| 部分词缀没还原（结果区有警告） | 警告列出未还原词条及原因，不影响主体导入；换更近的快照数据（ninja 链接）通常可减少 |
| 导入后想撤销 | 用导入前的存档备份（服务器元数据 `character-build-backup/...`）或仓库回滚，助手的「重置密码」备份仅覆盖账号凭据 |

## 八、分发包清单建议

```
服务器\（pob mod 装好后助手与本文就在里面，不用另外分发）
  Mods\Binaries\pob\
    pob.dll / mod.json / settings.json      pob mod（汉化补丁版）
    POB导入助手.py                          助手（Python 标准库，直接运行）
    POB导入功能部署与使用说明.md             本文
  Tools\PobImport\                          外部转换器（exe + 依赖）
  Mods\Source\pob\                          可选：mod 与转换器源码（便于自行重建）
```

分发对象按「三、服务端准备」五步走即可上线；助手就在 `Mods\Binaries\pob\` 里，按第四节跑起来就行。
