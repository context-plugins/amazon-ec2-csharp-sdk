using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record PrincipalIdFormat
{
    /// <summary>
    /// PrincipalIdFormatARN description
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// PrincipalIdFormatStatuses description
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Statuses")]
    public IReadOnlyList<IdFormat>? Statuses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PrincipalIdFormat? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Statuses.ValueEquals(other.Statuses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Statuses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
