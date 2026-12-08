using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record DeleteFleetSuccessItem
{
    /// <summary>
    /// The current state of the EC2 Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentFleetState")]
    public CurrentFleetStateAmazonElasticComputeCloudFleetApi? CurrentFleetState { get; init; }

    /// <summary>
    /// The previous state of the EC2 Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousFleetState")]
    public PreviousFleetStateAmazonElasticComputeCloudFleetApi? PreviousFleetState { get; init; }

    /// <summary>
    /// The ID of the EC2 Fleet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FleetId")]
    public string? FleetId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
