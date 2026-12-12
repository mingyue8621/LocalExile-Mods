using System.Globalization;
using System.Runtime.CompilerServices;
using GameServer.Core.Protocol.Instance;
using GameServer.Modding;

namespace LocalExile.Mods.TrainingDummy;

/// <summary>
/// A practice room, entered the way every other room is: a portal. Walking into the hideout stands a portal named
/// "训练场" beside the character; clicking it goes to the arena, where the dummies are already waiting — one group per
/// rarity, in four directions — and a portal back to the hideout stands beside the arrival. Nothing has to be typed.
///
/// A dummy is an ordinary monster: the client's own Target Dummy (<c>NoAi.ais</c>: never moves, never swings), its life
/// raised far past anything a hit can remove, and filled up again once it is down to its last fifth, so it never dies
/// and its bar still moves. Damage is read off the life it lost between two frames, which counts hits and ailments
/// alike — the same number a real monster of that rarity would have lost.
///
/// The four rarities are the server's own, so a rare dummy has a rare monster's life, defences and resistances: a hit
/// on it reads like a hit on a rare monster of that level, not like a punchbag of made-up numbers. The chat reports the
/// running DPS; the commands remain for anyone who wants them.
/// </summary>
public sealed class TrainingDummyMod : IMod
{
    /// <summary>The client's training dummy: the MannequinDestroyable model, and the AI file that does nothing.</summary>
    const string DummyVariety = "Metadata/Monsters/Dummy/Dummy";

    const int LifeFloor = 1_000_000;
    const int LifeCeiling = 2_000_000_000;
    const double RecentSeconds = 3;

    /// <summary>The portal into the arena, and where each rarity's group stands (angle in radians, from the arrival).</summary>
    const string ArenaPortalName = "训练场";
    const string ReturnPortalName = "回藏身处";
    const int GroupDistance = 15;

    static readonly (MonsterRarity Rarity, double Angle)[] Groups =
    [
        (MonsterRarity.Normal, -Math.PI / 2),
        (MonsterRarity.Magic, 0),
        (MonsterRarity.Rare, Math.PI / 2),
        (MonsterRarity.Unique, Math.PI),
    ];

    sealed record Choices(string? Arena, int Count, int Life, double MeterSeconds, int Level);

    Choices _choices = new("pvp1Open", 5, 500_000_000, 2, 0);
    string _id = "trainingdummy";
    IModContext? _mod;

    /// <summary>One character's practice session: the dummies it placed, what it has done to them, and its reporting.</summary>
    sealed class Session
    {
        public readonly HashSet<uint> Dummies = [];
        public readonly Dictionary<uint, uint> LastLife = [];
        public readonly Queue<(double At, double Damage)> Recent = new();
        public double Total;
        public double Peak;
        public double Started = -1;
        public double LastDamageAt = -1;
        public double NextReport;
        public long Hits;
        public long Samples;
        public bool Meter = true;
        public int Level;
        /// <summary>The area was furnished already (the portal, or the dummies of the arena).</summary>
        public bool Arranged;
        /// <summary>The hideout this character came from, for the portal back.</summary>
        public string? Hideout;
    }

    // Keyed by the connection: an area change is a new Player, so a session never counts across two areas (the dummies
    // stay behind in the old one).
    readonly ConditionalWeakTable<Player, Session> _sessions = new();

    // The hideout each character last stood in. A session does not survive the walk into the arena (a new Player), so
    // the portal back needs the answer kept by name.
    static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string> LastHideout = new(StringComparer.Ordinal);

    public void Load(IModContext mod)
    {
        _mod = mod;
        _id = mod.Manifest.Id;
        _choices = Clamp(mod.Settings<Choices>());
        mod.Log($"dummies: {_choices.Count} at a time (a unique one alone), life {_choices.Life}, level "
            + (_choices.Level > 0 ? _choices.Level.ToString(CultureInfo.InvariantCulture) : "the character's")
            + $", reports every {_choices.MeterSeconds:0.#} s"
            + (string.IsNullOrWhiteSpace(_choices.Arena) ? ", in place" : $", arena {_choices.Arena}")
            + "; a portal into it stands beside the character in a hideout");

        GameEvents.Command(_id, "dummy",
            "/dummy [spawn <normal|magic|rare|unique> [count] | clear | reset | arena | door | report | meter <on|off> | level <0-100>]",
            Command);
        GameEvents.AreaTick.Add(_id, GameEvents.Always(Tick));
        GameEvents.PlayerHitMonster.Add(_id, (player, targetId, _, _) =>
        {
            if (_sessions.TryGetValue(player, out var session) && session.Dummies.Contains(targetId)) session.Hits++;
        });
    }

