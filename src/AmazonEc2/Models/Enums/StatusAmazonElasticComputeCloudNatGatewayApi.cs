using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The address status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticComputeCloudNatGatewayApi>))]
public sealed class StatusAmazonElasticComputeCloudNatGatewayApi : OpenStringEnum<StatusAmazonElasticComputeCloudNatGatewayApi>
{
    private StatusAmazonElasticComputeCloudNatGatewayApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticComputeCloudNatGatewayApi Assigning = new("assigning");

    public static readonly StatusAmazonElasticComputeCloudNatGatewayApi Unassigning = new("unassigning");

    public static readonly StatusAmazonElasticComputeCloudNatGatewayApi Associating = new("associating");

    public static readonly StatusAmazonElasticComputeCloudNatGatewayApi Disassociating = new("disassociating");

    public static readonly StatusAmazonElasticComputeCloudNatGatewayApi Succeeded = new("succeeded");

    public static readonly StatusAmazonElasticComputeCloudNatGatewayApi Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onAssigning,
        Func<TResult> onUnassigning,
        Func<TResult> onAssociating,
        Func<TResult> onDisassociating,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Assigning => onAssigning(),
            _ when this == Unassigning => onUnassigning(),
            _ when this == Associating => onAssociating(),
            _ when this == Disassociating => onDisassociating(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onAssigning,
        Action onUnassigning,
        Action onAssociating,
        Action onDisassociating,
        Action onSucceeded,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Assigning) onAssigning();
        else if (this == Unassigning) onUnassigning();
        else if (this == Associating) onAssociating();
        else if (this == Disassociating) onDisassociating();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
