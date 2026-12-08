using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The order of the launch template overrides to use in fulfilling On-Demand capacity. If you specify lowestPrice, Spot Fleet uses price to determine the order, launching the lowest price first. If you specify prioritized, Spot Fleet uses the priority that you assign to each Spot Fleet launch template override, launching the highest priority first. If you do not specify a value, Spot Fleet defaults to lowestPrice.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OnDemandAllocationStrategy>))]
public sealed class OnDemandAllocationStrategy : OpenStringEnum<OnDemandAllocationStrategy>
{
    private OnDemandAllocationStrategy(string value) : base(value)
    {
    }

    public static readonly OnDemandAllocationStrategy LowestPrice = new("lowestPrice");

    public static readonly OnDemandAllocationStrategy Prioritized = new("prioritized");

    public TResult Match<TResult>(Func<TResult> onLowestPrice,
        Func<TResult> onPrioritized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LowestPrice => onLowestPrice(),
            _ when this == Prioritized => onPrioritized(),
            _ => otherwise(Value)
        };

    public void Match(Action onLowestPrice, Action onPrioritized, Action<string> otherwise)
    {
        if (this == LowestPrice) onLowestPrice();
        else if (this == Prioritized) onPrioritized();
        else otherwise(Value);
    }
}
