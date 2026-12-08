using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ReservedInstances
{
    /// <summary>
    /// The currency of the Reserved Instance. It's specified using ISO 4217 standard currency codes. At this time, the only supported currency is USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrencyCode")]
    public CurrencyCodeReservedInstances? CurrencyCode { get; init; }

    /// <summary>
    /// The tenancy of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTenancy")]
    public InstanceTenancyVariantUswtzl? InstanceTenancy { get; init; }

    /// <summary>
    /// The offering class of the Reserved Instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OfferingClass")]
    public OfferingClassReservedInstances? OfferingClass { get; init; }

    /// <summary>
    /// The Reserved Instance offering type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OfferingType")]
    public OfferingTypeVariantLrfedt? OfferingType { get; init; }

    /// <summary>
    /// The recurring charge tag assigned to the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RecurringCharges")]
    public IReadOnlyList<RecurringCharge>? RecurringCharges { get; init; }

    /// <summary>
    /// The scope of the Reserved Instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scope")]
    public ScopeReservedInstances? Scope { get; init; }

    /// <summary>
    /// Any tags assigned to the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the Availability Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZoneId")]
    public string? AvailabilityZoneId { get; init; }

    /// <summary>
    /// The ID of the Reserved Instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReservedInstancesId")]
    public string? ReservedInstancesId { get; init; }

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
    /// The date and time the Reserved Instance started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Start")]
    public DateTimeOffset? Start { get; init; }

    /// <summary>
    /// The time when the Reserved Instance expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("End")]
    public DateTimeOffset? End { get; init; }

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
    /// The number of reservations purchased.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceCount")]
    public int? InstanceCount { get; init; }

    /// <summary>
    /// The Reserved Instance product platform description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductDescription")]
    public ProductDescriptionVariantTtlxai? ProductDescription { get; init; }

    /// <summary>
    /// The state of the Reserved Instance purchase.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateReservedInstances? State { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReservedInstances? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CurrencyCode.ValueEquals(other.CurrencyCode)
            && InstanceTenancy.ValueEquals(other.InstanceTenancy)
            && OfferingClass.ValueEquals(other.OfferingClass)
            && OfferingType.ValueEquals(other.OfferingType)
            && RecurringCharges.ValueEquals(other.RecurringCharges)
            && Scope.ValueEquals(other.Scope)
            && Tags.ValueEquals(other.Tags)
            && AvailabilityZoneId.ValueEquals(other.AvailabilityZoneId)
            && ReservedInstancesId.ValueEquals(other.ReservedInstancesId)
            && InstanceType.ValueEquals(other.InstanceType)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && Start.ValueEquals(other.Start)
            && End.ValueEquals(other.End)
            && Duration.ValueEquals(other.Duration)
            && UsagePrice.ValueEquals(other.UsagePrice)
            && FixedPrice.ValueEquals(other.FixedPrice)
            && InstanceCount.ValueEquals(other.InstanceCount)
            && ProductDescription.ValueEquals(other.ProductDescription)
            && State.ValueEquals(other.State)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CurrencyCode);
        hash.AddValue(InstanceTenancy);
        hash.AddValue(OfferingClass);
        hash.AddValue(OfferingType);
        hash.AddValue(RecurringCharges);
        hash.AddValue(Scope);
        hash.AddValue(Tags);
        hash.AddValue(AvailabilityZoneId);
        hash.AddValue(ReservedInstancesId);
        hash.AddValue(InstanceType);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(Start);
        hash.AddValue(End);
        hash.AddValue(Duration);
        hash.AddValue(UsagePrice);
        hash.AddValue(FixedPrice);
        hash.AddValue(InstanceCount);
        hash.AddValue(ProductDescription);
        hash.AddValue(State);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
