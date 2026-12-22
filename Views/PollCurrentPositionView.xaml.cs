using System.Diagnostics;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.Views;

public partial class PollCurrentPositionView : ContentPage
{
    private const string SpinnerAnimation = "PollPositionSpinner";

    private static readonly TimeSpan StatusTimeout = TimeSpan.FromMinutes(25);
    private static readonly TimeSpan InitialCheckDelay = TimeSpan.FromSeconds(8);

    private readonly AssetModel _assetModel;
    private bool _isPolling;

    public PollCurrentPositionView(AssetModel assetModel)
    {
        ArgumentNullException.ThrowIfNull(assetModel);

        _assetModel = assetModel;
        InitializeComponent();

        lableAssetName.Text = $"Asset Name: {_assetModel.AssetName}";
        pollPositionStatusLable.Text = "Tap the button to poll the current position.";
    }

    private async void onClickPollPosition(object? sender, EventArgs e)
    {
        if (_isPolling)
            return;

        if (_assetModel.AssetGuid == Guid.Empty)
        {
            pollPositionStatusLable.Text = "Please select an asset.";
            return;
        }

        _isPolling = true;

        try
        {
            bool confirmed = await DisplayAlertAsync(
                "Confirm",
                "Do you want to poll the current position?",
                "Yes",
                "No");

            if (!confirmed)
                return;

            SetSpinnerVisible(true);
            pollPositionStatusLable.Text = "Sending position request…";

            await PollPositionAsync();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Position polling failed: {ex}");
            pollPositionStatusLable.Text = "An error occurred while polling the position.";
        }
        finally
        {
            SetSpinnerVisible(false);
            _isPolling = false;
        }
    }

    private async Task PollPositionAsync()
    {
        Guid assetGuid = _assetModel.AssetGuid;

        using IAssetGateway assetGateway = new AssetService();
        var terminal = await assetGateway.GetAssetTerminalByAssetGuidAsync(assetGuid);

        if (terminal is null)
        {
            pollPositionStatusLable.Text = "No terminal was found for this asset.";
            return;
        }

        if (terminal.FmtActivationCode != (short)TerminalStatusCodes.Online)
        {
            pollPositionStatusLable.Text = "The selected asset is offline.";
            return;
        }

        short provider = (short)terminal.TerminalServiceProvider;
        var pollService = new PollCommandsService();
        var result = await pollService.PollTerminalCurrentPostion(assetGuid, provider);

        if (result is null || result.OperationResult != "Successful")
        {
            pollPositionStatusLable.Text = string.IsNullOrWhiteSpace(result?.Message)
                ? "The position request could not be sent."
                : result.Message;
            return;
        }

        if (provider != (short)SbdTrackingServiceProviders.OrbComm_IDP_FMT &&
            provider != (short)SbdTrackingServiceProviders.OrbComm_IDP_As_Service)
        {
            pollPositionStatusLable.Text = "Position request sent.";
            return;
        }

        var elapsed = Stopwatch.StartNew();
        TimeSpan delay = InitialCheckDelay;
        pollPositionStatusLable.Text = "Waiting for command confirmation…";

        while (elapsed.Elapsed < StatusTimeout)
        {
            string? status = await pollService.GetForwardMessageStatus(
                assetGuid, result.ForwardMessageID);

            if (string.Equals(status, "RECEIVED", StringComparison.OrdinalIgnoreCase))
            {
                pollPositionStatusLable.Text = "The vessel received the position request.";
                return;
            }

            TimeSpan remaining = StatusTimeout - elapsed.Elapsed;
            if (remaining <= TimeSpan.Zero)
                break;

            pollPositionStatusLable.Text =
                $"Waiting for command confirmation… {elapsed.Elapsed:m\\:ss} elapsed.";

            await Task.Delay(delay < remaining ? delay : remaining);
            delay *= 2;
        }

        pollPositionStatusLable.Text =
            "The request was sent, but delivery was not confirmed in time.";
    }

    private void SetSpinnerVisible(bool isVisible)
    {
        this.AbortAnimation(SpinnerAnimation);
        progressBar.Rotation = 0;
        progressBar.IsVisible = isVisible;

        if (!isVisible)
            return;

        new Animation(angle => progressBar.Rotation = angle, 0, 360)
            .Commit(this, SpinnerAnimation, length: 1_200,
                easing: Easing.Linear, repeat: () => true);
    }
}