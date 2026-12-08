using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record Purchase
{
    /// <summary>
    /// The currency in which the UpfrontPrice and HourlyPrice amounts are specified. At this time, the only supported currency is USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public CurrencyCodePurchase? CurrencyCode { get; init; }

    /// <summary>
    /// The duration of the reservation's term in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// The IDs of the Dedicated Hosts associated with the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostIdSet")]
    public IReadOnlyList<string>? HostIdSet { get; init; }

    /// <summary>
    /// The ID of the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostReservationId")]
    public string? HostReservationId { get; init; }

    /// <summary>
    /// The hourly price of the reservation per hour.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HourlyPrice")]
    public string? HourlyPrice { get; init; }

    /// <summary>
    /// The instance family on the Dedicated Host that the reservation can be associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceFamily")]
    public string? InstanceFamily { get; init; }

    /// <summary>
    /// The payment option for the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentOption")]
    public PaymentOptionPurchase? PaymentOption { get; init; }

    /// <summary>
    /// The upfront price of the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpfrontPrice")]
    public string? UpfrontPrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Purchase? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CurrencyCode.ValueEquals(other.CurrencyCode)
            && Duration.ValueEquals(other.Duration)
            && HostIdSet.ValueEquals(other.HostIdSet)
            && HostReservationId.ValueEquals(other.HostReservationId)
            && HourlyPrice.ValueEquals(other.HourlyPrice)
            && InstanceFamily.ValueEquals(other.InstanceFamily)
            && PaymentOption.ValueEquals(other.PaymentOption)
            && UpfrontPrice.ValueEquals(other.UpfrontPrice)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CurrencyCode);
        hash.AddValue(Duration);
        hash.AddValue(HostIdSet);
        hash.AddValue(HostReservationId);
        hash.AddValue(HourlyPrice);
        hash.AddValue(InstanceFamily);
        hash.AddValue(PaymentOption);
        hash.AddValue(UpfrontPrice);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
