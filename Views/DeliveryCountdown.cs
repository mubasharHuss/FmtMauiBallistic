using System.Diagnostics;
using FmtMauiBallistic.Services;

namespace FmtMauiBallistic.Views;

internal static class DeliveryCountdown
{
    internal static async Task<string?> WaitAsync(Label icon, Label countdown,
        Func<CancellationToken, Task<string?>> read)
    {
        var clock = Stopwatch.StartNew();
        var timer = countdown.Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromSeconds(1);

        void Tick(object? sender, EventArgs args)
        {
            var seconds = Math.Max(0, (int)Math.Ceiling((DeliveryPoll.Limit - clock.Elapsed).TotalSeconds));
            countdown.Text = $"{seconds / 60:00}:{seconds % 60:00}";
            countdown.TextColor = seconds <= 5 ? Color.FromArgb("#FFD38A") : Colors.White;
        }

        try
        {
            Tick(null, EventArgs.Empty);
            icon.IsVisible = false;
            countdown.IsVisible = true;
            timer.Tick += Tick;
            timer.Start();
            return await DeliveryPoll.WaitAsync(read);
        }
        finally
        {
            timer.Stop();
            timer.Tick -= Tick;
            countdown.IsVisible = false;
            icon.IsVisible = true;
        }
    }
}
