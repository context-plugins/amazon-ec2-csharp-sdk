using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the transit gateway metering policy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyApi>))]
public sealed class StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyApi : OpenStringEnum<StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyApi>
{
    private StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyApi Available = new("available");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyApi Deleted = new("deleted");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyApi Pending = new("pending");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyApi Modifying = new("modifying");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyApi Deleting = new("deleting");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onDeleted,
        Func<TResult> onPending,
        Func<TResult> onModifying,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Deleted => onDeleted(),
            _ when this == Pending => onPending(),
            _ when this == Modifying => onModifying(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable,
        Action onDeleted,
        Action onPending,
        Action onModifying,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Deleted) onDeleted();
        else if (this == Pending) onPending();
        else if (this == Modifying) onModifying();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
