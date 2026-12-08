using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record EnableFastSnapshotRestoresResult
{
    /// <summary>
    /// Information about the snapshots for which fast snapshot restores were successfully enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Successful")]
    public IReadOnlyList<EnableFastSnapshotRestoreSuccessItem>? Successful { get; init; }

    /// <summary>
    /// Information about the snapshots for which fast snapshot restores could not be enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unsuccessful")]
    public IReadOnlyList<EnableFastSnapshotRestoreErrorItem>? Unsuccessful { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnableFastSnapshotRestoresResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Successful.ValueEquals(other.Successful)
            && Unsuccessful.ValueEquals(other.Unsuccessful)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Successful);
        hash.AddValue(Unsuccessful);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
