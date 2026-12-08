using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The capacity market to score.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MarketTypeAmazonElasticComputeCloudOperationsApi>))]
public sealed class MarketTypeAmazonElasticComputeCloudOperationsApi : OpenStringEnum<MarketTypeAmazonElasticComputeCloudOperationsApi>
{
    private MarketTypeAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly MarketTypeAmazonElasticComputeCloudOperationsApi OnDemand = new("on-demand");

    public static readonly MarketTypeAmazonElasticComputeCloudOperationsApi Spot = new("spot");

    public TResult Match<TResult>(Func<TResult> onOnDemand, Func<TResult> onSpot, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OnDemand => onOnDemand(),
            _ when this == Spot => onSpot(),
            _ => otherwise(Value)
        };

    public void Match(Action onOnDemand, Action onSpot, Action<string> otherwise)
    {
        if (this == OnDemand) onOnDemand();
        else if (this == Spot) onSpot();
        else otherwise(Value);
    }
}
