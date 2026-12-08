using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the conversion task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudInstancesApi>))]
public sealed class StateAmazonElasticComputeCloudInstancesApi : OpenStringEnum<StateAmazonElasticComputeCloudInstancesApi>
{
    private StateAmazonElasticComputeCloudInstancesApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudInstancesApi Active = new("active");

    public static readonly StateAmazonElasticComputeCloudInstancesApi Cancelling = new("cancelling");

    public static readonly StateAmazonElasticComputeCloudInstancesApi Cancelled = new("cancelled");

    public static readonly StateAmazonElasticComputeCloudInstancesApi Completed = new("completed");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onCancelling,
        Func<TResult> onCancelled,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onCancelling,
        Action onCancelled,
        Action onCompleted,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Cancelling) onCancelling();
        else if (this == Cancelled) onCancelled();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
