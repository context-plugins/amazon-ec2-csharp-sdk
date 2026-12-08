using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether appliance mode support is enabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplianceModeSupport>))]
public sealed class ApplianceModeSupport : OpenStringEnum<ApplianceModeSupport>
{
    private ApplianceModeSupport(string value) : base(value)
    {
    }

    public static readonly ApplianceModeSupport Enable = new("enable");

    public static readonly ApplianceModeSupport Disable = new("disable");

    public TResult Match<TResult>(Func<TResult> onEnable, Func<TResult> onDisable, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enable => onEnable(),
            _ when this == Disable => onDisable(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnable, Action onDisable, Action<string> otherwise)
    {
        if (this == Enable) onEnable();
        else if (this == Disable) onDisable();
        else otherwise(Value);
    }
}
