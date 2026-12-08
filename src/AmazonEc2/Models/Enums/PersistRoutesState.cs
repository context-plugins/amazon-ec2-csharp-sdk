using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of route persistence for the route server.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PersistRoutesState>))]
public sealed class PersistRoutesState : OpenStringEnum<PersistRoutesState>
{
    private PersistRoutesState(string value) : base(value)
    {
    }

    public static readonly PersistRoutesState Enabling = new("enabling");

    public static readonly PersistRoutesState Enabled = new("enabled");

    public static readonly PersistRoutesState Resetting = new("resetting");

    public static readonly PersistRoutesState Disabling = new("disabling");

    public static readonly PersistRoutesState Disabled = new("disabled");

    public static readonly PersistRoutesState Modifying = new("modifying");

    public TResult Match<TResult>(Func<TResult> onEnabling,
        Func<TResult> onEnabled,
        Func<TResult> onResetting,
        Func<TResult> onDisabling,
        Func<TResult> onDisabled,
        Func<TResult> onModifying,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabling => onEnabling(),
            _ when this == Enabled => onEnabled(),
            _ when this == Resetting => onResetting(),
            _ when this == Disabling => onDisabling(),
            _ when this == Disabled => onDisabled(),
            _ when this == Modifying => onModifying(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabling,
        Action onEnabled,
        Action onResetting,
        Action onDisabling,
        Action onDisabled,
        Action onModifying,
        Action<string> otherwise)
    {
        if (this == Enabling) onEnabling();
        else if (this == Enabled) onEnabled();
        else if (this == Resetting) onResetting();
        else if (this == Disabling) onDisabling();
        else if (this == Disabled) onDisabled();
        else if (this == Modifying) onModifying();
        else otherwise(Value);
    }
}
