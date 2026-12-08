using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The states of the listed Reserved Instances.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudReservedInstancesListingApi>))]
public sealed class StateAmazonElasticComputeCloudReservedInstancesListingApi : OpenStringEnum<StateAmazonElasticComputeCloudReservedInstancesListingApi>
{
    private StateAmazonElasticComputeCloudReservedInstancesListingApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudReservedInstancesListingApi Available = new("available");

    public static readonly StateAmazonElasticComputeCloudReservedInstancesListingApi Sold = new("sold");

    public static readonly StateAmazonElasticComputeCloudReservedInstancesListingApi Cancelled = new("cancelled");

    public static readonly StateAmazonElasticComputeCloudReservedInstancesListingApi Pending = new("pending");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onSold,
        Func<TResult> onCancelled,
        Func<TResult> onPending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Sold => onSold(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Pending => onPending(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onSold, Action onCancelled, Action onPending, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Sold) onSold();
        else if (this == Cancelled) onCancelled();
        else if (this == Pending) onPending();
        else otherwise(Value);
    }
}
