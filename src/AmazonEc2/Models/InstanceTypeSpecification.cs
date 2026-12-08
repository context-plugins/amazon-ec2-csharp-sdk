using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InstanceTypeSpecification
{
    /// <summary>
    /// The instance types that the AMI supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedInstanceTypes")]
    public IReadOnlyList<InstanceTypeItem>? SupportedInstanceTypes { get; init; }

    /// <summary>
    /// The instance types that the AMI does not support.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnsupportedInstanceTypes")]
    public IReadOnlyList<InstanceTypeItem>? UnsupportedInstanceTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceTypeSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SupportedInstanceTypes.ValueEquals(other.SupportedInstanceTypes)
            && UnsupportedInstanceTypes.ValueEquals(other.UnsupportedInstanceTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SupportedInstanceTypes);
        hash.AddValue(UnsupportedInstanceTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
