using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;
using FmtMauiBallistic.Views.Controls;

namespace FmtMauiBallistic.Views;

internal sealed class PollHeader(StandardHeaderCard card, AssetModel asset)
{
    private int version;

    internal async Task RefreshAsync()
    {
        int request = ++version;
        Show(null, checking: true);
        AssetTerminal? terminal = null;
        try
        {
            using var service = new AssetService();
            if (asset.AssetGuid != Guid.Empty)
                terminal = await service.FetchTerminalAsync(asset.AssetGuid);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Terminal status unavailable: {ex.GetType().Name}");
        }

        if (request == version) Show(terminal);
    }

    internal void Show(AssetTerminal? terminal, bool checking = false)
    {
        // A fresh pre-command check supersedes any pending page-load response.
        if (!checking) version++;
        if (terminal?.AssetGuid != asset.AssetGuid) terminal = null;
        string? mobile = string.IsNullOrWhiteSpace(terminal?.MobileID) ? asset.MobileID : terminal.MobileID;
        string status = checking ? "Checking terminal status…" : "Status unavailable";
        ImageSource? dot = null;
        if (terminal?.FmtActivationCode is { } code)
        {
            bool online = code == (short)TerminalStatusCodes.Online;
            status = online ? "Terminal status: Online" : "Terminal status: Offline";
            dot = ImageSource.FromResource("FmtMauiBallistic.Resources.Images." +
                (online ? "green.png" : "panic_red.png"));
        }

        card.Header = new StandardHeaderCardModel
        {
            Heading = terminal?.AssetName ?? asset.AssetName,
            PrimaryLabel = mobile ?? string.Empty,
            PrimaryLabelIsVisible = !string.IsNullOrWhiteSpace(mobile),
            SecondaryLabel = status,
            SecondaryLabelSuffixImage = dot,
            TirtiaryLabel = asset.NetworkTypeDisplayName ?? string.Empty,
            TirtiaryLabelIsVisible = !string.IsNullOrWhiteSpace(asset.NetworkTypeDisplayName),
            IconGlyph = (string)Application.Current!.Resources["IconShip"]
        };
    }
}
