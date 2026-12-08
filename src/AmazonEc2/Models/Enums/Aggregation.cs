using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The aggregation setting for the application status check. When set to included, the result of this check contributes to the instance-level application status. When set to excluded, the check runs independently and does not affect the instance-level status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Aggregation>))]
public sealed class Aggregation : OpenStringEnum<Aggregation>
{
    private Aggregation(string value) : base(value)
    {
    }

    public static readonly Aggregation Included = new("included");

    public static readonly Aggregation Excluded = new("excluded");

    public TResult Match<TResult>(Func<TResult> onIncluded,
        Func<TResult> onExcluded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Included => onIncluded(),
            _ when this == Excluded => onExcluded(),
            _ => otherwise(Value)
        };

    public void Match(Action onIncluded, Action onExcluded, Action<string> otherwise)
    {
        if (this == Included) onIncluded();
        else if (this == Excluded) onExcluded();
        else otherwise(Value);
    }
}
