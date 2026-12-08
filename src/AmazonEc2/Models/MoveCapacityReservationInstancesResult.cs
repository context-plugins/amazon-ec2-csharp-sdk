using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record MoveCapacityReservationInstancesResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceCapacityReservation")]
    public CapacityReservationAmazonElasticComputeCloudOperationsApi? SourceCapacityReservation { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationCapacityReservation")]
    public CapacityReservationAmazonElasticComputeCloudOperationsApi? DestinationCapacityReservation { get; init; }

    /// <summary>
    /// The number of instances that were moved from the source Capacity Reservation to the destination Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
