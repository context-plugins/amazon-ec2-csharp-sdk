using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the route server endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudRouteServerEndpointApi>))]
public sealed class StateAmazonElasticComputeCloudRouteServerEndpointApi : OpenStringEnum<StateAmazonElasticComputeCloudRouteServerEndpointApi>
{
    private StateAmazonElasticComputeCloudRouteServerEndpointApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudRouteServerEndpointApi Pending = new("pending");

    public static readonly StateAmazonElasticComputeCloudRouteServerEndpointApi Available = new("available");

    public static readonly StateAmazonElasticComputeCloudRouteServerEndpointApi Deleting = new("deleting");

    public static readonly StateAmazonElasticComputeCloudRouteServerEndpointApi Deleted = new("deleted");

    public static readonly StateAmazonElasticComputeCloudRouteServerEndpointApi Failing = new("failing");

    public static readonly StateAmazonElasticComputeCloudRouteServerEndpointApi Failed = new("failed");

    public static readonly StateAmazonElasticComputeCloudRouteServerEndpointApi DeleteFailed = new("delete-failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onFailing,
        Func<TResult> onFailed,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failing => onFailing(),
            _ when this == Failed => onFailed(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action onFailing,
        Action onFailed,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Failing) onFailing();
        else if (this == Failed) onFailed();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
