# 第三戒指槽

给所有角色开放第三个戒指槽——也就是「无形之手」升华天赋授予的 `enable_ring_slot_3` 属性——全职业、全赛季生效，
且不需要点出该升华。

用 Waypoint 安装，或把本文件夹复制到 `Mods/Binaries/thirdringslot`，然后 `/mod_enable thirdringslot`。服务端在每次
重算角色属性时（登录、切换区域、Gateway 重启）补上该属性，客户端在两个戒指槽旁显示第三个戒指插槽。

没有聊天命令，也没有设置项；它不改任何物品、任务或客户端文件。

**停用或卸载本模组前，请先把第三槽里的戒指取出来**：`/mod_disable thirdringslot` 会撤掉该属性，客户端随之关闭该槽，
届时留在里面的戒指就取不出来了，直到重新启用本模组。

1.0.2 兼容 LocalExile v0.6.0-beta、v0.6.1-beta、v0.7.0-beta、v0.7.1-beta（`uint` 版 `Stat.*` API）。
