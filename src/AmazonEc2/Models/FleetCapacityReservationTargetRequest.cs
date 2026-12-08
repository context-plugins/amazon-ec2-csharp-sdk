using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record FleetCapacityReservationTargetRequest
{
    /// <summary>
    /// The IDs of the Capacity Reservations in which to launch the instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationIds")]
    public IReadOnlyList<string>? CapacityReservationIds { get; init; }

    /// <summary>
    /// The ARNs of the Capacity Reservation Resource Groups in which to launch the instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationResourceGroupArns")]
    public IReadOnlyList<string>? CapacityReservationResourceGroupArns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FleetCapacityReservationTargetRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityReservationIds.ValueEquals(other.CapacityReservationIds)
            && CapacityReservationResourceGroupArns.ValueEquals(other.CapacityReservationResourceGroupArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityReservationIds);
        hash.AddValue(CapacityReservationResourceGroupArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
