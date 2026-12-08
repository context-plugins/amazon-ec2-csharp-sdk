using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CancelSpotFleetRequestsResponse
{
    /// <summary>
    /// Information about the Spot Fleet requests that are successfully canceled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SuccessfulFleetRequests")]
    public IReadOnlyList<CancelSpotFleetRequestsSuccessItem>? SuccessfulFleetRequests { get; init; }

    /// <summary>
    /// Information about the Spot Fleet requests that are not successfully canceled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnsuccessfulFleetRequests")]
    public IReadOnlyList<CancelSpotFleetRequestsErrorItem>? UnsuccessfulFleetRequests { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CancelSpotFleetRequestsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SuccessfulFleetRequests.ValueEquals(other.SuccessfulFleetRequests)
            && UnsuccessfulFleetRequests.ValueEquals(other.UnsuccessfulFleetRequests)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SuccessfulFleetRequests);
        hash.AddValue(UnsuccessfulFleetRequests);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
