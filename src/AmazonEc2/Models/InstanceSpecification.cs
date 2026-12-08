using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InstanceSpecification
{
    /// <summary>
    /// The instance to specify which volumes should be snapshotted.
    /// </summary>
    [JsonPropertyName("InstanceId")]
    public required string InstanceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Excludes the root volume from being snapshotted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeBootVolume")]
    public bool? ExcludeBootVolume { get; init; }

    /// <summary>
    /// The IDs of the data (non-root) volumes to exclude from the multi-volume snapshot set. If you specify the ID of the root volume, the request fails. To exclude the root volume, use ExcludeBootVolume. You can specify up to 40 volume IDs per request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludeDataVolumeIds")]
    public IReadOnlyList<string>? ExcludeDataVolumeIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceId.ValueEquals(other.InstanceId)
            && ExcludeBootVolume.ValueEquals(other.ExcludeBootVolume)
            && ExcludeDataVolumeIds.ValueEquals(other.ExcludeDataVolumeIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceId);
        hash.AddValue(ExcludeBootVolume);
        hash.AddValue(ExcludeDataVolumeIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
