using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Capacity Reservation Fleet. Possible states include: submitted - The Capacity Reservation Fleet request has been submitted and Amazon Elastic Compute Cloud is preparing to create the Capacity Reservations. modifying - The Capacity Reservation Fleet is being modified. The Fleet remains in this state until the modification is complete. active - The Capacity Reservation Fleet has fulfilled its total target capacity and it is attempting to maintain this capacity. The Fleet remains in this state until it is modified or deleted. partially_fulfilled - The Capacity Reservation Fleet h
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudCapacityReservationFleetApi>))]
public sealed class StateAmazonElasticComputeCloudCapacityReservationFleetApi : OpenStringEnum<StateAmazonElasticComputeCloudCapacityReservationFleetApi>
{
    private StateAmazonElasticComputeCloudCapacityReservationFleetApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudCapacityReservationFleetApi Submitted = new("submitted");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationFleetApi Modifying = new("modifying");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationFleetApi Active = new("active");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationFleetApi PartiallyFulfilled = new(
        "partially_fulfilled");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationFleetApi Expiring = new("expiring");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationFleetApi Expired = new("expired");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationFleetApi Cancelling = new("cancelling");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationFleetApi Cancelled = new("cancelled");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationFleetApi Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onModifying,
        Func<TResult> onActive,
        Func<TResult> onPartiallyFulfilled,
        Func<TResult> onExpiring,
        Func<TResult> onExpired,
        Func<TResult> onCancelling,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Modifying => onModifying(),
            _ when this == Active => onActive(),
            _ when this == PartiallyFulfilled => onPartiallyFulfilled(),
            _ when this == Expiring => onExpiring(),
            _ when this == Expired => onExpired(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onModifying,
        Action onActive,
        Action onPartiallyFulfilled,
        Action onExpiring,
        Action onExpired,
        Action onCancelling,
        Action onCancelled,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Modifying) onModifying();
        else if (this == Active) onActive();
        else if (this == PartiallyFulfilled) onPartiallyFulfilled();
        else if (this == Expiring) onExpiring();
        else if (this == Expired) onExpired();
        else if (this == Cancelling) onCancelling();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
