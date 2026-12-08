using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AcceptTransitGatewayMulticastDomainAssociationsResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Associations")]
    public TransitGatewayMulticastDomainAssociations? Associations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
