using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionAssociateSubnetCidrBlockRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "AssociateSubnetCidrBlock";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// An IPv6 IPAM pool ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6IpamPoolId")]
    public string? Ipv6IpamPoolId { get; init; }

    /// <summary>
    /// An IPv6 netmask length.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6NetmaskLength")]
    public int? Ipv6NetmaskLength { get; init; }

    /// <summary>
    /// The ID of your subnet.
    /// </summary>
    [JsonPropertyName("SubnetId")]
    public required string SubnetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The IPv6 CIDR block for your subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6CidrBlock")]
    public string? Ipv6CidrBlock { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
