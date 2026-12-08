using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether resource attachments are automatically associated with the default association route table. Enabled by default. Either defaultRouteTableAssociation or defaultRouteTablePropagation must be set to enable for Amazon Web Services Transit Gateway to create the default transit gateway route table.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultRouteTableAssociationTransitGatewayOptions>))]
public sealed class DefaultRouteTableAssociationTransitGatewayOptions : OpenStringEnum<DefaultRouteTableAssociationTransitGatewayOptions>
{
    private DefaultRouteTableAssociationTransitGatewayOptions(string value) : base(value)
    {
    }

    public static readonly DefaultRouteTableAssociationTransitGatewayOptions Enable = new("enable");

    public static readonly DefaultRouteTableAssociationTransitGatewayOptions Disable = new("disable");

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
