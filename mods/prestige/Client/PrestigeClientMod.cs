using LocalExile.Client.Sdk;
using LocalExile.Client.Sdk.Engine;

namespace Prestige.Client;

public sealed class PrestigeClientMod : IClientMod
{
    public sealed record RankReply(long RequestId, int Rank, bool Shimmer = false);

    IClientContext? context;
    PrestigePanel? panel;
    long currentRequest;
    bool installed;

    public void Load(IClientContext context)
    {
        this.context = context;
        panel = new PrestigePanel(context);
        // The rank row only exists on the in-game character sheet, so the sheet rewrite waits for an area:
        // replacing Metadata/UI/InGameState/CharacterPanel/CharacterPanel.ui while the client is still entering
        // its first area (login / character select) leaves the client stuck on the loading screen with no error.
        var lifecycle = context.Game.Lifecycle;
        if (!string.IsNullOrEmpty(lifecycle.CurrentAreaId)) InstallOnce();
        context.TrackDisposable(context.Net.On<RankReply>(reply =>
            context.Scheduler.RunOnGameThread(() =>
            {
                if (reply.RequestId > 0 && reply.RequestId == currentRequest && reply.Rank >= 0)
                    panel?.SetRank(reply.Rank, reply.Shimmer);
            }), "RankReply"));
        lifecycle.AreaEntered += Entered;
        lifecycle.AreaLeft += Leave;
        lifecycle.Disconnected += Leave;
        if (!string.IsNullOrEmpty(lifecycle.CurrentAreaId)) RequestRank();
    }

    void Entered(AreaEventArgs _)
    {
        InstallOnce();
        RequestRank();
    }

    /// <summary>Registers the rank row and the rewritten character sheet once, on the first area.</summary>
    void InstallOnce()
    {
        if (installed || panel is null) return;
        installed = true;
        panel.Install();
    }

    void RequestRank()
    {
        // A late answer from the previous area or character must never relabel the current sheet.
        currentRequest = Random.Shared.NextInt64(1, long.MaxValue);
        panel?.SetRank(null, false);
        context!.Net.Send(currentRequest, "RankRequest");
    }

    void Leave(string? _)
    {
        currentRequest = 0;
        panel?.SetRank(null, false);
    }

    public void Unload()
    {
        if (context is null) return;
        var lifecycle = context.Game.Lifecycle;
        lifecycle.AreaEntered -= Entered;
        lifecycle.AreaLeft -= Leave;
        lifecycle.Disconnected -= Leave;
        currentRequest = 0;
        panel?.Dispose();
        panel = null;
        context = null;
    }
}
