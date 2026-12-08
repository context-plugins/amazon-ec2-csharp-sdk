using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record GetHostReservationPurchasePreviewResult
{
    /// <summary>
    /// The currency in which the totalUpfrontPrice and totalHourlyPrice amounts are specified. At this time, the only supported currency is USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public CurrencyCodeVariantEbcave? CurrencyCode { get; init; }

    /// <summary>
    /// The purchase information of the Dedicated Host reservation and the Dedicated Hosts associated with it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Purchase")]
    public IReadOnlyList<Purchase>? Purchase { get; init; }

    /// <summary>
    /// The potential total hourly price of the reservation per hour.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalHourlyPrice")]
    public string? TotalHourlyPrice { get; init; }

    /// <summary>
    /// The potential total upfront price. This is billed immediately.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalUpfrontPrice")]
    public string? TotalUpfrontPrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetHostReservationPurchasePreviewResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CurrencyCode.ValueEquals(other.CurrencyCode)
            && Purchase.ValueEquals(other.Purchase)
            && TotalHourlyPrice.ValueEquals(other.TotalHourlyPrice)
            && TotalUpfrontPrice.ValueEquals(other.TotalUpfrontPrice)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CurrencyCode);
        hash.AddValue(Purchase);
        hash.AddValue(TotalHourlyPrice);
        hash.AddValue(TotalUpfrontPrice);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
