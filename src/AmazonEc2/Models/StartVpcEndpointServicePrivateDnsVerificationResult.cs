using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record StartVpcEndpointServicePrivateDnsVerificationResult
{
    /// <summary>
    /// Returns true if the request succeeds; otherwise, it returns an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnValue")]
    public bool? ReturnValue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
