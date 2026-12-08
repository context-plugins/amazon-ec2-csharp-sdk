using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record GetVerifiedAccessEndpointPolicyResult
{
    /// <summary>
    /// The status of the Verified Access policy.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyEnabled")]
    public bool? PolicyEnabled { get; init; }

    /// <summary>
    /// The Verified Access policy document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PolicyDocument")]
    public string? PolicyDocument { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
