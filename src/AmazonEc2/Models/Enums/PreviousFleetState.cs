using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The previous state of the Capacity Reservation Fleet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PreviousFleetState>))]
public sealed class PreviousFleetState : OpenStringEnum<PreviousFleetState>
{
    private PreviousFleetState(string value) : base(value)
    {
    }

    public static readonly PreviousFleetState Submitted = new("submitted");

    public static readonly PreviousFleetState Modifying = new("modifying");

    public static readonly PreviousFleetState Active = new("active");

    public static readonly PreviousFleetState PartiallyFulfilled = new("partially_fulfilled");

    public static readonly PreviousFleetState Expiring = new("expiring");

    public static readonly PreviousFleetState Expired = new("expired");

    public static readonly PreviousFleetState Cancelling = new("cancelling");

    public static readonly PreviousFleetState Cancelled = new("cancelled");

    public static readonly PreviousFleetState Failed = new("failed");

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
