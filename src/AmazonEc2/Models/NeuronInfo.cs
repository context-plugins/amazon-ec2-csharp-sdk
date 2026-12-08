using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record NeuronInfo
{
    /// <summary>
    /// Describes the neuron accelerators for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NeuronDevices")]
    public IReadOnlyList<NeuronDeviceInfo>? NeuronDevices { get; init; }

    /// <summary>
    /// The total size of the memory for the neuron accelerators for the instance type, in MiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalNeuronDeviceMemoryInMiB")]
    public int? TotalNeuronDeviceMemoryInMiB { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NeuronInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NeuronDevices.ValueEquals(other.NeuronDevices)
            && TotalNeuronDeviceMemoryInMiB.ValueEquals(other.TotalNeuronDeviceMemoryInMiB)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NeuronDevices);
        hash.AddValue(TotalNeuronDeviceMemoryInMiB);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
