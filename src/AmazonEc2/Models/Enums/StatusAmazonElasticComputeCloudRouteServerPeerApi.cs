using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The operational status of the BGP session. The status enables you to monitor session liveness if you lack monitoring on your router/appliance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticComputeCloudRouteServerPeerApi>))]
public sealed class StatusAmazonElasticComputeCloudRouteServerPeerApi : OpenStringEnum<StatusAmazonElasticComputeCloudRouteServerPeerApi>
{
    private StatusAmazonElasticComputeCloudRouteServerPeerApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticComputeCloudRouteServerPeerApi Up = new("up");

    public static readonly StatusAmazonElasticComputeCloudRouteServerPeerApi Down = new("down");

    public TResult Match<TResult>(Func<TResult> onUp, Func<TResult> onDown, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Up => onUp(),
            _ when this == Down => onDown(),
            _ => otherwise(Value)
        };

    public void Match(Action onUp, Action onDown, Action<string> otherwise)
    {
        if (this == Up) onUp();
        else if (this == Down) onDown();
        else otherwise(Value);
    }
}
