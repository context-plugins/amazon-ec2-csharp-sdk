using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record SlotDateTimeRangeRequest
{
    /// <summary>
    /// The earliest date and time, in UTC, for the Scheduled Instance to start.
    /// </summary>
    [JsonPropertyName("EarliestTime")]
    public required DateTimeOffset EarliestTime { get; init; }

    /// <summary>
    /// The latest date and time, in UTC, for the Scheduled Instance to start. This value must be later than or equal to the earliest date and at most three months in the future.
    /// </summary>
    [JsonPropertyName("LatestTime")]
    public required DateTimeOffset LatestTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
