using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VolumeStatusItem
{
    /// <summary>
    /// The details of the operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Actions")]
    public IReadOnlyList<VolumeStatusAction>? Actions { get; init; }

    /// <summary>
    /// The Availability Zone of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Outpost.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// A list of events associated with the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Events")]
    public IReadOnlyList<VolumeStatusEvent>? Events { get; init; }

    /// <summary>
    /// The volume ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeId")]
    public string? VolumeId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VolumeStatus")]
    public VolumeStatusInfo? VolumeStatus { get; init; }

    /// <summary>
    /// Information about the instances to which the volume is attached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentStatuses")]
    public IReadOnlyList<VolumeStatusAttachmentStatus>? AttachmentStatuses { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitializationStatusDetails")]
    public InitializationStatusDetails? InitializationStatusDetails { get; init; }

    /// <summary>
    /// The ID of the Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorResponse? Operator { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VolumeStatusItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Actions.ValueEquals(other.Actions)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && Events.ValueEquals(other.Events)
            && VolumeId.ValueEquals(other.VolumeId)
            && VolumeStatus.ValueEquals(other.VolumeStatus)
            && AttachmentStatuses.ValueEquals(other.AttachmentStatuses)
            && InitializationStatusDetails.ValueEquals(other.InitializationStatusDetails)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && Operator.ValueEquals(other.Operator)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Actions);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(OutpostArn);
        hash.AddValue(Events);
        hash.AddValue(VolumeId);
        hash.AddValue(VolumeStatus);
        hash.AddValue(AttachmentStatuses);
        hash.AddValue(InitializationStatusDetails);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(Operator);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
