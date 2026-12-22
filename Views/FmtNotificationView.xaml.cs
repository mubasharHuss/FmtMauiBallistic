using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class FmtNotificationView : ContentPage
{
    FmtNotificationViewModel _vm;
    public FmtNotificationView(FmtNotificationViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        _vm.initialized();
        base.OnAppearing();
    }

    private async void addNewFmtNotification_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.Navigation.PushAsync(new AddNewFmtNotificationView(new AddNewFmtNotificationViewModel(new FalconMegaSolutions.BaseStandard.Entities.NotificationSettingModel() { AssetGuid = _vm._assetModel.AssetGuid }))).ConfigureAwait(false);
    }
}