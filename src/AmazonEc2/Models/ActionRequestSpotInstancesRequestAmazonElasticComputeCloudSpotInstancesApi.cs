using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionRequestSpotInstancesRequestAmazonElasticComputeCloudSpotInstancesApi
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "RequestSpotInstances";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchSpecification")]
    public RequestSpotLaunchSpecification? LaunchSpecification { get; init; }

    /// <summary>
    /// The key-value pair for tagging the Spot Instance request on creation. The value for ResourceType must be spot-instances-request, otherwise the Spot Instance request fails. To tag the Spot Instance request after it has been created, see CreateTags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// The behavior when a Spot Instance is interrupted. The default is terminate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceInterruptionBehavior")]
    public InstanceInterruptionBehaviorVariantIkysgy? InstanceInterruptionBehavior { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The maximum price per unit hour that you are willing to pay for a Spot Instance. We do not recommend using this parameter because it can lead to increased interruptions. If you do not specify this parameter, you will pay the current Spot price. If you specify a maximum price, your instances will be interrupted more frequently than if you do not specify this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotPrice")]
    public string? SpotPrice { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see Ensuring idempotency in Amazon EC2 API requests in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The maximum number of Spot Instances to launch. Default: 1
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    /// <summary>
    /// The Spot Instance request type. Default: one-time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeVariantXbltgb? Type { get; init; }

    /// <summary>
    /// The start date of the request. If this is a one-time request, the request becomes active at this date and time and remains active until all instances launch, the request expires, or the request is canceled. If the request is persistent, the request becomes active at this date and time and remains active until it expires or is canceled. The specified start date and time cannot be equal to the current date and time. You must specify a start date and time that occurs after the current date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidFrom")]
    public DateTimeOffset? ValidFrom { get; init; }

    /// <summary>
    /// The end date of the request, in UTC format (YYYY-MM-DDTHH:MM:SSZ). For a persistent request, the request remains active until the ValidUntil date and time is reached. Otherwise, the request remains active until you cancel it. For a one-time request, the request remains active until all instances launch, the request is canceled, or the ValidUntil date and time is reached. By default, the request is valid for 7 days from the date the request was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidUntil")]
    public DateTimeOffset? ValidUntil { get; init; }

    /// <summary>
    /// The instance launch group. Launch groups are Spot Instances that launch together and terminate together. Default: Instances are launched and terminated individually
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchGroup")]
    public string? LaunchGroup { get; init; }

    /// <summary>
    /// The user-specified name for a logical grouping of requests. When you specify an Availability Zone group in a Spot Instance request, all Spot Instances in the request are launched in the same Availability Zone. Instance proximity is maintained with this parameter, but the choice of Availability Zone is not. The group applies only to requests for Spot Instances of the same instance type. Any additional Spot Instance requests that are specified with the same Availability Zone group name are launched in that same Availability Zone, as long as at least one instance from the group is still active. I
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneGroup")]
    public string? AvailabilityZoneGroup { get; init; }

    /// <summary>
    /// Deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDurationMinutes")]
    public int? BlockDurationMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionRequestSpotInstancesRequestAmazonElasticComputeCloudSpotInstancesApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && LaunchSpecification.ValueEquals(other.LaunchSpecification)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && InstanceInterruptionBehavior.ValueEquals(other.InstanceInterruptionBehavior)
            && DryRun.ValueEquals(other.DryRun)
            && SpotPrice.ValueEquals(other.SpotPrice)
            && ClientToken.ValueEquals(other.ClientToken)
            && InstanceCount.ValueEquals(other.InstanceCount)
            && Type.ValueEquals(other.Type)
            && ValidFrom.ValueEquals(other.ValidFrom)
            && ValidUntil.ValueEquals(other.ValidUntil)
            && LaunchGroup.ValueEquals(other.LaunchGroup)
            && AvailabilityZoneGroup.ValueEquals(other.AvailabilityZoneGroup)
            && BlockDurationMinutes.ValueEquals(other.BlockDurationMinutes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(LaunchSpecification);
        hash.AddValue(TagSpecifications);
        hash.AddValue(InstanceInterruptionBehavior);
        hash.AddValue(DryRun);
        hash.AddValue(SpotPrice);
        hash.AddValue(ClientToken);
        hash.AddValue(InstanceCount);
        hash.AddValue(Type);
        hash.AddValue(ValidFrom);
        hash.AddValue(ValidUntil);
        hash.AddValue(LaunchGroup);
        hash.AddValue(AvailabilityZoneGroup);
        hash.AddValue(BlockDurationMinutes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
