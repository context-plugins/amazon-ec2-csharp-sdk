using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityReservationCancellationQuote
{
    /// <summary>
    /// The ID of the cancellation quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationCancellationQuoteId")]
    public string? CapacityReservationCancellationQuoteId { get; init; }

    /// <summary>
    /// The ID of the Capacity Reservation associated with the cancellation quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationId")]
    public string? CapacityReservationId { get; init; }

    /// <summary>
    /// The date and time at which the cancellation quote was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// The date and time at which the cancellation quote expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationTime")]
    public DateTimeOffset? ExpirationTime { get; init; }

    /// <summary>
    /// The state of the cancellation quote. Possible values include pending, active, and expired.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuoteState")]
    public QuoteState? QuoteState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentConfiguration")]
    public CapacityReservationConfiguration? CurrentConfiguration { get; init; }

    /// <summary>
    /// The cancellation terms associated with the quote, including the fee type and charge details.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CancellationTerms")]
    public IReadOnlyList<CancellationTerms>? CancellationTerms { get; init; }

    /// <summary>
    /// The tags assigned to the cancellation quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityReservationCancellationQuote? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityReservationCancellationQuoteId.ValueEquals(other.CapacityReservationCancellationQuoteId)
            && CapacityReservationId.ValueEquals(other.CapacityReservationId)
            && CreateTime.ValueEquals(other.CreateTime)
            && ExpirationTime.ValueEquals(other.ExpirationTime)
            && QuoteState.ValueEquals(other.QuoteState)
            && CurrentConfiguration.ValueEquals(other.CurrentConfiguration)
            && CancellationTerms.ValueEquals(other.CancellationTerms)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityReservationCancellationQuoteId);
        hash.AddValue(CapacityReservationId);
        hash.AddValue(CreateTime);
        hash.AddValue(ExpirationTime);
        hash.AddValue(QuoteState);
        hash.AddValue(CurrentConfiguration);
        hash.AddValue(CancellationTerms);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
