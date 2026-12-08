using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The event type. error - An error with the Spot Fleet request. fleetRequestChange - A change in the status or configuration of the Spot Fleet request. instanceChange - An instance was launched or terminated. Information - An informational event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventTypeHistoryRecord>))]
public sealed class EventTypeHistoryRecord : OpenStringEnum<EventTypeHistoryRecord>
{
    private EventTypeHistoryRecord(string value) : base(value)
    {
    }

    public static readonly EventTypeHistoryRecord InstanceChange = new("instanceChange");

    public static readonly EventTypeHistoryRecord FleetRequestChange = new("fleetRequestChange");

    public static readonly EventTypeHistoryRecord Error = new("error");

    public static readonly EventTypeHistoryRecord Information = new("information");

    public TResult Match<TResult>(Func<TResult> onInstanceChange,
        Func<TResult> onFleetRequestChange,
        Func<TResult> onError,
        Func<TResult> onInformation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstanceChange => onInstanceChange(),
            _ when this == FleetRequestChange => onFleetRequestChange(),
            _ when this == Error => onError(),
            _ when this == Information => onInformation(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstanceChange,
        Action onFleetRequestChange,
        Action onError,
        Action onInformation,
        Action<string> otherwise)
    {
        if (this == InstanceChange) onInstanceChange();
        else if (this == FleetRequestChange) onFleetRequestChange();
        else if (this == Error) onError();
        else if (this == Information) onInformation();
        else otherwise(Value);
    }
}
