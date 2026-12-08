using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InstanceTagNotificationAttribute
{
    /// <summary>
    /// The registered tag keys.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTagKeys")]
    public IReadOnlyList<string>? InstanceTagKeys { get; init; }

    /// <summary>
    /// Indicates wheter all tag keys in the current Region are registered to appear in scheduled event notifications. true indicates that all tag keys in the current Region are registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeAllTagsOfInstance")]
    public bool? IncludeAllTagsOfInstance { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceTagNotificationAttribute? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceTagKeys.ValueEquals(other.InstanceTagKeys)
            && IncludeAllTagsOfInstance.ValueEquals(other.IncludeAllTagsOfInstance)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceTagKeys);
        hash.AddValue(IncludeAllTagsOfInstance);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
