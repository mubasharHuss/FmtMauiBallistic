using FmtMauiBallistic.ViewModel;
using System.Text.RegularExpressions;

namespace FmtMauiBallistic.Views;

public partial class ChangePasswordView : ContentPage
{
    Color textColor;
    ChangePasswordViewModel _vm;

    static readonly Regex rexAlphaLower = new Regex("[a-z]", RegexOptions.Compiled);
    static readonly Regex rexAlphaCapital = new Regex("[A-Z]", RegexOptions.Compiled);
    static readonly Regex rexNumeric = new Regex(@"\d", RegexOptions.Compiled);
    static readonly Regex rexChar = new Regex(@"[!@#$%^&*?_~\-\(\)]", RegexOptions.Compiled);

    public ChangePasswordView( ChangePasswordViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
        _vm = vm;
	}

    private async void btnSave_Clicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlertAsync("Please Confirm!", "Do you want to make the changes?", "Yes", "No");
        if (answer)
            await _vm.UpdateUserPassword();
    }

    private async void btnCancel_Clicked(object sender, EventArgs e)
    {
        bool answer = await DisplayAlertAsync("Please Confirm!", "Are you sure you want to cancel the changes?", "Yes", "No");
        if (answer)
            await Navigation.PopAsync();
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
    private void Entry_TextChanged(object sender, TextChangedEventArgs e)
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

        if(score < 4)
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
}