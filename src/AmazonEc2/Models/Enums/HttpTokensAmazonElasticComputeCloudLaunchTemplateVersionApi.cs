using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether IMDSv2 is required. optional - IMDSv2 is optional. You can choose whether to send a session token in your instance metadata retrieval requests. If you retrieve IAM role credentials without a session token, you receive the IMDSv1 role credentials. If you retrieve IAM role credentials using a valid session token, you receive the IMDSv2 role credentials. required - IMDSv2 is required. You must send a session token in your instance metadata retrieval requests. With this option, retrieving the IAM role credentials always returns IMDSv2 credentials; IMDSv1 credentials are not avail
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HttpTokensAmazonElasticComputeCloudLaunchTemplateVersionApi>))]
public sealed class HttpTokensAmazonElasticComputeCloudLaunchTemplateVersionApi : OpenStringEnum<HttpTokensAmazonElasticComputeCloudLaunchTemplateVersionApi>
{
    private HttpTokensAmazonElasticComputeCloudLaunchTemplateVersionApi(string value) : base(value)
    {
    }

    public static readonly HttpTokensAmazonElasticComputeCloudLaunchTemplateVersionApi Optional = new("optional");

    public static readonly HttpTokensAmazonElasticComputeCloudLaunchTemplateVersionApi Required = new("required");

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
