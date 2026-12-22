using FmtMauiBallistic.Models;
using FmtMauiBallistic.ViewModel;
using System.Text.RegularExpressions;

namespace FmtMauiBallistic.Views;

public partial class IdpVmailView : ContentPage
{
    IdpVmailViewModel _vm;
    static readonly Regex rexEmail = new Regex(@"^[a-zA-Z0-9_.+-]+@[a-z0-9-]+\.[a-z0-9-.]+$", RegexOptions.Compiled);

    public IdpVmailView(IdpVmailViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
        _vm = vm;

    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.GetIdpVmailDetail(_vm.ag);
    }

    private async void btnSave_Clicked(object sender, EventArgs e)
    {
        bool isUpdated = await _vm.UpdateIdpVmailSetting();
    }

    private async Task<bool> validateEmailAddress(string address)
    {
        if (!rexEmail.IsMatch(address))
            await Shell.Current.DisplayAlertAsync("Invalid Email Address", "Please enter a valid Email Address format.", "OK", FlowDirection.LeftToRight);
        else
            return true;

        return false;
    }

    private async void btnAddAddress_Clicked(object sender, EventArgs e)
    {

        bool isValid = await validateEmailAddress(editorNewAutoCcAddress.Text);

        if (isValid)
        {
            var res = await _vm.CreateAutoCcAddress(editorNewAutoCcAddress.Text);
            if (res)
                editorNewAutoCcAddress.Text = string.Empty;
        }
            
    }

    private async void deleteAutoCcAddress_Tapped(object sender, TappedEventArgs e)
    {
        if (e.Parameter is VmailAutoCcAddressesModel item)
        {
            bool ans = await DisplayAlertAsync("Please Confirm!", "Are you sure you want to delete this Auto Cc address?", "Yes", "No");
            if (ans)
            {
                bool isDeleted = await _vm.DeleteAutoCcAddress(item);
                if (isDeleted)
                {
                    _vm.CcList.Remove(item);
                    
                }                    
                else
                    await DisplayAlertAsync("Error", "There occured a problem while deleting this Auto Cc address. Please contact the system admin.", "Ok");
            }
                
        }
    }

    private void editorNewAutoCcAddress_TextChanged(object sender, TextChangedEventArgs e)
    {
        if(!string.IsNullOrWhiteSpace(e.NewTextValue) || e.NewTextValue != " ")
        {
            btnAddAddress.IsEnabled = true;
        }
    }
}