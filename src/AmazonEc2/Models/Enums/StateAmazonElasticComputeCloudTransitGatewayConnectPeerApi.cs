using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the Connect peer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudTransitGatewayConnectPeerApi>))]
public sealed class StateAmazonElasticComputeCloudTransitGatewayConnectPeerApi : OpenStringEnum<StateAmazonElasticComputeCloudTransitGatewayConnectPeerApi>
{
    private StateAmazonElasticComputeCloudTransitGatewayConnectPeerApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudTransitGatewayConnectPeerApi Pending = new("pending");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayConnectPeerApi Available = new("available");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayConnectPeerApi Deleting = new("deleting");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayConnectPeerApi Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
