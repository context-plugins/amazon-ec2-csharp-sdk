using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreateLocalGatewayVirtualInterfaceResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalGatewayVirtualInterface")]
    public LocalGatewayVirtualInterface? LocalGatewayVirtualInterface { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
