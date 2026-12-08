using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record CreateVolumePermissionModifications
{
    /// <summary>
    /// Adds the specified Amazon Web Services account ID or group to the list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Add")]
    public IReadOnlyList<CreateVolumePermission>? Add { get; init; }

    /// <summary>
    /// Removes the specified Amazon Web Services account ID or group from the list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Remove")]
    public IReadOnlyList<CreateVolumePermission>? Remove { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateVolumePermissionModifications? other)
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
