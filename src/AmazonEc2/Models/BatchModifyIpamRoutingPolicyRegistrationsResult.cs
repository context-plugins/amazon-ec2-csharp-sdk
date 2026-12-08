using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record BatchModifyIpamRoutingPolicyRegistrationsResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamRoutingPolicyRegistrationDelta")]
    public IpamRoutingPolicyRegistrationDelta? IpamRoutingPolicyRegistrationDelta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
