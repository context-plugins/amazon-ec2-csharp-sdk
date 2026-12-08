using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of hostname to assign to instances in the subnet at launch. For IPv4-only and dual-stack (IPv4 and IPv6) subnets, an instance DNS name can be based on the instance IPv4 address (ip-name) or the instance ID (resource-name). For IPv6 only subnets, an instance DNS name must be based on the instance ID (resource-name).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrivateDnsHostnameTypeOnLaunch>))]
public sealed class PrivateDnsHostnameTypeOnLaunch : OpenStringEnum<PrivateDnsHostnameTypeOnLaunch>
{
    private PrivateDnsHostnameTypeOnLaunch(string value) : base(value)
    {
    }

    public static readonly PrivateDnsHostnameTypeOnLaunch IpName = new("ip-name");

    public static readonly PrivateDnsHostnameTypeOnLaunch ResourceName = new("resource-name");

    public TResult Match<TResult>(Func<TResult> onIpName,
        Func<TResult> onResourceName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IpName => onIpName(),
            _ when this == ResourceName => onResourceName(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpName, Action onResourceName, Action<string> otherwise)
    {
        if (this == IpName) onIpName();
        else if (this == ResourceName) onResourceName();
        else otherwise(Value);
    }
}
