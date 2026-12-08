using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record AvailableCapacity
{
    /// <summary>
    /// The number of instances that can be launched onto the Dedicated Host depending on the host's available capacity. For Dedicated Hosts that support multiple instance types, this parameter represents the number of instances for each instance size that is supported on the host.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableInstanceCapacity")]
    public IReadOnlyList<InstanceCapacity>? AvailableInstanceCapacity { get; init; }

    /// <summary>
    /// The number of vCPUs available for launching instances onto the Dedicated Host.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailableVCpus")]
    public int? AvailableVCpus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AvailableCapacity? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AvailableInstanceCapacity.ValueEquals(other.AvailableInstanceCapacity)
            && AvailableVCpus.ValueEquals(other.AvailableVCpus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AvailableInstanceCapacity);
        hash.AddValue(AvailableVCpus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
