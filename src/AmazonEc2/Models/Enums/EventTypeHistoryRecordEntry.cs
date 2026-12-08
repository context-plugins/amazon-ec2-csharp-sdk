using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The event type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EventTypeHistoryRecordEntry>))]
public sealed class EventTypeHistoryRecordEntry : OpenStringEnum<EventTypeHistoryRecordEntry>
{
    private EventTypeHistoryRecordEntry(string value) : base(value)
    {
    }

    public static readonly EventTypeHistoryRecordEntry InstanceChange = new("instance-change");

    public static readonly EventTypeHistoryRecordEntry FleetChange = new("fleet-change");

    public static readonly EventTypeHistoryRecordEntry ServiceError = new("service-error");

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
