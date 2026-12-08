using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record HostReservation
{
    /// <summary>
    /// The number of Dedicated Hosts the reservation is associated with.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    public int? Count { get; init; }

    /// <summary>
    /// The currency in which the upfrontPrice and hourlyPrice amounts are specified. At this time, the only supported currency is USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public CurrencyCodeHostReservation? CurrencyCode { get; init; }

    /// <summary>
    /// The length of the reservation's term, specified in seconds. Can be 31536000 (1 year) | 94608000 (3 years).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// The date and time that the reservation ends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("End")]
    public DateTimeOffset? End { get; init; }

    /// <summary>
    /// The IDs of the Dedicated Hosts associated with the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostIdSet")]
    public IReadOnlyList<string>? HostIdSet { get; init; }

    /// <summary>
    /// The ID of the reservation that specifies the associated Dedicated Hosts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostReservationId")]
    public string? HostReservationId { get; init; }

    /// <summary>
    /// The hourly price of the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HourlyPrice")]
    public string? HourlyPrice { get; init; }

    /// <summary>
    /// The instance family of the Dedicated Host Reservation. The instance family on the Dedicated Host must be the same in order for it to benefit from the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceFamily")]
    public string? InstanceFamily { get; init; }

    /// <summary>
    /// The ID of the reservation. This remains the same regardless of which Dedicated Hosts are associated with it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OfferingId")]
    public string? OfferingId { get; init; }

    /// <summary>
    /// The payment option selected for this reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentOption")]
    public PaymentOptionHostReservation? PaymentOption { get; init; }

    /// <summary>
    /// The date and time that the reservation started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Start")]
    public DateTimeOffset? Start { get; init; }

    /// <summary>
    /// The state of the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateHostReservation? State { get; init; }

    /// <summary>
    /// The upfront price of the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpfrontPrice")]
    public string? UpfrontPrice { get; init; }

    /// <summary>
    /// Any tags assigned to the Dedicated Host Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(HostReservation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Count.ValueEquals(other.Count)
            && CurrencyCode.ValueEquals(other.CurrencyCode)
            && Duration.ValueEquals(other.Duration)
            && End.ValueEquals(other.End)
            && HostIdSet.ValueEquals(other.HostIdSet)
            && HostReservationId.ValueEquals(other.HostReservationId)
            && HourlyPrice.ValueEquals(other.HourlyPrice)
            && InstanceFamily.ValueEquals(other.InstanceFamily)
            && OfferingId.ValueEquals(other.OfferingId)
            && PaymentOption.ValueEquals(other.PaymentOption)
            && Start.ValueEquals(other.Start)
            && State.ValueEquals(other.State)
            && UpfrontPrice.ValueEquals(other.UpfrontPrice)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Count);
        hash.AddValue(CurrencyCode);
        hash.AddValue(Duration);
        hash.AddValue(End);
        hash.AddValue(HostIdSet);
        hash.AddValue(HostReservationId);
        hash.AddValue(HourlyPrice);
        hash.AddValue(InstanceFamily);
        hash.AddValue(OfferingId);
        hash.AddValue(PaymentOption);
        hash.AddValue(Start);
        hash.AddValue(State);
        hash.AddValue(UpfrontPrice);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
