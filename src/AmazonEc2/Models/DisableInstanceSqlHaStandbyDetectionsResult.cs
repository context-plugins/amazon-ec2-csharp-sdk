using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DisableInstanceSqlHaStandbyDetectionsResult
{
    /// <summary>
    /// Information about the instances that were disabled from SQL Server High Availability standby detection monitoring.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Instances")]
    public IReadOnlyList<RegisteredInstance>? Instances { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DisableInstanceSqlHaStandbyDetectionsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Instances.ValueEquals(other.Instances)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Instances);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
