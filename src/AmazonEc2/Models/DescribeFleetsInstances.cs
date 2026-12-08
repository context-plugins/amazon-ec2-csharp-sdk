using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record DescribeFleetsInstances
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeFleetsInstances? other)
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
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
