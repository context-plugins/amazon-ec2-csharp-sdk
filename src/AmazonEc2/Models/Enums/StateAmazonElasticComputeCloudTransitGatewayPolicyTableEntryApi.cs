using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the transit gateway policy table entry.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudTransitGatewayPolicyTableEntryApi>))]
public sealed class StateAmazonElasticComputeCloudTransitGatewayPolicyTableEntryApi : OpenStringEnum<StateAmazonElasticComputeCloudTransitGatewayPolicyTableEntryApi>
{
    private StateAmazonElasticComputeCloudTransitGatewayPolicyTableEntryApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudTransitGatewayPolicyTableEntryApi Active = new("active");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayPolicyTableEntryApi Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onDeleted, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDeleted, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
