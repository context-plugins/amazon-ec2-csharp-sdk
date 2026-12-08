using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether host recovery is enabled or disabled for the Dedicated Host.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HostRecoveryHost>))]
public sealed class HostRecoveryHost : OpenStringEnum<HostRecoveryHost>
{
    private HostRecoveryHost(string value) : base(value)
    {
    }

    public static readonly HostRecoveryHost On = new("on");

    public static readonly HostRecoveryHost Off = new("off");

    public TResult Match<TResult>(Func<TResult> onOn, Func<TResult> onOff, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == On => onOn(),
            _ when this == Off => onOff(),
            _ => otherwise(Value)
        };

    public void Match(Action onOn, Action onOff, Action<string> otherwise)
    {
        if (this == On) onOn();
        else if (this == Off) onOff();
        else otherwise(Value);
    }
}
