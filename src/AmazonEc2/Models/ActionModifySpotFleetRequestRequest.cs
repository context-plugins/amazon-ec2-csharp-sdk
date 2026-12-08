using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifySpotFleetRequestRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifySpotFleetRequest";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The launch template and overrides. You can only use this parameter if you specified a launch template (LaunchTemplateConfigs) in your Spot Fleet request. If you specified LaunchSpecifications in your Spot Fleet request, then omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTemplateConfigs")]
    public IReadOnlyList<LaunchTemplateConfig>? LaunchTemplateConfigs { get; init; }

    /// <summary>
    /// The number of On-Demand Instances in the fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandTargetCapacity")]
    public int? OnDemandTargetCapacity { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Context")]
    public string? Context { get; init; }

    /// <summary>
    /// The ID of the Spot Fleet request.
    /// </summary>
    [JsonPropertyName("SpotFleetRequestId")]
    public required string SpotFleetRequestId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The size of the fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetCapacity")]
    public int? TargetCapacity { get; init; }

    /// <summary>
    /// Indicates whether running instances should be terminated if the target capacity of the Spot Fleet request is decreased below the current size of the Spot Fleet. Supported only for fleets of type maintain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcessCapacityTerminationPolicy")]
    public ExcessCapacityTerminationPolicyVariantDnxhev? ExcessCapacityTerminationPolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifySpotFleetRequestRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && LaunchTemplateConfigs.ValueEquals(other.LaunchTemplateConfigs)
            && OnDemandTargetCapacity.ValueEquals(other.OnDemandTargetCapacity)
            && Context.ValueEquals(other.Context)
            && SpotFleetRequestId.ValueEquals(other.SpotFleetRequestId)
            && TargetCapacity.ValueEquals(other.TargetCapacity)
            && ExcessCapacityTerminationPolicy.ValueEquals(other.ExcessCapacityTerminationPolicy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(LaunchTemplateConfigs);
        hash.AddValue(OnDemandTargetCapacity);
        hash.AddValue(Context);
        hash.AddValue(SpotFleetRequestId);
        hash.AddValue(TargetCapacity);
        hash.AddValue(ExcessCapacityTerminationPolicy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
