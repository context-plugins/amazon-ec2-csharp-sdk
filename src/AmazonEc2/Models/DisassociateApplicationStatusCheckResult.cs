using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DisassociateApplicationStatusCheckResult
{
    /// <summary>
    /// The associations that were successfully removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessfulResults")]
    public IReadOnlyList<SuccessfulAssociationResponseObject>? SuccessfulResults { get; init; }

    /// <summary>
    /// The associations that failed to be removed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnsuccessfulResults")]
    public IReadOnlyList<UnsuccessfulAssociationResponseObject>? UnsuccessfulResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DisassociateApplicationStatusCheckResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulResults.ValueEquals(other.SuccessfulResults)
            && UnsuccessfulResults.ValueEquals(other.UnsuccessfulResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulResults);
        hash.AddValue(UnsuccessfulResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
