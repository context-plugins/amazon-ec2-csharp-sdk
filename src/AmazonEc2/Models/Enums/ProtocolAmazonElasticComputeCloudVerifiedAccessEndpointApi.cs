using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The protocol.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolAmazonElasticComputeCloudVerifiedAccessEndpointApi>))]
public sealed class ProtocolAmazonElasticComputeCloudVerifiedAccessEndpointApi : OpenStringEnum<ProtocolAmazonElasticComputeCloudVerifiedAccessEndpointApi>
{
    private ProtocolAmazonElasticComputeCloudVerifiedAccessEndpointApi(string value) : base(value)
    {
    }

    public static readonly ProtocolAmazonElasticComputeCloudVerifiedAccessEndpointApi Http = new("http");

    public static readonly ProtocolAmazonElasticComputeCloudVerifiedAccessEndpointApi Https = new("https");

    public static readonly ProtocolAmazonElasticComputeCloudVerifiedAccessEndpointApi Tcp = new("tcp");

    public TResult Match<TResult>(Func<TResult> onHttp,
        Func<TResult> onHttps,
        Func<TResult> onTcp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Http => onHttp(),
            _ when this == Https => onHttps(),
            _ when this == Tcp => onTcp(),
            _ => otherwise(Value)
        };

    public void Match(Action onHttp, Action onHttps, Action onTcp, Action<string> otherwise)
    {
        if (this == Http) onHttp();
        else if (this == Https) onHttps();
        else if (this == Tcp) onTcp();
        else otherwise(Value);
    }
}
