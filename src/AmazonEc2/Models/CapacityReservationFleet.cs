using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityReservationFleet
{
    /// <summary>
    /// The ID of the Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationFleetId")]
    public string? CapacityReservationFleetId { get; init; }

    /// <summary>
    /// The ARN of the Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationFleetArn")]
    public string? CapacityReservationFleetArn { get; init; }

    /// <summary>
    /// The state of the Capacity Reservation Fleet. Possible states include: submitted - The Capacity Reservation Fleet request has been submitted and Amazon Elastic Compute Cloud is preparing to create the Capacity Reservations. modifying - The Capacity Reservation Fleet is being modified. The Fleet remains in this state until the modification is complete. active - The Capacity Reservation Fleet has fulfilled its total target capacity and it is attempting to maintain this capacity. The Fleet remains in this state until it is modified or deleted. partially_fulfilled - The Capacity Reservation Fleet h
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonElasticComputeCloudCapacityReservationFleetApi? State { get; init; }

    /// <summary>
    /// The total number of capacity units for which the Capacity Reservation Fleet reserves capacity. For more information, see Total target capacity in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalTargetCapacity")]
    public int? TotalTargetCapacity { get; init; }

    /// <summary>
    /// The capacity units that have been fulfilled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalFulfilledCapacity")]
    public double? TotalFulfilledCapacity { get; init; }

    /// <summary>
    /// The tenancy of the Capacity Reservation Fleet. Tenancies include: default - The Capacity Reservation Fleet is created on hardware that is shared with other Amazon Web Services accounts. dedicated - The Capacity Reservation Fleet is created on single-tenant hardware that is dedicated to a single Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tenancy")]
    public TenancyAmazonElasticComputeCloudCapacityReservationFleetApi? Tenancy { get; init; }

    /// <summary>
    /// The date and time at which the Capacity Reservation Fleet expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// The date and time at which the Capacity Reservation Fleet was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// Indicates the type of instance launches that the Capacity Reservation Fleet accepts. All Capacity Reservations in the Fleet inherit this instance matching criteria. Currently, Capacity Reservation Fleets support open instance matching criteria only. This means that instances that have matching attributes (instance type, platform, and Availability Zone) run in the Capacity Reservations automatically. Instances do not need to explicitly target a Capacity Reservation Fleet to use its reserved capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMatchCriteria")]
    public InstanceMatchCriteriaAmazonElasticComputeCloudCapacityReservationFleetApi? InstanceMatchCriteria { get; init; }

    /// <summary>
    /// The strategy used by the Capacity Reservation Fleet to determine which of the specified instance types to use. For more information, see For more information, see Allocation strategy in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationStrategy")]
    public string? AllocationStrategy { get; init; }

    /// <summary>
    /// Information about the instance types for which to reserve the capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTypeSpecifications")]
    public IReadOnlyList<FleetCapacityReservation>? InstanceTypeSpecifications { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRequirements")]
    public InstanceRequirementsRequest? InstanceRequirements { get; init; }

    /// <summary>
    /// Reserved for internal use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// Reserved for internal use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The tags assigned to the Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityReservationFleet? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityReservationFleetId.ValueEquals(other.CapacityReservationFleetId)
            && CapacityReservationFleetArn.ValueEquals(other.CapacityReservationFleetArn)
            && State.ValueEquals(other.State)
            && TotalTargetCapacity.ValueEquals(other.TotalTargetCapacity)
            && TotalFulfilledCapacity.ValueEquals(other.TotalFulfilledCapacity)
            && Tenancy.ValueEquals(other.Tenancy)
            && EndDate.ValueEquals(other.EndDate)
            && CreateTime.ValueEquals(other.CreateTime)
            && InstanceMatchCriteria.ValueEquals(other.InstanceMatchCriteria)
            && AllocationStrategy.ValueEquals(other.AllocationStrategy)
            && InstanceTypeSpecifications.ValueEquals(other.InstanceTypeSpecifications)
            && InstanceRequirements.ValueEquals(other.InstanceRequirements)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityReservationFleetId);
        hash.AddValue(CapacityReservationFleetArn);
        hash.AddValue(State);
        hash.AddValue(TotalTargetCapacity);
        hash.AddValue(TotalFulfilledCapacity);
        hash.AddValue(Tenancy);
        hash.AddValue(EndDate);
        hash.AddValue(CreateTime);
        hash.AddValue(InstanceMatchCriteria);
        hash.AddValue(AllocationStrategy);
        hash.AddValue(InstanceTypeSpecifications);
        hash.AddValue(InstanceRequirements);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
