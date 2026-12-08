using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record GpuInfo
{
    /// <summary>
    /// Describes the GPU accelerators for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Gpus")]
    public IReadOnlyList<GpuDeviceInfo>? Gpus { get; init; }

    /// <summary>
    /// The total size of the memory for the GPU accelerators for the instance type, in MiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalGpuMemoryInMiB")]
    public int? TotalGpuMemoryInMiB { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GpuInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Gpus.ValueEquals(other.Gpus)
            && TotalGpuMemoryInMiB.ValueEquals(other.TotalGpuMemoryInMiB)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Gpus);
        hash.AddValue(TotalGpuMemoryInMiB);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
