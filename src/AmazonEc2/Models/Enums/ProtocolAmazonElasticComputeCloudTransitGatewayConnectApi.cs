using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The tunnel protocol.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolAmazonElasticComputeCloudTransitGatewayConnectApi>))]
public sealed class ProtocolAmazonElasticComputeCloudTransitGatewayConnectApi : OpenStringEnum<ProtocolAmazonElasticComputeCloudTransitGatewayConnectApi>
{
    private ProtocolAmazonElasticComputeCloudTransitGatewayConnectApi(string value) : base(value)
    {
    }

    public static readonly ProtocolAmazonElasticComputeCloudTransitGatewayConnectApi Gre = new("gre");

    public TResult Match<TResult>(Func<TResult> onGre, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Gre => onGre(),
            _ => otherwise(Value)
        };

    public void Match(Action onGre, Action<string> otherwise)
    {
        if (this == Gre) onGre();
        else otherwise(Value);
    }
}
