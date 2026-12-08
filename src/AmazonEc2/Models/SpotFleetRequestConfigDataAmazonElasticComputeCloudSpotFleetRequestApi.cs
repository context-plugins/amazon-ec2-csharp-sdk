using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record SpotFleetRequestConfigDataAmazonElasticComputeCloudSpotFleetRequestApi
{
    /// <summary>
    /// The strategy that determines how to allocate the target Spot Instance capacity across the Spot Instance pools specified by the Spot Fleet launch configuration. For more information, see Allocation strategies for Spot Instances in the Amazon EC2 User Guide. priceCapacityOptimized (recommended) Spot Fleet identifies the pools with the highest capacity availability for the number of instances that are launching. This means that we will request Spot Instances from the pools that we believe have the lowest chance of interruption in the near term. Spot Fleet then requests Spot Instances from the low
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationStrategy")]
    public AllocationStrategyAmazonElasticComputeCloudOperationsApi? AllocationStrategy { get; init; }

    /// <summary>
    /// The order of the launch template overrides to use in fulfilling On-Demand capacity. If you specify lowestPrice, Spot Fleet uses price to determine the order, launching the lowest price first. If you specify prioritized, Spot Fleet uses the priority that you assign to each Spot Fleet launch template override, launching the highest priority first. If you do not specify a value, Spot Fleet defaults to lowestPrice.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandAllocationStrategy")]
    public OnDemandAllocationStrategy? OnDemandAllocationStrategy { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotMaintenanceStrategies")]
    public SpotMaintenanceStrategies? SpotMaintenanceStrategies { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of your listings. This helps to avoid duplicate listings. For more information, see Ensuring Idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Indicates whether running instances should be terminated if you decrease the target capacity of the Spot Fleet request below the current size of the Spot Fleet. Supported only for fleets of type maintain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcessCapacityTerminationPolicy")]
    public ExcessCapacityTerminationPolicyAmazonElasticComputeCloudOperationsApi? ExcessCapacityTerminationPolicy { get; init; }

    /// <summary>
    /// The number of units fulfilled by this request compared to the set target capacity. You cannot set this value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FulfilledCapacity")]
    public double? FulfilledCapacity { get; init; }

    /// <summary>
    /// The number of On-Demand units fulfilled by this request compared to the set target On-Demand capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandFulfilledCapacity")]
    public double? OnDemandFulfilledCapacity { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an Identity and Access Management (IAM) role that grants the Spot Fleet the permission to request, launch, terminate, and tag instances on your behalf. For more information, see Spot Fleet prerequisites in the Amazon EC2 User Guide. Spot Fleet can terminate Spot Instances on your behalf when you cancel its Spot Fleet request using CancelSpotFleetRequests or when the Spot Fleet request expires, if you set TerminateInstancesWithExpiration.
    /// </summary>
    [JsonPropertyName("IamFleetRole")]
    public required string IamFleetRole
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The launch specifications for the Spot Fleet request. If you specify LaunchSpecifications, you can't specify LaunchTemplateConfigs. If you include On-Demand capacity in your request, you must use LaunchTemplateConfigs. If an AMI specified in a launch specification is deregistered or disabled, no new instances can be launched from the AMI. For fleets of type maintain, the target capacity will not be maintained.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchSpecifications")]
    public IReadOnlyList<SpotFleetLaunchSpecification>? LaunchSpecifications { get; init; }

    /// <summary>
    /// The launch template and overrides. If you specify LaunchTemplateConfigs, you can't specify LaunchSpecifications. If you include On-Demand capacity in your request, you must use LaunchTemplateConfigs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTemplateConfigs")]
    public IReadOnlyList<LaunchTemplateConfig>? LaunchTemplateConfigs { get; init; }

    /// <summary>
    /// The maximum price per unit hour that you are willing to pay for a Spot Instance. We do not recommend using this parameter because it can lead to increased interruptions. If you do not specify this parameter, you will pay the current Spot price. If you specify a maximum price, your instances will be interrupted more frequently than if you do not specify this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotPrice")]
    public string? SpotPrice { get; init; }

    /// <summary>
    /// The number of units to request for the Spot Fleet. You can choose to set the target capacity in terms of instances or a performance characteristic that is important to your application workload, such as vCPUs, memory, or I/O. If the request type is maintain, you can specify a target capacity of 0 and add capacity later.
    /// </summary>
    [JsonPropertyName("TargetCapacity")]
    public required int TargetCapacity { get; init; }

    /// <summary>
    /// The number of On-Demand units to request. You can choose to set the target capacity in terms of instances or a performance characteristic that is important to your application workload, such as vCPUs, memory, or I/O. If the request type is maintain, you can specify a target capacity of 0 and add capacity later.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandTargetCapacity")]
    public int? OnDemandTargetCapacity { get; init; }

    /// <summary>
    /// The maximum amount per hour for On-Demand Instances that you're willing to pay. You can use the onDemandMaxTotalPrice parameter, the spotMaxTotalPrice parameter, or both parameters to ensure that your fleet cost does not exceed your budget. If you set a maximum price per hour for the On-Demand Instances and Spot Instances in your request, Spot Fleet will launch instances until it reaches the maximum amount you're willing to pay. When the maximum amount you're willing to pay is reached, the fleet stops launching instances even if it hasn’t met the target capacity. If your fleet includes T insta
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandMaxTotalPrice")]
    public string? OnDemandMaxTotalPrice { get; init; }

    /// <summary>
    /// The maximum amount per hour for Spot Instances that you're willing to pay. You can use the spotMaxTotalPrice parameter, the onDemandMaxTotalPrice parameter, or both parameters to ensure that your fleet cost does not exceed your budget. If you set a maximum price per hour for the On-Demand Instances and Spot Instances in your request, Spot Fleet will launch instances until it reaches the maximum amount you're willing to pay. When the maximum amount you're willing to pay is reached, the fleet stops launching instances even if it hasn’t met the target capacity. If your fleet includes T instances
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotMaxTotalPrice")]
    public string? SpotMaxTotalPrice { get; init; }

    /// <summary>
    /// Indicates whether running Spot Instances are terminated when the Spot Fleet request expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminateInstancesWithExpiration")]
    public bool? TerminateInstancesWithExpiration { get; init; }

    /// <summary>
    /// The type of request. Indicates whether the Spot Fleet only requests the target capacity or also attempts to maintain it. When this value is request, the Spot Fleet only places the required requests. It does not attempt to replenish Spot Instances if capacity is diminished, nor does it submit requests in alternative Spot pools if capacity is not available. When this value is maintain, the Spot Fleet maintains the target capacity. The Spot Fleet places the required requests to meet capacity and automatically replenishes any interrupted instances. Default: maintain. instant is listed but is not u
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeSpotFleetRequestConfigData? Type { get; init; }

    /// <summary>
    /// The start date and time of the request, in UTC format (YYYY-MM-DDTHH:MM:SSZ). By default, Amazon EC2 starts fulfilling the request immediately.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidFrom")]
    public DateTimeOffset? ValidFrom { get; init; }

    /// <summary>
    /// The end date and time of the request, in UTC format (YYYY-MM-DDTHH:MM:SSZ). After the end date and time, no new Spot Instance requests are placed or able to fulfill the request. If no value is specified, the Spot Fleet request remains until you cancel it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidUntil")]
    public DateTimeOffset? ValidUntil { get; init; }

    /// <summary>
    /// Indicates whether Spot Fleet should replace unhealthy instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplaceUnhealthyInstances")]
    public bool? ReplaceUnhealthyInstances { get; init; }

    /// <summary>
    /// The behavior when a Spot Instance is interrupted. The default is terminate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceInterruptionBehavior")]
    public InstanceInterruptionBehaviorAmazonElasticComputeCloudLaunchTemplateVersionApi? InstanceInterruptionBehavior { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LoadBalancersConfig")]
    public LoadBalancersConfig? LoadBalancersConfig { get; init; }

    /// <summary>
    /// The number of Spot pools across which to allocate your target Spot capacity. Valid only when Spot AllocationStrategy is set to lowest-price. Spot Fleet selects the cheapest Spot pools and evenly allocates your target Spot capacity across the number of Spot pools that you specify. Note that Spot Fleet attempts to draw Spot Instances from the number of pools that you specify on a best effort basis. If a pool runs out of Spot capacity before fulfilling your target capacity, Spot Fleet will continue to fulfill your request by drawing from the next cheapest pool. To ensure that your target capacity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstancePoolsToUseCount")]
    public int? InstancePoolsToUseCount { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Context")]
    public string? Context { get; init; }

    /// <summary>
    /// The unit for the target capacity. You can specify this parameter only when using attribute-based instance type selection. Default: units (the number of instances)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetCapacityUnitType")]
    public TargetCapacityUnitTypeSpotFleetRequestConfigData? TargetCapacityUnitType { get; init; }

    /// <summary>
    /// The key-value pair for tagging the Spot Fleet request on creation. The value for ResourceType must be spot-fleet-request, otherwise the Spot Fleet request fails. To tag instances at launch, specify the tags in the launch template (valid only if you use LaunchTemplateConfigs) or in the SpotFleetTagSpecification (valid only if you use LaunchSpecifications). For information about tagging after launch, see Tag your resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecificationAmazonElasticComputeCloudFlowLogApi>? TagSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SpotFleetRequestConfigDataAmazonElasticComputeCloudSpotFleetRequestApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllocationStrategy.ValueEquals(other.AllocationStrategy)
            && OnDemandAllocationStrategy.ValueEquals(other.OnDemandAllocationStrategy)
            && SpotMaintenanceStrategies.ValueEquals(other.SpotMaintenanceStrategies)
            && ClientToken.ValueEquals(other.ClientToken)
            && ExcessCapacityTerminationPolicy.ValueEquals(other.ExcessCapacityTerminationPolicy)
            && FulfilledCapacity.ValueEquals(other.FulfilledCapacity)
            && OnDemandFulfilledCapacity.ValueEquals(other.OnDemandFulfilledCapacity)
            && IamFleetRole.ValueEquals(other.IamFleetRole)
            && LaunchSpecifications.ValueEquals(other.LaunchSpecifications)
            && LaunchTemplateConfigs.ValueEquals(other.LaunchTemplateConfigs)
            && SpotPrice.ValueEquals(other.SpotPrice)
            && TargetCapacity.ValueEquals(other.TargetCapacity)
            && OnDemandTargetCapacity.ValueEquals(other.OnDemandTargetCapacity)
            && OnDemandMaxTotalPrice.ValueEquals(other.OnDemandMaxTotalPrice)
            && SpotMaxTotalPrice.ValueEquals(other.SpotMaxTotalPrice)
            && TerminateInstancesWithExpiration.ValueEquals(other.TerminateInstancesWithExpiration)
            && Type.ValueEquals(other.Type)
            && ValidFrom.ValueEquals(other.ValidFrom)
            && ValidUntil.ValueEquals(other.ValidUntil)
            && ReplaceUnhealthyInstances.ValueEquals(other.ReplaceUnhealthyInstances)
            && InstanceInterruptionBehavior.ValueEquals(other.InstanceInterruptionBehavior)
            && LoadBalancersConfig.ValueEquals(other.LoadBalancersConfig)
            && InstancePoolsToUseCount.ValueEquals(other.InstancePoolsToUseCount)
            && Context.ValueEquals(other.Context)
            && TargetCapacityUnitType.ValueEquals(other.TargetCapacityUnitType)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllocationStrategy);
        hash.AddValue(OnDemandAllocationStrategy);
        hash.AddValue(SpotMaintenanceStrategies);
        hash.AddValue(ClientToken);
        hash.AddValue(ExcessCapacityTerminationPolicy);
        hash.AddValue(FulfilledCapacity);
        hash.AddValue(OnDemandFulfilledCapacity);
        hash.AddValue(IamFleetRole);
        hash.AddValue(LaunchSpecifications);
        hash.AddValue(LaunchTemplateConfigs);
        hash.AddValue(SpotPrice);
        hash.AddValue(TargetCapacity);
        hash.AddValue(OnDemandTargetCapacity);
        hash.AddValue(OnDemandMaxTotalPrice);
        hash.AddValue(SpotMaxTotalPrice);
        hash.AddValue(TerminateInstancesWithExpiration);
        hash.AddValue(Type);
        hash.AddValue(ValidFrom);
        hash.AddValue(ValidUntil);
        hash.AddValue(ReplaceUnhealthyInstances);
        hash.AddValue(InstanceInterruptionBehavior);
        hash.AddValue(LoadBalancersConfig);
        hash.AddValue(InstancePoolsToUseCount);
        hash.AddValue(Context);
        hash.AddValue(TargetCapacityUnitType);
        hash.AddValue(TagSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
