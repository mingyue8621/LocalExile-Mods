# 命名工坊

> **兼容性：** LocalExile `0.7.2-beta` 以上（稀有物品名、`/rename`、稀有怪物名都走原生 `GameEvents.MonsterName`）  
> **配合：** 任何物品过滤器（生成或自定义的名字不会破坏过滤规则）

把千篇一律的两段式稀有物品名与稀有怪物名，换成几百万种有主题的幻想名字——还能**给鼠标上的任意物品改名**。

---

## 功能

- **自定义物品改名：** 把任意物品拿到鼠标上，给它一个永久的自定义名，仓库、交易和重登都保留。
- **有主题的稀有掉落名：** 稀有掉落会拿到与物品类别相称的名字（例如 *Edge of Embers*、*The Devourer's Sundered Eye*、*Duskspike Volley*），继续制作也不会丢。
- **有主题的稀有怪物名：** 稀有怪物会按自己的族类（亡灵、野兽、恶魔、构装体、人类……）roll 称号（例如 *Balizar the Heartless*、*Judge Oglor the Graveborn*）。
- **词表完全可改：** 在 `names.json` 里改句式、权重与词池（保存后热重载）。

---

## 命令（`/rename` 与 `/namesmith`）

| 命令 | 说明 |
| --- | --- |
| `/rename <新名字>` | 给鼠标上当前的物品一个永久的自定义名 |
| `/rename random` | 给鼠标上的物品随便生成一个有主题的名字 |
| `/rename clear` | 去掉鼠标上物品的自定义名 |
| `/namesmith item [数量]` | 在聊天栏预览 `数量` 个生成的稀有物品名 |
| `/namesmith monster [数量]` | 在聊天栏预览 `数量` 个生成的稀有怪物名 |

> **关于 `/rename`：** 通货、宝石、命运卡，以及没有 `Mods` 组件的任务物品存不了自定义名。传奇物品默认不在 `rename.rarities` 里，因为 LocalExile 核心会用 `Item.CustomName` 判断某些传奇/遗物的佣兵与涂膏条件；确实想给传奇改名，就在设置里打开 `"unique"`。

---

## 设置

| 设置 | 默认 | 说明 |
| --- | --- | --- |
| `rename.enabled` / `maxLength` | `true` / `40` | 开关 `/rename` 与名字最长的字符数 |
| `rename.rarities` / `markup` | `normal`、`magic`、`rare` / `false` | 哪些稀有度能改名（`unique` 需手动开）；允许游戏的文本标记字符 |
| `items.enabled` / `chance` / `kinds` | `true` / `100%` / 全部 | 稀有物品掉落时自动起名 |
| `monsters.enabled` / `chance` / `rarities` | `true` / `100%` / 稀有 | 怪物生成时自动起名 |
| `monsters.friendly` / `named` | `false` / `false` | 是否也给召唤物改名，或替换已经被命名过的传奇怪物 |
