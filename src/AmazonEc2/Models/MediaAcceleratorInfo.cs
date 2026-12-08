using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record MediaAcceleratorInfo
{
    /// <summary>
    /// Describes the media accelerators for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Accelerators")]
    public IReadOnlyList<MediaDeviceInfo>? Accelerators { get; init; }

    /// <summary>
    /// The total size of the memory for the media accelerators for the instance type, in MiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalMediaMemoryInMiB")]
    public int? TotalMediaMemoryInMiB { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MediaAcceleratorInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Accelerators.ValueEquals(other.Accelerators)
            && TotalMediaMemoryInMiB.ValueEquals(other.TotalMediaMemoryInMiB)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Accelerators);
        hash.AddValue(TotalMediaMemoryInMiB);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
