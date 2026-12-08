using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the requested modification. For a description of each possible value, see the adjustmentStatus field of the CapacityReservation data type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdjustmentStatusModifyCapacityReservationResult>))]
public sealed class AdjustmentStatusModifyCapacityReservationResult : OpenStringEnum<AdjustmentStatusModifyCapacityReservationResult>
{
    private AdjustmentStatusModifyCapacityReservationResult(string value) : base(value)
    {
    }

    public static readonly AdjustmentStatusModifyCapacityReservationResult Requested = new("requested");

    public static readonly AdjustmentStatusModifyCapacityReservationResult Applied = new("applied");

    public static readonly AdjustmentStatusModifyCapacityReservationResult Rejected = new("rejected");

    public TResult Match<TResult>(Func<TResult> onRequested,
        Func<TResult> onApplied,
        Func<TResult> onRejected,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Requested => onRequested(),
            _ when this == Applied => onApplied(),
            _ when this == Rejected => onRejected(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequested, Action onApplied, Action onRejected, Action<string> otherwise)
    {
        if (this == Requested) onRequested();
        else if (this == Applied) onApplied();
        else if (this == Rejected) onRejected();
        else otherwise(Value);
    }
}
