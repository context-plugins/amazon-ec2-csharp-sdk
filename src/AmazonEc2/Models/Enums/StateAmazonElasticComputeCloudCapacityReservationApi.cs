using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The current state of the Capacity Reservation. A Capacity Reservation can be in one of the following states: active - The capacity is available for use. expired - The Capacity Reservation expired automatically at the date and time specified in your reservation request. The reserved capacity is no longer available for your use. cancelled - The Capacity Reservation was canceled. The reserved capacity is no longer available for your use. pending - The Capacity Reservation request was successful but the capacity provisioning is still pending. failed - The Capacity Reservation request has failed. A
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateAmazonElasticComputeCloudCapacityReservationApi>))]
public sealed class StateAmazonElasticComputeCloudCapacityReservationApi : OpenStringEnum<StateAmazonElasticComputeCloudCapacityReservationApi>
{
    private StateAmazonElasticComputeCloudCapacityReservationApi(string value) : base(value)
    {
    }

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi Active = new("active");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi Expired = new("expired");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi Cancelled = new("cancelled");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi Pending = new("pending");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi Failed = new("failed");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi Scheduled = new("scheduled");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi PaymentPending = new("payment-pending");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi PaymentFailed = new("payment-failed");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi Assessing = new("assessing");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi Delayed = new("delayed");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi Unsupported = new("unsupported");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi Cancelling = new("cancelling");

    public static readonly StateAmazonElasticComputeCloudCapacityReservationApi Unavailable = new("unavailable");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onExpired,
        Func<TResult> onCancelled,
        Func<TResult> onPending,
        Func<TResult> onFailed,
        Func<TResult> onScheduled,
        Func<TResult> onPaymentPending,
        Func<TResult> onPaymentFailed,
        Func<TResult> onAssessing,
        Func<TResult> onDelayed,
        Func<TResult> onUnsupported,
        Func<TResult> onCancelling,
        Func<TResult> onUnavailable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Expired => onExpired(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Pending => onPending(),
            _ when this == Failed => onFailed(),
            _ when this == Scheduled => onScheduled(),
            _ when this == PaymentPending => onPaymentPending(),
            _ when this == PaymentFailed => onPaymentFailed(),
            _ when this == Assessing => onAssessing(),
            _ when this == Delayed => onDelayed(),
            _ when this == Unsupported => onUnsupported(),
            _ when this == Cancelling => onCancelling(),
            _ when this == Unavailable => onUnavailable(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onExpired,
        Action onCancelled,
        Action onPending,
        Action onFailed,
        Action onScheduled,
        Action onPaymentPending,
        Action onPaymentFailed,
        Action onAssessing,
        Action onDelayed,
        Action onUnsupported,
        Action onCancelling,
        Action onUnavailable,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Expired) onExpired();
        else if (this == Cancelled) onCancelled();
        else if (this == Pending) onPending();
        else if (this == Failed) onFailed();
        else if (this == Scheduled) onScheduled();
        else if (this == PaymentPending) onPaymentPending();
        else if (this == PaymentFailed) onPaymentFailed();
        else if (this == Assessing) onAssessing();
        else if (this == Delayed) onDelayed();
        else if (this == Unsupported) onUnsupported();
        else if (this == Cancelling) onCancelling();
        else if (this == Unavailable) onUnavailable();
        else otherwise(Value);
    }
}
