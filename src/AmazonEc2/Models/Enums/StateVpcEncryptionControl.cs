using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the VPC Encryption Control configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateVpcEncryptionControl>))]
public sealed class StateVpcEncryptionControl : OpenStringEnum<StateVpcEncryptionControl>
{
    private StateVpcEncryptionControl(string value) : base(value)
    {
    }

    public static readonly StateVpcEncryptionControl EnforceInProgress = new("enforce-in-progress");

    public static readonly StateVpcEncryptionControl MonitorInProgress = new("monitor-in-progress");

    public static readonly StateVpcEncryptionControl EnforceFailed = new("enforce-failed");

    public static readonly StateVpcEncryptionControl MonitorFailed = new("monitor-failed");

    public static readonly StateVpcEncryptionControl Deleting = new("deleting");

    public static readonly StateVpcEncryptionControl Deleted = new("deleted");

    public static readonly StateVpcEncryptionControl Available = new("available");

    public static readonly StateVpcEncryptionControl Creating = new("creating");

    public static readonly StateVpcEncryptionControl DeleteFailed = new("delete-failed");

    public TResult Match<TResult>(Func<TResult> onEnforceInProgress,
        Func<TResult> onMonitorInProgress,
        Func<TResult> onEnforceFailed,
        Func<TResult> onMonitorFailed,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onAvailable,
        Func<TResult> onCreating,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EnforceInProgress => onEnforceInProgress(),
            _ when this == MonitorInProgress => onMonitorInProgress(),
            _ when this == EnforceFailed => onEnforceFailed(),
            _ when this == MonitorFailed => onMonitorFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Available => onAvailable(),
            _ when this == Creating => onCreating(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnforceInProgress,
        Action onMonitorInProgress,
        Action onEnforceFailed,
        Action onMonitorFailed,
        Action onDeleting,
        Action onDeleted,
        Action onAvailable,
        Action onCreating,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == EnforceInProgress) onEnforceInProgress();
        else if (this == MonitorInProgress) onMonitorInProgress();
        else if (this == EnforceFailed) onEnforceFailed();
        else if (this == MonitorFailed) onMonitorFailed();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Available) onAvailable();
        else if (this == Creating) onCreating();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
