using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityBlockExtension
{
    /// <summary>
    /// The reservation ID of the Capacity Block extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationId")]
    public string? CapacityReservationId { get; init; }

    /// <summary>
    /// The instance type of the Capacity Block extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The number of instances in the Capacity Block extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    /// <summary>
    /// The Availability Zone of the Capacity Block extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The Availability Zone ID of the Capacity Block extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The ID of the Capacity Block extension offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockExtensionOfferingId")]
    public string? CapacityBlockExtensionOfferingId { get; init; }

    /// <summary>
    /// The duration of the Capacity Block extension in hours.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockExtensionDurationHours")]
    public int? CapacityBlockExtensionDurationHours { get; init; }

    /// <summary>
    /// The status of the Capacity Block extension. A Capacity Block extension can have one of the following statuses: payment-pending - The Capacity Block extension payment is processing. If your payment can't be processed within 12 hours, the Capacity Block extension is failed. payment-failed - Payment for the Capacity Block extension request was not successful. payment-succeeded - Payment for the Capacity Block extension request was successful. You receive an invoice that reflects the one-time upfront payment. In the invoice, you can associate the paid amount with the Capacity Block reservation ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockExtensionStatus")]
    public CapacityBlockExtensionStatus? CapacityBlockExtensionStatus { get; init; }

    /// <summary>
    /// The date when the Capacity Block extension was purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockExtensionPurchaseDate")]
    public DateTimeOffset? CapacityBlockExtensionPurchaseDate { get; init; }

    /// <summary>
    /// The start date of the Capacity Block extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockExtensionStartDate")]
    public DateTimeOffset? CapacityBlockExtensionStartDate { get; init; }

    /// <summary>
    /// The end date of the Capacity Block extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockExtensionEndDate")]
    public DateTimeOffset? CapacityBlockExtensionEndDate { get; init; }

    /// <summary>
    /// The total price to be paid up front.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpfrontFee")]
    public string? UpfrontFee { get; init; }

    /// <summary>
    /// The currency of the payment for the Capacity Block extension.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public string? CurrencyCode { get; init; }

    /// <summary>
    /// The type of zone where the Capacity Block extension is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ZoneType")]
    public string? ZoneType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
