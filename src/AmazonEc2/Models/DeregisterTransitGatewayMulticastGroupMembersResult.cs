using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeregisterTransitGatewayMulticastGroupMembersResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeregisteredMulticastGroupMembers")]
    public TransitGatewayMulticastDeregisteredGroupMembers? DeregisteredMulticastGroupMembers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
