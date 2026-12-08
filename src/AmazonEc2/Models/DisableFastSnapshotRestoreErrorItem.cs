using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DisableFastSnapshotRestoreErrorItem
{
    /// <summary>
    /// The ID of the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotId")]
    public string? SnapshotId { get; init; }

    /// <summary>
    /// The errors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FastSnapshotRestoreStateErrors")]
    public IReadOnlyList<DisableFastSnapshotRestoreStateErrorItem>? FastSnapshotRestoreStateErrors { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DisableFastSnapshotRestoreErrorItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SnapshotId.ValueEquals(other.SnapshotId)
            && FastSnapshotRestoreStateErrors.ValueEquals(other.FastSnapshotRestoreStateErrors)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SnapshotId);
        hash.AddValue(FastSnapshotRestoreStateErrors);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
