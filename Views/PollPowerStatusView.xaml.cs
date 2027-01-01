using System.Diagnostics;
using FalconMegaSolutions.BaseStandard.Enums;
using FalconMegaSolutions.BaseStandard.Interfaces.Mobile;
using FmtMauiBallistic.Models;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.Views;

public partial class PollPowerStatusView : ContentPage
{
    private const string SpinnerAnimation = "PollPowerStatusSpinner";

    private readonly AssetModel _assetModel;
    private bool _isPolling;
    private bool _isProgressBarLoading;

    public PollPowerStatusView(AssetModel assetModel)
    {
        ArgumentNullException.ThrowIfNull(assetModel);

        _assetModel = assetModel;
        InitializeComponent();

        HeaderCard.Header = new StandardHeaderCardModel
        {
            Heading = assetModel.AssetName,
            PrimaryLabel = assetModel.MobileID,
            PrimaryLabelIsVisible = !string.IsNullOrWhiteSpace(assetModel.MobileID),
            SecondaryLabel = assetModel.NetworkTypeDisplayName,
            SecondaryLabelIsVisible = !string.IsNullOrWhiteSpace(assetModel.NetworkTypeDisplayName),
            TirtiaryLabelIsVisible = false,
            IconGlyph = (string)Application.Current!.Resources["IconShip"]
        };
        pollPositionStatusLable.Text = "Tap the button to poll current power status.";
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
            OnPropertyChanged();
        }
    }

    private async void onClickPollCurrentPowerStatus(object? sender, EventArgs e)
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
                "Do you want to poll the current power status?",
                "Yes",
                "No");

            if (!confirmed)
                return;

            IsProgressBarLoading = true;
            pollPositionStatusLable.Text = "Sending power status request…";

            await PollPowerStatusAsync(_assetModel.AssetGuid);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Power status polling failed: {ex}");
            pollPositionStatusLable.Text =
                "Request status unknown\nCheck your connection and the latest vessel report before retrying.";
        }
        finally
        {
            IsProgressBarLoading = false;
            _isPolling = false;
        }
    }

    private async Task PollPowerStatusAsync(Guid assetGuid)
    {
        short provider;

        using (IAssetGateway assetGateway = new AssetService())
        {
            var terminal = await assetGateway.GetAssetTerminalByAssetGuidAsync(assetGuid);

            if (terminal is null)
            {
                pollPositionStatusLable.Text = "No terminal was found for this asset.";
                return;
            }

            if (terminal.FmtActivationCode != (short)TerminalStatusCodes.Online)
            {
                pollPositionStatusLable.Text = "The selected satellite terminal is offline.";
                return;
            }

            provider = (short)terminal.TerminalServiceProvider;
        }

        if (provider != (short)SbdTrackingServiceProviders.OrbComm_IDP_FMT)
        {
            pollPositionStatusLable.Text =
                "The selected satellite terminal does not support power status polling.";
            return;
        }

        var pollService = new PollCommandsService();
        var result = await pollService.PollTerminalPowerStatus(assetGuid, provider);

        if (result is null || result.OperationResult != "Successful")
        {
            pollPositionStatusLable.Text = string.IsNullOrWhiteSpace(result?.Message)
                ? "The power status request could not be sent."
                : $"Power request failed\n{result.Message}";
            return;
        }

        pollPositionStatusLable.Text = "Waiting for the vessel to confirm delivery…";
        var status = await DeliveryCountdown.WaitAsync(actionIcon, countdown,
            token => pollService.GetForwardMessageStatus(assetGuid, result.ForwardMessageID, token));
        if (status != null)
        {
            pollPositionStatusLable.Text = "Power status request delivery confirmed.";
            return;
        }

        pollPositionStatusLable.Text =
            "Delivery unconfirmed\nThe vessel may still respond. Check the latest power status before polling again.";
    }

    private void UpdateSpinner()
    {
        this.AbortAnimation(SpinnerAnimation);
        progressBar.Rotation = 0;
        progressBar.IsVisible = _isProgressBarLoading;

        if (_isProgressBarLoading)
        {
            new Animation(angle => progressBar.Rotation = angle, 0, 360)
                .Commit(this, SpinnerAnimation, length: 1_200,
                    easing: Easing.Linear, repeat: () => true);
        }
    }
}