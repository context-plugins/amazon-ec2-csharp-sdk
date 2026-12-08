using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether burstable performance T instance types are included, excluded, or required. For more information, see Burstable performance instances. To include burstable performance instance types, specify included. To require only burstable performance instance types, specify required. To exclude burstable performance instance types, specify excluded. Default: excluded
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BurstablePerformance>))]
public sealed class BurstablePerformance : OpenStringEnum<BurstablePerformance>
{
    private BurstablePerformance(string value) : base(value)
    {
    }

    public static readonly BurstablePerformance Included = new("included");

    public static readonly BurstablePerformance Required = new("required");

    public static readonly BurstablePerformance Excluded = new("excluded");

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
