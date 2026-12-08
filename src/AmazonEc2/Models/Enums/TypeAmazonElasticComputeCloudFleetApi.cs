using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The fleet type. The default value is maintain. maintain - The EC2 Fleet places an asynchronous request for your desired capacity, and continues to maintain your desired Spot capacity by replenishing interrupted Spot Instances. request - The EC2 Fleet places an asynchronous one-time request for your desired capacity, but does submit Spot requests in alternative capacity pools if Spot capacity is unavailable, and does not maintain Spot capacity if Spot Instances are interrupted. instant - The EC2 Fleet places a synchronous one-time request for your desired capacity, and returns errors for any in
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAmazonElasticComputeCloudFleetApi>))]
public sealed class TypeAmazonElasticComputeCloudFleetApi : OpenStringEnum<TypeAmazonElasticComputeCloudFleetApi>
{
    private TypeAmazonElasticComputeCloudFleetApi(string value) : base(value)
    {
    }

    public static readonly TypeAmazonElasticComputeCloudFleetApi Request = new("request");

    public static readonly TypeAmazonElasticComputeCloudFleetApi Maintain = new("maintain");

    public static readonly TypeAmazonElasticComputeCloudFleetApi Instant = new("instant");

    public TResult Match<TResult>(Func<TResult> onRequest,
        Func<TResult> onMaintain,
        Func<TResult> onInstant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Request => onRequest(),
            _ when this == Maintain => onMaintain(),
            _ when this == Instant => onInstant(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequest, Action onMaintain, Action onInstant, Action<string> otherwise)
    {
        if (this == Request) onRequest();
        else if (this == Maintain) onMaintain();
        else if (this == Instant) onInstant();
        else otherwise(Value);
    }
}
