using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether detailed monitoring is enabled. Otherwise, basic monitoring is enabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateMonitoring>))]
public sealed class StateMonitoring : OpenStringEnum<StateMonitoring>
{
    private StateMonitoring(string value) : base(value)
    {
    }

    public static readonly StateMonitoring Disabled = new("disabled");

    public static readonly StateMonitoring Disabling = new("disabling");

    public static readonly StateMonitoring Enabled = new("enabled");

    public static readonly StateMonitoring Pending = new("pending");

    public TResult Match<TResult>(Func<TResult> onDisabled,
        Func<TResult> onDisabling,
        Func<TResult> onEnabled,
        Func<TResult> onPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Disabled => onDisabled(),
            _ when this == Disabling => onDisabling(),
            _ when this == Enabled => onEnabled(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onDisabled,
        Action onDisabling,
        Action onEnabled,
        Action onPending,
        Action<string> otherwise)
    {
        if (this == Disabled) onDisabled();
        else if (this == Disabling) onDisabling();
        else if (this == Enabled) onEnabled();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
