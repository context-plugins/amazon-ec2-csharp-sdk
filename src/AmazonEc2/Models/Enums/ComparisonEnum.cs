using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The comparison operator to use for the filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonEnum>))]
public sealed class ComparisonEnum : OpenStringEnum<ComparisonEnum>
{
    private ComparisonEnum(string value) : base(value)
    {
    }

    public static readonly ComparisonEnum EqualsMember = new("equals");

    public static readonly ComparisonEnum In = new("in");

    public TResult Match<TResult>(Func<TResult> onEqualsMember, Func<TResult> onIn, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualsMember => onEqualsMember(),
            _ when this == In => onIn(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualsMember, Action onIn, Action<string> otherwise)
    {
        if (this == EqualsMember) onEqualsMember();
        else if (this == In) onIn();
        else otherwise(Value);
    }
}
