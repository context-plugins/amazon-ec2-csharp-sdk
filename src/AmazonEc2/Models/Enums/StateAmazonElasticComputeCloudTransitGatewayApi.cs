using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the transit gateway.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudTransitGatewayApi>))]
public sealed class StateAmazonElasticComputeCloudTransitGatewayApi : OpenStringEnum<StateAmazonElasticComputeCloudTransitGatewayApi>
{
    private StateAmazonElasticComputeCloudTransitGatewayApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudTransitGatewayApi Pending = new("pending");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayApi Available = new("available");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayApi Modifying = new("modifying");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayApi Deleting = new("deleting");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayApi Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onModifying,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Modifying => onModifying(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onModifying,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Modifying) onModifying();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