    static Choices Clamp(Choices c) => c with
    {
        Count = Math.Clamp(c.Count, 1, 10),
        Life = Math.Clamp(c.Life, LifeFloor, LifeCeiling),
        MeterSeconds = Math.Clamp(c.MeterSeconds, 0, 30),
        Level = Math.Clamp(c.Level, 0, 100),
    };

    // ---- the room ----------------------------------------------------------------------------------------------------

    /// <summary>GameEvents.AreaTick: on the first frame of an area, stands the portal (in a hideout) or furnishes the
    /// arena; then reads the dummies' life.</summary>
    async Task Tick(Player player, double seconds)
    {
        var session = _sessions.GetOrCreateValue(player);
        if (!session.Arranged)
        {
            session.Arranged = true;
            try { await Arrange(player, session); }
            catch (Exception e) when (e is IOException or ObjectDisposedException or InvalidOperationException)
            {
                _mod?.Log($"could not furnish {player.Layout.Id}: {e.Message}");
            }
        }
        await Sample(player, session, seconds);
    }

    /// <summary>In a hideout: a portal into the arena beside the character. In the arena: the four groups of dummies
    /// and a portal back to the hideout. Anywhere else: nothing.</summary>
    async Task Arrange(Player player, Session session)
    {
        string arena = _choices.Arena?.Trim() ?? "";
        // The catalog's own answer first; a hideout area's id still says "Hideout" when its row is missing.
        string? hideoutArea = HideoutCatalog.ByArea(player.Layout.Hash)?.AreaId
            ?? (player.Layout.Id.Contains("Hideout", StringComparison.OrdinalIgnoreCase) ? player.Layout.Id : null);
        if (hideoutArea is not null)
        {
            session.Hideout = hideoutArea;
            if (player.Character.Name is { Length: > 0 } who) LastHideout[who] = hideoutArea;
            if (arena.Length == 0) return;
            string what = await PlaceDoor(player, arena, ArenaPortalName, newInstance: true);
            if (what.Length > 0 && player.Commands is not null)
                await player.Commands.Reply($"[木桩] {what}");
            return;
        }
        if (arena.Length > 0 && string.Equals(player.Layout.Id, arena, StringComparison.OrdinalIgnoreCase))
        {
            string home = session.Hideout
                ?? (player.Character.Name is { Length: > 0 } name && LastHideout.TryGetValue(name, out var last) ? last : null)
                ?? HideoutCatalog.Default?.AreaId ?? "";
            // The dummies first, so the way back can stand clear of them too.
            var placed = await Furnish(player, session);
            if (home.Length > 0) await PlaceDoor(player, home, ReturnPortalName, newInstance: false, placed);
        }
    }

    /// <summary>Stands a clickable portal leading to <paramref name="target"/>; "" once it is up, else why it is not.</summary>
    async Task<string> PlaceDoor(Player player, string target, string name, bool newInstance,
        IReadOnlyList<(int X, int Y)>? keepClearOf = null)
    {
        var world = Program.WorldOf(player);
        var here = player.Walk.Position(player.Clock.Elapsed.TotalSeconds);
        var spot = DoorSpot(player, here, keepClearOf);
        uint? id = await world.SpawnPortalAsync(spot.X, spot.Y, target, new PortalOptions(Owner: name, NewInstance: newInstance));
        if (id is not uint portal)
        {
            _mod?.Log($"no portal to {target} at ({spot.X}, {spot.Y})");
            return $"没能把「{name}」的门立起来（目标区域 {target} 可能用不了）。";
        }
        // Say how far it ended up from the waypoint: the whole point of the search, and the only way to tell from a
        // log whether a hideout's layout left it room (see the 12-cell "still on the waypoint" report of 2026-12-04).
        string berth = player.Layout.Waypoint is { } wp
            ? $", {Math.Round(Math.Sqrt(Math.Pow(spot.X - wp.GridX, 2) + Math.Pow(spot.Y - wp.GridY, 2)))} cells from the waypoint at ({wp.GridX}, {wp.GridY})"
            : ", no waypoint in this layout";
        _mod?.Log($"portal 0x{portal:x} \"{name}\" to {target} at ({spot.X}, {spot.Y}){berth}");
        return "";
    }

