using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enable or disable Equal Cost Multipath Protocol support.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VpnEcmpSupportModifyTransitGatewayOptions>))]
public sealed class VpnEcmpSupportModifyTransitGatewayOptions : OpenStringEnum<VpnEcmpSupportModifyTransitGatewayOptions>
{
    private VpnEcmpSupportModifyTransitGatewayOptions(string value) : base(value)
    {
    }

    public static readonly VpnEcmpSupportModifyTransitGatewayOptions Enable = new("enable");

    public static readonly VpnEcmpSupportModifyTransitGatewayOptions Disable = new("disable");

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
