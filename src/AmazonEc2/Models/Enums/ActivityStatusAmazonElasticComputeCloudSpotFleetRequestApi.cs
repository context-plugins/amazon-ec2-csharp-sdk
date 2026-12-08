using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The progress of the Spot Fleet request. If there is an error, the status is error. After all requests are placed, the status is pending_fulfillment. If the size of the fleet is equal to or greater than its target capacity, the status is fulfilled. If the size of the fleet is decreased, the status is pending_termination while Spot Instances are terminating.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActivityStatusAmazonElasticComputeCloudSpotFleetRequestApi>))]
public sealed class ActivityStatusAmazonElasticComputeCloudSpotFleetRequestApi : OpenStringEnum<ActivityStatusAmazonElasticComputeCloudSpotFleetRequestApi>
{
    private ActivityStatusAmazonElasticComputeCloudSpotFleetRequestApi(string value) : base(value)
    {
    }

    public static readonly ActivityStatusAmazonElasticComputeCloudSpotFleetRequestApi Error = new("error");

    public static readonly ActivityStatusAmazonElasticComputeCloudSpotFleetRequestApi PendingFulfillment = new(
        "pending_fulfillment");

    public static readonly ActivityStatusAmazonElasticComputeCloudSpotFleetRequestApi PendingTermination = new(
        "pending_termination");

    public static readonly ActivityStatusAmazonElasticComputeCloudSpotFleetRequestApi Fulfilled = new("fulfilled");

    public TResult Match<TResult>(Func<TResult> onError,
        Func<TResult> onPendingFulfillment,
        Func<TResult> onPendingTermination,
        Func<TResult> onFulfilled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Error => onError(),
            _ when this == PendingFulfillment => onPendingFulfillment(),
            _ when this == PendingTermination => onPendingTermination(),
            _ when this == Fulfilled => onFulfilled(),
            _ => otherwise(Value)
        };

    public void Match(Action onError,
        Action onPendingFulfillment,
        Action onPendingTermination,
        Action onFulfilled,
        Action<string> otherwise)
    {
        if (this == Error) onError();
        else if (this == PendingFulfillment) onPendingFulfillment();
        else if (this == PendingTermination) onPendingTermination();
        else if (this == Fulfilled) onFulfilled();
        else otherwise(Value);
    }
}
