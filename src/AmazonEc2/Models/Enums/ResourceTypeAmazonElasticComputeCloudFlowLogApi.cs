using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of resource to monitor.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceTypeAmazonElasticComputeCloudFlowLogApi>))]
public sealed class ResourceTypeAmazonElasticComputeCloudFlowLogApi : OpenStringEnum<ResourceTypeAmazonElasticComputeCloudFlowLogApi>
{
    private ResourceTypeAmazonElasticComputeCloudFlowLogApi(string value) : base(value)
    {
    }

    public static readonly ResourceTypeAmazonElasticComputeCloudFlowLogApi Vpc = new("VPC");

    public static readonly ResourceTypeAmazonElasticComputeCloudFlowLogApi Subnet = new("Subnet");

    public static readonly ResourceTypeAmazonElasticComputeCloudFlowLogApi NetworkInterface = new("NetworkInterface");

    public static readonly ResourceTypeAmazonElasticComputeCloudFlowLogApi TransitGateway = new("TransitGateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudFlowLogApi TransitGatewayAttachment = new(
        "TransitGatewayAttachment");

    public static readonly ResourceTypeAmazonElasticComputeCloudFlowLogApi RegionalNatGateway = new(
        "RegionalNatGateway");

    public static readonly ResourceTypeAmazonElasticComputeCloudFlowLogApi CoreNetwork = new("CoreNetwork");

    public static readonly ResourceTypeAmazonElasticComputeCloudFlowLogApi CoreNetworkEdge = new("CoreNetworkEdge");

    public static readonly ResourceTypeAmazonElasticComputeCloudFlowLogApi CoreNetworkAttachment = new(
        "CoreNetworkAttachment");

    public TResult Match<TResult>(Func<TResult> onVpc,
        Func<TResult> onSubnet,
        Func<TResult> onNetworkInterface,
        Func<TResult> onTransitGateway,
        Func<TResult> onTransitGatewayAttachment,
        Func<TResult> onRegionalNatGateway,
        Func<TResult> onCoreNetwork,
        Func<TResult> onCoreNetworkEdge,
        Func<TResult> onCoreNetworkAttachment,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vpc => onVpc(),
            _ when this == Subnet => onSubnet(),
            _ when this == NetworkInterface => onNetworkInterface(),
            _ when this == TransitGateway => onTransitGateway(),
            _ when this == TransitGatewayAttachment => onTransitGatewayAttachment(),
            _ when this == RegionalNatGateway => onRegionalNatGateway(),
            _ when this == CoreNetwork => onCoreNetwork(),
            _ when this == CoreNetworkEdge => onCoreNetworkEdge(),
            _ when this == CoreNetworkAttachment => onCoreNetworkAttachment(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpc,
        Action onSubnet,
        Action onNetworkInterface,
        Action onTransitGateway,
        Action onTransitGatewayAttachment,
        Action onRegionalNatGateway,
        Action onCoreNetwork,
        Action onCoreNetworkEdge,
        Action onCoreNetworkAttachment,
        Action<string> otherwise)
    {
        if (this == Vpc) onVpc();
        else if (this == Subnet) onSubnet();
        else if (this == NetworkInterface) onNetworkInterface();
        else if (this == TransitGateway) onTransitGateway();
        else if (this == TransitGatewayAttachment) onTransitGatewayAttachment();
        else if (this == RegionalNatGateway) onRegionalNatGateway();
        else if (this == CoreNetwork) onCoreNetwork();
        else if (this == CoreNetworkEdge) onCoreNetworkEdge();
        else if (this == CoreNetworkAttachment) onCoreNetworkAttachment();
        else otherwise(Value);
    }
}
