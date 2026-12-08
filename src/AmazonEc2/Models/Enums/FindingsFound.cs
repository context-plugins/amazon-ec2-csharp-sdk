using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether there are findings.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FindingsFound>))]
public sealed class FindingsFound : OpenStringEnum<FindingsFound>
{
    private FindingsFound(string value) : base(value)
    {
    }

    public static readonly FindingsFound True = new("true");

    public static readonly FindingsFound False = new("false");

    public static readonly FindingsFound Unknown = new("unknown");

    public TResult Match<TResult>(Func<TResult> onTrue,
        Func<TResult> onFalse,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == True => onTrue(),
            _ when this == False => onFalse(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onTrue, Action onFalse, Action onUnknown, Action<string> otherwise)
    {
        if (this == True) onTrue();
        else if (this == False) onFalse();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
