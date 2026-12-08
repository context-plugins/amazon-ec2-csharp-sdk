using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record FleetLaunchTemplateConfigRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTemplateSpecification")]
    public FleetLaunchTemplateSpecificationRequest? LaunchTemplateSpecification { get; init; }

    /// <summary>
    /// Any parameters that you specify override the same parameters in the launch template. For fleets of type request and maintain, a maximum of 300 items is allowed across all launch templates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Overrides")]
    public IReadOnlyList<FleetLaunchTemplateOverridesRequest>? Overrides { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FleetLaunchTemplateConfigRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return LaunchTemplateSpecification.ValueEquals(other.LaunchTemplateSpecification)
            && Overrides.ValueEquals(other.Overrides)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(LaunchTemplateSpecification);
        hash.AddValue(Overrides);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
