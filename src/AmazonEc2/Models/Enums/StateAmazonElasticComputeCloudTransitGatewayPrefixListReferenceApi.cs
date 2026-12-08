using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the prefix list reference.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudTransitGatewayPrefixListReferenceApi>))]
public sealed class StateAmazonElasticComputeCloudTransitGatewayPrefixListReferenceApi : OpenStringEnum<StateAmazonElasticComputeCloudTransitGatewayPrefixListReferenceApi>
{
    private StateAmazonElasticComputeCloudTransitGatewayPrefixListReferenceApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudTransitGatewayPrefixListReferenceApi Pending = new("pending");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayPrefixListReferenceApi Available = new(
        "available");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayPrefixListReferenceApi Modifying = new(
        "modifying");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayPrefixListReferenceApi Deleting = new(
        "deleting");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onModifying,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Modifying => onModifying(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onModifying,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Modifying) onModifying();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
