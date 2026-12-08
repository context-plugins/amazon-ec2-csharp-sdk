using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the Capacity Reservation Fleet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateCreateCapacityReservationFleetResult>))]
public sealed class StateCreateCapacityReservationFleetResult : OpenStringEnum<StateCreateCapacityReservationFleetResult>
{
    private StateCreateCapacityReservationFleetResult(string value) : base(value)
    {
    }

    public static readonly StateCreateCapacityReservationFleetResult Submitted = new("submitted");

    public static readonly StateCreateCapacityReservationFleetResult Modifying = new("modifying");

    public static readonly StateCreateCapacityReservationFleetResult Active = new("active");

    public static readonly StateCreateCapacityReservationFleetResult PartiallyFulfilled = new("partially_fulfilled");

    public static readonly StateCreateCapacityReservationFleetResult Expiring = new("expiring");

    public static readonly StateCreateCapacityReservationFleetResult Expired = new("expired");

    public static readonly StateCreateCapacityReservationFleetResult Cancelling = new("cancelling");

    public static readonly StateCreateCapacityReservationFleetResult Cancelled = new("cancelled");

    public static readonly StateCreateCapacityReservationFleetResult Failed = new("failed");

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
