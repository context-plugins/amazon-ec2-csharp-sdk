using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the route server peer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudRouteServerPeerApi>))]
public sealed class StateAmazonElasticComputeCloudRouteServerPeerApi : OpenStringEnum<StateAmazonElasticComputeCloudRouteServerPeerApi>
{
    private StateAmazonElasticComputeCloudRouteServerPeerApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudRouteServerPeerApi Pending = new("pending");

    public static readonly StateAmazonElasticComputeCloudRouteServerPeerApi Available = new("available");

    public static readonly StateAmazonElasticComputeCloudRouteServerPeerApi Deleting = new("deleting");

    public static readonly StateAmazonElasticComputeCloudRouteServerPeerApi Deleted = new("deleted");

    public static readonly StateAmazonElasticComputeCloudRouteServerPeerApi Failing = new("failing");

    public static readonly StateAmazonElasticComputeCloudRouteServerPeerApi Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<TResult> onFailing,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ when this == Failing => onFailing(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action onFailing,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else if (this == Failing) onFailing();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
