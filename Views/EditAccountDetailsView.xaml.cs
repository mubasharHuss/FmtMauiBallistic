using FalconMegaSolutions.BaseStandard.Entity;
using FmtMauiBallistic.ViewModel;
using System.Text.RegularExpressions;

namespace FmtMauiBallistic.Views;

public partial class EditAccountDetailsView : ContentPage
{
    EditAccountDetailsViewModel _vm;
    Color textColor;
    static readonly Regex rexEmail = new Regex(@"^[a-zA-Z0-9_.+-]+@[a-z0-9-]+\.[a-z0-9-.]+$", RegexOptions.Compiled);

    public EditAccountDetailsView(EditAccountDetailsViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
        _vm = vm;
	}

    private bool checkRequiredInputs()
    {
        bool toReturn = true;

        
        if (string.IsNullOrWhiteSpace(emailAddress.Text))
        {
            em_requiredLabel.IsVisible = true;
            toReturn = false;
        }
        else
            em_requiredLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(firstName.Text))
        {
            fN_requiredLabel.IsVisible = true;
            toReturn = false;
        }
        else
            fN_requiredLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(lastName.Text))
        {
            lN_requiredLabel.IsVisible = true;
            toReturn = false;
        }
        else
            lN_requiredLabel.IsVisible = false;

        return toReturn;
    }

    private async void btnSave_Clicked(object sender, EventArgs e)
    {
        bool isInputsOk = checkRequiredInputs();

        if (isInputsOk)
        {
            bool isEmailFormatOk = await checkEmailFormat(emailAddress.Text);
            if (isEmailFormatOk)
            {
                bool answer = await DisplayAlertAsync("Please Confirm!", "Do you want to make the changes?", "Yes", "No");
                if (answer)
                    await _vm.UpdateBillingProfile();
            }  
        }
    }

    private async void btnCancel_Clicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlertAsync("Please Confirm!", "Are you sure you want to cancel the changes?", "Yes", "No");
        if(answer)
            await Navigation.PopAsync();
    }

    protected override bool OnBackButtonPressed()
    {
        Dispatcher.Dispatch(async () =>
        {
            bool shouldLeave = await DisplayAlertAsync("Please Confirm!", "Are you sure you want to cancel the changes?", "Yes", "No");
            if (shouldLeave)
            {
                await Shell.Current.GoToAsync("..");
            }
        });

        return true;
    }

    private void Editor_Focused(object sender, FocusEventArgs e)
    {
        if (sender is Editor editor)
        {
            textColor = editor.TextColor;
            editor.TextColor = Color.Parse("Black");
        }
    }

    private void Editor_Unfocused(object sender, FocusEventArgs e)
    {
        if (sender is Editor editor)
            editor.TextColor = textColor; 
    }

    private async Task<bool> checkEmailFormat(string text)
    {
        if (!rexEmail.IsMatch(text))
            await Shell.Current.DisplayAlertAsync("Invalid Email Address", "Please enter a valid Email Address format.", "OK", FlowDirection.LeftToRight);
        else
            return true;

        return false;
    }
  
}