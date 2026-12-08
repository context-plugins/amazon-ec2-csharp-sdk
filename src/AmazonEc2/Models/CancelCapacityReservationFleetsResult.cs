using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CancelCapacityReservationFleetsResult
{
    /// <summary>
    /// Information about the Capacity Reservation Fleets that were successfully cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessfulFleetCancellations")]
    public IReadOnlyList<CapacityReservationFleetCancellationState>? SuccessfulFleetCancellations { get; init; }

    /// <summary>
    /// Information about the Capacity Reservation Fleets that could not be cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedFleetCancellations")]
    public IReadOnlyList<FailedCapacityReservationFleetCancellationResult>? FailedFleetCancellations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CancelCapacityReservationFleetsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulFleetCancellations.ValueEquals(other.SuccessfulFleetCancellations)
            && FailedFleetCancellations.ValueEquals(other.FailedFleetCancellations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulFleetCancellations);
        hash.AddValue(FailedFleetCancellations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
