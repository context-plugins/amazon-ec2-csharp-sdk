using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the subnet. failed: The underlying infrastructure to support the subnet failed to provision as expected. failed-insufficient-capacity: The underlying infrastructure to support the subnet failed to provision due to a shortage of EC2 instance capacity.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateSubnet>))]
public sealed class StateSubnet : OpenStringEnum<StateSubnet>
{
    private StateSubnet(string value) : base(value)
    {
    }

    public static readonly StateSubnet Pending = new("pending");

    public static readonly StateSubnet Available = new("available");

    public static readonly StateSubnet Unavailable = new("unavailable");

    public static readonly StateSubnet Failed = new("failed");

    public static readonly StateSubnet FailedInsufficientCapacity = new("failed-insufficient-capacity");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onUnavailable,
        Func<TResult> onFailed,
        Func<TResult> onFailedInsufficientCapacity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Unavailable => onUnavailable(),
            _ when this == Failed => onFailed(),
            _ when this == FailedInsufficientCapacity => onFailedInsufficientCapacity(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onUnavailable,
        Action onFailed,
        Action onFailedInsufficientCapacity,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Unavailable) onUnavailable();
        else if (this == Failed) onFailed();
        else if (this == FailedInsufficientCapacity) onFailedInsufficientCapacity();
        else otherwise(Value);
    }
}
