using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CreateCapacityReservationFleetResult
{
    /// <summary>
    /// The ID of the Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationFleetId")]
    public string? CapacityReservationFleetId { get; init; }

    /// <summary>
    /// The status of the Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateCreateCapacityReservationFleetResult? State { get; init; }

    /// <summary>
    /// The total number of capacity units for which the Capacity Reservation Fleet reserves capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalTargetCapacity")]
    public int? TotalTargetCapacity { get; init; }

    /// <summary>
    /// The requested capacity units that have been successfully reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalFulfilledCapacity")]
    public double? TotalFulfilledCapacity { get; init; }

    /// <summary>
    /// The instance matching criteria for the Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMatchCriteria")]
    public InstanceMatchCriteriaCreateCapacityReservationFleetResult? InstanceMatchCriteria { get; init; }

    /// <summary>
    /// The allocation strategy used by the Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationStrategy")]
    public string? AllocationStrategy { get; init; }

    /// <summary>
    /// The date and time at which the Capacity Reservation Fleet was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// The date and time at which the Capacity Reservation Fleet expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// Indicates the tenancy of Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tenancy")]
    public TenancyCreateCapacityReservationFleetResult? Tenancy { get; init; }

    /// <summary>
    /// Information about the individual Capacity Reservations in the Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetCapacityReservations")]
    public IReadOnlyList<FleetCapacityReservation>? FleetCapacityReservations { get; init; }

    /// <summary>
    /// The tags assigned to the Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateCapacityReservationFleetResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityReservationFleetId.ValueEquals(other.CapacityReservationFleetId)
            && State.ValueEquals(other.State)
            && TotalTargetCapacity.ValueEquals(other.TotalTargetCapacity)
            && TotalFulfilledCapacity.ValueEquals(other.TotalFulfilledCapacity)
            && InstanceMatchCriteria.ValueEquals(other.InstanceMatchCriteria)
            && AllocationStrategy.ValueEquals(other.AllocationStrategy)
            && CreateTime.ValueEquals(other.CreateTime)
            && EndDate.ValueEquals(other.EndDate)
            && Tenancy.ValueEquals(other.Tenancy)
            && FleetCapacityReservations.ValueEquals(other.FleetCapacityReservations)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityReservationFleetId);
        hash.AddValue(State);
        hash.AddValue(TotalTargetCapacity);
        hash.AddValue(TotalFulfilledCapacity);
        hash.AddValue(InstanceMatchCriteria);
        hash.AddValue(AllocationStrategy);
        hash.AddValue(CreateTime);
        hash.AddValue(EndDate);
        hash.AddValue(Tenancy);
        hash.AddValue(FleetCapacityReservations);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
