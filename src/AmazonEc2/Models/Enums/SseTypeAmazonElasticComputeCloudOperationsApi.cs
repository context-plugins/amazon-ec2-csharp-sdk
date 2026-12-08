using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// This parameter is not returned by CreateVolume. Reserved for future use.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SseTypeAmazonElasticComputeCloudOperationsApi>))]
public sealed class SseTypeAmazonElasticComputeCloudOperationsApi : OpenStringEnum<SseTypeAmazonElasticComputeCloudOperationsApi>
{
    private SseTypeAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly SseTypeAmazonElasticComputeCloudOperationsApi SseEbs = new("sse-ebs");

    public static readonly SseTypeAmazonElasticComputeCloudOperationsApi SseKms = new("sse-kms");

    public static readonly SseTypeAmazonElasticComputeCloudOperationsApi None = new("none");

    public TResult Match<TResult>(Func<TResult> onSseEbs,
        Func<TResult> onSseKms,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SseEbs => onSseEbs(),
            _ when this == SseKms => onSseKms(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onSseEbs, Action onSseKms, Action onNone, Action<string> otherwise)
    {
        if (this == SseEbs) onSseEbs();
        else if (this == SseKms) onSseKms();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
