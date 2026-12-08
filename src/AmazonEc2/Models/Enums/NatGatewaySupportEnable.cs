using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether to enable or disable NAT gateway support for the attachment. To enable NAT gateway support, the attachment must have at least one NAT gateway rule. You can't modify the NAT configuration while NAT gateway support is enabling or disabling. If you omit this parameter, the current value doesn't change.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NatGatewaySupportEnable>))]
public sealed class NatGatewaySupportEnable : OpenStringEnum<NatGatewaySupportEnable>
{
    private NatGatewaySupportEnable(string value) : base(value)
    {
    }

    public static readonly NatGatewaySupportEnable Enable = new("enable");

    public static readonly NatGatewaySupportEnable Disable = new("disable");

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
