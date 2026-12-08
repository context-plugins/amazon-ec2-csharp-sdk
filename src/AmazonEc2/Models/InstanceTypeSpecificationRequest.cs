using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InstanceTypeSpecificationRequest
{
    /// <summary>
    /// The instance types that the AMI supports. You can specify instance type names or use wildcard patterns (for example, t3.*). Constraints: Maximum 100 entries. Each entry must be 1-24 characters and match the pattern ^[A-Za-z0-9_.*-]+$. Consecutive wildcard characters (**) are not allowed. Entries must be unique within each list and across both lists; duplicate entries cause the request to fail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedInstanceTypes")]
    public IReadOnlyList<string>? SupportedInstanceTypes { get; init; }

    /// <summary>
    /// The instance types that the AMI does not support. You can specify instance type names or use wildcard patterns (for example, t3.*). Constraints: Maximum 100 entries. Each entry must be 1-24 characters and match the pattern ^[A-Za-z0-9_.*-]+$. Consecutive wildcard characters (**) are not allowed. Entries must be unique within each list and across both lists; duplicate entries cause the request to fail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnsupportedInstanceTypes")]
    public IReadOnlyList<string>? UnsupportedInstanceTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceTypeSpecificationRequest? other)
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
