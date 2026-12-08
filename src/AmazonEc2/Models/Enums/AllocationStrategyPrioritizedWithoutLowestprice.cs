using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The strategy that determines the order in which EC2 Fleet launches instances across the reservation types that you specify. The only supported value is prioritized, which launches instances in the priority order that you specify in your launch template overrides. If you don't specify an allocation strategy, instances are launched in a random order.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllocationStrategyPrioritizedWithoutLowestprice>))]
public sealed class AllocationStrategyPrioritizedWithoutLowestprice : OpenStringEnum<AllocationStrategyPrioritizedWithoutLowestprice>
{
    private AllocationStrategyPrioritizedWithoutLowestprice(string value) : base(value)
    {
    }

    public static readonly AllocationStrategyPrioritizedWithoutLowestprice Prioritized = new("prioritized");

    public TResult Match<TResult>(Func<TResult> onPrioritized, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Prioritized => onPrioritized(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrioritized, Action<string> otherwise)
    {
        if (this == Prioritized) onPrioritized();
        else otherwise(Value);
    }
}
