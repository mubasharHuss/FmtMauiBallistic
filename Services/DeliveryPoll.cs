using System.Diagnostics;

namespace FmtMauiBallistic.Services;

internal static class DeliveryPoll
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(30);

    // Only repeat status reads. A timeout does not mean the command failed.
    internal static async Task<string?> WaitAsync(Func<CancellationToken, Task<string?>> read,
        Action<TimeSpan>? progress = null)
    {
        var clock = Stopwatch.StartNew();
        using var deadline = new CancellationTokenSource(Limit);
        try
        {
            while (clock.Elapsed < Limit)
            {
                var status = await read(deadline.Token).WaitAsync(deadline.Token);
                var elapsed = clock.Elapsed;
                if (elapsed >= Limit || deadline.IsCancellationRequested) break;
                if (string.Equals(status, "RECEIVED", StringComparison.OrdinalIgnoreCase))
                    return status;

                progress?.Invoke(elapsed);
                await Task.Delay(TimeSpan.FromSeconds(8), deadline.Token);
            }
        }
        catch (OperationCanceledException) when (deadline.IsCancellationRequested)
        {
            // The deadline also interrupts the last delay or a slow status request.
        }
        return null;
    }
}
