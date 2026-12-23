using System.Diagnostics;
using FalconMegaSolutions.BaseStandard.Entities;
using FalconMegaSolutions.BaseStandard.Entity;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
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
        if (_isBusy || _assetTerminal is not { } terminal || !CanRunAction(terminal))
            return;

        _isBusy = true;

        try
        {
            bool resetAlert = HasActiveAlert(terminal);
            string question = resetAlert
                ? "Do you want to reset the SSAS alert?"
                : "Do you want to put SSAS into test mode?";

            if (!await DisplayAlertAsync("Confirm", question, "Yes", "No"))
                return;

            IsProgressBarLoading = true;
            var service = new PollCommandsService();

            if (resetAlert)
                await ResetAlertAsync(service, terminal);
            else
                await EnterTestModeAsync(service, terminal.AssetGuid);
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

        short provider = (short)terminal.TerminalServiceProvider;

        if (provider != (short)SbdTrackingServiceProviders.OrbComm_IDP_FMT &&
            provider != (short)SbdTrackingServiceProviders.OrbComm_IDP_As_Service)
        {
            showResultOfResetRequest.Text =
                "The selected terminal does not support the SSAS reset command.";
            return;
        }

        showResultOfResetRequest.Text = "Sending SSAS reset request…";

        var result = await service.ResetTerminalSsas(terminal.AssetGuid, provider);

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
        showResultOfResetRequest.Text = "Requesting SSAS test mode…";

        var result = await service.SetSsasTestModeON(assetGuid);

        if (result?.OperationResult != "SSAS_Test")
        {
            showResultOfResetRequest.Text = string.IsNullOrWhiteSpace(result?.OperationResult)
                ? "The SSAS test mode request failed."
                : result.OperationResult;
            return;
        }

        await RefreshTerminalAsync();

        showResultOfResetRequest.Text = _assetTerminal?.IsWebSetTestModeON == true
            ? "SSAS is in test mode."
            : "The test mode request was accepted. The updated SSAS state could not be verified.";
    }

    private async Task RefreshTerminalAsync()
    {
        _assetTerminal = null;
        UpdateHeader();

        if (_assetModel.AssetGuid == Guid.Empty)
            return;

        using IAssetGateway gateway = new AssetService();
        _assetTerminal = await gateway.GetAssetTerminalByAssetGuidAsync(_assetModel.AssetGuid);
        UpdateHeader();
    }

    private void UpdateHeader()
    {
        AssetTerminal? terminal = _assetTerminal;
        string status = "SSAS Status: Unavailable";
        string? imageName = null;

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
            else if (terminal.IsWebSetTestModeON == true)
            {
                status = "SSAS Status: Test Mode";
                imageName = "orangecircle.png";
            }
            else if (HasActiveAlert(terminal))
            {
                status = "SSAS Status: SSAS Alert";
                imageName = "panic_red.png";
            }
            else if (terminal.IsWebSetTestModeON == false)
            {
                status = "SSAS Status: Normal";
                imageName = "green.png";
            }
        }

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

        if (terminal.IsSsasServiceSuspended == true)
            return "SSAS service is suspended.";

        if (terminal.IsWebSetTestModeON == true)
            return "SSAS is in test mode.";

        if (HasActiveAlert(terminal))
            return "Tap the button to reset the SSAS alert.";

        return terminal.IsWebSetTestModeON == false
            ? "Tap the button to enter test mode."
            : "The current SSAS mode is unavailable.";
    }

    private void UpdateActionVisibility()
    {
        ssasAction.IsVisible = _assetTerminal is { } terminal && CanRunAction(terminal);
    }

    internal static string MapAction(AssetTerminal terminal)
    {
        if (terminal.IsSsasServiceSuspended == true) return "suspended";
        if (terminal.IsWebSetTestModeON == true) return "testing";
        if (!CanRunAction(terminal)) return "unavailable";
        return HasActiveAlert(terminal) ? "reset" : "test";
    }

    private static bool CanRunAction(AssetTerminal terminal)
    {
        return terminal.IsSsasServiceSuspended != true
            && (HasActiveAlert(terminal) || terminal.IsWebSetTestModeON == false);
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