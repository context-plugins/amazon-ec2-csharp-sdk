using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The tenancy options for instances launched into the VPC. For default, instances are launched with shared tenancy by default. You can launch instances with any tenancy into a shared tenancy VPC. For dedicated, instances are launched as dedicated tenancy instances by default. You can only launch instances with a tenancy of dedicated or host into a dedicated tenancy VPC. Important: The host value cannot be used with this parameter. Use the default or dedicated values only. Default: default
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceTenancyAmazonElasticComputeCloudVpcApi>))]
public sealed class InstanceTenancyAmazonElasticComputeCloudVpcApi : OpenStringEnum<InstanceTenancyAmazonElasticComputeCloudVpcApi>
{
    private InstanceTenancyAmazonElasticComputeCloudVpcApi(string value) : base(value)
    {
    }

    public static readonly InstanceTenancyAmazonElasticComputeCloudVpcApi Default = new("default");

    public static readonly InstanceTenancyAmazonElasticComputeCloudVpcApi Dedicated = new("dedicated");

    public static readonly InstanceTenancyAmazonElasticComputeCloudVpcApi Host = new("host");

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
