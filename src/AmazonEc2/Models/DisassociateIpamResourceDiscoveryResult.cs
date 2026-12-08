using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DisassociateIpamResourceDiscoveryResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpamResourceDiscoveryAssociation")]
    public IpamResourceDiscoveryAssociation? IpamResourceDiscoveryAssociation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
