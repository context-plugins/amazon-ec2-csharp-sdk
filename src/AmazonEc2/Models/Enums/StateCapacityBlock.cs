using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Capacity Block.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateCapacityBlock>))]
public sealed class StateCapacityBlock : OpenStringEnum<StateCapacityBlock>
{
    private StateCapacityBlock(string value) : base(value)
    {
    }

    public static readonly StateCapacityBlock Active = new("active");

    public static readonly StateCapacityBlock Expired = new("expired");

    public static readonly StateCapacityBlock Unavailable = new("unavailable");

    public static readonly StateCapacityBlock Cancelled = new("cancelled");

    public static readonly StateCapacityBlock Failed = new("failed");

    public static readonly StateCapacityBlock Scheduled = new("scheduled");

    public static readonly StateCapacityBlock PaymentPending = new("payment-pending");

    public static readonly StateCapacityBlock PaymentFailed = new("payment-failed");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onExpired,
        Func<TResult> onUnavailable,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<TResult> onScheduled,
        Func<TResult> onPaymentPending,
        Func<TResult> onPaymentFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Expired => onExpired(),
            _ when this == Unavailable => onUnavailable(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ when this == Scheduled => onScheduled(),
            _ when this == PaymentPending => onPaymentPending(),
            _ when this == PaymentFailed => onPaymentFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onExpired,
        Action onUnavailable,
        Action onCancelled,
        Action onFailed,
        Action onScheduled,
        Action onPaymentPending,
        Action onPaymentFailed,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Expired) onExpired();
        else if (this == Unavailable) onUnavailable();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else if (this == Scheduled) onScheduled();
        else if (this == PaymentPending) onPaymentPending();
        else if (this == PaymentFailed) onPaymentFailed();
        else otherwise(Value);
    }
}
