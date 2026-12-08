using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether running instances should be terminated if you decrease the target capacity of the Spot Fleet request below the current size of the Spot Fleet. Supported only for fleets of type maintain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExcessCapacityTerminationPolicyAmazonElasticComputeCloudOperationsApi>))]
public sealed class ExcessCapacityTerminationPolicyAmazonElasticComputeCloudOperationsApi : OpenStringEnum<ExcessCapacityTerminationPolicyAmazonElasticComputeCloudOperationsApi>
{
    private ExcessCapacityTerminationPolicyAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly ExcessCapacityTerminationPolicyAmazonElasticComputeCloudOperationsApi NoTermination = new(
        "noTermination");

    public static readonly ExcessCapacityTerminationPolicyAmazonElasticComputeCloudOperationsApi Default = new(
        "default");

    public TResult Match<TResult>(Func<TResult> onNoTermination,
        Func<TResult> onDefault,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoTermination => onNoTermination(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoTermination, Action onDefault, Action<string> otherwise)
    {
        if (this == NoTermination) onNoTermination();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
