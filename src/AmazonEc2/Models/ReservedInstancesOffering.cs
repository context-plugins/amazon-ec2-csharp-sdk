using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ReservedInstancesOffering
{
    /// <summary>
    /// The currency of the Reserved Instance offering you are purchasing. It's specified using ISO 4217 standard currency codes. At this time, the only supported currency is USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public CurrencyCodeReservedInstancesOffering? CurrencyCode { get; init; }

    /// <summary>
    /// The tenancy of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTenancy")]
    public InstanceTenancyVariantUswtzl? InstanceTenancy { get; init; }

    /// <summary>
    /// Indicates whether the offering is available through the Reserved Instance Marketplace (resale) or Amazon Web Services. If it's a Reserved Instance Marketplace offering, this is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marketplace")]
    public bool? Marketplace { get; init; }

    /// <summary>
    /// If convertible it can be exchanged for Reserved Instances of the same or higher monetary value, with different configurations. If standard, it is not possible to perform an exchange.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OfferingClass")]
    public OfferingClassReservedInstancesOffering? OfferingClass { get; init; }

    /// <summary>
    /// The Reserved Instance offering type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OfferingType")]
    public OfferingTypeVariantLrfedt? OfferingType { get; init; }

    /// <summary>
    /// The pricing details of the Reserved Instance offering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PricingDetails")]
    public IReadOnlyList<PricingDetail>? PricingDetails { get; init; }

    /// <summary>
    /// The recurring charge tag assigned to the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringCharges")]
    public IReadOnlyList<RecurringCharge>? RecurringCharges { get; init; }

    /// <summary>
    /// Whether the Reserved Instance is applied to instances in a Region or an Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scope")]
    public ScopeReservedInstancesOffering? Scope { get; init; }

    /// <summary>
    /// The ID of the Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The ID of the Reserved Instance offering. This is the offering ID used in GetReservedInstancesExchangeQuote to confirm that an exchange can be made.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstancesOfferingId")]
    public string? ReservedInstancesOfferingId { get; init; }

    /// <summary>
    /// The instance type on which the Reserved Instance can be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeVariantBvkdml? InstanceType { get; init; }

    /// <summary>
    /// The Availability Zone in which the Reserved Instance can be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The duration of the Reserved Instance, in seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Duration")]
    public int? Duration { get; init; }

    /// <summary>
    /// The usage price of the Reserved Instance, per hour.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsagePrice")]
    public double? UsagePrice { get; init; }

    /// <summary>
    /// The purchase price of the Reserved Instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FixedPrice")]
    public double? FixedPrice { get; init; }

    /// <summary>
    /// The Reserved Instance product platform description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductDescription")]
    public ProductDescriptionVariantTtlxai? ProductDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReservedInstancesOffering? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CurrencyCode.ValueEquals(other.CurrencyCode)
            && InstanceTenancy.ValueEquals(other.InstanceTenancy)
            && Marketplace.ValueEquals(other.Marketplace)
            && OfferingClass.ValueEquals(other.OfferingClass)
            && OfferingType.ValueEquals(other.OfferingType)
            && PricingDetails.ValueEquals(other.PricingDetails)
            && RecurringCharges.ValueEquals(other.RecurringCharges)
            && Scope.ValueEquals(other.Scope)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && ReservedInstancesOfferingId.ValueEquals(other.ReservedInstancesOfferingId)
            && InstanceType.ValueEquals(other.InstanceType)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && Duration.ValueEquals(other.Duration)
            && UsagePrice.ValueEquals(other.UsagePrice)
            && FixedPrice.ValueEquals(other.FixedPrice)
            && ProductDescription.ValueEquals(other.ProductDescription)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CurrencyCode);
        hash.AddValue(InstanceTenancy);
        hash.AddValue(Marketplace);
        hash.AddValue(OfferingClass);
        hash.AddValue(OfferingType);
        hash.AddValue(PricingDetails);
        hash.AddValue(RecurringCharges);
        hash.AddValue(Scope);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(ReservedInstancesOfferingId);
        hash.AddValue(InstanceType);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(Duration);
        hash.AddValue(UsagePrice);
        hash.AddValue(FixedPrice);
        hash.AddValue(ProductDescription);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
