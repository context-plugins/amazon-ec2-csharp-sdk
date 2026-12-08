using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of Verified Access endpoint to create.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndpointType>))]
public sealed class EndpointType : OpenStringEnum<EndpointType>
{
    private EndpointType(string value) : base(value)
    {
    }

    public static readonly EndpointType LoadBalancer = new("load-balancer");

    public static readonly EndpointType NetworkInterface = new("network-interface");

    public static readonly EndpointType Rds = new("rds");

    public static readonly EndpointType Cidr = new("cidr");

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
