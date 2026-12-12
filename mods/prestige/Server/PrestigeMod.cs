using System.Globalization;
using System.Runtime.CompilerServices;
using GameServer.Modding;

public sealed class PrestigeMod : IMod
{
    // A connection, not just a character id, owns its confirmation. Leaving the area cancels it.
    sealed class Selection
    {
        public int Rank;
        public PrestigeReward Reward;
        public bool Confirmed;
    }

    readonly ConditionalWeakTable<Player, Selection> selections = new();
    PrestigeSettings settings = new();
    Action<string> log = _ => { };

    public void Load(IModContext mod)
    {
        settings = mod.Settings<PrestigeSettings>();
        PrestigeRules.ValidateSettings(settings);
        log = mod.Log;
        var owner = mod.Manifest.Id;
        PrestigePanel.Register(owner, settings.RankShimmer);
        PrestigeChronicler.Register(owner, Interact);
        GameEvents.Command(owner, "prestige", "/prestige [history [page] | choose life/mana/speed/gold | confirm | cancel]", Command);
        GameEvents.CharacterAtRest.Add(owner, AtRest);
        PrestigeBonuses.Register(owner);
    }

    Task Command(Player player, string[] args)
    {
        var action = args.FirstOrDefault()?.ToLowerInvariant();
        if (action == "history") return History(player, args);
        if (args.Length == 0 || action is "status" or "preview") return Preview(player);
        if (action == "choose" && args.Length == 2 && ParseReward(args[1]) is { } reward)
            return Choose(player, reward);
        if (action == "confirm" && args.Length == 1)
            return settings.AllowChatConfirmation ? Confirm(player, npc: false)
                : Reply(player, "去卡鲁海岸找娜瓦莉确认你选的奖励。");
        if (action == "cancel")
        {
            if (selections.TryGetValue(player, out var selected) && selected.Confirmed)
                return Reply(player, "你已确认的退隐正在保存中。");
            selections.Remove(player);
            return Reply(player, "已取消转世选择。");
        }
        return Reply(player, "用法：/prestige、/prestige history、/prestige choose life|mana|speed|gold、/prestige confirm、/prestige cancel。");
    }

    Task Interact(Player player) => selections.TryGetValue(player, out _)
        ? Confirm(player, npc: true) : Preview(player);

    async Task Preview(Player player)
    {
        string? name = player.Character.Name;
        if (name is null) return;
        var history = PrestigeRetirement.History(name);
        int rank = history.Rank + 1;
        var save = CharacterSaves.Load(name);
        bool kitava = save is not null && PrestigeRetirement.HasEarnedKitava(save);
        int level = player.Pools.Level;
        await Reply(player, $"记述者娜瓦莉 —— 转世阶位 {history.Rank}。下一阶：第 {rank} 阶，需要 {PrestigeRules.RequiredLevel(settings, rank)} 级。你现在 {level} 级。"
            + (settings.RequireKitava ? $" 本世第十章奇塔弗：{(kitava ? "已完成" : "未完成")}。" : ""));
        var offers = Enum.GetValues<PrestigeReward>().Where(reward => PrestigeRules.RewardError(settings, history, reward) is null);
        await Reply(player, "任选一项：" + string.Join("、", offers.Select(reward => Describe(reward, PrestigeRules.RewardValue(settings, rank, reward)))) + "。");
        await Reply(player, "将在暮光海滩从 1 级重开：剧情任务、奖励、惩罚、天赋和升华都重新来过。保留你的名字与外观、仓库、金币、异界图鉴、转世记录和已发现的传送点。");
        if (PrestigeRetirement.InventoryRefusal(player) is { } why) await Reply(player, why);
        await Reply(player, "在城镇里用 /prestige choose life|mana|speed|gold 选择。用 /prestige history 查看过去的每一世。");
    }

