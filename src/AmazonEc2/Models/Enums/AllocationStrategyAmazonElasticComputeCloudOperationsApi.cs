using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The strategy that determines how to allocate the target Spot Instance capacity across the Spot Instance pools specified by the Spot Fleet launch configuration. For more information, see Allocation strategies for Spot Instances in the Amazon EC2 User Guide. priceCapacityOptimized (recommended) Spot Fleet identifies the pools with the highest capacity availability for the number of instances that are launching. This means that we will request Spot Instances from the pools that we believe have the lowest chance of interruption in the near term. Spot Fleet then requests Spot Instances from the low
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllocationStrategyAmazonElasticComputeCloudOperationsApi>))]
public sealed class AllocationStrategyAmazonElasticComputeCloudOperationsApi : OpenStringEnum<AllocationStrategyAmazonElasticComputeCloudOperationsApi>
{
    private AllocationStrategyAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly AllocationStrategyAmazonElasticComputeCloudOperationsApi LowestPrice = new("lowestPrice");

    public static readonly AllocationStrategyAmazonElasticComputeCloudOperationsApi Diversified = new("diversified");

    public static readonly AllocationStrategyAmazonElasticComputeCloudOperationsApi CapacityOptimized = new(
        "capacityOptimized");

    public static readonly AllocationStrategyAmazonElasticComputeCloudOperationsApi CapacityOptimizedPrioritized = new(
        "capacityOptimizedPrioritized");

    public static readonly AllocationStrategyAmazonElasticComputeCloudOperationsApi PriceCapacityOptimized = new(
        "priceCapacityOptimized");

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
