using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeregisterImageResult
{
    /// <summary>
    /// Returns true if the request succeeds; otherwise, it returns an error.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Return")]
    public bool? Return { get; init; }

    /// <summary>
    /// The deletion result for each snapshot associated with the AMI, including the snapshot ID and its success or error code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeleteSnapshotResults")]
    public IReadOnlyList<DeleteSnapshotReturnCode>? DeleteSnapshotResults { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeregisterImageResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Return.ValueEquals(other.Return)
            && DeleteSnapshotResults.ValueEquals(other.DeleteSnapshotResults)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Return);
        hash.AddValue(DeleteSnapshotResults);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
