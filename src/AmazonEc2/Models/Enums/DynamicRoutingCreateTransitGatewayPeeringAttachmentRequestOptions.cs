using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether dynamic routing is enabled or disabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DynamicRoutingCreateTransitGatewayPeeringAttachmentRequestOptions>))]
public sealed class DynamicRoutingCreateTransitGatewayPeeringAttachmentRequestOptions : OpenStringEnum<DynamicRoutingCreateTransitGatewayPeeringAttachmentRequestOptions>
{
    private DynamicRoutingCreateTransitGatewayPeeringAttachmentRequestOptions(string value) : base(value)
    {
    }

    public static readonly DynamicRoutingCreateTransitGatewayPeeringAttachmentRequestOptions Enable = new("enable");

    public static readonly DynamicRoutingCreateTransitGatewayPeeringAttachmentRequestOptions Disable = new("disable");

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
