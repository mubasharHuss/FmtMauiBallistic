using FmtMauiBallistic.ViewModel;

namespace FmtMauiBallistic.Views;

public partial class ManageUserPermissionsView : ContentPage
{
    ManageUserPermissionsViewModel _vm;

    public ManageUserPermissionsView(ManageUserPermissionsViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
        _vm = vm;
	}

    private async void btnSave_Clicked(object sender, EventArgs e)
    {
        await _vm.UpdateAdditionalClaimsSetting();
    }

    private async void btnCancel_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.Navigation.PopAsync();
    }
}