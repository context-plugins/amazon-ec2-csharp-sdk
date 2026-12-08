using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VolumeModification
{
    /// <summary>
    /// The ID of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeId")]
    public string? VolumeId { get; init; }

    /// <summary>
    /// The current modification state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModificationState")]
    public ModificationStateAmazonElasticComputeCloudOperationsApi? ModificationState { get; init; }

    /// <summary>
    /// A status message about the modification progress or failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The target size of the volume, in GiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetSize")]
    public int? TargetSize { get; init; }

    /// <summary>
    /// The target IOPS rate of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetIops")]
    public int? TargetIops { get; init; }

    /// <summary>
    /// The target EBS volume type of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetVolumeType")]
    public TargetVolumeType? TargetVolumeType { get; init; }

    /// <summary>
    /// The target throughput of the volume, in MiB/s.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetThroughput")]
    public int? TargetThroughput { get; init; }

    /// <summary>
    /// The target setting for Amazon EBS Multi-Attach.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetMultiAttachEnabled")]
    public bool? TargetMultiAttachEnabled { get; init; }

    /// <summary>
    /// The original size of the volume, in GiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginalSize")]
    public int? OriginalSize { get; init; }

    /// <summary>
    /// The original IOPS rate of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginalIops")]
    public int? OriginalIops { get; init; }

    /// <summary>
    /// The original EBS volume type of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginalVolumeType")]
    public OriginalVolumeType? OriginalVolumeType { get; init; }

    /// <summary>
    /// The original throughput of the volume, in MiB/s.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginalThroughput")]
    public int? OriginalThroughput { get; init; }

    /// <summary>
    /// The original setting for Amazon EBS Multi-Attach.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OriginalMultiAttachEnabled")]
    public bool? OriginalMultiAttachEnabled { get; init; }

    /// <summary>
    /// The modification progress, from 0 to 100 percent complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Progress")]
    public int? Progress { get; init; }

    /// <summary>
    /// The modification start time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The modification completion or failure time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorResponse? Operator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
