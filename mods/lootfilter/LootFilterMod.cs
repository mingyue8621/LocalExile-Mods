using System.Text;
using GameServer.Modding;

namespace LocalExile.Mods.LootFilter;

/// <summary>
/// 把「物品过滤器」装到客户端的过滤器目录（我的文档\My Games\Path of Exile）。
/// 自带三套：剑心（七档）、一乐（八档，小结巴音效）、文子（六档，物价版），设置里选一套；
/// 三套的 .filter 都已换算成 3.29 客户端数据（tools/adapt-lootfilter.py）。
/// <para>只负责把文件放到位，<b>不改客户端配置</b>：用哪一档由玩家在「选项 → 游戏 → 物品过滤器」里自己选，
/// 客户端把它记在 <c>production_Config.ini</c> 的 <c>item_filter</c>，下次上线仍是那一档（和官方一致）。</para>
/// <para>过滤器是客户端资源，服务端只能替**同一台机器**上的客户端装好；要让其他玩家也拿到，
/// 同样的文件得随客户端补丁或启动器分发（它们才在玩家的机器上跑）。</para>
/// </summary>
public sealed class LootFilterMod : IMod
{
    /// <summary>settings.json 的键，按名字对上（大小写无关）。</summary>
    public sealed record Options(bool Enabled, string FilterSet, bool CopySounds,
        string? SoundSource, string? TargetFolder, string? FiltersSource);

    /// <summary>一套过滤器：模组里的子目录名、装进客户端时音效文件夹叫什么。
    /// 音效文件夹名由过滤器本身决定（.filter 里 CustomAlertSound 写的就是这个相对路径）。</summary>
    sealed record FilterSet(string Id, string Label, string Folder, string SoundFolder);

    static readonly FilterSet Jianxin = new("jianxin", "剑心", "jianxin", "剑心音效");
    static readonly FilterSet Yile = new("yile", "一乐", "yile", "音效");
    static readonly FilterSet Wenzi = new("wenzi", "文子", "wenzi", "文子过滤音效");

    static readonly FilterSet[] Sets = [Jianxin, Yile, Wenzi];

    IModContext mod = null!;
    Options options = null!;
    FilterSet set = Jianxin;

    public void Load(IModContext context)
    {
        mod = context;
        options = mod.Settings<Options>();
        set = Sets.FirstOrDefault(s => string.Equals(s.Id, options.FilterSet, StringComparison.OrdinalIgnoreCase)) ?? Jianxin;
        GameEvents.Command(mod.Manifest.Id, "lootfilter", "/lootfilter [status|install] — 物品过滤器的安装状态与重装", Command);
        string summary = Install("启动");
        mod.Log($"物品过滤器（{set.Label}）：" + summary);
    }

    async Task Command(Player player, string[] args)
    {
        string action = args.Length == 0 ? "status" : args[0].ToLowerInvariant();
        if (action is "install" or "reload")
        {
            string summary = Install("手动");
            await Program.PlayerOf(player).Tell($"物品过滤器（{set.Label}）：{summary}");
            return;
        }
        if (action != "status" && action != "list")
        {
            await Program.PlayerOf(player).Tell("用法：/lootfilter [status|install]");
            return;
        }
        await Program.PlayerOf(player).Tell($"物品过滤器（{set.Label}）：{Describe()}\n用 /lootfilter install 重新安装一次。");
    }

    /// <summary>装一遍，返回一句给人看的结果。</summary>
    string Install(string why)
    {
        if (!options.Enabled) return "已在模组设置里关闭，没有动客户端";
        string target = TargetFolder();
        try
        {
            Directory.CreateDirectory(target);
            int filters = CopyFilters(target);
            int sounds = options.CopySounds ? CopySounds(target) : 0;
            // 只报「这次新复制了几个」：都是 0 说明客户端里已经是最新的，不是没装上。
            string work = filters + sounds == 0
                ? "客户端里已是最新，这次没有复制文件"
                : $"新复制 {filters} 个过滤文件、{sounds} 个音效";
            return $"{work}；目录 {target}；用哪一档进游戏在「选项 → 游戏 → 物品过滤器」里选，模组不改客户端设置（{why}）";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            return $"安装失败：{e.GetType().Name}: {e.Message}";
        }
    }

    string Describe()
    {
        if (!options.Enabled) return "已关闭（设置里重新打开后 /lootfilter install）";
        string target = TargetFolder();
        int present = CountFilters(target);
        string sounds = Directory.Exists(Path.Combine(target, set.SoundFolder)) ? "有音效" : "没有音效";
        return $"目录 {target}；{present} 个过滤文件，{sounds}；游戏里当前选中 {CurrentSelection(target)}（模组不代选，跟游戏里选的一致）";
    }

