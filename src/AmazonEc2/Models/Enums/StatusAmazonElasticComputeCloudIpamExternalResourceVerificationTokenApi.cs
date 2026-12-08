using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Token status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi>))]
public sealed class StatusAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi : OpenStringEnum<StatusAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi>
{
    private StatusAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi Valid = new("valid");

    public static readonly StatusAmazonElasticComputeCloudIpamExternalResourceVerificationTokenApi Expired = new(
        "expired");

    public TResult Match<TResult>(Func<TResult> onValid, Func<TResult> onExpired, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Valid => onValid(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onValid, Action onExpired, Action<string> otherwise)
    {
        if (this == Valid) onValid();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
