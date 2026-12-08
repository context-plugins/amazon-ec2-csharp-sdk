using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specifies whether IPv6 support is enabled for the attachment. When enabled, the transit gateway network interface receives an IPv6 address. When you enable route propagation, IPv6 VPC CIDRs propagate to the transit gateway route tables. When disabled, the network interface does not receive an IPv6 address, and IPv6 routes do not propagate. The setting does not filter IPv6 traffic.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Ipv6SupportModifyTransitGatewayVpcAttachmentRequestOptions>))]
public sealed class Ipv6SupportModifyTransitGatewayVpcAttachmentRequestOptions : OpenStringEnum<Ipv6SupportModifyTransitGatewayVpcAttachmentRequestOptions>
{
    private Ipv6SupportModifyTransitGatewayVpcAttachmentRequestOptions(string value) : base(value)
    {
    }

    public static readonly Ipv6SupportModifyTransitGatewayVpcAttachmentRequestOptions Enable = new("enable");

    public static readonly Ipv6SupportModifyTransitGatewayVpcAttachmentRequestOptions Disable = new("disable");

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
