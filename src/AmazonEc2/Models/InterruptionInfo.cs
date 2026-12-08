using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InterruptionInfo
{
    /// <summary>
    /// The ID of the source Capacity Reservation from which the interruptible reservation was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceCapacityReservationId")]
    public string? SourceCapacityReservationId { get; init; }

    /// <summary>
    /// The interruption type that determines how instances are terminated when capacity is reclaimed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InterruptionType")]
    public InterruptionTypeInterruptionInfo? InterruptionType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
