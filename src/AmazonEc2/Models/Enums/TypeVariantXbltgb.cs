using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Spot Instance request type. Default: one-time
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeVariantXbltgb>))]
public sealed class TypeVariantXbltgb : OpenStringEnum<TypeVariantXbltgb>
{
    private TypeVariantXbltgb(string value) : base(value)
    {
    }

    public static readonly TypeVariantXbltgb OneTime = new("one-time");

    public static readonly TypeVariantXbltgb Persistent = new("persistent");

    public TResult Match<TResult>(Func<TResult> onOneTime,
        Func<TResult> onPersistent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneTime => onOneTime(),
            _ when this == Persistent => onPersistent(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneTime, Action onPersistent, Action<string> otherwise)
    {
        if (this == OneTime) onOneTime();
        else if (this == Persistent) onPersistent();
        else otherwise(Value);
    }
}
