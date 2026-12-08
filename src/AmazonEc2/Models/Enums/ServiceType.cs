using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of service.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceType>))]
public sealed class ServiceType : OpenStringEnum<ServiceType>
{
    private ServiceType(string value) : base(value)
    {
    }

    public static readonly ServiceType Interface = new("Interface");

    public static readonly ServiceType Gateway = new("Gateway");

    public static readonly ServiceType GatewayLoadBalancer = new("GatewayLoadBalancer");

    public TResult Match<TResult>(Func<TResult> onInterface,
        Func<TResult> onGateway,
        Func<TResult> onGatewayLoadBalancer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Interface => onInterface(),
            _ when this == Gateway => onGateway(),
            _ when this == GatewayLoadBalancer => onGatewayLoadBalancer(),
            _ => otherwise(Value)
        };

    public void Match(Action onInterface, Action onGateway, Action onGatewayLoadBalancer, Action<string> otherwise)
    {
        if (this == Interface) onInterface();
        else if (this == Gateway) onGateway();
        else if (this == GatewayLoadBalancer) onGatewayLoadBalancer();
        else otherwise(Value);
    }
}
