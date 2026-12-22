using CommunityToolkit.Mvvm.Input;

namespace FmtMauiBallistic.ViewModel
{
    public partial class ShellViewModel : BaseViewModel
    {
        public ShellViewModel()
        {
        }

        [RelayCommand]
        private async Task TermsOfUse(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return;

            if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uri))
                return;

            try
            {
                _ = await Browser.Default.OpenAsync(uri, BrowserLaunchMode.SystemPreferred);
            }
            catch (Exception ex)
            {
                // Optional: log error
                System.Diagnostics.Debug.WriteLine($"Error opening URL: {ex.Message}");
            }
        }
    }
}