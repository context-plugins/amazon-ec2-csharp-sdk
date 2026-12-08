using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The IP scope to use for the health check. Valid value: private.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpScopeVariantVbewfq>))]
public sealed class IpScopeVariantVbewfq : OpenStringEnum<IpScopeVariantVbewfq>
{
    private IpScopeVariantVbewfq(string value) : base(value)
    {
    }

    public static readonly IpScopeVariantVbewfq Private = new("private");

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
