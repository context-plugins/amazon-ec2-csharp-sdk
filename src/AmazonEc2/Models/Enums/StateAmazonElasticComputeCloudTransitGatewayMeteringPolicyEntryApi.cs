using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the metering policy entry.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi>))]
public sealed class StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi : OpenStringEnum<StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi>
{
    private StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi Available = new(
        "available");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayMeteringPolicyEntryApi Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onDeleted, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
