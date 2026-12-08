using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The strategy that determines how to allocate the target Spot Instance capacity across the Spot Instance pools specified by the EC2 Fleet launch configuration. For more information, see Allocation strategies for Spot Instances in the Amazon EC2 User Guide. price-capacity-optimized (recommended) EC2 Fleet identifies the pools with the highest capacity availability for the number of instances that are launching. This means that we will request Spot Instances from the pools that we believe have the lowest chance of interruption in the near term. EC2 Fleet then requests Spot Instances from the lowe
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllocationStrategy>))]
public sealed class AllocationStrategy : OpenStringEnum<AllocationStrategy>
{
    private AllocationStrategy(string value) : base(value)
    {
    }

    public static readonly AllocationStrategy LowestPrice = new("lowest-price");

    public static readonly AllocationStrategy Diversified = new("diversified");

    public static readonly AllocationStrategy CapacityOptimized = new("capacity-optimized");

    public static readonly AllocationStrategy CapacityOptimizedPrioritized = new("capacity-optimized-prioritized");

    public static readonly AllocationStrategy PriceCapacityOptimized = new("price-capacity-optimized");

    public TResult Match<TResult>(Func<TResult> onLowestPrice,
        Func<TResult> onDiversified,
        Func<TResult> onCapacityOptimized,
        Func<TResult> onCapacityOptimizedPrioritized,
        Func<TResult> onPriceCapacityOptimized,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LowestPrice => onLowestPrice(),
            _ when this == Diversified => onDiversified(),
            _ when this == CapacityOptimized => onCapacityOptimized(),
            _ when this == CapacityOptimizedPrioritized => onCapacityOptimizedPrioritized(),
            _ when this == PriceCapacityOptimized => onPriceCapacityOptimized(),
            _ => otherwise(Value)
        };

    public void Match(Action onLowestPrice,
        Action onDiversified,
        Action onCapacityOptimized,
        Action onCapacityOptimizedPrioritized,
        Action onPriceCapacityOptimized,
        Action<string> otherwise)
    {
        if (this == LowestPrice) onLowestPrice();
        else if (this == Diversified) onDiversified();
        else if (this == CapacityOptimized) onCapacityOptimized();
        else if (this == CapacityOptimizedPrioritized) onCapacityOptimizedPrioritized();
        else if (this == PriceCapacityOptimized) onPriceCapacityOptimized();
        else otherwise(Value);
    }
}
