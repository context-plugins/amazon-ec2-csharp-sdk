using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current status of the monitored tag key. Valid values are activating, activated, deactivating, and suspended.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCapacityManagerMonitoredTagKey>))]
public sealed class StatusCapacityManagerMonitoredTagKey : OpenStringEnum<StatusCapacityManagerMonitoredTagKey>
{
    private StatusCapacityManagerMonitoredTagKey(string value) : base(value)
    {
    }

    public static readonly StatusCapacityManagerMonitoredTagKey Activating = new("activating");

    public static readonly StatusCapacityManagerMonitoredTagKey Activated = new("activated");

    public static readonly StatusCapacityManagerMonitoredTagKey Deactivating = new("deactivating");

    public static readonly StatusCapacityManagerMonitoredTagKey Suspended = new("suspended");

    public TResult Match<TResult>(Func<TResult> onActivating,
        Func<TResult> onActivated,
        Func<TResult> onDeactivating,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Activating => onActivating(),
            _ when this == Activated => onActivated(),
            _ when this == Deactivating => onDeactivating(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onActivating,
        Action onActivated,
        Action onDeactivating,
        Action onSuspended,
        Action<string> otherwise)
    {
        if (this == Activating) onActivating();
        else if (this == Activated) onActivated();
        else if (this == Deactivating) onDeactivating();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
