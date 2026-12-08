using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of traffic to monitor (accepted traffic, rejected traffic, or all traffic). This parameter is not supported for transit gateway or Cloud WAN resource types. It is required for the other resource types.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrafficType>))]
public sealed class TrafficType : OpenStringEnum<TrafficType>
{
    private TrafficType(string value) : base(value)
    {
    }

    public static readonly TrafficType Accept = new("ACCEPT");

    public static readonly TrafficType Reject = new("REJECT");

    public static readonly TrafficType All = new("ALL");

    public TResult Match<TResult>(Func<TResult> onAccept,
        Func<TResult> onReject,
        Func<TResult> onAll,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Accept => onAccept(),
            _ when this == Reject => onReject(),
            _ when this == All => onAll(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccept, Action onReject, Action onAll, Action<string> otherwise)
    {
        if (this == Accept) onAccept();
        else if (this == Reject) onReject();
        else if (this == All) onAll();
        else otherwise(Value);
    }
}
