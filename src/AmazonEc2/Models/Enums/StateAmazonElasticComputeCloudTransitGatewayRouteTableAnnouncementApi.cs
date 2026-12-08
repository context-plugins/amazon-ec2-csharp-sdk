using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the transit gateway announcement.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudTransitGatewayRouteTableAnnouncementApi>))]
public sealed class StateAmazonElasticComputeCloudTransitGatewayRouteTableAnnouncementApi : OpenStringEnum<StateAmazonElasticComputeCloudTransitGatewayRouteTableAnnouncementApi>
{
    private StateAmazonElasticComputeCloudTransitGatewayRouteTableAnnouncementApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudTransitGatewayRouteTableAnnouncementApi Available = new(
        "available");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayRouteTableAnnouncementApi Pending = new(
        "pending");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayRouteTableAnnouncementApi Failing = new(
        "failing");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayRouteTableAnnouncementApi Failed = new("failed");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayRouteTableAnnouncementApi Deleting = new(
        "deleting");

    public static readonly StateAmazonElasticComputeCloudTransitGatewayRouteTableAnnouncementApi Deleted = new(
        "deleted");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onPending,
        Func<TResult> onFailing,
        Func<TResult> onFailed,
        Func<TResult> onDeleting,
        Func<TResult> onDeleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Pending => onPending(),
            _ when this == Failing => onFailing(),
            _ when this == Failed => onFailed(),
            _ when this == Deleting => onDeleting(),
            _ when this == Deleted => onDeleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable,
        Action onPending,
        Action onFailing,
        Action onFailed,
        Action onDeleting,
        Action onDeleted,
        Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Pending) onPending();
        else if (this == Failing) onFailing();
        else if (this == Failed) onFailed();
        else if (this == Deleting) onDeleting();
        else if (this == Deleted) onDeleted();
        else otherwise(Value);
    }
}
