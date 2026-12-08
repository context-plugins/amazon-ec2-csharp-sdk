using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current status of the allocation request (creating, active, updating).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCreateInterruptibleCapacityReservationAllocationResult>))]
public sealed class StatusCreateInterruptibleCapacityReservationAllocationResult : OpenStringEnum<StatusCreateInterruptibleCapacityReservationAllocationResult>
{
    private StatusCreateInterruptibleCapacityReservationAllocationResult(string value) : base(value)
    {
    }

    public static readonly StatusCreateInterruptibleCapacityReservationAllocationResult Pending = new("pending");

    public static readonly StatusCreateInterruptibleCapacityReservationAllocationResult Active = new("active");

    public static readonly StatusCreateInterruptibleCapacityReservationAllocationResult Updating = new("updating");

    public static readonly StatusCreateInterruptibleCapacityReservationAllocationResult Canceling = new("canceling");

    public static readonly StatusCreateInterruptibleCapacityReservationAllocationResult Canceled = new("canceled");

    public static readonly StatusCreateInterruptibleCapacityReservationAllocationResult Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onActive,
        Func<TResult> onUpdating,
        Func<TResult> onCanceling,
        Func<TResult> onCanceled,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Active => onActive(),
            _ when this == Updating => onUpdating(),
            _ when this == Canceling => onCanceling(),
            _ when this == Canceled => onCanceled(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onActive,
        Action onUpdating,
        Action onCanceling,
        Action onCanceled,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Active) onActive();
        else if (this == Updating) onUpdating();
        else if (this == Canceling) onCanceling();
        else if (this == Canceled) onCanceled();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
