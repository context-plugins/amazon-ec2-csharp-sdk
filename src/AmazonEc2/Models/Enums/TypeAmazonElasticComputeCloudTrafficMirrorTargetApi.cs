using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of Traffic Mirror target.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonElasticComputeCloudTrafficMirrorTargetApi>))]
public sealed class TypeAmazonElasticComputeCloudTrafficMirrorTargetApi : OpenStringEnum<TypeAmazonElasticComputeCloudTrafficMirrorTargetApi>
{
    private TypeAmazonElasticComputeCloudTrafficMirrorTargetApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonElasticComputeCloudTrafficMirrorTargetApi NetworkInterface = new(
        "network-interface");

    public static readonly TypeAmazonElasticComputeCloudTrafficMirrorTargetApi NetworkLoadBalancer = new(
        "network-load-balancer");

    public static readonly TypeAmazonElasticComputeCloudTrafficMirrorTargetApi GatewayLoadBalancerEndpoint = new(
        "gateway-load-balancer-endpoint");

    public TResult Match<TResult>(Func<TResult> onNetworkInterface,
        Func<TResult> onNetworkLoadBalancer,
        Func<TResult> onGatewayLoadBalancerEndpoint,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NetworkInterface => onNetworkInterface(),
            _ when this == NetworkLoadBalancer => onNetworkLoadBalancer(),
            _ when this == GatewayLoadBalancerEndpoint => onGatewayLoadBalancerEndpoint(),
            _ => otherwise(Value)
        };

    public void Match(Action onNetworkInterface,
        Action onNetworkLoadBalancer,
        Action onGatewayLoadBalancerEndpoint,
        Action<string> otherwise)
    {
        if (this == NetworkInterface) onNetworkInterface();
        else if (this == NetworkLoadBalancer) onNetworkLoadBalancer();
        else if (this == GatewayLoadBalancerEndpoint) onGatewayLoadBalancerEndpoint();
        else otherwise(Value);
    }
}
