using FmtMauiBallistic.ViewModel;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace FmtMauiBallistic.Views;

public partial class CreateNewInternalUserView : ContentPage
{
	CreateNewInternalUserViewModel _vm;
    Color textColor;

    static readonly Regex rexAlphaLower = new Regex("[a-z]", RegexOptions.Compiled);
    static readonly Regex rexAlphaCapital = new Regex("[A-Z]", RegexOptions.Compiled);
    static readonly Regex rexNumeric = new Regex(@"\d", RegexOptions.Compiled);
    static readonly Regex rexChar = new Regex(@"[!@#$%^&*?_~\-\(\)]", RegexOptions.Compiled);

    static readonly Regex rexEmail = new Regex(@"^[a-zA-Z0-9_.+-]+@[a-z0-9-]+\.[a-z0-9-.]+$", RegexOptions.Compiled);
    static readonly Regex rexWhiteSpace = new Regex(@"\s", RegexOptions.Compiled);
    static readonly Regex rexUserNameDot = new Regex(@"\.", RegexOptions.Compiled);


    public CreateNewInternalUserView(CreateNewInternalUserViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
		_vm = vm;
	}

    //private void Editor_Focused(object sender, FocusEventArgs e)
    //{
    //    if (sender is Editor editor)
    //    {
    //        textColor = editor.TextColor;
    //        editor.TextColor = Color.Parse("Black");
    //    }
    //}

    //private void Editor_Unfocused(object sender, FocusEventArgs e)
    //{
    //    if (sender is Editor editor)
    //        editor.TextColor = textColor;
    //}

    private bool checkRequiredInputs()
    {
        bool toReturn = true;

        if (string.IsNullOrWhiteSpace(loginId.Text))
        {
            id_requiredLabel.IsVisible = true;
            toReturn = false;
        }
        else
            id_requiredLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(emailAddress.Text))
        {
            em_requiredLabel.IsVisible = true;
            toReturn = false;
        }
        else
            em_requiredLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(entryNewPass.Text))
        {
            pass_requiredLabel.IsVisible = true;
            toReturn = false;
        }
        else
            pass_requiredLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(confirmNewPasswordEntry.Text))
        {
            conPass_requiredLabel.IsVisible = true;
            toReturn = false;
        }
        else
            conPass_requiredLabel.IsVisible = false;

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
        bool isEmailFormatOk = false; 
        bool isPasswordFormatOk = false; 
        bool isPasswordMatching = false;  
        bool isUsernameFormatOk = false;


        bool requiredOk = checkRequiredInputs();

        if (requiredOk)
        {
            isUsernameFormatOk = await checkUserNameFormat(loginId.Text);
            if (isUsernameFormatOk)
            {
                isEmailFormatOk = await checkEmailFormat(emailAddress.Text);
                if (isEmailFormatOk)
                {
                    isPasswordFormatOk = await checkPasswordFormat(entryNewPass.Text);
                    if (isPasswordFormatOk)
                    {
                        isPasswordMatching = await checkPasswordConfirmation();
                        if (isPasswordMatching)
                        {
                            await _vm.CreateNewInternalUser();
                        }
                    }
                }
            }
        }
    }

    private async Task<bool> checkUserNameFormat(string text)
    {
        if (rexUserNameDot.IsMatch(text))
            await Shell.Current.DisplayAlertAsync("Invalid Username", "Dot (.) is NOT allowed in username.", "OK", FlowDirection.LeftToRight);

        else if (rexWhiteSpace.IsMatch(text))
            await Shell.Current.DisplayAlertAsync("Invalid Username", "White Space is NOT allowed in username.", "OK", FlowDirection.LeftToRight);
        else
            return true;

        return false;
    }

    private async Task<bool> checkEmailFormat(string text)
    {
        if (!rexEmail.IsMatch(text))
            await Shell.Current.DisplayAlertAsync("Invalid Email Address", "Please enter a valid Email Address format.", "OK", FlowDirection.LeftToRight);
        else
            return true;

        return false;
    }

    private async Task<bool> checkPasswordFormat(string text)
    {
        if (rexWhiteSpace.IsMatch(text))
            await Shell.Current.DisplayAlertAsync("Invalid Password", "White Space is NOT allowed in password.", "OK", FlowDirection.LeftToRight);
        else
            return true;

        return false;
    }

    private async Task<bool> checkPasswordConfirmation()
    {
        if (entryNewPass.Text != confirmNewPasswordEntry.Text)
            await Shell.Current.DisplayAlertAsync("Mismatch Found!", "Passowrd input does NOT match the Confirm Password input.", "OK", FlowDirection.LeftToRight);
        else
            return true;

        return false;
    }

    private async void btnCancel_Clicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlertAsync("Please Confirm!", "Are you sure you want to cancel the changes?", "Yes", "No");
        if (answer)
            await Navigation.PopAsync();
    }

    private void entryNewPass_TextChanged(object sender, TextChangedEventArgs e)
    {
        string text = e.NewTextValue ?? string.Empty;

        passwordScoreStack.IsVisible = text.Length >= 1;

        int score = 0;

        if (text.Length >= 8)
        {
            if (rexAlphaLower.IsMatch(text)) score++;
            if (rexAlphaCapital.IsMatch(text)) score++;
            if (rexNumeric.IsMatch(text)) score++;
            if (rexChar.IsMatch(text)) score++;
        }

        pbStrength.Progress = Math.Clamp(score / 4.0, 0, 1);

        if (score == 0)
        {
            passwordScoreText.Text = "Weak";
            passwordScoreText.TextColor = Color.Parse("DarkRed");
        }
        else if (score == 1)
        {
            passwordScoreText.Text = "Medium";
            passwordScoreText.TextColor = Color.Parse("DarkOrange");
        }
        else if (score == 2)
        {
            passwordScoreText.Text = "Better";
            passwordScoreText.TextColor = Color.Parse("Orange");

        }
        else if (score == 3)
        {
            passwordScoreText.Text = "Good";
            passwordScoreText.TextColor = Color.Parse("YellowGreen");

        }
        else if (score == 4)
        {
            passwordScoreText.Text = "Strong";
            passwordScoreText.TextColor = Color.Parse("Green");
        }

        passwordScoreCount.TextColor = passwordScoreText.TextColor;
        passwordScoreCount.Text = $"({score}/4)";
        pbStrength.ProgressColor = passwordScoreText.TextColor;

        if (score < 4)
        {
            tips.Text = $"To make a strong password, use:\r\n\r\n(1) AT LEAST 8 characters\r\n\r\n(2) Both upper case [A-Z] and lower case [a-z] characters\r\n\r\n" +
                $"(3) Numbers [0-9]\r\n\r\n(4) Special Characters, such as $, %, *, (, ), _ , - etc";
            tips.IsVisible = true;
            confirmNewPasswordEntry.IsEnabled = false;
        }
        else
        {
            tips.IsVisible = false;
            confirmNewPasswordEntry.IsEnabled = true;
        }
    }

    private void confirmNewPasswordEntry_TextChanged(object sender, TextChangedEventArgs e)
    {
        string text = e.NewTextValue ?? string.Empty;
        if (text.Length > 0)
            btnSave.IsEnabled = true;
        else
            btnSave.IsEnabled = false;
    }

    private void userTypeList_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (userTypeList.SelectedItem != null)
        {
            KeyValuePair<string, string> userSelected = (KeyValuePair<string, string>)userTypeList.SelectedItem;
            _vm.AccountDetail.UserRoles.Add(userSelected.Key);
        }          
       
    }
}