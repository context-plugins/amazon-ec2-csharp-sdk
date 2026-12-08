using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of traffic captured for the flow log.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrafficTypeFlowLog>))]
public sealed class TrafficTypeFlowLog : OpenStringEnum<TrafficTypeFlowLog>
{
    private TrafficTypeFlowLog(string value) : base(value)
    {
    }

    public static readonly TrafficTypeFlowLog Accept = new("ACCEPT");

    public static readonly TrafficTypeFlowLog Reject = new("REJECT");

    public static readonly TrafficTypeFlowLog All = new("ALL");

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
