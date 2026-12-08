using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InstanceRequirementsWithMetadataRequest
{
    /// <summary>
    /// The architecture type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ArchitectureTypes")]
    public IReadOnlyList<ArchitectureType>? ArchitectureTypes { get; init; }

    /// <summary>
    /// The virtualization type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualizationTypes")]
    public IReadOnlyList<VirtualizationTypeAmazonElasticComputeCloudOperationsApi>? VirtualizationTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRequirements")]
    public InstanceRequirementsRequest? InstanceRequirements { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceRequirementsWithMetadataRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ArchitectureTypes.ValueEquals(other.ArchitectureTypes)
            && VirtualizationTypes.ValueEquals(other.VirtualizationTypes)
            && InstanceRequirements.ValueEquals(other.InstanceRequirements)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ArchitectureTypes);
        hash.AddValue(VirtualizationTypes);
        hash.AddValue(InstanceRequirements);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
