using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CreateFleetInstance
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTemplateAndOverrides")]
    public LaunchTemplateAndOverridesResponse? LaunchTemplateAndOverrides { get; init; }

    /// <summary>
    /// Indicates if the instance that was launched is a Spot, On-Demand, Capacity Block for ML, or interruptible Capacity Reservation instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Lifecycle")]
    public LifecycleVariantNealkj? Lifecycle { get; init; }

    /// <summary>
    /// The IDs of the instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceIds")]
    public IReadOnlyList<string>? InstanceIds { get; init; }

    /// <summary>
    /// The instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeVariantZyktke? InstanceType { get; init; }

    /// <summary>
    /// The value is windows for Windows instances in an EC2 Fleet. Otherwise, the value is blank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Platform")]
    public PlatformAmazonElasticComputeCloudFleetApi? Platform { get; init; }

    /// <summary>
    /// The ID of the Availability Zone in which the instance was launched. For example, use2-az1. Supported only for fleets of type instant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The name of the Availability Zone in which the instance was launched. For example, us-east-2a. Supported only for fleets of type instant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The ID of the subnet in which the instance was launched. Supported only for fleets of type instant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateFleetInstance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LaunchTemplateAndOverrides.ValueEquals(other.LaunchTemplateAndOverrides)
            && Lifecycle.ValueEquals(other.Lifecycle)
            && InstanceIds.ValueEquals(other.InstanceIds)
            && InstanceType.ValueEquals(other.InstanceType)
            && Platform.ValueEquals(other.Platform)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && SubnetId.ValueEquals(other.SubnetId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LaunchTemplateAndOverrides);
        hash.AddValue(Lifecycle);
        hash.AddValue(InstanceIds);
        hash.AddValue(InstanceType);
        hash.AddValue(Platform);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(SubnetId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
