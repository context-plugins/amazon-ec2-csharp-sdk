using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record LaunchTemplatePrivateDnsNameOptionsRequest
{
    /// <summary>
    /// The type of hostname for Amazon EC2 instances. For IPv4 only subnets, an instance DNS name must be based on the instance IPv4 address. For IPv6 native subnets, an instance DNS name must be based on the instance ID. For dual-stack subnets, you can specify whether DNS names use the instance IPv4 address or the instance ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostnameType")]
    public HostnameTypeAmazonElasticComputeCloudLaunchTemplateVersionApi? HostnameType { get; init; }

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
