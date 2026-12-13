# 幸存者

「幸存者」赛季：在怪潮中活下去。技能自动施放，每升一级可三选一强化，七个阶段以七个关卡 Boss 收尾。流放之路没有这种
赛季，所以它是一个模组。

它原是 LocalExile 的三个 Custom 模块 `SurvivorsSkills`、`SurvivorsRewards`、`SurvivorsRun` 加上其赛季 `Survivors`，
代码一致，各自一个文件夹（按此顺序加载）；现在整局运行改为在玩家所在赛季里查找本模组的 id。一局的流程、奖励、Boss
与各项限制见 LocalExile 的
[Agents/docs/game/survivors-mode.md](https://github.com/LocalExile/LocalExile/blob/main/Agents/docs/game/survivors-mode.md)。

## 开启方式

安装后重启服务端即可。幸存者赛季随模组一起提供（`Leagues/Survivors/`）并列出它；幸存者角色也可以重新进游戏了。
它是赛季模组（`"leagues": "listed"`），且除自身外**只允许**外观、聊天、命令三类模组（`"only"`；游戏本体始终允许）：
若某赛季在列出它之外还列了别的东西，该赛季不会加载，并会说明原因。

原先列过旧模块（`Custom/Survivors/SurvivorsRun` 等）的赛季不会自动获得本模组：id 不同。请在同一次改动里把这三个
一起换成 `survivors`，因为旧条目不允许与它并存：

```json
{ "My Run": { "remove": ["SurvivorsSkills", "SurvivorsRewards", "SurvivorsRun"], "add": ["survivors"] } }
```

## 游戏内

在幸存者赛季中使用 `/survivors start`、`stop`、`pick <1-6>`、`status`，另有更多诊断命令（`test`、`link`、
`matrix`、`rank`、`unique`、`uniques`、`curve`）。环境变量 `Game_SURVIVORS_BOSS_LIFE`、
`Game_SURVIVORS_STAGE_SECONDS`、`Game_SURVIVORS_MAX_ALIVE`、`Game_SURVIVORS_TRACE` 用法同前，用于调节与追踪一局。

## LocalExile 版本

需要支持赛季模组的 LocalExile（[LocalExile #1588](https://github.com/LocalExile/LocalExile/pull/1588)）：兼容
LocalExile v0.7.0-beta、v0.7.1-beta（1.0.1 版兼容 v0.6.1-beta）。若某个 LocalExile 仍带这些 Custom 模块，则由它们运行、
使用 LocalExile 自带的幸存者赛季，本模组不加载（因为没有赛季列出它）。

`tests/` 保留了它从 LocalExile 三个模块时期带来的测试；这些测试需要 LocalExile 的测试工程，目前在此处尚不能运行。
要跑起来需先：从本模组的 `Leagues/` 读取赛季、用单一所有者 `survivors` 替代三个模块 id，并调用一次
`SurvivorsSkillsModule.LoadData()`。
