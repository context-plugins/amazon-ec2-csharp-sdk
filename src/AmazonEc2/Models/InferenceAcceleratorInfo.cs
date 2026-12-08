using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InferenceAcceleratorInfo
{
    /// <summary>
    /// Describes the Inference accelerators for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Accelerators")]
    public IReadOnlyList<InferenceDeviceInfo>? Accelerators { get; init; }

    /// <summary>
    /// The total size of the memory for the inference accelerators for the instance type, in MiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalInferenceMemoryInMiB")]
    public int? TotalInferenceMemoryInMiB { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InferenceAcceleratorInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Accelerators.ValueEquals(other.Accelerators)
            && TotalInferenceMemoryInMiB.ValueEquals(other.TotalInferenceMemoryInMiB)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Accelerators);
        hash.AddValue(TotalInferenceMemoryInMiB);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
