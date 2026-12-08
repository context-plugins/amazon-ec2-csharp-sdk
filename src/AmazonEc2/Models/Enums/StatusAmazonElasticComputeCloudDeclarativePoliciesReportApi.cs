using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current status of the report.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticComputeCloudDeclarativePoliciesReportApi>))]
public sealed class StatusAmazonElasticComputeCloudDeclarativePoliciesReportApi : OpenStringEnum<StatusAmazonElasticComputeCloudDeclarativePoliciesReportApi>
{
    private StatusAmazonElasticComputeCloudDeclarativePoliciesReportApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticComputeCloudDeclarativePoliciesReportApi Running = new("running");

    public static readonly StatusAmazonElasticComputeCloudDeclarativePoliciesReportApi Cancelled = new("cancelled");

    public static readonly StatusAmazonElasticComputeCloudDeclarativePoliciesReportApi Complete = new("complete");

    public static readonly StatusAmazonElasticComputeCloudDeclarativePoliciesReportApi Error = new("error");

    public TResult Match<TResult>(Func<TResult> onRunning,
        Func<TResult> onCancelled,
        Func<TResult> onComplete,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Running => onRunning(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Complete => onComplete(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onRunning, Action onCancelled, Action onComplete, Action onError, Action<string> otherwise)
    {
        if (this == Running) onRunning();
        else if (this == Cancelled) onCancelled();
        else if (this == Complete) onComplete();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
