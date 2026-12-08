using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of Verified Access trust provider.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessTrustProviderApi>))]
public sealed class TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessTrustProviderApi : OpenStringEnum<TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessTrustProviderApi>
{
    private TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessTrustProviderApi(string value) : base(value)
    {
    }

    public static readonly TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessTrustProviderApi User = new("user");

    public static readonly TrustProviderTypeAmazonElasticComputeCloudVerifiedAccessTrustProviderApi Device = new(
        "device");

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
