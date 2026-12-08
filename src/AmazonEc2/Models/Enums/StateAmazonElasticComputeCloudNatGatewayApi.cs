using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the NAT gateway. pending: The NAT gateway is being created and is not ready to process traffic. failed: The NAT gateway could not be created. Check the failureCode and failureMessage fields for the reason. available: The NAT gateway is able to process traffic. This status remains until you delete the NAT gateway, and does not indicate the health of the NAT gateway. deleting: The NAT gateway is in the process of being terminated and may still be processing traffic. deleted: The NAT gateway has been terminated and is no longer processing traffic.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudNatGatewayApi>))]
public sealed class StateAmazonElasticComputeCloudNatGatewayApi : OpenStringEnum<StateAmazonElasticComputeCloudNatGatewayApi>
{
    private StateAmazonElasticComputeCloudNatGatewayApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudNatGatewayApi Pending = new("pending");

    public static readonly StateAmazonElasticComputeCloudNatGatewayApi Failed = new("failed");

    public static readonly StateAmazonElasticComputeCloudNatGatewayApi Available = new("available");

    public static readonly StateAmazonElasticComputeCloudNatGatewayApi Deleting = new("deleting");

    public static readonly StateAmazonElasticComputeCloudNatGatewayApi Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onFailed,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Failed => onFailed(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onFailed,
        Action onAvailable,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Failed) onFailed();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
