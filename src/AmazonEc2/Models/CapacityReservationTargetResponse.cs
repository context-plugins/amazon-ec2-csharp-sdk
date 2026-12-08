using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CapacityReservationTargetResponse
{
    /// <summary>
    /// The ID of the targeted Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationId")]
    public string? CapacityReservationId { get; init; }

    /// <summary>
    /// The ARN of the targeted Capacity Reservation group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationResourceGroupArn")]
    public string? CapacityReservationResourceGroupArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
