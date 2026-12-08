using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The IP address type of the endpoint. If no value is specified, the default value is determined by the IP address type of the subnet: dualstack - If the subnet has both IPv4 and IPv6 CIDRs ipv4 - If the subnet has only IPv4 CIDRs ipv6 - If the subnet has only IPv6 CIDRs PreserveClientIp is only supported on IPv4 EC2 Instance Connect Endpoints. To use PreserveClientIp, the value for IpAddressType must be ipv4.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpAddressType>))]
public sealed class IpAddressType : OpenStringEnum<IpAddressType>
{
    private IpAddressType(string value) : base(value)
    {
    }

    public static readonly IpAddressType Ipv4 = new("ipv4");

    public static readonly IpAddressType Dualstack = new("dualstack");

    public static readonly IpAddressType Ipv6 = new("ipv6");

    public TResult Match<TResult>(Func<TResult> onIpv4,
        Func<TResult> onDualstack,
        Func<TResult> onIpv6,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Dualstack => onDualstack(),
            _ when this == Ipv6 => onIpv6(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onDualstack, Action onIpv6, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Dualstack) onDualstack();
        else if (this == Ipv6) onIpv6();
        else otherwise(Value);
    }
}
