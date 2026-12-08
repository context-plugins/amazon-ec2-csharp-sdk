using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the Spot Fleet request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrentSpotFleetRequestState>))]
public sealed class CurrentSpotFleetRequestState : OpenStringEnum<CurrentSpotFleetRequestState>
{
    private CurrentSpotFleetRequestState(string value) : base(value)
    {
    }

    public static readonly CurrentSpotFleetRequestState Submitted = new("submitted");

    public static readonly CurrentSpotFleetRequestState Active = new("active");

    public static readonly CurrentSpotFleetRequestState Cancelled = new("cancelled");

    public static readonly CurrentSpotFleetRequestState Failed = new("failed");

    public static readonly CurrentSpotFleetRequestState CancelledRunning = new("cancelled_running");

    public static readonly CurrentSpotFleetRequestState CancelledTerminating = new("cancelled_terminating");

    public static readonly CurrentSpotFleetRequestState Modifying = new("modifying");

    public TResult Match<TResult>(Func<TResult> onSubmitted,
        Func<TResult> onActive,
        Func<TResult> onCancelled,
        Func<TResult> onFailed,
        Func<TResult> onCancelledRunning,
        Func<TResult> onCancelledTerminating,
        Func<TResult> onModifying,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Submitted => onSubmitted(),
            _ when this == Active => onActive(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Failed => onFailed(),
            _ when this == CancelledRunning => onCancelledRunning(),
            _ when this == CancelledTerminating => onCancelledTerminating(),
            _ when this == Modifying => onModifying(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubmitted,
        Action onActive,
        Action onCancelled,
        Action onFailed,
        Action onCancelledRunning,
        Action onCancelledTerminating,
        Action onModifying,
        Action<string> otherwise)
    {
        if (this == Submitted) onSubmitted();
        else if (this == Active) onActive();
        else if (this == Cancelled) onCancelled();
        else if (this == Failed) onFailed();
        else if (this == CancelledRunning) onCancelledRunning();
        else if (this == CancelledTerminating) onCancelledTerminating();
        else if (this == Modifying) onModifying();
        else otherwise(Value);
    }
}
