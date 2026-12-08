using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of network interface.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InterfaceTypeNetworkInterface>))]
public sealed class InterfaceTypeNetworkInterface : OpenStringEnum<InterfaceTypeNetworkInterface>
{
    private InterfaceTypeNetworkInterface(string value) : base(value)
    {
    }

    public static readonly InterfaceTypeNetworkInterface Interface = new("interface");

    public static readonly InterfaceTypeNetworkInterface NatGateway = new("natGateway");

    public static readonly InterfaceTypeNetworkInterface Efa = new("efa");

    public static readonly InterfaceTypeNetworkInterface EfaOnly = new("efa-only");

    public static readonly InterfaceTypeNetworkInterface Trunk = new("trunk");

    public static readonly InterfaceTypeNetworkInterface LoadBalancer = new("load_balancer");

    public static readonly InterfaceTypeNetworkInterface NetworkLoadBalancer = new("network_load_balancer");

    public static readonly InterfaceTypeNetworkInterface VpcEndpoint = new("vpc_endpoint");

    public static readonly InterfaceTypeNetworkInterface Branch = new("branch");

    public static readonly InterfaceTypeNetworkInterface TransitGateway = new("transit_gateway");

    public static readonly InterfaceTypeNetworkInterface Lambda = new("lambda");

    public static readonly InterfaceTypeNetworkInterface Quicksight = new("quicksight");

    public static readonly InterfaceTypeNetworkInterface GlobalAcceleratorManaged = new("global_accelerator_managed");

    public static readonly InterfaceTypeNetworkInterface ApiGatewayManaged = new("api_gateway_managed");

    public static readonly InterfaceTypeNetworkInterface GatewayLoadBalancer = new("gateway_load_balancer");

    public static readonly InterfaceTypeNetworkInterface GatewayLoadBalancerEndpoint = new(
        "gateway_load_balancer_endpoint");

    public static readonly InterfaceTypeNetworkInterface IotRulesManaged = new("iot_rules_managed");

    public static readonly InterfaceTypeNetworkInterface AwsCodestarConnectionsManaged = new(
        "aws_codestar_connections_managed");

    public TResult Match<TResult>(Func<TResult> onInterface,
        Func<TResult> onNatGateway,
        Func<TResult> onEfa,
        Func<TResult> onEfaOnly,
        Func<TResult> onTrunk,
        Func<TResult> onLoadBalancer,
        Func<TResult> onNetworkLoadBalancer,
        Func<TResult> onVpcEndpoint,
        Func<TResult> onBranch,
        Func<TResult> onTransitGateway,
        Func<TResult> onLambda,
        Func<TResult> onQuicksight,
        Func<TResult> onGlobalAcceleratorManaged,
        Func<TResult> onApiGatewayManaged,
        Func<TResult> onGatewayLoadBalancer,
        Func<TResult> onGatewayLoadBalancerEndpoint,
        Func<TResult> onIotRulesManaged,
        Func<TResult> onAwsCodestarConnectionsManaged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Interface => onInterface(),
            _ when this == NatGateway => onNatGateway(),
            _ when this == Efa => onEfa(),
            _ when this == EfaOnly => onEfaOnly(),
            _ when this == Trunk => onTrunk(),
            _ when this == LoadBalancer => onLoadBalancer(),
            _ when this == NetworkLoadBalancer => onNetworkLoadBalancer(),
            _ when this == VpcEndpoint => onVpcEndpoint(),
            _ when this == Branch => onBranch(),
            _ when this == TransitGateway => onTransitGateway(),
            _ when this == Lambda => onLambda(),
            _ when this == Quicksight => onQuicksight(),
            _ when this == GlobalAcceleratorManaged => onGlobalAcceleratorManaged(),
            _ when this == ApiGatewayManaged => onApiGatewayManaged(),
            _ when this == GatewayLoadBalancer => onGatewayLoadBalancer(),
            _ when this == GatewayLoadBalancerEndpoint => onGatewayLoadBalancerEndpoint(),
            _ when this == IotRulesManaged => onIotRulesManaged(),
            _ when this == AwsCodestarConnectionsManaged => onAwsCodestarConnectionsManaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onInterface,
        Action onNatGateway,
        Action onEfa,
        Action onEfaOnly,
        Action onTrunk,
        Action onLoadBalancer,
        Action onNetworkLoadBalancer,
        Action onVpcEndpoint,
        Action onBranch,
        Action onTransitGateway,
        Action onLambda,
        Action onQuicksight,
        Action onGlobalAcceleratorManaged,
        Action onApiGatewayManaged,
        Action onGatewayLoadBalancer,
        Action onGatewayLoadBalancerEndpoint,
        Action onIotRulesManaged,
        Action onAwsCodestarConnectionsManaged,
        Action<string> otherwise)
    {
        if (this == Interface) onInterface();
        else if (this == NatGateway) onNatGateway();
        else if (this == Efa) onEfa();
        else if (this == EfaOnly) onEfaOnly();
        else if (this == Trunk) onTrunk();
        else if (this == LoadBalancer) onLoadBalancer();
        else if (this == NetworkLoadBalancer) onNetworkLoadBalancer();
        else if (this == VpcEndpoint) onVpcEndpoint();
        else if (this == Branch) onBranch();
        else if (this == TransitGateway) onTransitGateway();
        else if (this == Lambda) onLambda();
        else if (this == Quicksight) onQuicksight();
        else if (this == GlobalAcceleratorManaged) onGlobalAcceleratorManaged();
        else if (this == ApiGatewayManaged) onApiGatewayManaged();
        else if (this == GatewayLoadBalancer) onGatewayLoadBalancer();
        else if (this == GatewayLoadBalancerEndpoint) onGatewayLoadBalancerEndpoint();
        else if (this == IotRulesManaged) onIotRulesManaged();
        else if (this == AwsCodestarConnectionsManaged) onAwsCodestarConnectionsManaged();
        else otherwise(Value);
    }
}
