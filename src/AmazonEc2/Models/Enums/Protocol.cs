using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The protocol used for the health check.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Protocol>))]
public sealed class Protocol : OpenStringEnum<Protocol>
{
    private Protocol(string value) : base(value)
    {
    }

    public static readonly Protocol Http = new("http");

    public static readonly Protocol Https = new("https");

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
