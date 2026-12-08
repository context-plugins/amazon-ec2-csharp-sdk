using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeregisterTransitGatewayMulticastGroupSourcesResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeregisteredMulticastGroupSources")]
    public TransitGatewayMulticastDeregisteredGroupSources? DeregisteredMulticastGroupSources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
