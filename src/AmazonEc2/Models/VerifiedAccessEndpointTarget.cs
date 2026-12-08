using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VerifiedAccessEndpointTarget
{
    /// <summary>
    /// The ID of the Verified Access endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessEndpointId")]
    public string? VerifiedAccessEndpointId { get; init; }

    /// <summary>
    /// The IP address of the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessEndpointTargetIpAddress")]
    public string? VerifiedAccessEndpointTargetIpAddress { get; init; }

    /// <summary>
    /// The DNS name of the target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VerifiedAccessEndpointTargetDns")]
    public string? VerifiedAccessEndpointTargetDns { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
