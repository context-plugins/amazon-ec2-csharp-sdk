using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The transport protocol to be used by the VPN session. Default value: udp
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransportProtocolVariantYsdnvu>))]
public sealed class TransportProtocolVariantYsdnvu : OpenStringEnum<TransportProtocolVariantYsdnvu>
{
    private TransportProtocolVariantYsdnvu(string value) : base(value)
    {
    }

    public static readonly TransportProtocolVariantYsdnvu Tcp = new("tcp");

    public static readonly TransportProtocolVariantYsdnvu Udp = new("udp");

    public TResult Match<TResult>(Func<TResult> onTcp, Func<TResult> onUdp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tcp => onTcp(),
            _ when this == Udp => onUdp(),
            _ => otherwise(Value)
        };

    public void Match(Action onTcp, Action onUdp, Action<string> otherwise)
    {
        if (this == Tcp) onTcp();
        else if (this == Udp) onUdp();
        else otherwise(Value);
    }
}
