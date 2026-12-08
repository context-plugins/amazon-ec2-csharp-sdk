using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record Snapshot
{
    /// <summary>
    /// The Amazon Web Services owner alias, from an Amazon-maintained list (amazon). This is not the user-configured Amazon Web Services account alias set using the IAM console.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerAlias")]
    public string? OwnerAlias { get; init; }

    /// <summary>
    /// The ARN of the Outpost on which the snapshot is stored. For more information, see Amazon EBS local snapshots on Outposts in the Amazon EBS User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// Any tags assigned to the snapshot.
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
    /// Only for archived snapshots that are temporarily restored. Indicates the date and time when a temporarily restored snapshot will be automatically re-archived.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RestoreExpiryTime")]
    public DateTimeOffset? RestoreExpiryTime { get; init; }

    /// <summary>
    /// Reserved for future use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SseType")]
    public SseType? SseType { get; init; }

    /// <summary>
    /// The Availability Zone or Local Zone of the snapshot. For example, us-west-1a (Availability Zone) or us-west-2-lax-1a (Local Zone).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// Only for snapshot copies. Indicates whether the snapshot copy was created with a standard or time-based snapshot copy operation. Time-based snapshot copy operations complete within the completion duration specified in the request. Standard snapshot copy operations are completed on a best-effort basis. standard - The snapshot copy was created with a standard snapshot copy operation. time-based - The snapshot copy was created with a time-based snapshot copy operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransferType")]
    public TransferType? TransferType { get; init; }

    /// <summary>
    /// Only for snapshot copies created with time-based snapshot copy operations. The completion duration requested for the time-based snapshot copy operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompletionDurationMinutes")]
    public int? CompletionDurationMinutes { get; init; }

    /// <summary>
    /// The time stamp when the snapshot was completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompletionTime")]
    public DateTimeOffset? CompletionTime { get; init; }

    /// <summary>
    /// The full size of the snapshot, in bytes. This is not the incremental size of the snapshot. This is the full snapshot size and represents the size of all the blocks that were written to the source volume at the time the snapshot was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FullSnapshotSizeInBytes")]
    public int? FullSnapshotSizeInBytes { get; init; }

    /// <summary>
    /// The ID of the snapshot. Each snapshot receives a unique identifier when it is created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotId")]
    public string? SnapshotId { get; init; }

    /// <summary>
    /// The ID of the volume that was used to create the snapshot. Snapshots created by a copy snapshot operation have an arbitrary volume ID that you should not use for any purpose.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeId")]
    public string? VolumeId { get; init; }

    /// <summary>
    /// The snapshot state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateSnapshot? State { get; init; }

    /// <summary>
    /// Encrypted Amazon EBS snapshots are copied asynchronously. If a snapshot copy operation fails (for example, if the proper KMS permissions are not obtained) this field displays error state details to help you diagnose why the error occurred. This parameter is only returned by DescribeSnapshots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateMessage")]
    public string? StateMessage { get; init; }

    /// <summary>
    /// The time stamp when the snapshot was initiated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The progress of the snapshot, as a percentage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Progress")]
    public string? Progress { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the EBS snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The description for the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The size of the volume, in GiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeSize")]
    public int? VolumeSize { get; init; }

    /// <summary>
    /// Indicates whether the snapshot is encrypted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encrypted")]
    public bool? Encrypted { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key that was used to protect the volume encryption key for the parent volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    /// <summary>
    /// The data encryption key identifier for the snapshot. This value is a unique identifier that corresponds to the data encryption key that was used to encrypt the original volume or snapshot copy. Because data encryption keys are inherited by volumes created from snapshots, and vice versa, if snapshots share the same data encryption key identifier, then they belong to the same volume/snapshot lineage. This parameter is only returned by DescribeSnapshots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataEncryptionKeyId")]
    public string? DataEncryptionKeyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Snapshot? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerAlias.ValueEquals(other.OwnerAlias)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && Tags.ValueEquals(other.Tags)
            && StorageTier.ValueEquals(other.StorageTier)
            && RestoreExpiryTime.ValueEquals(other.RestoreExpiryTime)
            && SseType.ValueEquals(other.SseType)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && TransferType.ValueEquals(other.TransferType)
            && CompletionDurationMinutes.ValueEquals(other.CompletionDurationMinutes)
            && CompletionTime.ValueEquals(other.CompletionTime)
            && FullSnapshotSizeInBytes.ValueEquals(other.FullSnapshotSizeInBytes)
            && SnapshotId.ValueEquals(other.SnapshotId)
            && VolumeId.ValueEquals(other.VolumeId)
            && State.ValueEquals(other.State)
            && StateMessage.ValueEquals(other.StateMessage)
            && StartTime.ValueEquals(other.StartTime)
            && Progress.ValueEquals(other.Progress)
            && OwnerId.ValueEquals(other.OwnerId)
            && Description.ValueEquals(other.Description)
            && VolumeSize.ValueEquals(other.VolumeSize)
            && Encrypted.ValueEquals(other.Encrypted)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && DataEncryptionKeyId.ValueEquals(other.DataEncryptionKeyId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerAlias);
        hash.AddValue(OutpostArn);
        hash.AddValue(Tags);
        hash.AddValue(StorageTier);
        hash.AddValue(RestoreExpiryTime);
        hash.AddValue(SseType);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(TransferType);
        hash.AddValue(CompletionDurationMinutes);
        hash.AddValue(CompletionTime);
        hash.AddValue(FullSnapshotSizeInBytes);
        hash.AddValue(SnapshotId);
        hash.AddValue(VolumeId);
        hash.AddValue(State);
        hash.AddValue(StateMessage);
        hash.AddValue(StartTime);
        hash.AddValue(Progress);
        hash.AddValue(OwnerId);
        hash.AddValue(Description);
        hash.AddValue(VolumeSize);
        hash.AddValue(Encrypted);
        hash.AddValue(KmsKeyId);
        hash.AddValue(DataEncryptionKeyId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
