using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The IP scope used for the health check.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpScope>))]
public sealed class IpScope : OpenStringEnum<IpScope>
{
    private IpScope(string value) : base(value)
    {
    }

    public static readonly IpScope Private = new("private");

    public TResult Match<TResult>(Func<TResult> onPrivate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Private => onPrivate(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrivate, Action<string> otherwise)
    {
        if (this == Private) onPrivate();
        else otherwise(Value);
    }
}
