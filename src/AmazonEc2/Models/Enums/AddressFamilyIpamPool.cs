using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The address family of the pool.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AddressFamilyIpamPool>))]
public sealed class AddressFamilyIpamPool : OpenStringEnum<AddressFamilyIpamPool>
{
    private AddressFamilyIpamPool(string value) : base(value)
    {
    }

    public static readonly AddressFamilyIpamPool Ipv4 = new("ipv4");

    public static readonly AddressFamilyIpamPool Ipv6 = new("ipv6");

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
