using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreateLocalGatewayRouteTableVpcAssociationResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableVpcAssociation")]
    public LocalGatewayRouteTableVpcAssociation? LocalGatewayRouteTableVpcAssociation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
