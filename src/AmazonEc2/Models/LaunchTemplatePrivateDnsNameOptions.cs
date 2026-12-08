using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record LaunchTemplatePrivateDnsNameOptions
{
    /// <summary>
    /// The type of hostname to assign to an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostnameType")]
    public HostnameTypeLaunchTemplatePrivateDnsNameOptions? HostnameType { get; init; }

    /// <summary>
    /// Indicates whether to respond to DNS queries for instance hostnames with DNS A records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableResourceNameDnsARecord")]
    public bool? EnableResourceNameDnsARecord { get; init; }

    /// <summary>
    /// Indicates whether to respond to DNS queries for instance hostnames with DNS AAAA records.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableResourceNameDnsAAAARecord")]
    public bool? EnableResourceNameDnsAaaaRecord { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
