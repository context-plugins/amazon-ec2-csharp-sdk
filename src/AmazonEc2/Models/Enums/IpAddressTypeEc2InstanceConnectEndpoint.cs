using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The IP address type of the endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpAddressTypeEc2InstanceConnectEndpoint>))]
public sealed class IpAddressTypeEc2InstanceConnectEndpoint : OpenStringEnum<IpAddressTypeEc2InstanceConnectEndpoint>
{
    private IpAddressTypeEc2InstanceConnectEndpoint(string value) : base(value)
    {
    }

    public static readonly IpAddressTypeEc2InstanceConnectEndpoint Ipv4 = new("ipv4");

    public static readonly IpAddressTypeEc2InstanceConnectEndpoint Dualstack = new("dualstack");

    public static readonly IpAddressTypeEc2InstanceConnectEndpoint Ipv6 = new("ipv6");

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
