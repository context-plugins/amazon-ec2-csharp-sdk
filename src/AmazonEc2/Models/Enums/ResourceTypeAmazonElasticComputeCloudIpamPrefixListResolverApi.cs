using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// For rules of type ipam-resource-cidr, this is the resource type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeAmazonElasticComputeCloudIpamPrefixListResolverApi>))]
public sealed class ResourceTypeAmazonElasticComputeCloudIpamPrefixListResolverApi : OpenStringEnum<ResourceTypeAmazonElasticComputeCloudIpamPrefixListResolverApi>
{
    private ResourceTypeAmazonElasticComputeCloudIpamPrefixListResolverApi(string value) : base(value)
    {
    }

    public static readonly ResourceTypeAmazonElasticComputeCloudIpamPrefixListResolverApi Vpc = new("vpc");

    public static readonly ResourceTypeAmazonElasticComputeCloudIpamPrefixListResolverApi Subnet = new("subnet");

    public static readonly ResourceTypeAmazonElasticComputeCloudIpamPrefixListResolverApi Eip = new("eip");

    public static readonly ResourceTypeAmazonElasticComputeCloudIpamPrefixListResolverApi PublicIpv4Pool = new(
        "public-ipv4-pool");

    public static readonly ResourceTypeAmazonElasticComputeCloudIpamPrefixListResolverApi Ipv6Pool = new("ipv6-pool");

    public static readonly ResourceTypeAmazonElasticComputeCloudIpamPrefixListResolverApi Eni = new("eni");

    public static readonly ResourceTypeAmazonElasticComputeCloudIpamPrefixListResolverApi AnycastIpList = new(
        "anycast-ip-list");

    public TResult Match<TResult>(Func<TResult> onVpc,
        Func<TResult> onSubnet,
        Func<TResult> onEip,
        Func<TResult> onPublicIpv4Pool,
        Func<TResult> onIpv6Pool,
        Func<TResult> onEni,
        Func<TResult> onAnycastIpList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vpc => onVpc(),
            _ when this == Subnet => onSubnet(),
            _ when this == Eip => onEip(),
            _ when this == PublicIpv4Pool => onPublicIpv4Pool(),
            _ when this == Ipv6Pool => onIpv6Pool(),
            _ when this == Eni => onEni(),
            _ when this == AnycastIpList => onAnycastIpList(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpc,
        Action onSubnet,
        Action onEip,
        Action onPublicIpv4Pool,
        Action onIpv6Pool,
        Action onEni,
        Action onAnycastIpList,
        Action<string> otherwise)
    {
        if (this == Vpc) onVpc();
        else if (this == Subnet) onSubnet();
        else if (this == Eip) onEip();
        else if (this == PublicIpv4Pool) onPublicIpv4Pool();
        else if (this == Ipv6Pool) onIpv6Pool();
        else if (this == Eni) onEni();
        else if (this == AnycastIpList) onAnycastIpList();
        else otherwise(Value);
    }
}
