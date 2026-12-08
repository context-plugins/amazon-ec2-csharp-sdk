using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Reserved Instance purchase.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateReservedInstances>))]
public sealed class StateReservedInstances : OpenStringEnum<StateReservedInstances>
{
    private StateReservedInstances(string value) : base(value)
    {
    }

    public static readonly StateReservedInstances PaymentPending = new("payment-pending");

    public static readonly StateReservedInstances Active = new("active");

    public static readonly StateReservedInstances PaymentFailed = new("payment-failed");

    public static readonly StateReservedInstances Retired = new("retired");

    public static readonly StateReservedInstances Queued = new("queued");

    public static readonly StateReservedInstances QueuedDeleted = new("queued-deleted");

    public TResult Match<TResult>(Func<TResult> onPaymentPending,
        Func<TResult> onActive,
        Func<TResult> onPaymentFailed,
        Func<TResult> onRetired,
        Func<TResult> onQueued,
        Func<TResult> onQueuedDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PaymentPending => onPaymentPending(),
            _ when this == Active => onActive(),
            _ when this == PaymentFailed => onPaymentFailed(),
            _ when this == Retired => onRetired(),
            _ when this == Queued => onQueued(),
            _ when this == QueuedDeleted => onQueuedDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPaymentPending,
        Action onActive,
        Action onPaymentFailed,
        Action onRetired,
        Action onQueued,
        Action onQueuedDeleted,
        Action<string> otherwise)
    {
        if (this == PaymentPending) onPaymentPending();
        else if (this == Active) onActive();
        else if (this == PaymentFailed) onPaymentFailed();
        else if (this == Retired) onRetired();
        else if (this == Queued) onQueued();
        else if (this == QueuedDeleted) onQueuedDeleted();
        else otherwise(Value);
    }
}
