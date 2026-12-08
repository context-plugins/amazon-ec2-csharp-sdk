using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DeregisterInstanceTagAttributeRequest
{
    /// <summary>
    /// Indicates whether to deregister all tag keys in the current Region. Specify false to deregister all tag keys.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeAllTagsOfInstance")]
    public bool? IncludeAllTagsOfInstance { get; init; }

    /// <summary>
    /// Information about the tag keys to deregister.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTagKeys")]
    public IReadOnlyList<string>? InstanceTagKeys { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeregisterInstanceTagAttributeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IncludeAllTagsOfInstance.ValueEquals(other.IncludeAllTagsOfInstance)
            && InstanceTagKeys.ValueEquals(other.InstanceTagKeys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IncludeAllTagsOfInstance);
        hash.AddValue(InstanceTagKeys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
