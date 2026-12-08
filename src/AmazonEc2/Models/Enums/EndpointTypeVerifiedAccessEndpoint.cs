using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of Amazon Web Services Verified Access endpoint. Incoming application requests will be sent to an IP address, load balancer or a network interface depending on the endpoint type specified.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndpointTypeVerifiedAccessEndpoint>))]
public sealed class EndpointTypeVerifiedAccessEndpoint : OpenStringEnum<EndpointTypeVerifiedAccessEndpoint>
{
    private EndpointTypeVerifiedAccessEndpoint(string value) : base(value)
    {
    }

    public static readonly EndpointTypeVerifiedAccessEndpoint LoadBalancer = new("load-balancer");

    public static readonly EndpointTypeVerifiedAccessEndpoint NetworkInterface = new("network-interface");

    public static readonly EndpointTypeVerifiedAccessEndpoint Rds = new("rds");

    public static readonly EndpointTypeVerifiedAccessEndpoint Cidr = new("cidr");

    public TResult Match<TResult>(Func<TResult> onLoadBalancer,
        Func<TResult> onNetworkInterface,
        Func<TResult> onRds,
        Func<TResult> onCidr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LoadBalancer => onLoadBalancer(),
            _ when this == NetworkInterface => onNetworkInterface(),
            _ when this == Rds => onRds(),
            _ when this == Cidr => onCidr(),
            _ => otherwise(Value)
        };

    public void Match(Action onLoadBalancer,
        Action onNetworkInterface,
        Action onRds,
        Action onCidr,
        Action<string> otherwise)
    {
        if (this == LoadBalancer) onLoadBalancer();
        else if (this == NetworkInterface) onNetworkInterface();
        else if (this == Rds) onRds();
        else if (this == Cidr) onCidr();
        else otherwise(Value);
    }
}
