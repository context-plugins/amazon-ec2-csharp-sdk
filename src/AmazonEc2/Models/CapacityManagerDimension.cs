using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityManagerDimension
{
    /// <summary>
    /// The Amazon Web Services Region where the capacity resource is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceRegion")]
    public string? ResourceRegion { get; init; }

    /// <summary>
    /// The unique identifier of the Availability Zone where the capacity resource is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID that owns the capacity resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The name of the Amazon Web Services account that owns the capacity resource. This dimension is only available when Organizations access is enabled for Capacity Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountName")]
    public string? AccountName { get; init; }

    /// <summary>
    /// The EC2 instance family of the capacity resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceFamily")]
    public string? InstanceFamily { get; init; }

    /// <summary>
    /// The specific EC2 instance type of the capacity resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The platform or operating system of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstancePlatform")]
    public string? InstancePlatform { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the capacity reservation. This provides a unique identifier that can be used across Amazon Web Services services to reference the specific reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationArn")]
    public string? ReservationArn { get; init; }

    /// <summary>
    /// The unique identifier of the capacity reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationId")]
    public string? ReservationId { get; init; }

    /// <summary>
    /// The type of capacity reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationType")]
    public ReservationTypeAmazonElasticComputeCloudOperationsApi? ReservationType { get; init; }

    /// <summary>
    /// The timestamp when the capacity reservation was originally created, in milliseconds since epoch. This differs from the start timestamp as reservations can be created before they become active.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationCreateTimestamp")]
    public DateTimeOffset? ReservationCreateTimestamp { get; init; }

    /// <summary>
    /// The timestamp when the capacity reservation becomes active and available for use, in milliseconds since epoch. This is when the reservation begins providing capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationStartTimestamp")]
    public DateTimeOffset? ReservationStartTimestamp { get; init; }

    /// <summary>
    /// The timestamp when the capacity reservation expires and is no longer available, in milliseconds since epoch. After this time, the reservation will not provide any capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationEndTimestamp")]
    public DateTimeOffset? ReservationEndTimestamp { get; init; }

    /// <summary>
    /// The type of end date for the capacity reservation. This indicates whether the reservation has a fixed end date, is open-ended, or follows a specific termination pattern.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationEndDateType")]
    public ReservationEndDateType? ReservationEndDateType { get; init; }

    /// <summary>
    /// The tenancy of the EC2 instances associated with this capacity dimension. Valid values are 'default' for shared tenancy, 'dedicated' for dedicated instances, or 'host' for dedicated hosts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tenancy")]
    public TenancyCapacityManagerDimension? Tenancy { get; init; }

    /// <summary>
    /// The current state of the capacity reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationState")]
    public ReservationState? ReservationState { get; init; }

    /// <summary>
    /// The instance matching criteria for the capacity reservation, determining how instances are matched to the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationInstanceMatchCriteria")]
    public string? ReservationInstanceMatchCriteria { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID that is financially responsible for unused capacity reservation costs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationUnusedFinancialOwner")]
    public string? ReservationUnusedFinancialOwner { get; init; }

    /// <summary>
    /// The tags associated with the capacity resource, represented as key-value pairs. Only tags that have been activated for monitoring via UpdateCapacityManagerMonitoredTagKeys are included.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<CapacityManagerTagDimension>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityManagerDimension? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceRegion.ValueEquals(other.ResourceRegion)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && AccountId.ValueEquals(other.AccountId)
            && AccountName.ValueEquals(other.AccountName)
            && InstanceFamily.ValueEquals(other.InstanceFamily)
            && InstanceType.ValueEquals(other.InstanceType)
            && InstancePlatform.ValueEquals(other.InstancePlatform)
            && ReservationArn.ValueEquals(other.ReservationArn)
            && ReservationId.ValueEquals(other.ReservationId)
            && ReservationType.ValueEquals(other.ReservationType)
            && ReservationCreateTimestamp.ValueEquals(other.ReservationCreateTimestamp)
            && ReservationStartTimestamp.ValueEquals(other.ReservationStartTimestamp)
            && ReservationEndTimestamp.ValueEquals(other.ReservationEndTimestamp)
            && ReservationEndDateType.ValueEquals(other.ReservationEndDateType)
            && Tenancy.ValueEquals(other.Tenancy)
            && ReservationState.ValueEquals(other.ReservationState)
            && ReservationInstanceMatchCriteria.ValueEquals(other.ReservationInstanceMatchCriteria)
            && ReservationUnusedFinancialOwner.ValueEquals(other.ReservationUnusedFinancialOwner)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceRegion);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(AccountId);
        hash.AddValue(AccountName);
        hash.AddValue(InstanceFamily);
        hash.AddValue(InstanceType);
        hash.AddValue(InstancePlatform);
        hash.AddValue(ReservationArn);
        hash.AddValue(ReservationId);
        hash.AddValue(ReservationType);
        hash.AddValue(ReservationCreateTimestamp);
        hash.AddValue(ReservationStartTimestamp);
        hash.AddValue(ReservationEndTimestamp);
        hash.AddValue(ReservationEndDateType);
        hash.AddValue(Tenancy);
        hash.AddValue(ReservationState);
        hash.AddValue(ReservationInstanceMatchCriteria);
        hash.AddValue(ReservationUnusedFinancialOwner);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