    async Task Choose(Player player, PrestigeReward reward)
    {
        if (!Game.InTown(player)) { await Reply(player, "请在城镇里选择转世奖励。"); return; }
        if (player.Character.Name is not { } name) return;
        int rank = PrestigeRetirement.History(name).Rank;
        if (PrestigeRetirement.Check(player, settings, rank, reward) is { } why) { await Reply(player, why); return; }
        var selection = selections.GetOrCreateValue(player);
        if (selection.Confirmed) return;
        selection.Rank = rank;
        selection.Reward = reward;
        await Reply(player, $"第 {rank + 1} 阶：{Describe(reward, PrestigeRules.RewardValue(settings, rank + 1, reward))}。确认后会结束本次会话，等级、经验、剧情和天赋全部重置；重新选同一个角色即可开始新的一世。仓库、传送点和《生平之书》都会保留。");
        await Reply(player, settings.AllowChatConfirmation
            ? "去卡鲁海岸找娜瓦莉说话，或输入 /prestige confirm 完成退隐。/prestige cancel 保留这一世。"
            : "去卡鲁海岸找娜瓦莉说话即可退隐。/prestige cancel 保留这一世。");
    }

    async Task Confirm(Player player, bool npc)
    {
        if (!Game.InTown(player) || (npc && !PrestigeChronicler.IsNearby(player)))
        { await Reply(player, "回城镇站到娜瓦莉身边再确认。"); return; }
        if (!selections.TryGetValue(player, out var selection))
        { await Reply(player, "先用 /prestige choose 选中一项奖励再确认。"); return; }
        if (selection.Confirmed) return;
        string? why = PrestigeRetirement.Check(player, settings, selection.Rank, selection.Reward);
        if (why is not null) { selections.Remove(player); await Reply(player, why); return; }
        selection.Confirmed = true;
        // EndAsync waits for this command's connection loop. The final save invokes AtRest.
        _ = End(player);
    }

    async Task End(Player player)
    {
        try { await Program.EndAsync(player, "prestige retirement", "娜瓦莉正在记录这一世，请重新选择你的角色。"); }
        catch (Exception error) { selections.Remove(player); log($"Could not finish retiring {player.Character.Name}: {error.Message}"); }
    }

    Task AtRest(Player player)
    {
        if (!selections.TryGetValue(player, out var selection) || !selection.Confirmed) return Task.CompletedTask;
        selections.Remove(player);
        string? why = PrestigeRetirement.Apply(player, settings, selection.Rank, selection.Reward);
        log(why is null ? $"{player.Character.Name} earned prestige rank {selection.Rank + 1} ({selection.Reward})."
            : $"{player.Character.Name} kept the previous life: {why}");
        return Task.CompletedTask;
    }

    async Task History(Player player, string[] args)
    {
        if (player.Character.Name is not { } name) return;
        int page = 1;
        if (args.Length > 2 || (args.Length == 2 && !int.TryParse(args[1], NumberStyles.None, CultureInfo.InvariantCulture, out page)))
        { await Reply(player, "用法：/prestige history [页码]。"); return; }
        var history = PrestigeRetirement.History(name);
        if (history.Rank == 0) { await Reply(player, "《生平之书》：你的第一世还在进行中。"); return; }
        int pages = 1 + (history.Rank - 1) / 5;
        if (page < 1 || page > pages) { await Reply(player, $"请选择第 1 到 {pages} 页。"); return; }
        await Reply(player, $"《生平之书》—— {name}，阶位 {history.Rank}。第 {page}/{pages} 页。");
        foreach (var life in history.Lives.Reverse().Skip((page - 1) * 5).Take(5))
            await Reply(player, $"第 {life.Rank} 阶：{life.ActualLevel} 级 {life.Ascendancy}（要求 {life.RequiredLevel} 级），{Describe(life.Reward, life.Value)}。"
                + (life.HeirloomMilestone ? " 已记录传家宝里程碑。" : "")
                + (life.LevelHundredMilestone ? " 已记录首次 100 级转世。" : ""));
    }

    static Task Reply(Player player, string line) => player.Commands!.Reply(line);
    static PrestigeReward? ParseReward(string word) => word.ToLowerInvariant() switch
    {
        "life" => PrestigeReward.Life, "mana" => PrestigeReward.Mana,
        "speed" => PrestigeReward.MovementSpeed, "gold" => PrestigeReward.Gold, _ => null
    };
    static string Describe(PrestigeReward reward, int value) => reward switch
    {
        PrestigeReward.Life => $"+{value} 最大生命", PrestigeReward.Mana => $"+{value} 最大魔力",
        PrestigeReward.MovementSpeed => $"+{value}% 移动速度", _ => $"{value:N0} 联赛金币"
    };
}
