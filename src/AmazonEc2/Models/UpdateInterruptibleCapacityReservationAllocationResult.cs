using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record UpdateInterruptibleCapacityReservationAllocationResult
{
    /// <summary>
    /// The ID of the interruptible Capacity Reservation that was modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterruptibleCapacityReservationId")]
    public string? InterruptibleCapacityReservationId { get; init; }

    /// <summary>
    /// The ID of the source Capacity Reservation to which capacity was reclaimed or from which capacity was allocated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceCapacityReservationId")]
    public string? SourceCapacityReservationId { get; init; }

    /// <summary>
    /// The current number of instances allocated to the interruptible reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    /// <summary>
    /// The requested number of instances for the interruptible Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetInstanceCount")]
    public int? TargetInstanceCount { get; init; }

    /// <summary>
    /// The current status of the allocation (updating during reclamation, active when complete).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusPending? Status { get; init; }

    /// <summary>
    /// The interruption type for the interruptible reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterruptionType")]
    public InterruptionTypeUpdateInterruptibleCapacityReservationAllocationResult? InterruptionType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
