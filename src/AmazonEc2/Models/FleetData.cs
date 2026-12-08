using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record FleetData
{
    /// <summary>
    /// The progress of the EC2 Fleet. For fleets of type instant, the status is fulfilled after all requests are placed, regardless of whether target capacity is met (this is the only possible status for instant fleets). For fleets of type request or maintain, the status is pending_fulfillment after all requests are placed, fulfilled when the fleet size meets or exceeds target capacity, pending_termination while instances are terminating when fleet size is decreased, and error if there's an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActivityStatus")]
    public ActivityStatus? ActivityStatus { get; init; }

    /// <summary>
    /// The creation date and time of the EC2 Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// The ID of the EC2 Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetId")]
    public string? FleetId { get; init; }

    /// <summary>
    /// The state of the EC2 Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetState")]
    public FleetState? FleetState { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see Ensuring idempotency. Constraints: Maximum 64 ASCII characters
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Indicates whether running instances should be terminated if the target capacity of the EC2 Fleet is decreased below the current size of the EC2 Fleet. Supported only for fleets of type maintain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcessCapacityTerminationPolicy")]
    public ExcessCapacityTerminationPolicyFleetData? ExcessCapacityTerminationPolicy { get; init; }

    /// <summary>
    /// The number of units fulfilled by this request compared to the set target capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FulfilledCapacity")]
    public double? FulfilledCapacity { get; init; }

    /// <summary>
    /// The number of units fulfilled by this request compared to the set target On-Demand capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FulfilledOnDemandCapacity")]
    public double? FulfilledOnDemandCapacity { get; init; }

    /// <summary>
    /// The launch template and overrides.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTemplateConfigs")]
    public IReadOnlyList<FleetLaunchTemplateConfig>? LaunchTemplateConfigs { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetCapacitySpecification")]
    public TargetCapacitySpecification? TargetCapacitySpecification { get; init; }

    /// <summary>
    /// Indicates whether running instances should be terminated when the EC2 Fleet expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminateInstancesWithExpiration")]
    public bool? TerminateInstancesWithExpiration { get; init; }

    /// <summary>
    /// The type of request. Indicates whether the EC2 Fleet only requests the target capacity, or also attempts to maintain it. If you request a certain target capacity, EC2 Fleet only places the required requests; it does not attempt to replenish instances if capacity is diminished, and it does not submit requests in alternative capacity pools if capacity is unavailable. To maintain a certain target capacity, EC2 Fleet places the required requests to meet this target capacity. It also automatically replenishes any interrupted Spot Instances. Default: maintain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeFleetData? Type { get; init; }

    /// <summary>
    /// The start date and time of the request, in UTC format (for example, YYYY-MM-DDTHH:MM:SSZ). The default is to start fulfilling the request immediately.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidFrom")]
    public DateTimeOffset? ValidFrom { get; init; }

    /// <summary>
    /// The end date and time of the request, in UTC format (for example, YYYY-MM-DDTHH:MM:SSZ). At this point, no new instance requests are placed or able to fulfill the request. The default end date is 7 days from the current date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidUntil")]
    public DateTimeOffset? ValidUntil { get; init; }

    /// <summary>
    /// Indicates whether EC2 Fleet should replace unhealthy Spot Instances. Supported only for fleets of type maintain. For more information, see EC2 Fleet health checks in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplaceUnhealthyInstances")]
    public bool? ReplaceUnhealthyInstances { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotOptions")]
    public SpotOptions? SpotOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandOptions")]
    public OnDemandOptions? OnDemandOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedCapacityOptions")]
    public ReservedCapacityOptions? ReservedCapacityOptions { get; init; }

    /// <summary>
    /// The tags for an EC2 Fleet resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// Information about the instances that could not be launched by the fleet. Valid only when Type is set to instant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Errors")]
    public IReadOnlyList<DescribeFleetError>? Errors { get; init; }

    /// <summary>
    /// Information about the instances that were launched by the fleet. Valid only when Type is set to instant.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Instances")]
    public IReadOnlyList<DescribeFleetsInstances>? Instances { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Context")]
    public string? Context { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FleetData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActivityStatus.ValueEquals(other.ActivityStatus)
            && CreateTime.ValueEquals(other.CreateTime)
            && FleetId.ValueEquals(other.FleetId)
            && FleetState.ValueEquals(other.FleetState)
            && ClientToken.ValueEquals(other.ClientToken)
            && ExcessCapacityTerminationPolicy.ValueEquals(other.ExcessCapacityTerminationPolicy)
            && FulfilledCapacity.ValueEquals(other.FulfilledCapacity)
            && FulfilledOnDemandCapacity.ValueEquals(other.FulfilledOnDemandCapacity)
            && LaunchTemplateConfigs.ValueEquals(other.LaunchTemplateConfigs)
            && TargetCapacitySpecification.ValueEquals(other.TargetCapacitySpecification)
            && TerminateInstancesWithExpiration.ValueEquals(other.TerminateInstancesWithExpiration)
            && Type.ValueEquals(other.Type)
            && ValidFrom.ValueEquals(other.ValidFrom)
            && ValidUntil.ValueEquals(other.ValidUntil)
            && ReplaceUnhealthyInstances.ValueEquals(other.ReplaceUnhealthyInstances)
            && SpotOptions.ValueEquals(other.SpotOptions)
            && OnDemandOptions.ValueEquals(other.OnDemandOptions)
            && ReservedCapacityOptions.ValueEquals(other.ReservedCapacityOptions)
            && Tags.ValueEquals(other.Tags)
            && Errors.ValueEquals(other.Errors)
            && Instances.ValueEquals(other.Instances)
            && Context.ValueEquals(other.Context)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActivityStatus);
        hash.AddValue(CreateTime);
        hash.AddValue(FleetId);
        hash.AddValue(FleetState);
        hash.AddValue(ClientToken);
        hash.AddValue(ExcessCapacityTerminationPolicy);
        hash.AddValue(FulfilledCapacity);
        hash.AddValue(FulfilledOnDemandCapacity);
        hash.AddValue(LaunchTemplateConfigs);
        hash.AddValue(TargetCapacitySpecification);
        hash.AddValue(TerminateInstancesWithExpiration);
        hash.AddValue(Type);
        hash.AddValue(ValidFrom);
        hash.AddValue(ValidUntil);
        hash.AddValue(ReplaceUnhealthyInstances);
        hash.AddValue(SpotOptions);
        hash.AddValue(OnDemandOptions);
        hash.AddValue(ReservedCapacityOptions);
        hash.AddValue(Tags);
        hash.AddValue(Errors);
        hash.AddValue(Instances);
        hash.AddValue(Context);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
