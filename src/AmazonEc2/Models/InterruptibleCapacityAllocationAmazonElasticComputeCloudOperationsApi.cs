using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InterruptibleCapacityAllocationAmazonElasticComputeCloudOperationsApi
{
    /// <summary>
    /// The current number of instances allocated to the interruptible reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    /// <summary>
    /// After your modify request, the requested number of instances allocated to interruptible reservation.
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
    /// The ID of the interruptible Capacity Reservation created from the allocation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterruptibleCapacityReservationId")]
    public string? InterruptibleCapacityReservationId { get; init; }

    /// <summary>
    /// The type of interruption policy applied to the interruptible reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterruptionType")]
    public InterruptionType? InterruptionType { get; init; }

    /// <summary>
    /// Specifies how Amazon EC2 handles the interruptible Capacity Reservation when you reduce its allocation to zero instances. A value of retain keeps the interruptible Capacity Reservation active at zero capacity so that you can allocate instances to it again later. A value of default cancels the interruptible Capacity Reservation and returns the capacity to your source Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZeroSizePreference")]
    public ZeroSizePreference? ZeroSizePreference { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
