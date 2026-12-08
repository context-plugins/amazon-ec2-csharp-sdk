using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the route.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudLocalGatewayRouteApi>))]
public sealed class StateAmazonElasticComputeCloudLocalGatewayRouteApi : OpenStringEnum<StateAmazonElasticComputeCloudLocalGatewayRouteApi>
{
    private StateAmazonElasticComputeCloudLocalGatewayRouteApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudLocalGatewayRouteApi Pending = new("pending");

    public static readonly StateAmazonElasticComputeCloudLocalGatewayRouteApi Active = new("active");

    public static readonly StateAmazonElasticComputeCloudLocalGatewayRouteApi Blackhole = new("blackhole");

    public static readonly StateAmazonElasticComputeCloudLocalGatewayRouteApi Deleting = new("deleting");

    public static readonly StateAmazonElasticComputeCloudLocalGatewayRouteApi Deleted = new("deleted");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onActive,
        Func<TResult> onBlackhole,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Active => onActive(),
            _ when this == Blackhole => onBlackhole(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onActive,
        Action onBlackhole,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Active) onActive();
        else if (this == Blackhole) onBlackhole();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
