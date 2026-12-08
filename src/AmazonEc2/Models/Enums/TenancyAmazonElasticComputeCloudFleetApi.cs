using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The tenancy of the instance. An instance with a tenancy of dedicated runs on single-tenant hardware. This parameter is not supported for CreateFleet. The host tenancy is not supported for ImportInstance or for T3 instances that are configured for the unlimited CPU credit option.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TenancyAmazonElasticComputeCloudFleetApi>))]
public sealed class TenancyAmazonElasticComputeCloudFleetApi : OpenStringEnum<TenancyAmazonElasticComputeCloudFleetApi>
{
    private TenancyAmazonElasticComputeCloudFleetApi(string value) : base(value)
    {
    }

    public static readonly TenancyAmazonElasticComputeCloudFleetApi Default = new("default");

    public static readonly TenancyAmazonElasticComputeCloudFleetApi Dedicated = new("dedicated");

    public static readonly TenancyAmazonElasticComputeCloudFleetApi Host = new("host");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onDedicated,
        Func<TResult> onHost,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Dedicated => onDedicated(),
            _ when this == Host => onHost(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onDedicated, Action onHost, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Dedicated) onDedicated();
        else if (this == Host) onHost();
        else otherwise(Value);
    }
}
