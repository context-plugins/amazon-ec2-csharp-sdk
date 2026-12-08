using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Enables you to reference a security group across VPCs attached to a transit gateway to simplify security group management. This option is set to enable by default. However, at the transit gateway level the default is set to disable. For more information about security group referencing, see Security group referencing in the Amazon Web Services Transit Gateways Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SecurityGroupReferencingSupportCreateTransitGatewayVpcAttachmentRequestOptions>))]
public sealed class SecurityGroupReferencingSupportCreateTransitGatewayVpcAttachmentRequestOptions : OpenStringEnum<SecurityGroupReferencingSupportCreateTransitGatewayVpcAttachmentRequestOptions>
{
    private SecurityGroupReferencingSupportCreateTransitGatewayVpcAttachmentRequestOptions(string value) : base(value)
    {
    }

    public static readonly SecurityGroupReferencingSupportCreateTransitGatewayVpcAttachmentRequestOptions Enable = new(
        "enable");

    public static readonly SecurityGroupReferencingSupportCreateTransitGatewayVpcAttachmentRequestOptions Disable = new(
        "disable");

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
