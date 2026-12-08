using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The IP address type for the Client VPN endpoint. Valid values are ipv4 (default) for IPv4 addressing only, ipv6 for IPv6 addressing only, or dual-stack for both IPv4 and IPv6 addressing. When set to dual-stack, clients can connect to the endpoint using either IPv4 or IPv6 addresses..
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndpointIpAddressTypeVariantCrqell>))]
public sealed class EndpointIpAddressTypeVariantCrqell : OpenStringEnum<EndpointIpAddressTypeVariantCrqell>
{
    private EndpointIpAddressTypeVariantCrqell(string value) : base(value)
    {
    }

    public static readonly EndpointIpAddressTypeVariantCrqell Ipv4 = new("ipv4");

    public static readonly EndpointIpAddressTypeVariantCrqell Ipv6 = new("ipv6");

    public static readonly EndpointIpAddressTypeVariantCrqell DualStack = new("dual-stack");

    public TResult Match<TResult>(Func<TResult> onIpv4,
        Func<TResult> onIpv6,
        Func<TResult> onDualStack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Ipv6 => onIpv6(),
            _ when this == DualStack => onDualStack(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onIpv6, Action onDualStack, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Ipv6) onIpv6();
        else if (this == DualStack) onDualStack();
        else otherwise(Value);
    }
}
