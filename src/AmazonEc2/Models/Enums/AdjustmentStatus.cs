using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the most recent modification to the Capacity Reservation. A Capacity Reservation can have one of the following adjustment statuses: requested - The modification was requested and is being processed. applied - The modification was applied to the Capacity Reservation. rejected - The modification was not applied and the Capacity Reservation keeps its existing configuration. This field is not returned if the Capacity Reservation has never been modified.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdjustmentStatus>))]
public sealed class AdjustmentStatus : OpenStringEnum<AdjustmentStatus>
{
    private AdjustmentStatus(string value) : base(value)
    {
    }

    public static readonly AdjustmentStatus Requested = new("requested");

    public static readonly AdjustmentStatus Applied = new("applied");

    public static readonly AdjustmentStatus Rejected = new("rejected");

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
