using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether resource attachments automatically propagate routes to the default propagation route table. Enabled by default. If defaultRouteTablePropagation is set to enable, Amazon Web Services Transit Gateway creates the default transit gateway route table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultRouteTablePropagationTransitGatewayOptions>))]
public sealed class DefaultRouteTablePropagationTransitGatewayOptions : OpenStringEnum<DefaultRouteTablePropagationTransitGatewayOptions>
{
    private DefaultRouteTablePropagationTransitGatewayOptions(string value) : base(value)
    {
    }

    public static readonly DefaultRouteTablePropagationTransitGatewayOptions Enable = new("enable");

    public static readonly DefaultRouteTablePropagationTransitGatewayOptions Disable = new("disable");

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
