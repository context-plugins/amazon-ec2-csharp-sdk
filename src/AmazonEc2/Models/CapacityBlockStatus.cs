using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityBlockStatus
{
    /// <summary>
    /// The ID of the Capacity Block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockId")]
    public string? CapacityBlockId { get; init; }

    /// <summary>
    /// The status of the high-bandwidth accelerator interconnect. Possible states include: ok the accelerator interconnect is healthy. impaired - accelerator interconnect communication is impaired. insufficient-data - insufficient data to determine accelerator interconnect status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterconnectStatus")]
    public InterconnectStatus? InterconnectStatus { get; init; }

    /// <summary>
    /// The combined amount of Available and Unavailable capacity in the Capacity Block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalCapacity")]
    public int? TotalCapacity { get; init; }

    /// <summary>
    /// The remaining capacity. Indicates the number of resources that can be launched into the Capacity Block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalAvailableCapacity")]
    public int? TotalAvailableCapacity { get; init; }

    /// <summary>
    /// The unavailable capacity. Indicates the instance capacity that is unavailable for use due to a system status check failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalUnavailableCapacity")]
    public int? TotalUnavailableCapacity { get; init; }

    /// <summary>
    /// The availability of capacity for the Capacity Block reservations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationStatuses")]
    public IReadOnlyList<CapacityReservationStatus>? CapacityReservationStatuses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityBlockStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityBlockId.ValueEquals(other.CapacityBlockId)
            && InterconnectStatus.ValueEquals(other.InterconnectStatus)
            && TotalCapacity.ValueEquals(other.TotalCapacity)
            && TotalAvailableCapacity.ValueEquals(other.TotalAvailableCapacity)
            && TotalUnavailableCapacity.ValueEquals(other.TotalUnavailableCapacity)
            && CapacityReservationStatuses.ValueEquals(other.CapacityReservationStatuses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityBlockId);
        hash.AddValue(InterconnectStatus);
        hash.AddValue(TotalCapacity);
        hash.AddValue(TotalAvailableCapacity);
        hash.AddValue(TotalUnavailableCapacity);
        hash.AddValue(CapacityReservationStatuses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
