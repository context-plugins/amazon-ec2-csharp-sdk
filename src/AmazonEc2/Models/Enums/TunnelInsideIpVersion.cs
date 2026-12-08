using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether the VPN tunnels process IPv4 or IPv6 traffic.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TunnelInsideIpVersion>))]
public sealed class TunnelInsideIpVersion : OpenStringEnum<TunnelInsideIpVersion>
{
    private TunnelInsideIpVersion(string value) : base(value)
    {
    }

    public static readonly TunnelInsideIpVersion Ipv4 = new("ipv4");

    public static readonly TunnelInsideIpVersion Ipv6 = new("ipv6");

    public TResult Match<TResult>(Func<TResult> onIpv4, Func<TResult> onIpv6, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Ipv6 => onIpv6(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onIpv6, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Ipv6) onIpv6();
        else otherwise(Value);
    }
}
