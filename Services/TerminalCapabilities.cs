using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;

namespace FmtMauiBallistic.Services;

internal static class TerminalCapabilities
{
    internal static bool CanPollPower(AssetTerminal terminal) =>
        terminal.TerminalServiceProvider == (short)SbdTrackingServiceProviders.OrbComm_IDP_FMT
        && !IsSatC(terminal);

    internal static bool IsSatC(AssetTerminal terminal)
    {
        // Match SatC, Sat_C and Inmarsat_C provider names in the shared enum.
        short? code = (short?)terminal.TerminalServiceProvider;
        if (!code.HasValue)
            return false;

        string provider = ((SbdTrackingServiceProviders)code.Value).ToString()
            .Replace("_", "").Replace("-", "");
        if (provider.Contains("SatC", StringComparison.OrdinalIgnoreCase))
            return true;

        // Asset Details uses MobileID as the IMN for non-IDP terminals.
        // An Inmarsat-C IMN is nine digits starting with 4.
        return HasSatCNumber(terminal.MobileID);
    }

    internal static bool HasSatCNumber(string? mobileId)
    {
        string? imn = mobileId?.Trim();
        return imn is { Length: 9 } && imn[0] == '4' && imn.All(char.IsAsciiDigit);
    }
}
