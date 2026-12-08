using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Amazon Web Services account ID to which the metered traffic is attributed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MeteredAccountTransitGatewayMeteringPolicyEntry>))]
public sealed class MeteredAccountTransitGatewayMeteringPolicyEntry : OpenStringEnum<MeteredAccountTransitGatewayMeteringPolicyEntry>
{
    private MeteredAccountTransitGatewayMeteringPolicyEntry(string value) : base(value)
    {
    }

    public static readonly MeteredAccountTransitGatewayMeteringPolicyEntry SourceAttachmentOwner = new(
        "source-attachment-owner");

    public static readonly MeteredAccountTransitGatewayMeteringPolicyEntry DestinationAttachmentOwner = new(
        "destination-attachment-owner");

    public static readonly MeteredAccountTransitGatewayMeteringPolicyEntry TransitGatewayOwner = new(
        "transit-gateway-owner");

    public TResult Match<TResult>(Func<TResult> onSourceAttachmentOwner,
        Func<TResult> onDestinationAttachmentOwner,
        Func<TResult> onTransitGatewayOwner,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SourceAttachmentOwner => onSourceAttachmentOwner(),
            _ when this == DestinationAttachmentOwner => onDestinationAttachmentOwner(),
            _ when this == TransitGatewayOwner => onTransitGatewayOwner(),
            _ => otherwise(Value)
        };

    public void Match(Action onSourceAttachmentOwner,
        Action onDestinationAttachmentOwner,
        Action onTransitGatewayOwner,
        Action<string> otherwise)
    {
        if (this == SourceAttachmentOwner) onSourceAttachmentOwner();
        else if (this == DestinationAttachmentOwner) onDestinationAttachmentOwner();
        else if (this == TransitGatewayOwner) onTransitGatewayOwner();
        else otherwise(Value);
    }
}
