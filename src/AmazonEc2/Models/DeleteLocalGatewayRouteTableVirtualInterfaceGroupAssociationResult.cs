using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeleteLocalGatewayRouteTableVirtualInterfaceGroupAssociationResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayRouteTableVirtualInterfaceGroupAssociation")]
    public LocalGatewayRouteTableVirtualInterfaceGroupAssociation? LocalGatewayRouteTableVirtualInterfaceGroupAssociation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
