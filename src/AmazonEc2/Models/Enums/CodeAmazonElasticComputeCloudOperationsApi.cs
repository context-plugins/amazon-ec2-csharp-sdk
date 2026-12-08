using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the authorization rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CodeAmazonElasticComputeCloudOperationsApi>))]
public sealed class CodeAmazonElasticComputeCloudOperationsApi : OpenStringEnum<CodeAmazonElasticComputeCloudOperationsApi>
{
    private CodeAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly CodeAmazonElasticComputeCloudOperationsApi Authorizing = new("authorizing");

    public static readonly CodeAmazonElasticComputeCloudOperationsApi Active = new("active");

    public static readonly CodeAmazonElasticComputeCloudOperationsApi Failed = new("failed");

    public static readonly CodeAmazonElasticComputeCloudOperationsApi Revoking = new("revoking");

    public TResult Match<TResult>(Func<TResult> onAuthorizing,
        Func<TResult> onActive,
        Func<TResult> onFailed,
        Func<TResult> onRevoking,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Authorizing => onAuthorizing(),
            _ when this == Active => onActive(),
            _ when this == Failed => onFailed(),
            _ when this == Revoking => onRevoking(),
            _ => otherwise(Value)
        };

    public void Match(Action onAuthorizing,
        Action onActive,
        Action onFailed,
        Action onRevoking,
        Action<string> otherwise)
    {
        if (this == Authorizing) onAuthorizing();
        else if (this == Active) onActive();
        else if (this == Failed) onFailed();
        else if (this == Revoking) onRevoking();
        else otherwise(Value);
    }
}
