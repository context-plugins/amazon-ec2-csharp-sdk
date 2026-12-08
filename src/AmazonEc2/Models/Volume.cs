using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record Volume
{
    /// <summary>
    /// The ID of the Availability Zone for the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Outpost.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// The ID of the source volume from which the volume copy was created. Only for volume copies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceVolumeId")]
    public string? SourceVolumeId { get; init; }

    /// <summary>
    /// The number of I/O operations per second (IOPS). For gp3, io1, and io2 volumes, this represents the number of IOPS that are provisioned for the volume. For gp2 volumes, this represents the baseline performance of the volume and the rate at which the volume accumulates I/O credits for bursting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Iops")]
    public int? Iops { get; init; }

    /// <summary>
    /// Any tags assigned to the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The volume type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeType")]
    public VolumeTypeVariantAyetfp? VolumeType { get; init; }

    /// <summary>
    /// This parameter is not returned by CreateVolume. Indicates whether the volume was created using fast snapshot restore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FastRestored")]
    public bool? FastRestored { get; init; }

    /// <summary>
    /// Indicates whether Amazon EBS Multi-Attach is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MultiAttachEnabled")]
    public bool? MultiAttachEnabled { get; init; }

    /// <summary>
    /// The throughput that the volume supports, in MiB/s.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Throughput")]
    public int? Throughput { get; init; }

    /// <summary>
    /// This parameter is not returned by CreateVolume. Reserved for future use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SseType")]
    public SseTypeAmazonElasticComputeCloudOperationsApi? SseType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorResponse? Operator { get; init; }

    /// <summary>
    /// The Amazon EBS Provisioned Rate for Volume Initialization (volume initialization rate) specified for the volume during creation, in MiB/s. If no volume initialization rate was specified, the value is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeInitializationRate")]
    public int? VolumeInitializationRate { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeArn")]
    public string? VolumeArn { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The ID of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeId")]
    public string? VolumeId { get; init; }

    /// <summary>
    /// The size of the volume, in GiBs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Size")]
    public int? Size { get; init; }

    /// <summary>
    /// The snapshot from which the volume was created, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotId")]
    public string? SnapshotId { get; init; }

    /// <summary>
    /// The Availability Zone for the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The volume state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateVolume? State { get; init; }

    /// <summary>
    /// The time stamp when volume creation was initiated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// This parameter is not returned by CreateVolume. Information about the volume attachments.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attachments")]
    public IReadOnlyList<VolumeAttachment>? Attachments { get; init; }

    /// <summary>
    /// Indicates whether the volume is encrypted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Encrypted")]
    public bool? Encrypted { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the KMS key that was used to protect the volume encryption key for the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKeyId")]
    public string? KmsKeyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Volume? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && SourceVolumeId.ValueEquals(other.SourceVolumeId)
            && Iops.ValueEquals(other.Iops)
            && Tags.ValueEquals(other.Tags)
            && VolumeType.ValueEquals(other.VolumeType)
            && FastRestored.ValueEquals(other.FastRestored)
            && MultiAttachEnabled.ValueEquals(other.MultiAttachEnabled)
            && Throughput.ValueEquals(other.Throughput)
            && SseType.ValueEquals(other.SseType)
            && Operator.ValueEquals(other.Operator)
            && VolumeInitializationRate.ValueEquals(other.VolumeInitializationRate)
            && VolumeArn.ValueEquals(other.VolumeArn)
            && OwnerId.ValueEquals(other.OwnerId)
            && VolumeId.ValueEquals(other.VolumeId)
            && Size.ValueEquals(other.Size)
            && SnapshotId.ValueEquals(other.SnapshotId)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && State.ValueEquals(other.State)
            && CreateTime.ValueEquals(other.CreateTime)
            && Attachments.ValueEquals(other.Attachments)
            && Encrypted.ValueEquals(other.Encrypted)
            && KmsKeyId.ValueEquals(other.KmsKeyId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(OutpostArn);
        hash.AddValue(SourceVolumeId);
        hash.AddValue(Iops);
        hash.AddValue(Tags);
        hash.AddValue(VolumeType);
        hash.AddValue(FastRestored);
        hash.AddValue(MultiAttachEnabled);
        hash.AddValue(Throughput);
        hash.AddValue(SseType);
        hash.AddValue(Operator);
        hash.AddValue(VolumeInitializationRate);
        hash.AddValue(VolumeArn);
        hash.AddValue(OwnerId);
        hash.AddValue(VolumeId);
        hash.AddValue(Size);
        hash.AddValue(SnapshotId);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(State);
        hash.AddValue(CreateTime);
        hash.AddValue(Attachments);
        hash.AddValue(Encrypted);
        hash.AddValue(KmsKeyId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
