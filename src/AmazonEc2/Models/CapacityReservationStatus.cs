using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CapacityReservationStatus
{
    /// <summary>
    /// The ID of the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationId")]
    public string? CapacityReservationId { get; init; }

    /// <summary>
    /// The combined amount of Available and Unavailable capacity in the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalCapacity")]
    public int? TotalCapacity { get; init; }

    /// <summary>
    /// The remaining capacity. Indicates the amount of resources that can be launched into the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalAvailableCapacity")]
    public int? TotalAvailableCapacity { get; init; }

    /// <summary>
    /// The used capacity. Indicates that the capacity is in use by resources that are running in the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalUnavailableCapacity")]
    public int? TotalUnavailableCapacity { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
