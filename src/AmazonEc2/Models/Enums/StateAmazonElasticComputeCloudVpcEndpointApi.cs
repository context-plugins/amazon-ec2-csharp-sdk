using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudVpcEndpointApi>))]
public sealed class StateAmazonElasticComputeCloudVpcEndpointApi : OpenStringEnum<StateAmazonElasticComputeCloudVpcEndpointApi>
{
    private StateAmazonElasticComputeCloudVpcEndpointApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudVpcEndpointApi PendingAcceptance = new("PendingAcceptance");

    public static readonly StateAmazonElasticComputeCloudVpcEndpointApi Pending = new("Pending");

    public static readonly StateAmazonElasticComputeCloudVpcEndpointApi Available = new("Available");

    public static readonly StateAmazonElasticComputeCloudVpcEndpointApi Deleting = new("Deleting");

    public static readonly StateAmazonElasticComputeCloudVpcEndpointApi Deleted = new("Deleted");

    public static readonly StateAmazonElasticComputeCloudVpcEndpointApi Rejected = new("Rejected");

    public static readonly StateAmazonElasticComputeCloudVpcEndpointApi Failed = new("Failed");

    public static readonly StateAmazonElasticComputeCloudVpcEndpointApi Expired = new("Expired");

    public static readonly StateAmazonElasticComputeCloudVpcEndpointApi Partial = new("Partial");

    public TResult Match<TResult>(Func<TResult> onPendingAcceptance,
        Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onRejected,
        Func<TResult> onFailed,
        Func<TResult> onExpired,
        Func<TResult> onPartial,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingAcceptance => onPendingAcceptance(),
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Rejected => onRejected(),
            _ when this == Failed => onFailed(),
            _ when this == Expired => onExpired(),
            _ when this == Partial => onPartial(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingAcceptance,
        Action onPending,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action onRejected,
        Action onFailed,
        Action onExpired,
        Action onPartial,
        Action<string> otherwise)
    {
        if (this == PendingAcceptance) onPendingAcceptance();
        else if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Rejected) onRejected();
        else if (this == Failed) onFailed();
        else if (this == Expired) onExpired();
        else if (this == Partial) onPartial();
        else otherwise(Value);
    }
}
