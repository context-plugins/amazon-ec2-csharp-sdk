using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CreateInterruptibleCapacityReservationAllocationResult
{
    /// <summary>
    /// The ID of the source Capacity Reservation from which the interruptible Capacity Reservation was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceCapacityReservationId")]
    public string? SourceCapacityReservationId { get; init; }

    /// <summary>
    /// The number of instances allocated to the interruptible reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetInstanceCount")]
    public int? TargetInstanceCount { get; init; }

    /// <summary>
    /// The current status of the allocation request (creating, active, updating).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusCreateInterruptibleCapacityReservationAllocationResult? Status { get; init; }

    /// <summary>
    /// The type of interruption applied to the interruptible reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterruptionType")]
    public InterruptionTypeCreateInterruptibleCapacityReservationAllocationResult? InterruptionType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
