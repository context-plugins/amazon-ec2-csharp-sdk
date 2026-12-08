using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of fast snapshot restores for the snapshot.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateDisableFastSnapshotRestoreSuccessItem>))]
public sealed class StateDisableFastSnapshotRestoreSuccessItem : OpenStringEnum<StateDisableFastSnapshotRestoreSuccessItem>
{
    private StateDisableFastSnapshotRestoreSuccessItem(string value) : base(value)
    {
    }

    public static readonly StateDisableFastSnapshotRestoreSuccessItem Enabling = new("enabling");

    public static readonly StateDisableFastSnapshotRestoreSuccessItem Optimizing = new("optimizing");

    public static readonly StateDisableFastSnapshotRestoreSuccessItem Enabled = new("enabled");

    public static readonly StateDisableFastSnapshotRestoreSuccessItem Disabling = new("disabling");

    public static readonly StateDisableFastSnapshotRestoreSuccessItem Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onEnabling,
        Func<TResult> onOptimizing,
        Func<TResult> onEnabled,
        Func<TResult> onDisabling,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabling => onEnabling(),
            _ when this == Optimizing => onOptimizing(),
            _ when this == Enabled => onEnabled(),
            _ when this == Disabling => onDisabling(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabling,
        Action onOptimizing,
        Action onEnabled,
        Action onDisabling,
        Action onDisabled,
        Action<string> otherwise)
    {
        if (this == Enabling) onEnabling();
        else if (this == Optimizing) onOptimizing();
        else if (this == Enabled) onEnabled();
        else if (this == Disabling) onDisabling();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
