using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record GetCapacityManagerSupportabilityScoresResult
{
    /// <summary>
    /// The score for all instance type and Availability Zone combinations in the request together. A high aggregate score with lower individual scores means that no single combination can support the full request, but the combinations together can.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AggregateScore")]
    public AggregateScore? AggregateScore { get; init; }

    /// <summary>
    /// The score for each instance type and Availability Zone combination in the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityManagerSupportabilityScores")]
    public IReadOnlyList<CapacityManagerSupportabilityScore>? CapacityManagerSupportabilityScores { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCapacityManagerSupportabilityScoresResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AggregateScore.ValueEquals(other.AggregateScore)
            && CapacityManagerSupportabilityScores.ValueEquals(other.CapacityManagerSupportabilityScores)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AggregateScore);
        hash.AddValue(CapacityManagerSupportabilityScores);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
