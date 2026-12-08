using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The market type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MarketTypeAmazonElasticComputeCloudInstancesApi>))]
public sealed class MarketTypeAmazonElasticComputeCloudInstancesApi : OpenStringEnum<MarketTypeAmazonElasticComputeCloudInstancesApi>
{
    private MarketTypeAmazonElasticComputeCloudInstancesApi(string value) : base(value)
    {
    }

    public static readonly MarketTypeAmazonElasticComputeCloudInstancesApi Spot = new("spot");

    public static readonly MarketTypeAmazonElasticComputeCloudInstancesApi CapacityBlock = new("capacity-block");

    public static readonly MarketTypeAmazonElasticComputeCloudInstancesApi InterruptibleCapacityReservation = new(
        "interruptible-capacity-reservation");

    public static readonly MarketTypeAmazonElasticComputeCloudInstancesApi OnDemand = new("on-demand");

    public TResult Match<TResult>(Func<TResult> onSpot,
        Func<TResult> onCapacityBlock,
        Func<TResult> onInterruptibleCapacityReservation,
        Func<TResult> onOnDemand,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Spot => onSpot(),
            _ when this == CapacityBlock => onCapacityBlock(),
            _ when this == InterruptibleCapacityReservation => onInterruptibleCapacityReservation(),
            _ when this == OnDemand => onOnDemand(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpot,
        Action onCapacityBlock,
        Action onInterruptibleCapacityReservation,
        Action onOnDemand,
        Action<string> otherwise)
    {
        if (this == Spot) onSpot();
        else if (this == CapacityBlock) onCapacityBlock();
        else if (this == InterruptibleCapacityReservation) onInterruptibleCapacityReservation();
        else if (this == OnDemand) onOnDemand();
        else otherwise(Value);
    }
}
