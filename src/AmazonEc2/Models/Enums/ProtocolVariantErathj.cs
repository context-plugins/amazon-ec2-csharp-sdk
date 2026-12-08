using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The IP protocol.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolVariantErathj>))]
public sealed class ProtocolVariantErathj : OpenStringEnum<ProtocolVariantErathj>
{
    private ProtocolVariantErathj(string value) : base(value)
    {
    }

    public static readonly ProtocolVariantErathj Http = new("http");

    public static readonly ProtocolVariantErathj Https = new("https");

    public static readonly ProtocolVariantErathj Tcp = new("tcp");

    public TResult Match<TResult>(Func<TResult> onHttp,
        Func<TResult> onHttps,
        Func<TResult> onTcp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Http => onHttp(),
            _ when this == Https => onHttps(),
            _ when this == Tcp => onTcp(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttp, Action onHttps, Action onTcp, Action<string> otherwise)
    {
        if (this == Http) onHttp();
        else if (this == Https) onHttps();
        else if (this == Tcp) onTcp();
        else otherwise(Value);
    }
}
