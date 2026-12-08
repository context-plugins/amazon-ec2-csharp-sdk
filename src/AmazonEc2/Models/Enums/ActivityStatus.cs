using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The progress of the EC2 Fleet. For fleets of type instant, the status is fulfilled after all requests are placed, regardless of whether target capacity is met (this is the only possible status for instant fleets). For fleets of type request or maintain, the status is pending_fulfillment after all requests are placed, fulfilled when the fleet size meets or exceeds target capacity, pending_termination while instances are terminating when fleet size is decreased, and error if there's an error.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActivityStatus>))]
public sealed class ActivityStatus : OpenStringEnum<ActivityStatus>
{
    private ActivityStatus(string value) : base(value)
    {
    }

    public static readonly ActivityStatus Error = new("error");

    public static readonly ActivityStatus PendingFulfillment = new("pending_fulfillment");

    public static readonly ActivityStatus PendingTermination = new("pending_termination");

    public static readonly ActivityStatus Fulfilled = new("fulfilled");

    public TResult Match<TResult>(Func<TResult> onError,
        Func<TResult> onPendingFulfillment,
        Func<TResult> onPendingTermination,
        Func<TResult> onFulfilled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Error => onError(),
            _ when this == PendingFulfillment => onPendingFulfillment(),
            _ when this == PendingTermination => onPendingTermination(),
            _ when this == Fulfilled => onFulfilled(),
            _ => otherwise(Value)
        };

    public void Match(Action onError,
        Action onPendingFulfillment,
        Action onPendingTermination,
        Action onFulfilled,
        Action<string> otherwise)
    {
        if (this == Error) onError();
        else if (this == PendingFulfillment) onPendingFulfillment();
        else if (this == PendingTermination) onPendingTermination();
        else if (this == Fulfilled) onFulfilled();
        else otherwise(Value);
    }
}
