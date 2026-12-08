using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record GetReservedInstancesExchangeQuoteResult
{
    /// <summary>
    /// The currency of the transaction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public string? CurrencyCode { get; init; }

    /// <summary>
    /// If true, the exchange is valid. If false, the exchange cannot be completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsValidExchange")]
    public bool? IsValidExchange { get; init; }

    /// <summary>
    /// The new end date of the reservation term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutputReservedInstancesWillExpireAt")]
    public DateTimeOffset? OutputReservedInstancesWillExpireAt { get; init; }

    /// <summary>
    /// The total true upfront charge for the exchange.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentDue")]
    public string? PaymentDue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstanceValueRollup")]
    public ReservationValue? ReservedInstanceValueRollup { get; init; }

    /// <summary>
    /// The configuration of your Convertible Reserved Instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstanceValueSet")]
    public IReadOnlyList<ReservedInstanceReservationValue>? ReservedInstanceValueSet { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetConfigurationValueRollup")]
    public ReservationValue? TargetConfigurationValueRollup { get; init; }

    /// <summary>
    /// The values of the target Convertible Reserved Instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetConfigurationValueSet")]
    public IReadOnlyList<TargetReservationValue>? TargetConfigurationValueSet { get; init; }

    /// <summary>
    /// Describes the reason why the exchange cannot be completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidationFailureReason")]
    public string? ValidationFailureReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetReservedInstancesExchangeQuoteResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CurrencyCode.ValueEquals(other.CurrencyCode)
            && IsValidExchange.ValueEquals(other.IsValidExchange)
            && OutputReservedInstancesWillExpireAt.ValueEquals(other.OutputReservedInstancesWillExpireAt)
            && PaymentDue.ValueEquals(other.PaymentDue)
            && ReservedInstanceValueRollup.ValueEquals(other.ReservedInstanceValueRollup)
            && ReservedInstanceValueSet.ValueEquals(other.ReservedInstanceValueSet)
            && TargetConfigurationValueRollup.ValueEquals(other.TargetConfigurationValueRollup)
            && TargetConfigurationValueSet.ValueEquals(other.TargetConfigurationValueSet)
            && ValidationFailureReason.ValueEquals(other.ValidationFailureReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CurrencyCode);
        hash.AddValue(IsValidExchange);
        hash.AddValue(OutputReservedInstancesWillExpireAt);
        hash.AddValue(PaymentDue);
        hash.AddValue(ReservedInstanceValueRollup);
        hash.AddValue(ReservedInstanceValueSet);
        hash.AddValue(TargetConfigurationValueRollup);
        hash.AddValue(TargetConfigurationValueSet);
        hash.AddValue(ValidationFailureReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
