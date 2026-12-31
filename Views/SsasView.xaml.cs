using System.Diagnostics;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.Views;

public partial class SsasView : ContentPage
{
    private const string SpinnerAnimation = "SsasSpinner";
    private const string ImageResourcePrefix = "FmtMauiBallistic.Resources.Images.";

    private static readonly TimeSpan ConfirmationTimeout = TimeSpan.FromMinutes(25);
    private static readonly TimeSpan InitialCheckDelay = TimeSpan.FromSeconds(8);

    private readonly AssetModel _assetModel;
    private AssetTerminal? _assetTerminal;
    private bool _isBusy;
    private bool _isProgressBarLoading;

    public SsasView(AssetModel assetModel)
    {
        ArgumentNullException.ThrowIfNull(assetModel);

        _assetModel = assetModel;
        InitializeComponent();
        ssasAction.IsVisible = false;
    }

    public bool IsProgressBarLoading
    {
        get => _isProgressBarLoading;
        set
        {
            if (_isProgressBarLoading == value)
                return;

            _isProgressBarLoading = value;
            UpdateSpinner();
            OnPropertyChanged(nameof(IsProgressBarLoading));
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_isBusy)
            return;

        _isBusy = true;
        ssasAction.IsVisible = false;

        try
        {
            await RefreshTerminalAsync();
            showResultOfResetRequest.Text = GetActionPrompt();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"SSAS status lookup failed: {ex}");
            showResultOfResetRequest.Text = "Could not load SSAS status.";
        }
        finally
        {
            _isBusy = false;
            UpdateActionVisibility();
        }
    }

    private async void onclickedResetSsas(object? sender, EventArgs e)
    {
        if (_isBusy || _assetTerminal is not { } terminal || MapAction(terminal) is not ("reset" or "test"))
            return;

        _isBusy = true;

        try
        {
            string action = MapAction(terminal);
            bool testing = terminal.IsWebSetTestModeON == true;
            string question = testing
                ? "Reset SSAS to exit Test Mode?"
                : action == "reset"
                    ? "Do you want to reset the SSAS alert?"
                    : "Do you want to put SSAS into test mode?";

            if (!await DisplayAlertAsync("Confirm", question, "Yes", "No"))
                return;

            // A test can end or an alert can arrive while the dialog is open.
            await RefreshTerminalAsync();
            if (_assetTerminal is not { } current || MapAction(current) != action ||
                current.IsWebSetTestModeON != terminal.IsWebSetTestModeON ||
                current.TerminalServiceProvider != terminal.TerminalServiceProvider ||
                current.SsasLastAlertType != terminal.SsasLastAlertType)
            {
                showResultOfResetRequest.Text = GetActionPrompt();
                return;
            }

            IsProgressBarLoading = true;
            var service = new PollCommandsService();

            if (action == "reset")
                await ResetAlertAsync(service, current);
            else
                await EnterTestModeAsync(service, current.AssetGuid);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"SSAS action failed: {ex}");
            showResultOfResetRequest.Text =
                "Could not confirm the SSAS action. Reopen this page to refresh the status.";
        }
        finally
        {
            IsProgressBarLoading = false;
            _isBusy = false;
            UpdateActionVisibility();
        }
    }

    private async Task ResetAlertAsync(PollCommandsService service, AssetTerminal terminal)
    {
        if (terminal.FmtActivationCode != (short)TerminalStatusCodes.Online)
        {
            showResultOfResetRequest.Text = "The selected terminal is offline.";
            return;
        }

        if (MapAction(terminal) != "reset")
            return;

        if (!IsIdp(terminal) && !IsSatC(terminal))
        {
            showResultOfResetRequest.Text =
                $"Cannot verify SatC provider ({terminal.TerminalServiceProvider}). No reset was sent.";
            return;
        }

        short provider = (short)terminal.TerminalServiceProvider;
        showResultOfResetRequest.Text = "Sending SSAS reset request…";
        FalconMegaSolutions.BaseStandard.Entities.ForwardMessageActionResult result = null;
        if (provider == (short)SbdTrackingServiceProviders.OrbComm_IDP_FMT || provider == (short)SbdTrackingServiceProviders.OrbComm_IDP_As_Service)
        {
            result = await service.ResetIdpTerminalSsas(terminal.AssetGuid, provider);
        }
        else
        {
            result = await service.ResetSatCTerminalSsas(terminal.AssetGuid, provider);
        }

        // SatC returns a status string, not an IDP forward-message ID.
        if (!IsIdp(terminal))
        {
            await RefreshTerminalAsync();
            showResultOfResetRequest.Text = _assetTerminal is { } updated
                && updated.IsWebSetTestModeON == false && MapAction(updated) == "test"
                ? "SSAS Test Mode ended."
                : _assetTerminal is { } latest && MapAction(latest) == "onboard"
                    ? OnboardMessage
                    : "Could not verify that SSAS Test Mode ended. Refresh the terminal status.";
            return;
        }

        if (result?.OperationResult != "Successful")
        {
            showResultOfResetRequest.Text = string.IsNullOrWhiteSpace(result?.Message)
                ? "The SSAS reset request could not be sent."
                : result.Message;
            return;
        }

        var elapsed = Stopwatch.StartNew();
        TimeSpan delay = InitialCheckDelay;
        showResultOfResetRequest.Text = "Waiting for reset delivery confirmation…";

        while (elapsed.Elapsed < ConfirmationTimeout)
        {
            string? status = await service.GetForwardMessageStatus(
                terminal.AssetGuid, result.ForwardMessageID);

            if (string.Equals(status, "RECEIVED", StringComparison.OrdinalIgnoreCase))
            {
                // Preserve the status value expected by the existing reset service.
                await service.SetSsasReset(terminal.AssetGuid, status!);
                await RefreshTerminalAsync();

                showResultOfResetRequest.Text = _assetTerminal is { } refreshed
                    && refreshed.IsSsasServiceSuspended != true
                    && refreshed.IsWebSetTestModeON == false
                    && refreshed.SsasLastAlertType ==
                        (short)NotificationSettingReportType.Automatic_Position_Report
                    ? "Security alert reset completed."
                    : "Reset delivery was confirmed. The updated SSAS state could not be verified.";

                return;
            }

            TimeSpan remaining = ConfirmationTimeout - elapsed.Elapsed;
            if (remaining <= TimeSpan.Zero)
                break;

            showResultOfResetRequest.Text =
                $"Waiting for reset delivery confirmation… {elapsed.Elapsed:m\\:ss} elapsed.";

            await Task.Delay(delay < remaining ? delay : remaining);
            delay *= 2;
        }

        showResultOfResetRequest.Text = "Reset delivery was not confirmed in time.";
    }

    private async Task EnterTestModeAsync(PollCommandsService service, Guid assetGuid)
    {
        // Keep the command disabled and distinguish pending from confirmed Test Mode.
        string session = SessionStore.Snapshot;
        actionLabel.Text = "Enabling Test Mode…";
        showResultOfResetRequest.Text = "Waiting for SSAS confirmation…";
        UpdateHeader(testPending: true);
        try
        {
            FalconMegaSolutions.BaseStandard.Entities.ForwardMessageActionResult? result = null;
            try
            {
                result = await service.SetSsasTestModeON(assetGuid);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                // The command may have reached the server even if its reply was lost.
                Debug.WriteLine($"SSAS enable response unavailable: {ex.GetType().Name}");
            }
            bool accepted = string.Equals(result?.OperationResult?.Trim(), "SSAS_Test",
                StringComparison.OrdinalIgnoreCase);

            // The status endpoint can lag the command. Retry reads only.
            using var gateway = new AssetService();
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
            _assetTerminal = null;
            foreach (int delay in new[] { 0, 500, 1000, 2000 })
            {
                await Task.Delay(delay, timeout.Token);
                if (session.Length == 0 || session != SessionStore.Snapshot) return;
                var latest = await gateway.FetchTerminalAsync(assetGuid, timeout.Token);
                if (session != SessionStore.Snapshot) return;
                if (latest == null || latest.AssetGuid != assetGuid) continue;
                _assetTerminal = latest;
                if (latest.IsSsasServiceSuspended == true || HasActiveAlert(latest))
                {
                    showResultOfResetRequest.Text = GetActionPrompt();
                    return;
                }
                if (latest.IsWebSetTestModeON == true)
                {
                    showResultOfResetRequest.Text = "SSAS is in test mode.";
                    return;
                }
            }

            showResultOfResetRequest.Text = accepted
                ? "Request accepted. The terminal has not confirmed Test Mode."
                : "SSAS Test Mode was not confirmed. Check the terminal status before retrying.";
        }
        finally
        {
            UpdateHeader();
        }
    }

    private async Task RefreshTerminalAsync()
    {
        _assetTerminal = null;
        UpdateHeader();

        if (_assetModel.AssetGuid == Guid.Empty)
            return;

        using var gateway = new AssetService();
        var terminal = await gateway.FetchTerminalAsync(_assetModel.AssetGuid);
        if (terminal?.AssetGuid == _assetModel.AssetGuid)
            _assetTerminal = terminal;
        UpdateHeader();
    }

    private void UpdateHeader(bool testPending = false)
    {
        AssetTerminal? terminal = _assetTerminal;
        string status = "SSAS Status: Unavailable";
        string? imageName = null;
        Color indicator = Colors.LightGray;

        if (terminal is not null)
        {
            if (terminal.IsSsasServiceSuspended == true)
            {
                status = "SSAS Status: Suspended";

                if (!string.IsNullOrWhiteSpace(terminal.SsasSuspendedBy))
                    status += $" by {terminal.SsasSuspendedBy}";

                if (terminal.SsasSuspendedOn is { } suspendedOn)
                    status += $" on {suspendedOn:dd-MMM-yyyy HH:mm}";

                if (terminal.SsasServiceUnsuspendDataTime is { } resumesOn)
                    status += $" until {resumesOn:dd-MMM-yyyy HH:mm}";
            }
            else if (testPending || terminal.IsWebSetTestModeON == true)
            {
                status = testPending ? "SSAS Status: Confirming Test Mode…" : "SSAS Status: Test Mode";
                imageName = "orangecircle.png";
                indicator = Color.FromArgb("#FFAB40");
            }
            else if (HasActiveAlert(terminal))
            {
                status = "SSAS Status: SSAS Alert";
                imageName = "panic_red.png";
                indicator = Color.FromArgb("#FF6868");
            }
            else if (terminal.IsWebSetTestModeON == false)
            {
                status = "SSAS Status: Normal";
                imageName = "green.png";
                indicator = Color.FromArgb("#50D890");
            }
        }

        actionIcon.TextColor = indicator;
        actionRing.Fill = new SolidColorBrush(indicator);

        HeaderCard.Header = new StandardHeaderCardModel
        {
            Heading = terminal?.AssetName ?? _assetModel.AssetName,
            PrimaryLabel = terminal is null ? string.Empty : terminal.MobileID,
            SecondaryLabel = status,
            SecondaryLabelSuffixImage = imageName is null
                ? null
                : ImageSource.FromResource(ImageResourcePrefix + imageName),
            IconGlyph = (string)Application.Current!.Resources["IconShip"]
        };
    }

    private string GetActionPrompt()
    {
        if (_assetModel.AssetGuid == Guid.Empty)
            return "Please select an asset.";

        if (_assetTerminal is not { } terminal)
            return "No terminal was found for this asset.";

        return MapAction(terminal) switch
        {
            "suspended" => "SSAS service is suspended.",
            "onboard" => OnboardMessage,
            "reset" when terminal.IsWebSetTestModeON == true => "Reset SSAS to exit Test Mode.",
            "reset" => "Tap the button to reset the SSAS alert.",
            "test" => "Tap the button to enter test mode.",
            _ => "The current SSAS action is unavailable."
        };
    }

    private const string OnboardMessage = "Reset the SSAS alert on board using the SatC device.";

    private void UpdateActionVisibility()
    {
        string action = _assetTerminal is { } terminal ? MapAction(terminal) : "unavailable";
        ssasAction.IsVisible = action is "reset" or "test";
        actionLabel.Text = action == "reset" ? "Reset SSAS" : "Enable Test Mode";
    }

    private static bool IsIdp(AssetTerminal terminal) =>
        terminal.TerminalServiceProvider == (short)SbdTrackingServiceProviders.OrbComm_IDP_FMT ||
        terminal.TerminalServiceProvider == (short)SbdTrackingServiceProviders.OrbComm_IDP_As_Service;

    private static bool IsSatC(AssetTerminal terminal)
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
        string? imn = terminal.MobileID?.Trim();
        return imn is { Length: 9 } && imn[0] == '4' && imn.All(char.IsAsciiDigit);
    }

    internal static string MapAction(AssetTerminal terminal)
    {
        if (terminal.IsSsasServiceSuspended == true) return "suspended";
        // Use the same status as the header, even for numeric provider names.
        // ResetAlertAsync verifies the freshly loaded provider before dispatch.
        if (terminal.IsWebSetTestModeON == true) return "reset";
        if (HasActiveAlert(terminal))
        {
            if (IsIdp(terminal)) return "reset";
            return IsSatC(terminal) ? "onboard" : "unavailable";
        }
        return terminal.IsWebSetTestModeON == false ? "test" : "unavailable";
    }

    private static bool HasActiveAlert(AssetTerminal terminal)
    {
        return terminal.IsWebSetTestModeON != true
            && terminal.SsasLastAlertType ==
                (short)NotificationSettingReportType.Ship_Security_Alert;
    }

    private void UpdateSpinner()
    {
        this.AbortAnimation(SpinnerAnimation);
        progressBar.Rotation = 0;
        progressBar.IsVisible = IsProgressBarLoading;

        if (IsProgressBarLoading)
        {
            new Animation(angle => progressBar.Rotation = angle, 0, 360)
                .Commit(this, SpinnerAnimation, length: 1_200,
                    easing: Easing.Linear, repeat: () => true);
        }
    }
}