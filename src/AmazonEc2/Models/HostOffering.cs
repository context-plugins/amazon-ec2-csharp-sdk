using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record HostOffering
{
    /// <summary>
    /// The currency of the offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public CurrencyCode? CurrencyCode { get; init; }

    /// <summary>
    /// The duration of the offering (in seconds).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// The hourly price of the offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HourlyPrice")]
    public string? HourlyPrice { get; init; }

    /// <summary>
    /// The instance family of the offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceFamily")]
    public string? InstanceFamily { get; init; }

    /// <summary>
    /// The ID of the offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OfferingId")]
    public string? OfferingId { get; init; }

    /// <summary>
    /// The available payment option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentOption")]
    public PaymentOption? PaymentOption { get; init; }

    /// <summary>
    /// The upfront price of the offering. Does not apply to No Upfront offerings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpfrontPrice")]
    public string? UpfrontPrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
