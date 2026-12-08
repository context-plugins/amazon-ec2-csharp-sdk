using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The source type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceType>))]
public sealed class SourceType : OpenStringEnum<SourceType>
{
    private SourceType(string value) : base(value)
    {
    }

    public static readonly SourceType Static = new("static");

    public static readonly SourceType Igmp = new("igmp");

    public TResult Match<TResult>(Func<TResult> onStatic, Func<TResult> onIgmp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Static => onStatic(),
            _ when this == Igmp => onIgmp(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatic, Action onIgmp, Action<string> otherwise)
    {
        if (this == Static) onStatic();
        else if (this == Igmp) onIgmp();
        else otherwise(Value);
    }
}
