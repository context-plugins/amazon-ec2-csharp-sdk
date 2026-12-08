using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of trust provider (user- or device-based).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessInstanceApi>))]
public sealed class TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessInstanceApi : OpenStringEnum<TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessInstanceApi>
{
    private TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessInstanceApi(string value) : base(value)
    {
    }

    public static readonly TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessInstanceApi User = new("user");

    public static readonly TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessInstanceApi Device = new("device");

    public TResult Match<TResult>(Func<TResult> onUser, Func<TResult> onDevice, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ when this == Device => onDevice(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action onDevice, Action<string> otherwise)
    {
        if (this == User) onUser();
        else if (this == Device) onDevice();
        else otherwise(Value);
    }
}
