using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Transit Gateway attachment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudTransitGatewayClientVpnAttachmentApi>))]
public sealed class StateAmazonElasticComputeCloudTransitGatewayClientVpnAttachmentApi : OpenStringEnum<StateAmazonElasticComputeCloudTransitGatewayClientVpnAttachmentApi>
{
    private StateAmazonElasticComputeCloudTransitGatewayClientVpnAttachmentApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudTransitGatewayClientVpnAttachmentApi PendingAcceptance = new(
        "pending-acceptance");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayClientVpnAttachmentApi Pending = new("pending");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayClientVpnAttachmentApi Rejected = new(
        "rejected");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayClientVpnAttachmentApi Available = new(
        "available");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayClientVpnAttachmentApi Deleting = new(
        "deleting");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayClientVpnAttachmentApi Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onPendingAcceptance,
        Func<TResult> onPending,
        Func<TResult> onRejected,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingAcceptance => onPendingAcceptance(),
            _ when this == Pending => onPending(),
            _ when this == Rejected => onRejected(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingAcceptance,
        Action onPending,
        Action onRejected,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == PendingAcceptance) onPendingAcceptance();
        else if (this == Pending) onPending();
        else if (this == Rejected) onRejected();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
