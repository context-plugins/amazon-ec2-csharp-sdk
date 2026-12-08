using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of route propagation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudRouteServerPropagationApi>))]
public sealed class StateAmazonElasticComputeCloudRouteServerPropagationApi : OpenStringEnum<StateAmazonElasticComputeCloudRouteServerPropagationApi>
{
    private StateAmazonElasticComputeCloudRouteServerPropagationApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudRouteServerPropagationApi Pending = new("pending");

    public static readonly StateAmazonElasticComputeCloudRouteServerPropagationApi Available = new("available");

    public static readonly StateAmazonElasticComputeCloudRouteServerPropagationApi Deleting = new("deleting");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending, Action onAvailable, Action onDeleting, Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
