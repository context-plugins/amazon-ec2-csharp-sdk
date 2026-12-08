using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record FailedCapacityReservationFleetCancellationResult
{
    /// <summary>
    /// The ID of the Capacity Reservation Fleet that could not be cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationFleetId")]
    public string? CapacityReservationFleetId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CancelCapacityReservationFleetError")]
    public CancelCapacityReservationFleetError? CancelCapacityReservationFleetError { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
