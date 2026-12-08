using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The instance operating system.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlatformAmazonElasticComputeCloudInstancesApi>))]
public sealed class PlatformAmazonElasticComputeCloudInstancesApi : OpenStringEnum<PlatformAmazonElasticComputeCloudInstancesApi>
{
    private PlatformAmazonElasticComputeCloudInstancesApi(string value) : base(value)
    {
    }

    public static readonly PlatformAmazonElasticComputeCloudInstancesApi Windows = new("Windows");

    public TResult Match<TResult>(Func<TResult> onWindows, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Windows => onWindows(),
            _ => otherwise(Value)
        };

    public void Match(Action onWindows, Action<string> otherwise)
    {
        if (this == Windows) onWindows();
        else otherwise(Value);
    }
}
