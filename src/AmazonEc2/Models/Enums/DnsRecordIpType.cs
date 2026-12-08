using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The DNS records created for the endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DnsRecordIpType>))]
public sealed class DnsRecordIpType : OpenStringEnum<DnsRecordIpType>
{
    private DnsRecordIpType(string value) : base(value)
    {
    }

    public static readonly DnsRecordIpType Ipv4 = new("ipv4");

    public static readonly DnsRecordIpType Dualstack = new("dualstack");

    public static readonly DnsRecordIpType Ipv6 = new("ipv6");

    public static readonly DnsRecordIpType ServiceDefined = new("service-defined");

    public TResult Match<TResult>(Func<TResult> onIpv4,
        Func<TResult> onDualstack,
        Func<TResult> onIpv6,
        Func<TResult> onServiceDefined,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Dualstack => onDualstack(),
            _ when this == Ipv6 => onIpv6(),
            _ when this == ServiceDefined => onServiceDefined(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4,
        Action onDualstack,
        Action onIpv6,
        Action onServiceDefined,
        Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Dualstack) onDualstack();
        else if (this == Ipv6) onIpv6();
        else if (this == ServiceDefined) onServiceDefined();
        else otherwise(Value);
    }
}
