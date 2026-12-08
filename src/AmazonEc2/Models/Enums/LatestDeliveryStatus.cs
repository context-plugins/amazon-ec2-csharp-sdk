using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the most recent export delivery.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LatestDeliveryStatus>))]
public sealed class LatestDeliveryStatus : OpenStringEnum<LatestDeliveryStatus>
{
    private LatestDeliveryStatus(string value) : base(value)
    {
    }

    public static readonly LatestDeliveryStatus Pending = new("pending");

    public static readonly LatestDeliveryStatus InProgress = new("in-progress");

    public static readonly LatestDeliveryStatus Delivered = new("delivered");

    public static readonly LatestDeliveryStatus Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onDelivered,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Delivered => onDelivered(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onDelivered,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Delivered) onDelivered();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
