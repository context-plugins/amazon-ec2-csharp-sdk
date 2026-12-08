using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of events to describe. By default, all events are described.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventType>))]
public sealed class EventType : OpenStringEnum<EventType>
{
    private EventType(string value) : base(value)
    {
    }

    public static readonly EventType InstanceChange = new("instance-change");

    public static readonly EventType FleetChange = new("fleet-change");

    public static readonly EventType ServiceError = new("service-error");

    public TResult Match<TResult>(Func<TResult> onInstanceChange,
        Func<TResult> onFleetChange,
        Func<TResult> onServiceError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstanceChange => onInstanceChange(),
            _ when this == FleetChange => onFleetChange(),
            _ when this == ServiceError => onServiceError(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstanceChange, Action onFleetChange, Action onServiceError, Action<string> otherwise)
    {
        if (this == InstanceChange) onInstanceChange();
        else if (this == FleetChange) onFleetChange();
        else if (this == ServiceError) onServiceError();
        else otherwise(Value);
    }
}
