using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateHostReservation>))]
public sealed class StateHostReservation : OpenStringEnum<StateHostReservation>
{
    private StateHostReservation(string value) : base(value)
    {
    }

    public static readonly StateHostReservation Active = new("active");

    public static readonly StateHostReservation Expired = new("expired");

    public static readonly StateHostReservation Cancelled = new("cancelled");

    public static readonly StateHostReservation Scheduled = new("scheduled");

    public static readonly StateHostReservation Pending = new("pending");

    public static readonly StateHostReservation Failed = new("failed");

    public static readonly StateHostReservation Delayed = new("delayed");

    public static readonly StateHostReservation Unsupported = new("unsupported");

    public static readonly StateHostReservation PaymentPending = new("payment-pending");

    public static readonly StateHostReservation PaymentFailed = new("payment-failed");

    public static readonly StateHostReservation Retired = new("retired");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onExpired,
        Func<TResult> onCancelled,
        Func<TResult> onScheduled,
        Func<TResult> onPending,
        Func<TResult> onFailed,
        Func<TResult> onDelayed,
        Func<TResult> onUnsupported,
        Func<TResult> onPaymentPending,
        Func<TResult> onPaymentFailed,
        Func<TResult> onRetired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Expired => onExpired(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Scheduled => onScheduled(),
            _ when this == Pending => onPending(),
            _ when this == Failed => onFailed(),
            _ when this == Delayed => onDelayed(),
            _ when this == Unsupported => onUnsupported(),
            _ when this == PaymentPending => onPaymentPending(),
            _ when this == PaymentFailed => onPaymentFailed(),
            _ when this == Retired => onRetired(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onExpired,
        Action onCancelled,
        Action onScheduled,
        Action onPending,
        Action onFailed,
        Action onDelayed,
        Action onUnsupported,
        Action onPaymentPending,
        Action onPaymentFailed,
        Action onRetired,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Expired) onExpired();
        else if (this == Cancelled) onCancelled();
        else if (this == Scheduled) onScheduled();
        else if (this == Pending) onPending();
        else if (this == Failed) onFailed();
        else if (this == Delayed) onDelayed();
        else if (this == Unsupported) onUnsupported();
        else if (this == PaymentPending) onPaymentPending();
        else if (this == PaymentFailed) onPaymentFailed();
        else if (this == Retired) onRetired();
        else otherwise(Value);
    }
}
