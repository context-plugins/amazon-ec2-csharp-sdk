using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of the resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeIpamPoolAllocation>))]
public sealed class ResourceTypeIpamPoolAllocation : OpenStringEnum<ResourceTypeIpamPoolAllocation>
{
    private ResourceTypeIpamPoolAllocation(string value) : base(value)
    {
    }

    public static readonly ResourceTypeIpamPoolAllocation IpamPool = new("ipam-pool");

    public static readonly ResourceTypeIpamPoolAllocation Vpc = new("vpc");

    public static readonly ResourceTypeIpamPoolAllocation Ec2PublicIpv4Pool = new("ec2-public-ipv4-pool");

    public static readonly ResourceTypeIpamPoolAllocation Custom = new("custom");

    public static readonly ResourceTypeIpamPoolAllocation Subnet = new("subnet");

    public static readonly ResourceTypeIpamPoolAllocation Eip = new("eip");

    public static readonly ResourceTypeIpamPoolAllocation AnycastIpList = new("anycast-ip-list");

    public TResult Match<TResult>(Func<TResult> onIpamPool,
        Func<TResult> onVpc,
        Func<TResult> onEc2PublicIpv4Pool,
        Func<TResult> onCustom,
        Func<TResult> onSubnet,
        Func<TResult> onEip,
        Func<TResult> onAnycastIpList,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IpamPool => onIpamPool(),
            _ when this == Vpc => onVpc(),
            _ when this == Ec2PublicIpv4Pool => onEc2PublicIpv4Pool(),
            _ when this == Custom => onCustom(),
            _ when this == Subnet => onSubnet(),
            _ when this == Eip => onEip(),
            _ when this == AnycastIpList => onAnycastIpList(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpamPool,
        Action onVpc,
        Action onEc2PublicIpv4Pool,
        Action onCustom,
        Action onSubnet,
        Action onEip,
        Action onAnycastIpList,
        Action<string> otherwise)
    {
        if (this == IpamPool) onIpamPool();
        else if (this == Vpc) onVpc();
        else if (this == Ec2PublicIpv4Pool) onEc2PublicIpv4Pool();
        else if (this == Custom) onCustom();
        else if (this == Subnet) onSubnet();
        else if (this == Eip) onEip();
        else if (this == AnycastIpList) onAnycastIpList();
        else otherwise(Value);
    }
}
