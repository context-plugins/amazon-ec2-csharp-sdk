using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The operation to perform when evaluating this condition. Valid values include equals, not-equals, contains, and not-contains.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperationAmazonElasticComputeCloudOperationsApi>))]
public sealed class OperationAmazonElasticComputeCloudOperationsApi : OpenStringEnum<OperationAmazonElasticComputeCloudOperationsApi>
{
    private OperationAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly OperationAmazonElasticComputeCloudOperationsApi EqualsMember = new("equals");

    public static readonly OperationAmazonElasticComputeCloudOperationsApi NotEquals = new("not-equals");

    public static readonly OperationAmazonElasticComputeCloudOperationsApi SubnetOf = new("subnet-of");

    public TResult Match<TResult>(Func<TResult> onEqualsMember,
        Func<TResult> onNotEquals,
        Func<TResult> onSubnetOf,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualsMember => onEqualsMember(),
            _ when this == NotEquals => onNotEquals(),
            _ when this == SubnetOf => onSubnetOf(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualsMember, Action onNotEquals, Action onSubnetOf, Action<string> otherwise)
    {
        if (this == EqualsMember) onEqualsMember();
        else if (this == NotEquals) onNotEquals();
        else if (this == SubnetOf) onSubnetOf();
        else otherwise(Value);
    }
}
