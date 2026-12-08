using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether bare metal instance types must be included, excluded, or required. To include bare metal instance types, specify included. To require only bare metal instance types, specify required. To exclude bare metal instance types, specify excluded. Default: excluded
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BareMetal>))]
public sealed class BareMetal : OpenStringEnum<BareMetal>
{
    private BareMetal(string value) : base(value)
    {
    }

    public static readonly BareMetal Included = new("included");

    public static readonly BareMetal Required = new("required");

    public static readonly BareMetal Excluded = new("excluded");

    public TResult Match<TResult>(Func<TResult> onIncluded,
        Func<TResult> onRequired,
        Func<TResult> onExcluded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Included => onIncluded(),
            _ when this == Required => onRequired(),
            _ when this == Excluded => onExcluded(),
            _ => otherwise(Value)
        };

    public void Match(Action onIncluded, Action onRequired, Action onExcluded, Action<string> otherwise)
    {
        if (this == Included) onIncluded();
        else if (this == Required) onRequired();
        else if (this == Excluded) onExcluded();
        else otherwise(Value);
    }
}
