using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CapacityReservationModificationQuote
{
    /// <summary>
    /// The ID of the modification quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationModificationQuoteId")]
    public string? CapacityReservationModificationQuoteId { get; init; }

    /// <summary>
    /// The ID of the Capacity Reservation associated with the modification quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationId")]
    public string? CapacityReservationId { get; init; }

    /// <summary>
    /// The date and time at which the modification quote was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateTime")]
    public DateTimeOffset? CreateTime { get; init; }

    /// <summary>
    /// The date and time at which the modification quote expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationTime")]
    public DateTimeOffset? ExpirationTime { get; init; }

    /// <summary>
    /// The state of the modification quote itself. Possible values are: active - The quote can still be used. expired - The quote can no longer be used. A quote becomes expired at its expirationTime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuoteState")]
    public QuoteStateCapacityReservationModificationQuote? QuoteState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentConfiguration")]
    public ModificationQuoteCurrentConfiguration? CurrentConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ModificationTerms")]
    public ModificationTerms? ModificationTerms { get; init; }

    /// <summary>
    /// The tags assigned to the modification quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacityReservationModificationQuote? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityReservationModificationQuoteId.ValueEquals(other.CapacityReservationModificationQuoteId)
            && CapacityReservationId.ValueEquals(other.CapacityReservationId)
            && CreateTime.ValueEquals(other.CreateTime)
            && ExpirationTime.ValueEquals(other.ExpirationTime)
            && QuoteState.ValueEquals(other.QuoteState)
            && CurrentConfiguration.ValueEquals(other.CurrentConfiguration)
            && ModificationTerms.ValueEquals(other.ModificationTerms)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityReservationModificationQuoteId);
        hash.AddValue(CapacityReservationId);
        hash.AddValue(CreateTime);
        hash.AddValue(ExpirationTime);
        hash.AddValue(QuoteState);
        hash.AddValue(CurrentConfiguration);
        hash.AddValue(ModificationTerms);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
