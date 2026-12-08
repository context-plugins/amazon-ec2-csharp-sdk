using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Spot Instance data feed subscription.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudSpotDatafeedSubscriptionApi>))]
public sealed class StateAmazonElasticComputeCloudSpotDatafeedSubscriptionApi : OpenStringEnum<StateAmazonElasticComputeCloudSpotDatafeedSubscriptionApi>
{
    private StateAmazonElasticComputeCloudSpotDatafeedSubscriptionApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudSpotDatafeedSubscriptionApi Active = new("Active");

    public static readonly StateAmazonElasticComputeCloudSpotDatafeedSubscriptionApi Inactive = new("Inactive");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