    /// <summary>Where the door stands: on a ring 17–24 cells out from the hideout's waypoint, on the side nearest the
    /// character. Measured from the waypoint because the character lands on it, and that far out because both models
    /// are five cells wide — the live log of 2026-12-04 has a door 12.2 cells away that still read as "on the waypoint".
    /// Stays clear of the map device and the furniture too, and only widens when the hideout leaves no such cell.</summary>
    (int X, int Y) DoorSpot(Player player, (int X, int Y) here, IReadOnlyList<(int X, int Y)>? keepClearOf)
    {
        var layout = player.Layout;
        var world = Program.WorldOf(player);
        // Anchors are the tall, solid things a door must not be drawn over; the rest of the doodads only need not to be
        // stood in. A hideout's waypoint is on the layout itself, the map device among its doodads.
        var anchors = new List<(int X, int Y)>();
        if (layout.Waypoint is { } waypoint) anchors.Add((waypoint.GridX, waypoint.GridY));
        var furniture = new List<(int X, int Y)>();
        if (HideoutCatalog.ByArea(layout.Hash) is { } hideout)
            foreach (var doodad in hideout.Doodads)
                if (doodad.Type is { } type && HideoutCatalog.IsMapDevice(type)) anchors.Add((doodad.X, doodad.Y));
                else furniture.Add((doodad.X, doodad.Y));

        static bool Clear(int x, int y, IReadOnlyList<(int X, int Y)> blocks, int distance)
        {
            long limit = (long)distance * distance;
            for (int i = 0; i < blocks.Count; i++)
            {
                long dx = x - blocks[i].X, dy = y - blocks[i].Y;
                if (dx * dx + dy * dy < limit) return false;
            }
            return true;
        }
        bool Fits(int x, int y) => x >= 0 && y >= 0 && x < layout.GridW && y < layout.GridH
            && layout.WalkableFor(x, y, 3) && Clear(x, y, anchors, 15) && Clear(x, y, furniture, 5)
            && (keepClearOf is null || Clear(x, y, keepClearOf, 6));

        // A ring at a fixed distance from the waypoint, not an offset off the character: the character lands on the
        // waypoint itself (log 2026-12-04: spawn (235,191), waypoint (241,197)), so anything measured from it is
        // either touching the waypoint or off the map. Of the cells on the ring, take the one nearest the character,
        // so the door is a short walk away rather than behind a pillar.
        var centre = anchors.Count > 0 ? anchors[0] : here;
        (int X, int Y)? pick = null;
        double nearest = double.MaxValue;
        for (int k = 0; k < 16; k++)
        {
            double angle = k * Math.Tau / 16;
            foreach (var radius in new[] { 20, 24, 17 })
            {
                int x = centre.X + (int)Math.Round(radius * Math.Cos(angle));
                int y = centre.Y + (int)Math.Round(radius * Math.Sin(angle));
                if (!Fits(x, y)) continue;
                double dx = x - here.X, dy = y - here.Y;
                double distance = dx * dx + dy * dy;
                if (distance < nearest) { nearest = distance; pick = (x, y); }
            }
        }
        if (pick is { } chosen) return chosen;

        // A hideout crowded enough to leave no such cell: settle for the widest berth the layout allows at all.
        var avoid = new List<(int X, int Y)>(anchors);
        if (keepClearOf is not null) avoid.AddRange(keepClearOf);
        foreach (var (radius, clear) in new[] { (34, 15), (44, 10), (54, 7) })
            if (world.FindOpenSpot(here, 8, radius, avoid, clear) is { } found) return found;
        avoid.AddRange(furniture);
        if (world.FindOpenSpot(here, 8, 54, avoid, 5) is { } beside) return beside;
        return world.FindOpenSpot(here, 8, 54, anchors, 5) ?? (here.X + 14, here.Y + 14);
    }

