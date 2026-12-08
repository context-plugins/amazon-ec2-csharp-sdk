using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The value is windows for Windows instances in an EC2 Fleet. Otherwise, the value is blank.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PlatformAmazonElasticComputeCloudFleetApi>))]
public sealed class PlatformAmazonElasticComputeCloudFleetApi : OpenStringEnum<PlatformAmazonElasticComputeCloudFleetApi>
{
    private PlatformAmazonElasticComputeCloudFleetApi(string value) : base(value)
    {
    }

    public static readonly PlatformAmazonElasticComputeCloudFleetApi Windows = new("Windows");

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
