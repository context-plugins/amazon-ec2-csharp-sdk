using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current mode of VPC BPA. off: VPC BPA is not enabled and traffic is allowed to and from internet gateways and egress-only internet gateways in this Region. block-bidirectional: Block all traffic to and from internet gateways and egress-only internet gateways in this Region (except for excluded VPCs and subnets). block-ingress: Block all internet traffic to the VPCs in this Region (except for VPCs or subnets which are excluded). Only traffic to and from NAT gateways and egress-only internet gateways is allowed because these gateways only allow outbound connections to be established.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InternetGatewayBlockModeVpcBlockPublicAccessOptions>))]
public sealed class InternetGatewayBlockModeVpcBlockPublicAccessOptions : OpenStringEnum<InternetGatewayBlockModeVpcBlockPublicAccessOptions>
{
    private InternetGatewayBlockModeVpcBlockPublicAccessOptions(string value) : base(value)
    {
    }

    public static readonly InternetGatewayBlockModeVpcBlockPublicAccessOptions Off = new("off");

    public static readonly InternetGatewayBlockModeVpcBlockPublicAccessOptions BlockBidirectional = new(
        "block-bidirectional");

    public static readonly InternetGatewayBlockModeVpcBlockPublicAccessOptions BlockIngress = new("block-ingress");

    public TResult Match<TResult>(Func<TResult> onOff,
        Func<TResult> onBlockBidirectional,
        Func<TResult> onBlockIngress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Off => onOff(),
            _ when this == BlockBidirectional => onBlockBidirectional(),
            _ when this == BlockIngress => onBlockIngress(),
            _ => otherwise(Value)
        };

    public void Match(Action onOff, Action onBlockBidirectional, Action onBlockIngress, Action<string> otherwise)
    {
        if (this == Off) onOff();
        else if (this == BlockBidirectional) onBlockBidirectional();
        else if (this == BlockIngress) onBlockIngress();
        else otherwise(Value);
    }
}
