using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeleteFleetsResult
{
    /// <summary>
    /// Information about the EC2 Fleets that are successfully deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessfulFleetDeletions")]
    public IReadOnlyList<DeleteFleetSuccessItem>? SuccessfulFleetDeletions { get; init; }

    /// <summary>
    /// Information about the EC2 Fleets that are not successfully deleted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnsuccessfulFleetDeletions")]
    public IReadOnlyList<DeleteFleetErrorItem>? UnsuccessfulFleetDeletions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteFleetsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulFleetDeletions.ValueEquals(other.SuccessfulFleetDeletions)
            && UnsuccessfulFleetDeletions.ValueEquals(other.UnsuccessfulFleetDeletions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulFleetDeletions);
        hash.AddValue(UnsuccessfulFleetDeletions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
