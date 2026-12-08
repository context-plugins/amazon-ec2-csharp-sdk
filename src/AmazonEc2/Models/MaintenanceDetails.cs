using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record MaintenanceDetails
{
    /// <summary>
    /// Verify existence of a pending maintenance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingMaintenance")]
    public string? PendingMaintenance { get; init; }

    /// <summary>
    /// The timestamp after which Amazon Web Services will automatically apply maintenance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceAutoAppliedAfter")]
    public DateTimeOffset? MaintenanceAutoAppliedAfter { get; init; }

    /// <summary>
    /// Timestamp of last applied maintenance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastMaintenanceApplied")]
    public DateTimeOffset? LastMaintenanceApplied { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
