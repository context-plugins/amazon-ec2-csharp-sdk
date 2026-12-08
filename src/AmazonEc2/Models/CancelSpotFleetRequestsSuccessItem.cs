using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CancelSpotFleetRequestsSuccessItem
{
    /// <summary>
    /// The current state of the Spot Fleet request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentSpotFleetRequestState")]
    public CurrentSpotFleetRequestState? CurrentSpotFleetRequestState { get; init; }

    /// <summary>
    /// The previous state of the Spot Fleet request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousSpotFleetRequestState")]
    public PreviousSpotFleetRequestState? PreviousSpotFleetRequestState { get; init; }

    /// <summary>
    /// The ID of the Spot Fleet request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotFleetRequestId")]
    public string? SpotFleetRequestId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
