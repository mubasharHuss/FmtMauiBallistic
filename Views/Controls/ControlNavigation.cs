namespace FmtMauiBallistic.Views.Controls;

internal static class ControlNavigation
{
    // Tab and flyout taps run on the UI thread. Ignore repeat taps during a push.
    private static bool _opening;

    internal static async Task OpenAsync<TPage>(Func<TPage> createPage) where TPage : Page
    {
        var shell = Shell.Current;
        if (shell == null || _opening || shell.CurrentPage is TPage) return;

        _opening = true;
        try
        {
            await shell.Navigation.PushAsync(createPage());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            await shell.DisplayAlertAsync("Navigation", "Unable to open this page. Please try again.", "OK");
        }
        finally
        {
            _opening = false;
        }
    }
}
