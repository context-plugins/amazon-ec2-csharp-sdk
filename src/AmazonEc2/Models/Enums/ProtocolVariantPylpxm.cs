using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The protocol to use for the health check. Valid values: http | https.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolVariantPylpxm>))]
public sealed class ProtocolVariantPylpxm : OpenStringEnum<ProtocolVariantPylpxm>
{
    private ProtocolVariantPylpxm(string value) : base(value)
    {
    }

    public static readonly ProtocolVariantPylpxm Http = new("http");

    public static readonly ProtocolVariantPylpxm Https = new("https");

    public TResult Match<TResult>(Func<TResult> onHttp, Func<TResult> onHttps, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Http => onHttp(),
            _ when this == Https => onHttps(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttp, Action onHttps, Action<string> otherwise)
    {
        if (this == Http) onHttp();
        else if (this == Https) onHttps();
        else otherwise(Value);
    }
}
