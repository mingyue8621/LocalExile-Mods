# 传奇收集追踪

使用客户端原生的地面光柱、小地图图标与聊天播报，高亮掉落中「传奇仓库页尚未收集」的传奇装备——无需修改掉落过滤器，也不会改动掉落物本身。

聊天播报与命令支持中英文（`auto`、`zh`、`en`），`settings.json` 中的选项为英中双语标注。

兼容 LocalExile **0.8.0-beta**、**0.9.0-beta**、**0.9.1-beta** 与 **0.10.0-beta**。

## 功能

- **地面光柱（`beam`）**：在掉落位置生成常驻的原生客户端过滤光柱（11 种颜色），拾取后立即移除，无需任何过滤器改动。
- **小地图图标（`minimapIcon`）**：生成隐形、不阻挡操作、不可选中的标记，可使用全部 396 种原生 `LootFilter*` 小地图图标（11 种颜色 × 12 种形状 × 3 种尺寸），拾取时隐藏并移除。
- **聊天播报（`chat`）**：在聊天栏播报未拥有的传奇掉落；可选在未鉴定时直接显示传奇名称，或只显示基底类型。
- **拥有判定范围（`collection`）**：默认只检查传奇仓库页；可另外选择检查所有可见仓库页，以及当前角色背包中携带的物品。
- **独立开关**：光柱、小地图图标与聊天播报可任意组合开关。

## 命令

| 命令 | 说明 |
|---|---|
| `/uniques` | 显示传奇仓库页收集进度（`已收集 / 总数` 与百分比）及当前追踪设置。 |
| `/uniques test` | 在脚下预览当前配置的光柱、小地图图标与聊天播报（持续 8 秒后消失）。 |

## 设置

| 设置 | 默认 | 说明 |
|---|---|---|
| `language` | `auto` | 聊天与命令语言：`auto`（按系统区域设置或已提取的汉化客户端文件自动识别中文）、`zh` 或 `en`。 |
| `beam.enabled` | `true` | 是否在未拥有的传奇掉落上显示地面光柱。 |
| `beam.color` | `Cyan` | 光柱颜色（`Cyan`、`Red`、`Green`、`Blue`、`White`、`Brown`、`Yellow`、`Grey`、`Orange`、`Pink`、`Purple`）。 |
| `minimapIcon.enabled` | `true` | 是否在未拥有的传奇掉落上显示小地图/大地图图标。 |
| `minimapIcon.color` | `Cyan` | 图标颜色（与 `beam.color` 相同的 11 种颜色）。 |
| `minimapIcon.shape` | `Star` | 图标形状（`Star`、`Circle`、`Diamond`、`Hexagon`、`Square`、`Triangle`、`Cross`、`Moon`、`Raindrop`、`Kite`、`Pentagon`、`UpsideDownHouse`）。 |
| `minimapIcon.size` | `Large` | 图标尺寸（`Large`、`Medium`、`Small`）。 |
| `chat.enabled` | `true` | 是否有未拥有的传奇掉落时在聊天栏播报。 |
| `chat.revealName` | `true` | 未鉴定时也显示传奇名称；关闭则只显示基底类型。 |
| `collection.checkAllStashTabs` | `false` | 关：只检查传奇仓库页；开：检查本联盟内所有可见仓库页。 |
| `collection.checkInventory` | `false` | 开启后，当前角色背包中携带的传奇也视为已拥有。 |

---

## 兼容性

- 适用于 LocalExile **0.8.0-beta**、**0.9.0-beta**、**0.9.1-beta** 与 **0.10.0-beta**。
- 游戏内输入 `/uniques` 查看收集进度与状态，输入 `/uniques test` 在脚下预览当前样式。
