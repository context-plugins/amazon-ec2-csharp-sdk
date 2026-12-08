using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityManagerMonitoredTagKey
{
    /// <summary>
    /// The tag key being monitored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagKey")]
    public string? TagKey { get; init; }

    /// <summary>
    /// The current status of the monitored tag key. Valid values are activating, activated, deactivating, and suspended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusCapacityManagerMonitoredTagKey? Status { get; init; }

    /// <summary>
    /// A message providing additional details about the current status of the monitored tag key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// Indicates whether this tag key is provided by Capacity Manager by default, rather than being user-activated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityManagerProvided")]
    public bool? CapacityManagerProvided { get; init; }

    /// <summary>
    /// The earliest timestamp from which tag data is available for queries, in UTC ISO 8601 format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EarliestDatapointTimestamp")]
    public DateTimeOffset? EarliestDatapointTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
