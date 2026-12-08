using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record SlotStartTimeRangeRequest
{
    /// <summary>
    /// The earliest date and time, in UTC, for the Scheduled Instance to start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EarliestTime")]
    public DateTimeOffset? EarliestTime { get; init; }

    /// <summary>
    /// The latest date and time, in UTC, for the Scheduled Instance to start.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestTime")]
    public DateTimeOffset? LatestTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
