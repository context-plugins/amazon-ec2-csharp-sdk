using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record SnapshotTierStatus
{
    /// <summary>
    /// The ID of the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotId")]
    public string? SnapshotId { get; init; }

    /// <summary>
    /// The ID of the volume from which the snapshot was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeId")]
    public string? VolumeId { get; init; }

    /// <summary>
    /// The state of the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusSnapshotTierStatus? Status { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The tags that are assigned to the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The storage tier in which the snapshot is stored. standard indicates that the snapshot is stored in the standard snapshot storage tier and that it is ready for use. archive indicates that the snapshot is currently archived and that it must be restored before it can be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StorageTier")]
    public StorageTier? StorageTier { get; init; }

    /// <summary>
    /// The date and time when the last archive or restore process was started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastTieringStartTime")]
    public DateTimeOffset? LastTieringStartTime { get; init; }

    /// <summary>
    /// The progress of the last archive or restore process, as a percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastTieringProgress")]
    public int? LastTieringProgress { get; init; }

    /// <summary>
    /// The status of the last archive or restore process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastTieringOperationStatus")]
    public LastTieringOperationStatus? LastTieringOperationStatus { get; init; }

    /// <summary>
    /// A message describing the status of the last archive or restore process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastTieringOperationStatusDetail")]
    public string? LastTieringOperationStatusDetail { get; init; }

    /// <summary>
    /// The date and time when the last archive process was completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArchivalCompleteTime")]
    public DateTimeOffset? ArchivalCompleteTime { get; init; }

    /// <summary>
    /// Only for archived snapshots that are temporarily restored. Indicates the date and time when a temporarily restored snapshot will be automatically re-archived.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RestoreExpiryTime")]
    public DateTimeOffset? RestoreExpiryTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SnapshotTierStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SnapshotId.ValueEquals(other.SnapshotId)
            && VolumeId.ValueEquals(other.VolumeId)
            && Status.ValueEquals(other.Status)
            && OwnerId.ValueEquals(other.OwnerId)
            && Tags.ValueEquals(other.Tags)
            && StorageTier.ValueEquals(other.StorageTier)
            && LastTieringStartTime.ValueEquals(other.LastTieringStartTime)
            && LastTieringProgress.ValueEquals(other.LastTieringProgress)
            && LastTieringOperationStatus.ValueEquals(other.LastTieringOperationStatus)
            && LastTieringOperationStatusDetail.ValueEquals(other.LastTieringOperationStatusDetail)
            && ArchivalCompleteTime.ValueEquals(other.ArchivalCompleteTime)
            && RestoreExpiryTime.ValueEquals(other.RestoreExpiryTime)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SnapshotId);
        hash.AddValue(VolumeId);
        hash.AddValue(Status);
        hash.AddValue(OwnerId);
        hash.AddValue(Tags);
        hash.AddValue(StorageTier);
        hash.AddValue(LastTieringStartTime);
        hash.AddValue(LastTieringProgress);
        hash.AddValue(LastTieringOperationStatus);
        hash.AddValue(LastTieringOperationStatusDetail);
        hash.AddValue(ArchivalCompleteTime);
        hash.AddValue(RestoreExpiryTime);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
