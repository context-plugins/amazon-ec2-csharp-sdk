using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The tenancy of the instance. An instance with a tenancy of dedicated runs on single-tenant hardware.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TenancyAmazonElasticComputeCloudLaunchTemplateVersionApi>))]
public sealed class TenancyAmazonElasticComputeCloudLaunchTemplateVersionApi : OpenStringEnum<TenancyAmazonElasticComputeCloudLaunchTemplateVersionApi>
{
    private TenancyAmazonElasticComputeCloudLaunchTemplateVersionApi(string value) : base(value)
    {
    }

    public static readonly TenancyAmazonElasticComputeCloudLaunchTemplateVersionApi Default = new("default");

    public static readonly TenancyAmazonElasticComputeCloudLaunchTemplateVersionApi Dedicated = new("dedicated");

    public static readonly TenancyAmazonElasticComputeCloudLaunchTemplateVersionApi Host = new("host");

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
