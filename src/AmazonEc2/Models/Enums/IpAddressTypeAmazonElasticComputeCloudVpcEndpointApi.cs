using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The IP address type for the endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpAddressTypeAmazonElasticComputeCloudVpcEndpointApi>))]
public sealed class IpAddressTypeAmazonElasticComputeCloudVpcEndpointApi : OpenStringEnum<IpAddressTypeAmazonElasticComputeCloudVpcEndpointApi>
{
    private IpAddressTypeAmazonElasticComputeCloudVpcEndpointApi(string value) : base(value)
    {
    }

    public static readonly IpAddressTypeAmazonElasticComputeCloudVpcEndpointApi Ipv4 = new("ipv4");

    public static readonly IpAddressTypeAmazonElasticComputeCloudVpcEndpointApi Dualstack = new("dualstack");

    public static readonly IpAddressTypeAmazonElasticComputeCloudVpcEndpointApi Ipv6 = new("ipv6");

    public TResult Match<TResult>(Func<TResult> onIpv4,
        Func<TResult> onDualstack,
        Func<TResult> onIpv6,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == Dualstack => onDualstack(),
            _ when this == Ipv6 => onIpv6(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onDualstack, Action onIpv6, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == Dualstack) onDualstack();
        else if (this == Ipv6) onIpv6();
        else otherwise(Value);
    }
}
