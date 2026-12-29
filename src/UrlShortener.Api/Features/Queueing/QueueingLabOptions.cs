using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Api.Features.Queueing;

public sealed class QueueingLabOptions
{
    public const string SectionName = "QueueingLab";

    /// <summary>How many requests may do the work at once (like a DB pool's max size).</summary>
    [Range(1, 10_000)]
    public int Slots { get; init; } = 10;

    /// <summary>How long the work itself takes, without any waiting.</summary>
    [Range(1, 60_000)]
    public int WorkMs { get; init; } = 100;
}