    /// <summary>The arena's four groups: one per rarity, each a ring of its own, a short walk apart. Returns every cell
    /// a dummy stands on, so the portal back can keep clear of them.</summary>
    async Task<List<(int X, int Y)>> Furnish(Player player, Session session)
    {
        var world = Program.WorldOf(player);
        var here = player.Walk.Position(player.Clock.Elapsed.TotalSeconds);
        var placed = new List<(int X, int Y)>();
        var made = new List<(MonsterRarity Rarity, int Count)>();
        foreach (var (rarity, angle) in Groups)
        {
            var center = (X: here.X + (int)Math.Round(GroupDistance * Math.Cos(angle)),
                Y: here.Y + (int)Math.Round(GroupDistance * Math.Sin(angle)));
            var at = world.FindOpenSpot(center, 0, 7, placed, 5) ?? center;
            int count = rarity == MonsterRarity.Unique ? 1 : _choices.Count;
            int done = await Spawn(player, session, rarity, count, at, 4, placed);
            made.Add((rarity, done));
        }
        session.NextReport = 0;

        if (player.Commands is null) return placed;
        string list = string.Join(" · ", made.Select(m => $"{Label(m.Rarity)} {m.Count}"));
        await player.Commands.Reply($"[木桩] 训练场就位：{list}，四个方向各一组，想测哪档就打哪组。");
        await player.Commands.Reply("[木桩] 命中与 DPS 会每几秒报在聊天里（/dummy report 看详情）；旁边的门可以回藏身处。");
        return placed;
    }

    // ---- the meter ---------------------------------------------------------------------------------------------------

    /// <summary>GameEvents.AreaTick: reads the life every dummy lost since the last frame, fills a dummy that has been
    /// beaten down to its last 5% back up, and reports on the configured interval.</summary>
    async Task Sample(Player player, Session session, double seconds)
    {
        if (session.Dummies.Count == 0) return;
        double now = player.Clock.Elapsed.TotalSeconds;
        double damage = 0;
        var monsters = player.Area.Monsters;
        foreach (uint id in session.Dummies.ToArray())
        {
            if (!monsters.TryGetValue(id, out var monster) || monster.Dead)
            {
                session.Dummies.Remove(id);
                session.LastLife.Remove(id);
                continue;
            }
            uint last = session.LastLife.TryGetValue(id, out uint seen) ? seen : monster.Life;
            // Down to 1 is the culling floor: that frame's damage was cut short, so it is dropped rather than reported
            // as a hit of the whole bar.
            if (monster.Life < last && monster.Life > 1) damage += last - monster.Life;
            if (monster.Life < monster.MaxLife / 5)
            {
                monster.Life = monster.MaxLife;
                last = monster.MaxLife;
            }
            else last = monster.Life;
            session.LastLife[id] = last;
        }
        if (damage <= 0) return;

        if (session.Started < 0) session.Started = now;
        session.Total += damage;
        if (damage > session.Peak) session.Peak = damage;
        session.LastDamageAt = now;
        session.Samples++;
        session.Recent.Enqueue((now, damage));
        while (session.Recent.Count > 0 && session.Recent.Peek().At < now - RecentSeconds) session.Recent.Dequeue();

        if (!session.Meter || _choices.MeterSeconds <= 0 || now < session.NextReport) return;
        session.NextReport = now + _choices.MeterSeconds;
        await player.Commands!.Reply(Brief(session, now));
    }

    static string Brief(Session session, double now)
    {
        double elapsed = Elapsed(session, now);
        double recent = RecentDps(session, now);
        return $"[木桩] 最近 {Num(recent)} DPS · 平均 {Num(session.Total / elapsed)} DPS · 累计 {Num(session.Total)}"
            + $" · {elapsed:0.0} 秒 · 命中 {session.Hits}";
    }

    static double Elapsed(Session session, double now) =>
        Math.Max(0.5, (session.LastDamageAt > session.Started ? session.LastDamageAt : now) - session.Started);

    static double RecentDps(Session session, double now) =>
        session.Recent.Sum(sample => sample.Damage) / Math.Min(RecentSeconds, Elapsed(session, now));

    // ---- the commands ------------------------------------------------------------------------------------------------

