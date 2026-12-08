using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enable or disable DNS support.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DnsSupportModifyTransitGatewayOptions>))]
public sealed class DnsSupportModifyTransitGatewayOptions : OpenStringEnum<DnsSupportModifyTransitGatewayOptions>
{
    private DnsSupportModifyTransitGatewayOptions(string value) : base(value)
    {
    }

    public static readonly DnsSupportModifyTransitGatewayOptions Enable = new("enable");

    public static readonly DnsSupportModifyTransitGatewayOptions Disable = new("disable");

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
