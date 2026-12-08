using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of appliance attached to the NAT Gateway. For network firewall proxy functionality, this will be "network-firewall-proxy".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonElasticComputeCloudNatGatewayApi>))]
public sealed class TypeAmazonElasticComputeCloudNatGatewayApi : OpenStringEnum<TypeAmazonElasticComputeCloudNatGatewayApi>
{
    private TypeAmazonElasticComputeCloudNatGatewayApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonElasticComputeCloudNatGatewayApi NetworkFirewallProxy = new(
        "network-firewall-proxy");

    public TResult Match<TResult>(Func<TResult> onNetworkFirewallProxy, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NetworkFirewallProxy => onNetworkFirewallProxy(),
            _ => otherwise(Value)
        };

    public void Match(Action onNetworkFirewallProxy, Action<string> otherwise)
    {
        if (this == NetworkFirewallProxy) onNetworkFirewallProxy();
        else otherwise(Value);
    }
}
