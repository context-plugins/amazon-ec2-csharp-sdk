using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RegisterTransitGatewayMulticastGroupMembersResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegisteredMulticastGroupMembers")]
    public TransitGatewayMulticastRegisteredGroupMembers? RegisteredMulticastGroupMembers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
