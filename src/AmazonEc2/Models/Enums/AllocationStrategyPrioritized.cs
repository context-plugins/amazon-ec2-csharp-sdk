using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The strategy that determines the order of the launch template overrides to use in fulfilling On-Demand capacity. lowest-price - EC2 Fleet uses price to determine the order, launching the lowest price first. prioritized - EC2 Fleet uses the priority that you assigned to each launch template override, launching the highest priority first. Default: lowest-price
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllocationStrategyPrioritized>))]
public sealed class AllocationStrategyPrioritized : OpenStringEnum<AllocationStrategyPrioritized>
{
    private AllocationStrategyPrioritized(string value) : base(value)
    {
    }

    public static readonly AllocationStrategyPrioritized LowestPrice = new("lowest-price");

    public static readonly AllocationStrategyPrioritized Prioritized = new("prioritized");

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
