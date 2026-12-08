using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The member type (for example, static).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MemberType>))]
public sealed class MemberType : OpenStringEnum<MemberType>
{
    private MemberType(string value) : base(value)
    {
    }

    public static readonly MemberType Static = new("static");

    public static readonly MemberType Igmp = new("igmp");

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
