using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record SpotInstanceRequest
{
    /// <summary>
    /// Deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActualBlockHourlyPrice")]
    public string? ActualBlockHourlyPrice { get; init; }

    /// <summary>
    /// The Availability Zone group. If you specify the same Availability Zone group for all Spot Instance requests, all Spot Instances are launched in the same Availability Zone.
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

    /// <summary>
    /// The date and time when the Spot Instance request was created, in UTC format (for example, YYYY-MM-DDTHH:MM:SSZ).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fault")]
    public SpotInstanceStateFault? Fault { get; init; }

    /// <summary>
    /// The instance ID, if an instance has been launched to fulfill the Spot Instance request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The instance launch group. Launch groups are Spot Instances that launch together and terminate together.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchGroup")]
    public string? LaunchGroup { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchSpecification")]
    public LaunchSpecification? LaunchSpecification { get; init; }

    /// <summary>
    /// The Availability Zone in which the request is launched. Either launchedAvailabilityZone or launchedAvailabilityZoneId can be specified, but not both
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchedAvailabilityZone")]
    public string? LaunchedAvailabilityZone { get; init; }

    /// <summary>
    /// The ID of the Availability Zone in which the request is launched. Either launchedAvailabilityZone or launchedAvailabilityZoneId can be specified, but not both
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchedAvailabilityZoneId")]
    public string? LaunchedAvailabilityZoneId { get; init; }

    /// <summary>
    /// The product description associated with the Spot Instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductDescription")]
    public ProductDescriptionSpotInstanceRequest? ProductDescription { get; init; }

    /// <summary>
    /// The ID of the Spot Instance request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotInstanceRequestId")]
    public string? SpotInstanceRequestId { get; init; }

    /// <summary>
    /// The maximum price per unit hour that you are willing to pay for a Spot Instance. We do not recommend using this parameter because it can lead to increased interruptions. If you do not specify this parameter, you will pay the current Spot price. If you specify a maximum price, your instances will be interrupted more frequently than if you do not specify this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotPrice")]
    public string? SpotPrice { get; init; }

    /// <summary>
    /// The state of the Spot Instance request. Spot request status information helps track your Spot Instance requests. For more information, see Spot request status in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateSpotInstanceRequest? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public SpotInstanceStatus? Status { get; init; }

    /// <summary>
    /// Any tags assigned to the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The Spot Instance request type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeSpotInstanceRequest? Type { get; init; }

    /// <summary>
    /// The start date of the request, in UTC format (for example, YYYY-MM-DDTHH:MM:SSZ). The request becomes active at this date and time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidFrom")]
    public DateTimeOffset? ValidFrom { get; init; }

    /// <summary>
    /// The end date of the request, in UTC format (YYYY-MM-DDTHH:MM:SSZ). For a persistent request, the request remains active until the validUntil date and time is reached. Otherwise, the request remains active until you cancel it. For a one-time request, the request remains active until all instances launch, the request is canceled, or the validUntil date and time is reached. By default, the request is valid for 7 days from the date the request was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidUntil")]
    public DateTimeOffset? ValidUntil { get; init; }

    /// <summary>
    /// The behavior when a Spot Instance is interrupted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceInterruptionBehavior")]
    public InstanceInterruptionBehaviorLaunchTemplateSpotMarketOptions? InstanceInterruptionBehavior { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SpotInstanceRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ActualBlockHourlyPrice.ValueEquals(other.ActualBlockHourlyPrice)
            && AvailabilityZoneGroup.ValueEquals(other.AvailabilityZoneGroup)
            && BlockDurationMinutes.ValueEquals(other.BlockDurationMinutes)
            && CreateTime.ValueEquals(other.CreateTime)
            && Fault.ValueEquals(other.Fault)
            && InstanceId.ValueEquals(other.InstanceId)
            && LaunchGroup.ValueEquals(other.LaunchGroup)
            && LaunchSpecification.ValueEquals(other.LaunchSpecification)
            && LaunchedAvailabilityZone.ValueEquals(other.LaunchedAvailabilityZone)
            && LaunchedAvailabilityZoneId.ValueEquals(other.LaunchedAvailabilityZoneId)
            && ProductDescription.ValueEquals(other.ProductDescription)
            && SpotInstanceRequestId.ValueEquals(other.SpotInstanceRequestId)
            && SpotPrice.ValueEquals(other.SpotPrice)
            && State.ValueEquals(other.State)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && Type.ValueEquals(other.Type)
            && ValidFrom.ValueEquals(other.ValidFrom)
            && ValidUntil.ValueEquals(other.ValidUntil)
            && InstanceInterruptionBehavior.ValueEquals(other.InstanceInterruptionBehavior)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ActualBlockHourlyPrice);
        hash.AddValue(AvailabilityZoneGroup);
        hash.AddValue(BlockDurationMinutes);
        hash.AddValue(CreateTime);
        hash.AddValue(Fault);
        hash.AddValue(InstanceId);
        hash.AddValue(LaunchGroup);
        hash.AddValue(LaunchSpecification);
        hash.AddValue(LaunchedAvailabilityZone);
        hash.AddValue(LaunchedAvailabilityZoneId);
        hash.AddValue(ProductDescription);
        hash.AddValue(SpotInstanceRequestId);
        hash.AddValue(SpotPrice);
        hash.AddValue(State);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(Type);
        hash.AddValue(ValidFrom);
        hash.AddValue(ValidUntil);
        hash.AddValue(InstanceInterruptionBehavior);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
