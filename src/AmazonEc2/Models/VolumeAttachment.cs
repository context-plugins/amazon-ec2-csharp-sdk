using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record VolumeAttachment
{
    /// <summary>
    /// Indicates whether the EBS volume is deleted on instance termination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteOnTermination")]
    public bool? DeleteOnTermination { get; init; }

    /// <summary>
    /// The ARN of the Amazon Web Services-managed resource to which the volume is attached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedResource")]
    public string? AssociatedResource { get; init; }

    /// <summary>
    /// The service principal of the Amazon Web Services service that owns the underlying resource to which the volume is attached. This parameter is returned only for volumes that are attached to Amazon Web Services-managed resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceOwningService")]
    public string? InstanceOwningService { get; init; }

    /// <summary>
    /// The index of the EBS card. Some instance types support multiple EBS cards. The default EBS card index is 0.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsCardIndex")]
    public int? EbsCardIndex { get; init; }

    /// <summary>
    /// The ID of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeId")]
    public string? VolumeId { get; init; }

    /// <summary>
    /// The ID of the instance. If the volume is attached to an Amazon Web Services-managed resource, this parameter returns null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The device name. If the volume is attached to an Amazon Web Services-managed resource, this parameter returns null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Device")]
    public string? Device { get; init; }

    /// <summary>
    /// The attachment state of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateVolumeAttachment? State { get; init; }

    /// <summary>
    /// The time stamp when the attachment initiated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachTime")]
    public DateTimeOffset? AttachTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
