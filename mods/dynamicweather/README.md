# 动态天气与时间（`dynamicweather`）

纯服务端 LocalExile 模组：你每次进入地图、剧情区域，以及（可选）城镇或藏身处时，它都为这个实例 roll 一套彼此协调的
**时间与光照（`.env`）**、**全局天气（`.env`）**，以及可选的**附着的环境粒子发射器（`.ao`）**。

## 功能

- **原版区域保持概率（`defaultArea`）：** 可开关并设百分比（`0–100%`，默认 `35%`），让区域完全保留原版的光照与天气。
- **三层氛围：**
  1. **时间与色调分级（`.env`）：** 白天（`EndGameColdRiverDay`、`EndGameBeachStrand`、`EndGameFields`、`EndGameDunes`、
     `HideoutLight`……）、日出/日落（`1_3` 黎明、`HideoutSunspire`、`HideoutTwilightTempleSolaris`、`HideoutTwilightTempleLunaris`、
     `3_1` 黄昏）、夜晚（`1_2` 夜晚、`EndGameOasisNight`、`HideoutMoonTemple`、`HideoutDarkwood`、`HideoutDark`），
     以及特殊色相（`HideoutLunarisCelestial`、`HideoutSolarisCelestial`、`HideoutCosmicAtlas`、`HellscapeFlesh/Demon/Pale`）。
  2. **全局天气（`.env`）：** 风暴（`BismuthOreStormEnv`、`KaruiHideoutStormEnv`）、雪（`BismuthOreSnowEnv`、
     `KaruiHideoutSnowEnv`、`HideoutBlankSnow`）、火/灰/余烬（`BismuthOreFireEnv`、`KaruiHideoutFireEnv`、
     `HellscapeAshesFalling`、`HellscapeEmbersFalling*`）、雾（`HideoutMistWood`、`EndGameEncounter_ReflectingMist`、
     `LeagueAfflictionEncounter`、`HideoutBlankClouds`）、沙（`ExpeditionUndergroundSand`）、雨（`EndGameGraveyard`、
     `EndGameIndustrialDocks2`、`3_18_3_demon_rain`）、血雨/雷祭。
  3. **藏身处 / 天气 `.ao` 粒子（`aoParticles`）：** `Snowfall`、`Rain`、`Blood Rain`、`Ice Gale`、`Fire Gale`、
     `Wasteland Sandstorm`、`Wild Wind`、`Falling Leaves`、`Blown Leaves`、`Blown Grass`、`Ghostly Fog`、`Water Fog`、
     `Blood Fog`、`Fetid Smog`、`Glowing Embers`、`Lava Glow`、`Glow Worms`、`Wisp Swarm`、`Golden Sparkles`、
     `Madcap Spores`、`Huntsman Spores`、`Affliction Dust`、`Demon Clouds`、`Automaton Lightning`、`Black/White Polaris`、
     `Corrupted Specks`、`Wrangler Gold Rain`。
- **两种 `.ao` 组合模式：**
  - `stack`：`.ao` 粒子作为第二层独立 roll，叠在 `.env` 天气之上。
  - `countAsWeather`：`.ao` 粒子与 `.env` 天气共用同一次天气 roll（每个区域要么 `.env` 天气，要么 `.ao` 粒子，不会同时有）。
- **一致的氛围与地貌标记：**
  - `Indoor` / `Outdoor`：洞穴与室内区域跳过天空/雨/雪，但保留适合室内的雾、余烬、孢子、光照与灾祸色相。
  - `Hot` / `Cold`：沙漠/火山地图永远不 roll 霜雪；雪原/冰川地图永远不 roll 火风/沙暴；同一区域里 `Hot` 与 `Cold`
    预设不会跨层混用。
  - `Normal` / `Relaxing` / `Wild`：各自可配权重、可开关（含 `relaxingOnly` 模式）。

## 设置

LocalExile v0.7.2-beta 与 v0.7.3-beta。这个服务端脚本依赖 Game。不需要客户端插件。
启动器保存的改动对整个服务端生效。重载会清掉当前天气。重新进区域或用 `/weather roll` 才会应用新设置。

- `enabled` 打开或关闭模组。`where` 默认打开地图与剧情（含支线区域）；城镇与藏身处要手动开。
- `defaultArea.enabled` 与 `chancePct` 控制第一次 roll。只有这次 roll 允许改动时，其他概率才会生效。
- `timeOfDay`、`weather` 与 `aoParticles` 各有开关与百分比概率。时间权重会乘到每个匹配预设的权重上。
  `weather.overlaysOnly` 默认跳过整区环境。
- `aoParticles.mode` 控制叠加方式。`countAsWeather` 模式下，天气的开关与概率同时管两个池。`scalePct` 范围 50 到 250。
- `coherence` 的三项各自独立开关室内/室外过滤、地貌检查与层间兼容。`vibes` 下关掉某个标签，就会排除所有带该标签的
  预设。匹配到的最大的权重（0–500）生效。`relaxingOnly` 要求带 Relaxing 标签。
- `presentation` 控制实时渐变（0–15 秒）、聊天播报与命令注册。进入区域时光照立即生效。

## 游戏内命令

roll、预览与清除都对这个实例里的所有人生效。手动预览会绕过自动的区域与标签过滤。
`default` 与 `aomode` 命令需要 `presentation.allowSettingsCommands`（默认关闭）。打开它等于允许任何玩家为整个服务端
保存改动。

- `/weather` —— 显示当前区域的室内/室外与地貌标签，以及生效的时间/天气/粒子层。
- `/weather roll [force]` —— 给当前实例重新 roll 一套氛围（`force` 跳过原版默认概率那一次 roll）。
- `/weather clear` —— 把模组氛围清回区域的原版默认。
- `/weather list [time|weather|ao|indoor|outdoor|cold|hot|normal|wild|relaxing]` —— 列出可用预设。
- `/weather set <键|名字|none>` —— 给某一层预览/应用任意预设（`none` 表示重置）。
- `/weather default <on|off|0-100>` —— 实时更新并保存「保持原版区域」的设置。
- `/weather aomode <stack|weather|off>` —— 实时更新并保存 `.ao` 粒子的叠加方式。
