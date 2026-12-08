using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether the Dedicated Host supports multiple instance types of the same instance family. If the value is on, the Dedicated Host supports multiple instance types in the instance family. If the value is off, the Dedicated Host supports a single instance type only.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AllowsMultipleInstanceTypes>))]
public sealed class AllowsMultipleInstanceTypes : OpenStringEnum<AllowsMultipleInstanceTypes>
{
    private AllowsMultipleInstanceTypes(string value) : base(value)
    {
    }

    public static readonly AllowsMultipleInstanceTypes On = new("on");

    public static readonly AllowsMultipleInstanceTypes Off = new("off");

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
