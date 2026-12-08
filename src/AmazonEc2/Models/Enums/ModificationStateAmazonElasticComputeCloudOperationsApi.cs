using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current modification state.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ModificationStateAmazonElasticComputeCloudOperationsApi>))]
public sealed class ModificationStateAmazonElasticComputeCloudOperationsApi : OpenStringEnum<ModificationStateAmazonElasticComputeCloudOperationsApi>
{
    private ModificationStateAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly ModificationStateAmazonElasticComputeCloudOperationsApi Modifying = new("modifying");

    public static readonly ModificationStateAmazonElasticComputeCloudOperationsApi Optimizing = new("optimizing");

    public static readonly ModificationStateAmazonElasticComputeCloudOperationsApi Completed = new("completed");

    public static readonly ModificationStateAmazonElasticComputeCloudOperationsApi Failed = new("failed");

    public TResult Match<TResult>(Func<TResult> onModifying,
        Func<TResult> onOptimizing,
        Func<TResult> onCompleted,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Modifying => onModifying(),
            _ when this == Optimizing => onOptimizing(),
            _ when this == Completed => onCompleted(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onModifying,
        Action onOptimizing,
        Action onCompleted,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Modifying) onModifying();
        else if (this == Optimizing) onOptimizing();
        else if (this == Completed) onCompleted();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