    async Task Command(Player player, string[] args)
    {
        if (player.Commands is null) return;
        var session = _sessions.GetOrCreateValue(player);
        string what = args.Length == 0 ? "help" : args[0].ToLowerInvariant();
        switch (what)
        {
            case "help":
                await Help(player, session);
                return;
            case "spawn":
            {
                if (args.Length > 1 && ParseRarity(args[1]) is not { } parsed)
                {
                    await player.Commands.Reply($"难度要 normal、magic、rare 或 unique，不是 \"{args[1]}\"。");
                    return;
                }
                var rarity = args.Length > 1 ? ParseRarity(args[1])!.Value : MonsterRarity.Normal;
                int count = rarity == MonsterRarity.Unique
                    ? 1
                    : args.Length > 2 && int.TryParse(args[2], out int asked) ? Math.Clamp(asked, 1, 10) : _choices.Count;
                int made = await Spawn(player, session, rarity, count);
                await player.Commands.Reply(made == 0
                    ? "木桩没放出来：这个区域不能生成怪物（看看服务端日志）。"
                    : $"放了 {made} 个{Label(rarity)}木桩（等级 {session.Level}），开始打吧。");
                return;
            }
            case "clear":
            {
                int removed = await Clear(player, session);
                await player.Commands.Reply(removed == 0 ? "这里没有你放的木桩。" : $"清掉了 {removed} 个木桩。");
                return;
            }
            case "reset":
                Reset(session);
                await player.Commands.Reply("统计已清零，重新计时。");
                return;
            case "arena":
                await Arena(player);
                return;
            case "door":
            {
                string arena = _choices.Arena?.Trim() ?? "";
                if (arena.Length == 0)
                {
                    await player.Commands.Reply("设置里没填训练场区域（arena），门没地方可去。");
                    return;
                }
                string problem = await PlaceDoor(player, arena, ArenaPortalName, newInstance: true);
                await player.Commands.Reply(problem.Length > 0 ? problem : $"「{ArenaPortalName}」的门已经放在你旁边了。");
                return;
            }
            case "report":
                await Report(player, session);
                return;
            case "meter":
            {
                if (args.Length > 1 && args[1].ToLowerInvariant() is "on" or "off")
                    session.Meter = args[1].ToLowerInvariant() == "on";
                session.NextReport = 0;
                await player.Commands.Reply(session.Meter ? "实时播报已打开。" : "实时播报已关闭（用 /dummy report 看）。");
                return;
            }
            case "level":
            {
                if (args.Length > 1 && int.TryParse(args[1], out int level))
                {
                    session.Level = Math.Clamp(level, 0, 100);
                    await player.Commands.Reply(session.Level == 0
                        ? "木桩等级跟随角色，下次生成生效。"
                        : $"木桩等级 {session.Level}，下次生成生效。");
                    return;
                }
                await player.Commands.Reply($"木桩等级 {session.Level}（0 跟随角色）。用法 /dummy level <0-100>");
                return;
            }
            default:
                await player.Commands.Reply($"不知道 \"/dummy {what}\"。");
                await Help(player, session);
                return;
        }
    }

    async Task Help(Player player, Session session)
    {
        if (player.Commands is null) return;
        await player.Commands.Reply("回藏身处：脚边会有「训练场」的门，点它进去，四档木桩已经摆好，打完点旁边的门回来。");
        await player.Commands.Reply("/dummy spawn <normal|magic|rare|unique> [数量] — 就地再放一组，传奇固定 1 个");
        await player.Commands.Reply("/dummy clear — 清掉自己放的木桩；/dummy reset — 统计清零");
        await player.Commands.Reply("/dummy door — 在身边再立一扇训练场的门；/dummy arena — 直接传送");
        await player.Commands.Reply($"/dummy report — 详细战绩；/dummy meter <on|off> — 实时播报（现在{(session.Meter ? "开" : "关")}）"
            + $"；/dummy level <0-100> — 木桩等级（现在 {(session.Level == 0 ? "跟随角色" : session.Level.ToString(CultureInfo.InvariantCulture))}）");
    }

    async Task Report(Player player, Session session)
    {
        if (player.Commands is null) return;
        if (session.Total <= 0)
        {
            await player.Commands.Reply("还没有伤害。进训练场打那几组木桩，或者 /dummy spawn 放一组。");
            return;
        }
        double now = player.Clock.Elapsed.TotalSeconds;
        double elapsed = Elapsed(session, now);
        await player.Commands.Reply($"[木桩] {session.Dummies.Count} 个木桩，等级 {session.Level}，战斗 {elapsed:0.0} 秒");
        await player.Commands.Reply($"[木桩] 累计 {Num(session.Total)} · 平均 {Num(session.Total / elapsed)} DPS"
            + $" · 最近 {RecentSeconds:0} 秒 {Num(RecentDps(session, now))} DPS");
        await player.Commands.Reply($"[木桩] 命中 {session.Hits} 次 · 采样 {session.Samples} 帧 · 单帧峰值 {Num(session.Peak)}");
    }

    // ---- the dummies -------------------------------------------------------------------------------------------------

