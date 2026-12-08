using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether Equal Cost Multipath Protocol support is enabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VpnEcmpSupportTransitGatewayOptions>))]
public sealed class VpnEcmpSupportTransitGatewayOptions : OpenStringEnum<VpnEcmpSupportTransitGatewayOptions>
{
    private VpnEcmpSupportTransitGatewayOptions(string value) : base(value)
    {
    }

    public static readonly VpnEcmpSupportTransitGatewayOptions Enable = new("enable");

    public static readonly VpnEcmpSupportTransitGatewayOptions Disable = new("disable");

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
