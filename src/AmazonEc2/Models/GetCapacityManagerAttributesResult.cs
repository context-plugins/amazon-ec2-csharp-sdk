using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record GetCapacityManagerAttributesResult
{
    /// <summary>
    /// The current status of Capacity Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityManagerStatus")]
    public CapacityManagerStatusGetCapacityManagerAttributesResult? CapacityManagerStatus { get; init; }

    /// <summary>
    /// Indicates whether Organizations access is enabled for cross-account data aggregation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrganizationsAccess")]
    public bool? OrganizationsAccess { get; init; }

    /// <summary>
    /// The number of active data export configurations for this account. This count includes all data exports regardless of their current delivery status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataExportCount")]
    public int? DataExportCount { get; init; }

    /// <summary>
    /// The current data ingestion status. Initial ingestion may take several hours after enabling Capacity Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngestionStatus")]
    public IngestionStatus? IngestionStatus { get; init; }

    /// <summary>
    /// A descriptive message providing additional details about the current ingestion status. This may include error information if ingestion has failed or progress details during initial setup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IngestionStatusMessage")]
    public string? IngestionStatusMessage { get; init; }

    /// <summary>
    /// The timestamp of the earliest data point available in Capacity Manager, in milliseconds since epoch. This indicates how far back historical data is available for queries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EarliestDatapointTimestamp")]
    public DateTimeOffset? EarliestDatapointTimestamp { get; init; }

    /// <summary>
    /// The timestamp of the most recent data point ingested by Capacity Manager, in milliseconds since epoch. This indicates how current your capacity data is.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatestDatapointTimestamp")]
    public DateTimeOffset? LatestDatapointTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
