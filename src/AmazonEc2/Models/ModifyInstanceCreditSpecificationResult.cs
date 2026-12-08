using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ModifyInstanceCreditSpecificationResult
{
    /// <summary>
    /// Information about the instances whose credit option for CPU usage was successfully modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessfulInstanceCreditSpecifications")]
    public IReadOnlyList<SuccessfulInstanceCreditSpecificationItem>? SuccessfulInstanceCreditSpecifications { get; init; }

    /// <summary>
    /// Information about the instances whose credit option for CPU usage was not modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnsuccessfulInstanceCreditSpecifications")]
    public IReadOnlyList<UnsuccessfulInstanceCreditSpecificationItem>? UnsuccessfulInstanceCreditSpecifications { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyInstanceCreditSpecificationResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulInstanceCreditSpecifications.ValueEquals(other.SuccessfulInstanceCreditSpecifications)
            && UnsuccessfulInstanceCreditSpecifications.ValueEquals(other.UnsuccessfulInstanceCreditSpecifications)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulInstanceCreditSpecifications);
        hash.AddValue(UnsuccessfulInstanceCreditSpecifications);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
