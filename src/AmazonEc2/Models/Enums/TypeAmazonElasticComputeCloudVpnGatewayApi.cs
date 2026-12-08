using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of VPN connection the virtual private gateway supports.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonElasticComputeCloudVpnGatewayApi>))]
public sealed class TypeAmazonElasticComputeCloudVpnGatewayApi : OpenStringEnum<TypeAmazonElasticComputeCloudVpnGatewayApi>
{
    private TypeAmazonElasticComputeCloudVpnGatewayApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonElasticComputeCloudVpnGatewayApi Ipsec1 = new("ipsec.1");

    public TResult Match<TResult>(Func<TResult> onIpsec1, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipsec1 => onIpsec1(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpsec1, Action<string> otherwise)
    {
        if (this == Ipsec1) onIpsec1();
        else otherwise(Value);
    }
}
