using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CreateTransitGatewayPeeringAttachmentRequestOptions
{
    /// <summary>
    /// Indicates whether dynamic routing is enabled or disabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DynamicRouting")]
    public DynamicRoutingCreateTransitGatewayPeeringAttachmentRequestOptions? DynamicRouting { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
