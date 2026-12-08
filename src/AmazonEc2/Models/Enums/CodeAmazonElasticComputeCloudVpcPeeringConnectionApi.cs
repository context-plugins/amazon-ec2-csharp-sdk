using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the VPC peering connection.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticComputeCloudVpcPeeringConnectionApi>))]
public sealed class CodeAmazonElasticComputeCloudVpcPeeringConnectionApi : OpenStringEnum<CodeAmazonElasticComputeCloudVpcPeeringConnectionApi>
{
    private CodeAmazonElasticComputeCloudVpcPeeringConnectionApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticComputeCloudVpcPeeringConnectionApi InitiatingRequest = new(
        "initiating-request");

    public static readonly CodeAmazonElasticComputeCloudVpcPeeringConnectionApi PendingAcceptance = new(
        "pending-acceptance");

    public static readonly CodeAmazonElasticComputeCloudVpcPeeringConnectionApi Active = new("active");

    public static readonly CodeAmazonElasticComputeCloudVpcPeeringConnectionApi Deleted = new("deleted");

    public static readonly CodeAmazonElasticComputeCloudVpcPeeringConnectionApi Rejected = new("rejected");

    public static readonly CodeAmazonElasticComputeCloudVpcPeeringConnectionApi Failed = new("failed");

    public static readonly CodeAmazonElasticComputeCloudVpcPeeringConnectionApi Expired = new("expired");

    public static readonly CodeAmazonElasticComputeCloudVpcPeeringConnectionApi Provisioning = new("provisioning");

    public static readonly CodeAmazonElasticComputeCloudVpcPeeringConnectionApi Deleting = new("deleting");

    public TResult Match<TResult>(Func<TResult> onInitiatingRequest,
        Func<TResult> onPendingAcceptance,
        Func<TResult> onActive,
        Func<TResult> onDeleted,
        Func<TResult> onRejected,
        Func<TResult> onFailed,
        Func<TResult> onExpired,
        Func<TResult> onProvisioning,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InitiatingRequest => onInitiatingRequest(),
            _ when this == PendingAcceptance => onPendingAcceptance(),
            _ when this == Active => onActive(),
            _ when this == Deleted => onDeleted(),
            _ when this == Rejected => onRejected(),
            _ when this == Failed => onFailed(),
            _ when this == Expired => onExpired(),
            _ when this == Provisioning => onProvisioning(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitiatingRequest,
        Action onPendingAcceptance,
        Action onActive,
        Action onDeleted,
        Action onRejected,
        Action onFailed,
        Action onExpired,
        Action onProvisioning,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == InitiatingRequest) onInitiatingRequest();
        else if (this == PendingAcceptance) onPendingAcceptance();
        else if (this == Active) onActive();
        else if (this == Deleted) onDeleted();
        else if (this == Rejected) onRejected();
        else if (this == Failed) onFailed();
        else if (this == Expired) onExpired();
        else if (this == Provisioning) onProvisioning();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
