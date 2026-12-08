using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether IMDSv2 is required. optional – IMDSv2 is optional, which means that you can use either IMDSv2 or IMDSv1. required – IMDSv2 is required, which means that IMDSv1 is disabled, and you must use IMDSv2.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpTokensAmazonElasticComputeCloudOperationsApi>))]
public sealed class HttpTokensAmazonElasticComputeCloudOperationsApi : OpenStringEnum<HttpTokensAmazonElasticComputeCloudOperationsApi>
{
    private HttpTokensAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly HttpTokensAmazonElasticComputeCloudOperationsApi Optional = new("optional");

    public static readonly HttpTokensAmazonElasticComputeCloudOperationsApi Required = new("required");

    public TResult Match<TResult>(Func<TResult> onOptional,
        Func<TResult> onRequired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Optional => onOptional(),
            _ when this == Required => onRequired(),
            _ => otherwise(Value)
        };

    public void Match(Action onOptional, Action onRequired, Action<string> otherwise)
    {
        if (this == Optional) onOptional();
        else if (this == Required) onRequired();
        else otherwise(Value);
    }
}
