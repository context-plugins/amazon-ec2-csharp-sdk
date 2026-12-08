using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionAssociateVpcCidrBlockRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "AssociateVpcCidrBlock";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// An IPv4 CIDR block to associate with the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrBlock")]
    public string? CidrBlock { get; init; }

    /// <summary>
    /// The name of the location from which we advertise the IPV6 CIDR block. Use this parameter to limit the CIDR block to this location. You must set AmazonProvidedIpv6CidrBlock to true to use this parameter. You can have one IPv6 CIDR block association per network border group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6CidrBlockNetworkBorderGroup")]
    public string? Ipv6CidrBlockNetworkBorderGroup { get; init; }

    /// <summary>
    /// The ID of an IPv6 address pool from which to allocate the IPv6 CIDR block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Pool")]
    public string? Ipv6Pool { get; init; }

    /// <summary>
    /// An IPv6 CIDR block from the IPv6 address pool. You must also specify Ipv6Pool in the request. To let Amazon choose the IPv6 CIDR block for you, omit this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6CidrBlock")]
    public string? Ipv6CidrBlock { get; init; }

    /// <summary>
    /// Associate a CIDR allocated from an IPv4 IPAM pool to a VPC. For more information about Amazon VPC IP Address Manager (IPAM), see What is IPAM? in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4IpamPoolId")]
    public string? Ipv4IpamPoolId { get; init; }

    /// <summary>
    /// The netmask length of the IPv4 CIDR you would like to associate from an Amazon VPC IP Address Manager (IPAM) pool. For more information about IPAM, see What is IPAM? in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv4NetmaskLength")]
    public int? Ipv4NetmaskLength { get; init; }

    /// <summary>
    /// Associates a CIDR allocated from an IPv6 IPAM pool to a VPC. For more information about Amazon VPC IP Address Manager (IPAM), see What is IPAM? in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6IpamPoolId")]
    public string? Ipv6IpamPoolId { get; init; }

    /// <summary>
    /// The netmask length of the IPv6 CIDR you would like to associate from an Amazon VPC IP Address Manager (IPAM) pool. For more information about IPAM, see What is IPAM? in the Amazon VPC IPAM User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6NetmaskLength")]
    public int? Ipv6NetmaskLength { get; init; }

    /// <summary>
    /// The ID of the VPC.
    /// </summary>
    [JsonPropertyName("VpcId")]
    public required string VpcId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Requests an Amazon-provided IPv6 CIDR block with a /56 prefix length for the VPC. You cannot specify the range of IPv6 addresses or the size of the CIDR block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmazonProvidedIpv6CidrBlock")]
    public bool? AmazonProvidedIpv6CidrBlock { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
