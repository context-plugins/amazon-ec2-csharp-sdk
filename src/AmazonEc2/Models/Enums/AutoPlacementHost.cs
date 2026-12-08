using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Whether auto-placement is on or off.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutoPlacementHost>))]
public sealed class AutoPlacementHost : OpenStringEnum<AutoPlacementHost>
{
    private AutoPlacementHost(string value) : base(value)
    {
    }

    public static readonly AutoPlacementHost On = new("on");

    public static readonly AutoPlacementHost Off = new("off");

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
