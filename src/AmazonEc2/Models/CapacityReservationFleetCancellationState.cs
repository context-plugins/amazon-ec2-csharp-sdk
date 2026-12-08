using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityReservationFleetCancellationState
{
    /// <summary>
    /// The current state of the Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentFleetState")]
    public CurrentFleetState? CurrentFleetState { get; init; }

    /// <summary>
    /// The previous state of the Capacity Reservation Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousFleetState")]
    public PreviousFleetState? PreviousFleetState { get; init; }

    /// <summary>
    /// The ID of the Capacity Reservation Fleet that was successfully cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationFleetId")]
    public string? CapacityReservationFleetId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
