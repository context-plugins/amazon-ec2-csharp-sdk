using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record FpgaInfo
{
    /// <summary>
    /// Describes the FPGAs for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fpgas")]
    public IReadOnlyList<FpgaDeviceInfo>? Fpgas { get; init; }

    /// <summary>
    /// The total memory of all FPGA accelerators for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalFpgaMemoryInMiB")]
    public int? TotalFpgaMemoryInMiB { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FpgaInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Fpgas.ValueEquals(other.Fpgas)
            && TotalFpgaMemoryInMiB.ValueEquals(other.TotalFpgaMemoryInMiB)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Fpgas);
        hash.AddValue(TotalFpgaMemoryInMiB);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
