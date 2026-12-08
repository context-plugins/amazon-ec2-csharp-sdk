using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InstanceStatus
{
    /// <summary>
    /// The Availability Zone of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The ID of the Availability Zone of the instance.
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorResponse? Operator { get; init; }

    /// <summary>
    /// Any scheduled events associated with the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Events")]
    public IReadOnlyList<InstanceStatusEvent>? Events { get; init; }

    /// <summary>
    /// The ID of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceState")]
    public InstanceState? InstanceState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceStatus")]
    public InstanceStatusSummary? InstanceStatusValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SystemStatus")]
    public InstanceStatusSummary? SystemStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachedEbsStatus")]
    public EbsStatusSummary? AttachedEbsStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApplicationStatus")]
    public ApplicationStatusSummary? ApplicationStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformanceStatus")]
    public PerformanceStatusSummary? PerformanceStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && Operator.ValueEquals(other.Operator)
            && Events.ValueEquals(other.Events)
            && InstanceId.ValueEquals(other.InstanceId)
            && InstanceState.ValueEquals(other.InstanceState)
            && InstanceStatusValue.ValueEquals(other.InstanceStatusValue)
            && SystemStatus.ValueEquals(other.SystemStatus)
            && AttachedEbsStatus.ValueEquals(other.AttachedEbsStatus)
            && ApplicationStatus.ValueEquals(other.ApplicationStatus)
            && PerformanceStatus.ValueEquals(other.PerformanceStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(OutpostArn);
        hash.AddValue(Operator);
        hash.AddValue(Events);
        hash.AddValue(InstanceId);
        hash.AddValue(InstanceState);
        hash.AddValue(InstanceStatusValue);
        hash.AddValue(SystemStatus);
        hash.AddValue(AttachedEbsStatus);
        hash.AddValue(ApplicationStatus);
        hash.AddValue(PerformanceStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
