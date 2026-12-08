using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the subnet association.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudTransitGatewayMulticastDomainApi>))]
public sealed class StateAmazonElasticComputeCloudTransitGatewayMulticastDomainApi : OpenStringEnum<StateAmazonElasticComputeCloudTransitGatewayMulticastDomainApi>
{
    private StateAmazonElasticComputeCloudTransitGatewayMulticastDomainApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMulticastDomainApi PendingAcceptance = new(
        "pendingAcceptance");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMulticastDomainApi Associating = new(
        "associating");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMulticastDomainApi Associated = new(
        "associated");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMulticastDomainApi Disassociating = new(
        "disassociating");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMulticastDomainApi Disassociated = new(
        "disassociated");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMulticastDomainApi Rejected = new("rejected");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMulticastDomainApi Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPendingAcceptance,
        Func<TResult> onAssociating,
        Func<TResult> onAssociated,
        Func<TResult> onDisassociating,
        Func<TResult> onDisassociated,
        Func<TResult> onRejected,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingAcceptance => onPendingAcceptance(),
            _ when this == Associating => onAssociating(),
            _ when this == Associated => onAssociated(),
            _ when this == Disassociating => onDisassociating(),
            _ when this == Disassociated => onDisassociated(),
            _ when this == Rejected => onRejected(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingAcceptance,
        Action onAssociating,
        Action onAssociated,
        Action onDisassociating,
        Action onDisassociated,
        Action onRejected,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == PendingAcceptance) onPendingAcceptance();
        else if (this == Associating) onAssociating();
        else if (this == Associated) onAssociated();
        else if (this == Disassociating) onDisassociating();
        else if (this == Disassociated) onDisassociated();
        else if (this == Rejected) onRejected();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
