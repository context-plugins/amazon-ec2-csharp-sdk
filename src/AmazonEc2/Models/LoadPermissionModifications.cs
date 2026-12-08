using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record LoadPermissionModifications
{
    /// <summary>
    /// The load permissions to add.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Add")]
    public IReadOnlyList<LoadPermissionRequest>? Add { get; init; }

    /// <summary>
    /// The load permissions to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Remove")]
    public IReadOnlyList<LoadPermissionRequest>? Remove { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LoadPermissionModifications? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Add.ValueEquals(other.Add)
            && Remove.ValueEquals(other.Remove)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Add);
        hash.AddValue(Remove);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
