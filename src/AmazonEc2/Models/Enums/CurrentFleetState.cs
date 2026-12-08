using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the Capacity Reservation Fleet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrentFleetState>))]
public sealed class CurrentFleetState : OpenStringEnum<CurrentFleetState>
{
    private CurrentFleetState(string value) : base(value)
    {
    }

    public static readonly CurrentFleetState Submitted = new("submitted");

    public static readonly CurrentFleetState Modifying = new("modifying");

    public static readonly CurrentFleetState Active = new("active");

    public static readonly CurrentFleetState PartiallyFulfilled = new("partially_fulfilled");

    public static readonly CurrentFleetState Expiring = new("expiring");

    public static readonly CurrentFleetState Expired = new("expired");

    public static readonly CurrentFleetState Cancelling = new("cancelling");

    public static readonly CurrentFleetState Cancelled = new("cancelled");

    public static readonly CurrentFleetState Failed = new("failed");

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
