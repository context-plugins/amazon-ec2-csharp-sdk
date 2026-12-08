using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record PurchaseHostReservationResult
{
    /// <summary>
    /// Unique, case-sensitive identifier that you provide to ensure the idempotency of the request. For more information, see Ensuring Idempotency.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// The currency in which the totalUpfrontPrice and totalHourlyPrice amounts are specified. At this time, the only supported currency is USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public CurrencyCodeVariantEbcave? CurrencyCode { get; init; }

    /// <summary>
    /// Describes the details of the purchase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Purchase")]
    public IReadOnlyList<Purchase>? Purchase { get; init; }

    /// <summary>
    /// The total hourly price of the reservation calculated per hour.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalHourlyPrice")]
    public string? TotalHourlyPrice { get; init; }

    /// <summary>
    /// The total amount charged to your account when you purchase the reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalUpfrontPrice")]
    public string? TotalUpfrontPrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PurchaseHostReservationResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ClientToken.ValueEquals(other.ClientToken)
            && CurrencyCode.ValueEquals(other.CurrencyCode)
            && Purchase.ValueEquals(other.Purchase)
            && TotalHourlyPrice.ValueEquals(other.TotalHourlyPrice)
            && TotalUpfrontPrice.ValueEquals(other.TotalUpfrontPrice)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ClientToken);
        hash.AddValue(CurrencyCode);
        hash.AddValue(Purchase);
        hash.AddValue(TotalHourlyPrice);
        hash.AddValue(TotalUpfrontPrice);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
