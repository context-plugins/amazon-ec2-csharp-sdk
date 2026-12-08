using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enable or disable support for appliance mode. If enabled, a traffic flow between a source and destination uses the same Availability Zone for the VPC attachment for the lifetime of that flow. The default is disable.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ApplianceModeSupportVariantVsasqk>))]
public sealed class ApplianceModeSupportVariantVsasqk : OpenStringEnum<ApplianceModeSupportVariantVsasqk>
{
    private ApplianceModeSupportVariantVsasqk(string value) : base(value)
    {
    }

    public static readonly ApplianceModeSupportVariantVsasqk Enable = new("enable");

    public static readonly ApplianceModeSupportVariantVsasqk Disable = new("disable");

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
