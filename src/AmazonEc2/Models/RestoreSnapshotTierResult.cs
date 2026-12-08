using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RestoreSnapshotTierResult
{
    /// <summary>
    /// The ID of the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotId")]
    public string? SnapshotId { get; init; }

    /// <summary>
    /// The date and time when the snapshot restore process started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RestoreStartTime")]
    public DateTimeOffset? RestoreStartTime { get; init; }

    /// <summary>
    /// For temporary restores only. The number of days for which the archived snapshot is temporarily restored.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RestoreDuration")]
    public int? RestoreDuration { get; init; }

    /// <summary>
    /// Indicates whether the snapshot is permanently restored. true indicates a permanent restore. false indicates a temporary restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsPermanentRestore")]
    public bool? IsPermanentRestore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
