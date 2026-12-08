using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record IpamRoutingPolicyRegistrationDeltaAmazonElasticComputeCloudOperationsApi
{
    /// <summary>
    /// The unique identifier of the delta.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeltaId")]
    public string? DeltaId { get; init; }

    /// <summary>
    /// The JSON specification describing the changes applied in this delta.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeltaJson")]
    public string? DeltaJson { get; init; }

    /// <summary>
    /// The state of the delta. Valid values: pending | published | failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateIpamRoutingPolicyRegistrationDelta? State { get; init; }

    /// <summary>
    /// A message describing the current state, including error information if the delta failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateMessage")]
    public string? StateMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
