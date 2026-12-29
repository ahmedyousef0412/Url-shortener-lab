using System.Diagnostics;
using Microsoft.Extensions.Options;

namespace UrlShortener.Api.Features.Queueing;

/// <summary>
/// Stands in for a database connection pool: a fixed number of slots,
/// and every caller beyond that number waits in line.
/// </summary>
public sealed class LimitedResource(IOptions<QueueingLabOptions> options) : IDisposable
{
    private readonly SemaphoreSlim _slots = new(options.Value.Slots, options.Value.Slots);
    private readonly TimeSpan _work = TimeSpan.FromMilliseconds(options.Value.WorkMs);

    public async Task<WorkTiming> UseAsync(CancellationToken cancellationToken)
    {
        var start = Stopwatch.GetTimestamp();

        await _slots.WaitAsync(cancellationToken);

        try
        {
            //Calculate how long we waited in the queue until the slot was available. (Queue Time)
            var queued = Stopwatch.GetElapsedTime(start);

            var workStart = Stopwatch.GetTimestamp();

            await Task.Delay(_work, cancellationToken);

            var worked = Stopwatch.GetElapsedTime(workStart);

            return new WorkTiming(queued.TotalMilliseconds, worked.TotalMilliseconds);
        }
        finally
        {
            _slots.Release();
        }
    }

    public void Dispose() => _slots.Dispose();
}

public readonly record struct WorkTiming(double QueueMs, double WorkMs);
