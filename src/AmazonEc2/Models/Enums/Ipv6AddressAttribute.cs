using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Public IPv6 addresses are those advertised on the internet from Amazon Web Services. Private IP addresses are not and cannot be advertised on the internet from Amazon Web Services.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Ipv6AddressAttribute>))]
public sealed class Ipv6AddressAttribute : OpenStringEnum<Ipv6AddressAttribute>
{
    private Ipv6AddressAttribute(string value) : base(value)
    {
    }

    public static readonly Ipv6AddressAttribute Public = new("public");

    public static readonly Ipv6AddressAttribute Private = new("private");

    public TResult Match<TResult>(Func<TResult> onPublic, Func<TResult> onPrivate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == Private => onPrivate(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onPrivate, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == Private) onPrivate();
        else otherwise(Value);
    }
}
