using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of events to describe. By default, all events are described.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventTypeFleetRequestChange>))]
public sealed class EventTypeFleetRequestChange : OpenStringEnum<EventTypeFleetRequestChange>
{
    private EventTypeFleetRequestChange(string value) : base(value)
    {
    }

    public static readonly EventTypeFleetRequestChange InstanceChange = new("instanceChange");

    public static readonly EventTypeFleetRequestChange FleetRequestChange = new("fleetRequestChange");

    public static readonly EventTypeFleetRequestChange Error = new("error");

    public static readonly EventTypeFleetRequestChange Information = new("information");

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
