using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RegisterTransitGatewayMulticastGroupSourcesResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegisteredMulticastGroupSources")]
    public TransitGatewayMulticastRegisteredGroupSources? RegisteredMulticastGroupSources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
