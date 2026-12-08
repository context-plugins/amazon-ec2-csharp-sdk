using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record IntegrateServices
{
    /// <summary>
    /// Information about the integration with Amazon Athena.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AthenaIntegrations")]
    public IReadOnlyList<AthenaIntegration>? AthenaIntegrations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IntegrateServices? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AthenaIntegrations.ValueEquals(other.AthenaIntegrations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AthenaIntegrations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
