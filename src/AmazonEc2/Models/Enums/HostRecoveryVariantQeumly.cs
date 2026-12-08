using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether to enable or disable host recovery for the Dedicated Host. For more information, see Host recovery in the Amazon EC2 User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HostRecoveryVariantQeumly>))]
public sealed class HostRecoveryVariantQeumly : OpenStringEnum<HostRecoveryVariantQeumly>
{
    private HostRecoveryVariantQeumly(string value) : base(value)
    {
    }

    public static readonly HostRecoveryVariantQeumly On = new("on");

    public static readonly HostRecoveryVariantQeumly Off = new("off");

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
