using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The verification state of the VPC endpoint service. Consumers of the endpoint service can use the private name only when the state is verified.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudVpcEndpointServiceConfigurationApi>))]
public sealed class StateAmazonElasticComputeCloudVpcEndpointServiceConfigurationApi : OpenStringEnum<StateAmazonElasticComputeCloudVpcEndpointServiceConfigurationApi>
{
    private StateAmazonElasticComputeCloudVpcEndpointServiceConfigurationApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudVpcEndpointServiceConfigurationApi PendingVerification = new(
        "pendingVerification");

    public static readonly StateAmazonElasticComputeCloudVpcEndpointServiceConfigurationApi Verified = new("verified");

    public static readonly StateAmazonElasticComputeCloudVpcEndpointServiceConfigurationApi Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onPendingVerification,
        Func<TResult> onVerified,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingVerification => onPendingVerification(),
            _ when this == Verified => onVerified(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingVerification, Action onVerified, Action onFailed, Action<string> otherwise)
    {
        if (this == PendingVerification) onPendingVerification();
        else if (this == Verified) onVerified();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
