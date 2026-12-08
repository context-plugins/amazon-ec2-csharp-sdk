using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the Reserved Instance listing.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonElasticComputeCloudReservedInstancesListingApi>))]
public sealed class StatusAmazonElasticComputeCloudReservedInstancesListingApi : OpenStringEnum<StatusAmazonElasticComputeCloudReservedInstancesListingApi>
{
    private StatusAmazonElasticComputeCloudReservedInstancesListingApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonElasticComputeCloudReservedInstancesListingApi Active = new("active");

    public static readonly StatusAmazonElasticComputeCloudReservedInstancesListingApi Pending = new("pending");

    public static readonly StatusAmazonElasticComputeCloudReservedInstancesListingApi Cancelled = new("cancelled");

    public static readonly StatusAmazonElasticComputeCloudReservedInstancesListingApi Closed = new("closed");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onPending,
        Func<TResult> onCancelled,
        Func<TResult> onClosed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Pending => onPending(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Closed => onClosed(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onPending, Action onCancelled, Action onClosed, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Pending) onPending();
        else if (this == Cancelled) onCancelled();
        else if (this == Closed) onClosed();
        else otherwise(Value);
    }
}
