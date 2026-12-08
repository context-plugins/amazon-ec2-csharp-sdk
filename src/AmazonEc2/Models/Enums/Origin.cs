using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Describes how the route was created. CreateRouteTable - The route was automatically created when the route table was created. CreateRoute - The route was manually added to the route table. EnableVgwRoutePropagation - The route was propagated by route propagation. Advertisement - The route was created dynamically by Amazon VPC Route Server.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Origin>))]
public sealed class Origin : OpenStringEnum<Origin>
{
    private Origin(string value) : base(value)
    {
    }

    public static readonly Origin CreateRouteTable = new("CreateRouteTable");

    public static readonly Origin CreateRoute = new("CreateRoute");

    public static readonly Origin EnableVgwRoutePropagation = new("EnableVgwRoutePropagation");

    public static readonly Origin Advertisement = new("Advertisement");

    public TResult Match<TResult>(Func<TResult> onCreateRouteTable,
        Func<TResult> onCreateRoute,
        Func<TResult> onEnableVgwRoutePropagation,
        Func<TResult> onAdvertisement,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreateRouteTable => onCreateRouteTable(),
            _ when this == CreateRoute => onCreateRoute(),
            _ when this == EnableVgwRoutePropagation => onEnableVgwRoutePropagation(),
            _ when this == Advertisement => onAdvertisement(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreateRouteTable,
        Action onCreateRoute,
        Action onEnableVgwRoutePropagation,
        Action onAdvertisement,
        Action<string> otherwise)
    {
        if (this == CreateRouteTable) onCreateRouteTable();
        else if (this == CreateRoute) onCreateRoute();
        else if (this == EnableVgwRoutePropagation) onEnableVgwRoutePropagation();
        else if (this == Advertisement) onAdvertisement();
        else otherwise(Value);
    }
}
