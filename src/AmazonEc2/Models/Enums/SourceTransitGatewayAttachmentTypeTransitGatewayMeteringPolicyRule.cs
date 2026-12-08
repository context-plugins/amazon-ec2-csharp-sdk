using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of the source transit gateway attachment. Note that the tgw-peering resource type has been deprecated. To configure metering policies for Connect, use the transport attachment type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule>))]
public sealed class SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule : OpenStringEnum<SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule>
{
    private SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule(string value) : base(value)
    {
    }

    public static readonly SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule Vpc = new("vpc");

    public static readonly SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule Vpn = new("vpn");

    public static readonly SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule VpnConcentrator = new(
        "vpn-concentrator");

    public static readonly SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule DirectConnectGateway = new(
        "direct-connect-gateway");

    public static readonly SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule Connect = new("connect");

    public static readonly SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule Peering = new("peering");

    public static readonly SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule TgwPeering = new(
        "tgw-peering");

    public static readonly SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule NetworkFunction = new(
        "network-function");

    public static readonly SourceTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule ClientVpn = new(
        "client-vpn");

    public TResult Match<TResult>(Func<TResult> onVpc,
        Func<TResult> onVpn,
        Func<TResult> onVpnConcentrator,
        Func<TResult> onDirectConnectGateway,
        Func<TResult> onConnect,
        Func<TResult> onPeering,
        Func<TResult> onTgwPeering,
        Func<TResult> onNetworkFunction,
        Func<TResult> onClientVpn,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vpc => onVpc(),
            _ when this == Vpn => onVpn(),
            _ when this == VpnConcentrator => onVpnConcentrator(),
            _ when this == DirectConnectGateway => onDirectConnectGateway(),
            _ when this == Connect => onConnect(),
            _ when this == Peering => onPeering(),
            _ when this == TgwPeering => onTgwPeering(),
            _ when this == NetworkFunction => onNetworkFunction(),
            _ when this == ClientVpn => onClientVpn(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpc,
        Action onVpn,
        Action onVpnConcentrator,
        Action onDirectConnectGateway,
        Action onConnect,
        Action onPeering,
        Action onTgwPeering,
        Action onNetworkFunction,
        Action onClientVpn,
        Action<string> otherwise)
    {
        if (this == Vpc) onVpc();
        else if (this == Vpn) onVpn();
        else if (this == VpnConcentrator) onVpnConcentrator();
        else if (this == DirectConnectGateway) onDirectConnectGateway();
        else if (this == Connect) onConnect();
        else if (this == Peering) onPeering();
        else if (this == TgwPeering) onTgwPeering();
        else if (this == NetworkFunction) onNetworkFunction();
        else if (this == ClientVpn) onClientVpn();
        else otherwise(Value);
    }
}