    async Task<int> Spawn(Player player, Session session, MonsterRarity rarity, int count,
        (int X, int Y)? center = null, int ring = 7, List<(int X, int Y)>? taken = null)
    {
        var world = Program.WorldOf(player);
        int level = session.Level > 0 ? session.Level : Math.Clamp(player.Pools.Level, 1, 100);
        session.Level = level;
        uint life = (uint)_choices.Life;
        var origin = center ?? player.Walk.Position(player.Clock.Elapsed.TotalSeconds);
        var placed = taken ?? [];
        int made = 0;
        for (int i = 0; i < count; i++)
        {
            double angle = -Math.PI / 2 + (count == 1 ? 0 : i * Math.Tau / count);
            var aim = (X: origin.X + (int)Math.Round(ring * Math.Cos(angle)),
                Y: origin.Y + (int)Math.Round(ring * Math.Sin(angle)));
            var spot = world.FindOpenSpot(aim, 1, 6, placed, 3) ?? aim;
            placed.Add(spot);
            uint? spawned = await world.SpawnMonsterAsync(DummyVariety, spot.X, spot.Y,
                new MonsterSpawnOptions(Level: (byte)level, Rarity: rarity, Name: $"木桩·{Label(rarity)}"));
            if (spawned is not uint id || id == 0) continue;
            if (player.Area.Monsters.TryGetValue(id, out var monster))
            {
                monster.MaxLife = life;
                monster.Life = life;
                // A culling strike takes what is left of a bar; this one is never allowed to go below its floor.
                monster.CannotDie = true;
            }
            session.Dummies.Add(id);
            session.LastLife[id] = life;
            made++;
        }
        if (made > 0) session.NextReport = 0;
        return made;
    }

    async Task<int> Clear(Player player, Session session)
    {
        int removed = 0;
        foreach (uint id in session.Dummies.ToArray())
        {
            if (!player.Area.Monsters.Remove(id)) continue;
            await Program.Send(player, InstanceProtocol.RemoveObject(id), $"0x02bd remove dummy 0x{id:x}");
            removed++;
        }
        session.Dummies.Clear();
        session.LastLife.Clear();
        return removed;
    }

    static void Reset(Session session)
    {
        session.Total = 0;
        session.Peak = 0;
        session.Started = -1;
        session.LastDamageAt = -1;
        session.NextReport = 0;
        session.Hits = 0;
        session.Samples = 0;
        session.Recent.Clear();
    }

    async Task Arena(Player player)
    {
        if (player.Commands is null) return;
        string arena = _choices.Arena?.Trim() ?? "";
        if (arena.Length == 0)
        {
            await player.Commands.Reply("设置里没填训练场区域（arena），木桩就在脚下生成。");
            return;
        }
        if (string.Equals(player.Layout.Id, arena, StringComparison.OrdinalIgnoreCase))
        {
            await player.Commands.Reply($"已经在训练场（{arena}）了。");
            return;
        }
        await player.Commands.Reply($"正在传送到训练场 {arena}…");
        if (!await Program.WorldOf(player).TravelTo(arena, "training dummy arena"))
            await player.Commands.Reply($"进不去 {arena}：服务器没有到那里的路。可以试试 /goto {arena}，或者把 arena 留空就地生成。");
    }

    // ---- names and numbers -------------------------------------------------------------------------------------------

    static MonsterRarity? ParseRarity(string word) => word.ToLowerInvariant() switch
    {
        "normal" or "n" or "普通" => MonsterRarity.Normal,
        "magic" or "m" or "魔法" or "蓝" => MonsterRarity.Magic,
        "rare" or "r" or "稀有" or "黄" or "精英" => MonsterRarity.Rare,
        "unique" or "u" or "传奇" or "boss" or "首领" => MonsterRarity.Unique,
        _ => null,
    };

    static string Label(MonsterRarity rarity) => rarity switch
    {
        MonsterRarity.Magic => "魔法",
        MonsterRarity.Rare => "稀有",
        MonsterRarity.Unique => "传奇",
        _ => "普通",
    };

    /// <summary>A damage number as Chinese players read it: 万 above ten thousand, 亿 above a hundred million.</summary>
    static string Num(double value) => value switch
    {
        >= 1e8 => (value / 1e8).ToString("0.##", CultureInfo.InvariantCulture) + "亿",
        >= 1e4 => (value / 1e4).ToString("0.##", CultureInfo.InvariantCulture) + "万",
        _ => value.ToString("0", CultureInfo.InvariantCulture),
    };
}
