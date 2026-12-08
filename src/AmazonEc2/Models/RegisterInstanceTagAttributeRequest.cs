using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RegisterInstanceTagAttributeRequest
{
    /// <summary>
    /// Indicates whether to register all tag keys in the current Region. Specify true to register all tag keys.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeAllTagsOfInstance")]
    public bool? IncludeAllTagsOfInstance { get; init; }

    /// <summary>
    /// The tag keys to register.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTagKeys")]
    public IReadOnlyList<string>? InstanceTagKeys { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RegisterInstanceTagAttributeRequest? other)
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
