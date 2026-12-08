using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of hostname for Amazon EC2 instances. For IPv4 only subnets, an instance DNS name must be based on the instance IPv4 address. For IPv6 native subnets, an instance DNS name must be based on the instance ID. For dual-stack subnets, you can specify whether DNS names use the instance IPv4 address or the instance ID.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HostnameTypeAmazonElasticComputeCloudLaunchTemplateVersionApi>))]
public sealed class HostnameTypeAmazonElasticComputeCloudLaunchTemplateVersionApi : OpenStringEnum<HostnameTypeAmazonElasticComputeCloudLaunchTemplateVersionApi>
{
    private HostnameTypeAmazonElasticComputeCloudLaunchTemplateVersionApi(string value) : base(value)
    {
    }

    public static readonly HostnameTypeAmazonElasticComputeCloudLaunchTemplateVersionApi IpName = new("ip-name");

    public static readonly HostnameTypeAmazonElasticComputeCloudLaunchTemplateVersionApi ResourceName = new(
        "resource-name");

    public TResult Match<TResult>(Func<TResult> onIpName,
        Func<TResult> onResourceName,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IpName => onIpName(),
            _ when this == ResourceName => onResourceName(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpName, Action onResourceName, Action<string> otherwise)
    {
        if (this == IpName) onIpName();
        else if (this == ResourceName) onResourceName();
        else otherwise(Value);
    }
}