    static int CountFilters(string target)
    {
        try { return Directory.Exists(target) ? Directory.GetFiles(target, "*.filter").Length : 0; }
        catch (IOException) { return 0; }
    }

    /// <summary>客户端自己记的选中项，只读来显示，一个字节都不写。</summary>
    static string CurrentSelection(string target)
    {
        string ini = Path.Combine(target, "production_Config.ini");
        try
        {
            if (!File.Exists(ini)) return "（还没进过游戏）";
            foreach (string line in File.ReadAllText(ini, Encoding.UTF8).Replace("\r\n", "\n").Split('\n'))
                if (line.StartsWith("item_filter=", StringComparison.Ordinal))
                {
                    string value = line["item_filter=".Length..].Trim();
                    return value.Length == 0 ? "（没选）" : value;
                }
            return "（客户端不按 ini 记过滤器）";
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            return "（读不出来：" + e.GetType().Name + "）";
        }
    }

    /// <summary>客户端的过滤器目录：设置里写了就用它，没写就找「我的文档\My Games\Path of Exile」。</summary>
    string TargetFolder()
    {
        if (options.TargetFolder is { Length: > 0 } given) return given.Trim();
        string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string[] documents =
        [
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Path.Combine(home, "Documents"),
            Path.Combine(home, "OneDrive", "Documents"),
        ];
        foreach (string folder in documents)
        {
            if (string.IsNullOrEmpty(folder)) continue;
            string candidate = Path.Combine(folder, "My Games", "Path of Exile");
            if (Directory.Exists(candidate)) return candidate;
        }
        string fallback = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "My Games", "Path of Exile");
        return fallback.Length > 0 ? fallback : Path.Combine(home, "Documents", "My Games", "Path of Exile");
    }

    /// <summary>这一套的所有档位文件都放过去，客户端才能在游戏里自由切换；内容没变的不重写。
    /// 源目录优先用设置里指定的（换一版过滤器只改设置），否则用模组自带的 filters/&lt;这套&gt;。
    /// 换套不过滤的另一套：留在客户端的旧文件还能在游戏里选，不会顶掉这次的选中项。</summary>
    int CopyFilters(string target)
    {
        string source = FiltersFrom();
        if (source.Length == 0 || !Directory.Exists(source)) return 0;
        int copied = 0;
        foreach (string file in Directory.GetFiles(source, "*.filter"))
        {
            string destination = Path.Combine(target, Path.GetFileName(file));
            if (Same(file, destination)) continue;
            File.Copy(file, destination, overwrite: true);
            copied++;
        }
        return copied;
    }

    /// <summary>过滤器文件从哪来：设置里的「过滤器来源目录」，没设就用模组自带的这一套。</summary>
    string FiltersFrom()
    {
        string configured = (options.FiltersSource ?? "").Trim();
        if (configured.Length > 0 && Directory.Exists(configured)) return configured;
        return Path.Combine(mod.Folder, "filters", set.Folder);
    }

    /// <summary>音效按需补齐（12~13 MB、200 多个），只在缺失或大小不同时复制。源优先用设置里指定的
    /// （换了风格包只改设置），否则用模组自带的 sounds/&lt;这套&gt;。</summary>
    int CopySounds(string target)
    {
        string source = SoundsFrom();
        if (source.Length == 0 || !Directory.Exists(source)) return 0;
        string destination = Path.Combine(target, set.SoundFolder);
        Directory.CreateDirectory(destination);
        int copied = 0;
        foreach (string file in Directory.GetFiles(source, "*.mp3"))
        {
            string to = Path.Combine(destination, Path.GetFileName(file));
            if (Same(file, to)) continue;
            File.Copy(file, to, overwrite: true);
            copied++;
        }
        return copied;
    }

    /// <summary>音效从哪来：设置里的「音效来源目录」，没设就用模组自带的这一套。</summary>
    string SoundsFrom()
    {
        string configured = (options.SoundSource ?? "").Trim();
        if (configured.Length > 0 && Directory.Exists(configured)) return configured;
        return Path.Combine(mod.Folder, "sounds", set.Folder);
    }

    static bool Same(string from, string to)
    {
        try
        {
            if (!File.Exists(to)) return false;
            return new FileInfo(from).Length == new FileInfo(to).Length;
        }
        catch (IOException) { return false; }
    }
}
