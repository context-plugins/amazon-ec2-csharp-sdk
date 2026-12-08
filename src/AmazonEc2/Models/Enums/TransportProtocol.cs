using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The transport protocol used by the Client VPN endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransportProtocol>))]
public sealed class TransportProtocol : OpenStringEnum<TransportProtocol>
{
    private TransportProtocol(string value) : base(value)
    {
    }

    public static readonly TransportProtocol Tcp = new("tcp");

    public static readonly TransportProtocol Udp = new("udp");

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
