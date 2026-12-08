using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of fast snapshot restores.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudFastSnapshotRestoreApi>))]
public sealed class StateAmazonElasticComputeCloudFastSnapshotRestoreApi : OpenStringEnum<StateAmazonElasticComputeCloudFastSnapshotRestoreApi>
{
    private StateAmazonElasticComputeCloudFastSnapshotRestoreApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudFastSnapshotRestoreApi Enabling = new("enabling");

    public static readonly StateAmazonElasticComputeCloudFastSnapshotRestoreApi Optimizing = new("optimizing");

    public static readonly StateAmazonElasticComputeCloudFastSnapshotRestoreApi Enabled = new("enabled");

    public static readonly StateAmazonElasticComputeCloudFastSnapshotRestoreApi Disabling = new("disabling");

    public static readonly StateAmazonElasticComputeCloudFastSnapshotRestoreApi Disabled = new("disabled");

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
