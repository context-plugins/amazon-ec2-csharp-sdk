using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The status of the Capacity Block extension. A Capacity Block extension can have one of the following statuses: payment-pending - The Capacity Block extension payment is processing. If your payment can't be processed within 12 hours, the Capacity Block extension is failed. payment-failed - Payment for the Capacity Block extension request was not successful. payment-succeeded - Payment for the Capacity Block extension request was successful. You receive an invoice that reflects the one-time upfront payment. In the invoice, you can associate the paid amount with the Capacity Block reservation ID.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityBlockExtensionStatus>))]
public sealed class CapacityBlockExtensionStatus : OpenStringEnum<CapacityBlockExtensionStatus>
{
    private CapacityBlockExtensionStatus(string value) : base(value)
    {
    }

    public static readonly CapacityBlockExtensionStatus PaymentPending = new("payment-pending");

    public static readonly CapacityBlockExtensionStatus PaymentFailed = new("payment-failed");

    public static readonly CapacityBlockExtensionStatus PaymentSucceeded = new("payment-succeeded");

    public TResult Match<TResult>(Func<TResult> onPaymentPending,
        Func<TResult> onPaymentFailed,
        Func<TResult> onPaymentSucceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PaymentPending => onPaymentPending(),
            _ when this == PaymentFailed => onPaymentFailed(),
            _ when this == PaymentSucceeded => onPaymentSucceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onPaymentPending,
        Action onPaymentFailed,
        Action onPaymentSucceeded,
        Action<string> otherwise)
    {
        if (this == PaymentPending) onPaymentPending();
        else if (this == PaymentFailed) onPaymentFailed();
        else if (this == PaymentSucceeded) onPaymentSucceeded();
        else otherwise(Value);
    }
}
