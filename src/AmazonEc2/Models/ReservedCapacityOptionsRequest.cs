using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ReservedCapacityOptionsRequest
{
    /// <summary>
    /// The strategy that determines the order in which EC2 Fleet launches instances across the reservation types that you specify. The only supported value is prioritized, which launches instances in the priority order that you specify in your launch template overrides. If you don't specify an allocation strategy, instances are launched in a random order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllocationStrategy")]
    public AllocationStrategyPrioritizedWithoutLowestprice? AllocationStrategy { get; init; }

    /// <summary>
    /// The types of Capacity Reservations to use for fulfilling the EC2 Fleet request. This is an ordered list: EC2 Fleet attempts to launch instances into each Capacity Reservation type in the order that you specify them before moving on to the next type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservationTypes")]
    public IReadOnlyList<ReservationTypeAmazonElasticComputeCloudFleetApi>? ReservationTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationTarget")]
    public FleetCapacityReservationTargetRequest? CapacityReservationTarget { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedCapacityFallbackOptions")]
    public ReservedCapacityFallbackOptionsRequest? ReservedCapacityFallbackOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReservedCapacityOptionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllocationStrategy.ValueEquals(other.AllocationStrategy)
            && ReservationTypes.ValueEquals(other.ReservationTypes)
            && CapacityReservationTarget.ValueEquals(other.CapacityReservationTarget)
            && ReservedCapacityFallbackOptions.ValueEquals(other.ReservedCapacityFallbackOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllocationStrategy);
        hash.AddValue(ReservationTypes);
        hash.AddValue(CapacityReservationTarget);
        hash.AddValue(ReservedCapacityFallbackOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
