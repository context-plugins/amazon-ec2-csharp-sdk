using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of Windows fast launch for the specified AMI.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateEnableFastLaunchResult>))]
public sealed class StateEnableFastLaunchResult : OpenStringEnum<StateEnableFastLaunchResult>
{
    private StateEnableFastLaunchResult(string value) : base(value)
    {
    }

    public static readonly StateEnableFastLaunchResult Enabling = new("enabling");

    public static readonly StateEnableFastLaunchResult EnablingFailed = new("enabling-failed");

    public static readonly StateEnableFastLaunchResult Enabled = new("enabled");

    public static readonly StateEnableFastLaunchResult EnabledFailed = new("enabled-failed");

    public static readonly StateEnableFastLaunchResult Disabling = new("disabling");

    public static readonly StateEnableFastLaunchResult DisablingFailed = new("disabling-failed");

    public TResult Match<TResult>(Func<TResult> onEnabling,
        Func<TResult> onEnablingFailed,
        Func<TResult> onEnabled,
        Func<TResult> onEnabledFailed,
        Func<TResult> onDisabling,
        Func<TResult> onDisablingFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabling => onEnabling(),
            _ when this == EnablingFailed => onEnablingFailed(),
            _ when this == Enabled => onEnabled(),
            _ when this == EnabledFailed => onEnabledFailed(),
            _ when this == Disabling => onDisabling(),
            _ when this == DisablingFailed => onDisablingFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabling,
        Action onEnablingFailed,
        Action onEnabled,
        Action onEnabledFailed,
        Action onDisabling,
        Action onDisablingFailed,
        Action<string> otherwise)
    {
        if (this == Enabling) onEnabling();
        else if (this == EnablingFailed) onEnablingFailed();
        else if (this == Enabled) onEnabled();
        else if (this == EnabledFailed) onEnabledFailed();
        else if (this == Disabling) onDisabling();
        else if (this == DisablingFailed) onDisablingFailed();
        else otherwise(Value);
    }
}
