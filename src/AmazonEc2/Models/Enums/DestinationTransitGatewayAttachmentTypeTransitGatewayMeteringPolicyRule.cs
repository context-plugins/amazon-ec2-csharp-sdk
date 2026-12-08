using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of the destination transit gateway attachment. Note that the tgw-peering resource type has been deprecated. To configure metering policies for Connect, use the transport attachment type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule>))]
public sealed class DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule : OpenStringEnum<DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule>
{
    private DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule(string value) : base(value)
    {
    }

    public static readonly DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule Vpc = new("vpc");

    public static readonly DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule Vpn = new("vpn");

    public static readonly DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule VpnConcentrator = new(
        "vpn-concentrator");

    public static readonly DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule DirectConnectGateway = new(
        "direct-connect-gateway");

    public static readonly DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule Connect = new(
        "connect");

    public static readonly DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule Peering = new(
        "peering");

    public static readonly DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule TgwPeering = new(
        "tgw-peering");

    public static readonly DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule NetworkFunction = new(
        "network-function");

    public static readonly DestinationTransitGatewayAttachmentTypeTransitGatewayMeteringPolicyRule ClientVpn = new(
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
