using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The Amazon Web Services account ID to which the metered traffic should be attributed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MeteredAccountAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi>))]
public sealed class MeteredAccountAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi : OpenStringEnum<MeteredAccountAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi>
{
    private MeteredAccountAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi(string value) : base(value)
    {
    }

    public static readonly MeteredAccountAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi SourceAttachmentOwner = new(
        "source-attachment-owner");

    public static readonly MeteredAccountAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi DestinationAttachmentOwner = new(
        "destination-attachment-owner");

    public static readonly MeteredAccountAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi TransitGatewayOwner = new(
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
