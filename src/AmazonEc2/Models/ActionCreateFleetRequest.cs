using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionCreateFleetRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "CreateFleet";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If you do not specify a client token, a randomly generated token is used for the request to ensure idempotency. For more information, see Ensuring idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotOptions")]
    public SpotOptionsRequest? SpotOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandOptions")]
    public OnDemandOptionsRequest? OnDemandOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedCapacityOptions")]
    public ReservedCapacityOptionsRequest? ReservedCapacityOptions { get; init; }

    /// <summary>
    /// Indicates whether running instances should be terminated if the total target capacity of the EC2 Fleet is decreased below the current size of the EC2 Fleet. Supported only for fleets of type maintain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcessCapacityTerminationPolicy")]
    public ExcessCapacityTerminationPolicy? ExcessCapacityTerminationPolicy { get; init; }

    /// <summary>
    /// The configuration for the EC2 Fleet.
    /// </summary>
    [JsonPropertyName("LaunchTemplateConfigs")]
    public required IReadOnlyList<FleetLaunchTemplateConfigRequest> LaunchTemplateConfigs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("TargetCapacitySpecification")]
    public required TargetCapacitySpecificationRequest TargetCapacitySpecification
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether running instances should be terminated when the EC2 Fleet expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TerminateInstancesWithExpiration")]
    public bool? TerminateInstancesWithExpiration { get; init; }

    /// <summary>
    /// The fleet type. The default value is maintain. maintain - The EC2 Fleet places an asynchronous request for your desired capacity, and continues to maintain your desired Spot capacity by replenishing interrupted Spot Instances. request - The EC2 Fleet places an asynchronous one-time request for your desired capacity, but does submit Spot requests in alternative capacity pools if Spot capacity is unavailable, and does not maintain Spot capacity if Spot Instances are interrupted. instant - The EC2 Fleet places a synchronous one-time request for your desired capacity, and returns errors for any in
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAmazonElasticComputeCloudFleetApi? Type { get; init; }

    /// <summary>
    /// The start date and time of the request, in UTC format (for example, YYYY-MM-DDTHH:MM:SSZ). The default is to start fulfilling the request immediately.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidFrom")]
    public DateTimeOffset? ValidFrom { get; init; }

    /// <summary>
    /// The end date and time of the request, in UTC format (for example, YYYY-MM-DDTHH:MM:SSZ). At this point, no new EC2 Fleet requests are placed or able to fulfill the request. If no value is specified, the request remains until you cancel it.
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

    /// <summary>
    /// The key-value pair for tagging the EC2 Fleet request on creation. For more information, see Tag your resources. If the fleet type is instant, specify a resource type of fleet to tag the fleet, instance to tag the instances at launch, volume to tag the volumes at launch, or network-interface to tag the network interfaces at launch. If the fleet type is maintain or request, specify a resource type of fleet to tag the fleet. You cannot specify a resource type of instance, volume, or network-interface. To tag instances at launch, specify the tags in a launch template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Context")]
    public string? Context { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateFleetRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DryRun.ValueEquals(other.DryRun)
            && ClientToken.ValueEquals(other.ClientToken)
            && SpotOptions.ValueEquals(other.SpotOptions)
            && OnDemandOptions.ValueEquals(other.OnDemandOptions)
            && ReservedCapacityOptions.ValueEquals(other.ReservedCapacityOptions)
            && ExcessCapacityTerminationPolicy.ValueEquals(other.ExcessCapacityTerminationPolicy)
            && LaunchTemplateConfigs.ValueEquals(other.LaunchTemplateConfigs)
            && TargetCapacitySpecification.ValueEquals(other.TargetCapacitySpecification)
            && TerminateInstancesWithExpiration.ValueEquals(other.TerminateInstancesWithExpiration)
            && Type.ValueEquals(other.Type)
            && ValidFrom.ValueEquals(other.ValidFrom)
            && ValidUntil.ValueEquals(other.ValidUntil)
            && ReplaceUnhealthyInstances.ValueEquals(other.ReplaceUnhealthyInstances)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && Context.ValueEquals(other.Context)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DryRun);
        hash.AddValue(ClientToken);
        hash.AddValue(SpotOptions);
        hash.AddValue(OnDemandOptions);
        hash.AddValue(ReservedCapacityOptions);
        hash.AddValue(ExcessCapacityTerminationPolicy);
        hash.AddValue(LaunchTemplateConfigs);
        hash.AddValue(TargetCapacitySpecification);
        hash.AddValue(TerminateInstancesWithExpiration);
        hash.AddValue(Type);
        hash.AddValue(ValidFrom);
        hash.AddValue(ValidUntil);
        hash.AddValue(ReplaceUnhealthyInstances);
        hash.AddValue(TagSpecifications);
        hash.AddValue(Context);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
