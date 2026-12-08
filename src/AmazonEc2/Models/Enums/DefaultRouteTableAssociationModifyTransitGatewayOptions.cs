using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enable or disable automatic association with the default association route table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultRouteTableAssociationModifyTransitGatewayOptions>))]
public sealed class DefaultRouteTableAssociationModifyTransitGatewayOptions : OpenStringEnum<DefaultRouteTableAssociationModifyTransitGatewayOptions>
{
    private DefaultRouteTableAssociationModifyTransitGatewayOptions(string value) : base(value)
    {
    }

    public static readonly DefaultRouteTableAssociationModifyTransitGatewayOptions Enable = new("enable");

    public static readonly DefaultRouteTableAssociationModifyTransitGatewayOptions Disable = new("disable");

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
