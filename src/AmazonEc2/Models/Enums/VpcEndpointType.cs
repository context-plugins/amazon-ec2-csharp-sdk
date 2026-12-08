using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of endpoint. For more information about the types of VPC endpoints, see VPC endpoints in the Amazon Web Services PrivateLink User Guide. Default: Gateway
/// </summary>
[JsonConverter(typeof(StringEnumConverter<VpcEndpointType>))]
public sealed class VpcEndpointType : OpenStringEnum<VpcEndpointType>
{
    private VpcEndpointType(string value) : base(value)
    {
    }

    public static readonly VpcEndpointType Interface = new("Interface");

    public static readonly VpcEndpointType Gateway = new("Gateway");

    public static readonly VpcEndpointType GatewayLoadBalancer = new("GatewayLoadBalancer");

    public static readonly VpcEndpointType Resource = new("Resource");

    public static readonly VpcEndpointType ServiceNetwork = new("ServiceNetwork");

    public static readonly VpcEndpointType Tunnel = new("Tunnel");

    public TResult Match<TResult>(Func<TResult> onInterface,
        Func<TResult> onGateway,
        Func<TResult> onGatewayLoadBalancer,
        Func<TResult> onResource,
        Func<TResult> onServiceNetwork,
        Func<TResult> onTunnel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Interface => onInterface(),
            _ when this == Gateway => onGateway(),
            _ when this == GatewayLoadBalancer => onGatewayLoadBalancer(),
            _ when this == Resource => onResource(),
            _ when this == ServiceNetwork => onServiceNetwork(),
            _ when this == Tunnel => onTunnel(),
            _ => otherwise(Value)
        };

    public void Match(Action onInterface,
        Action onGateway,
        Action onGatewayLoadBalancer,
        Action onResource,
        Action onServiceNetwork,
        Action onTunnel,
        Action<string> otherwise)
    {
        if (this == Interface) onInterface();
        else if (this == Gateway) onGateway();
        else if (this == GatewayLoadBalancer) onGatewayLoadBalancer();
        else if (this == Resource) onResource();
        else if (this == ServiceNetwork) onServiceNetwork();
        else if (this == Tunnel) onTunnel();
        else otherwise(Value);
    }
}
