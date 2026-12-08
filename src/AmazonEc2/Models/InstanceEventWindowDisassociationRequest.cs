using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InstanceEventWindowDisassociationRequest
{
    /// <summary>
    /// The IDs of the instances to disassociate from the event window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceIds")]
    public IReadOnlyList<string>? InstanceIds { get; init; }

    /// <summary>
    /// The instance tags to disassociate from the event window. Any instances associated with the tags will be disassociated from the event window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTags")]
    public IReadOnlyList<Tag>? InstanceTags { get; init; }

    /// <summary>
    /// The IDs of the Dedicated Hosts to disassociate from the event window.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DedicatedHostIds")]
    public IReadOnlyList<string>? DedicatedHostIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceEventWindowDisassociationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceIds.ValueEquals(other.InstanceIds)
            && InstanceTags.ValueEquals(other.InstanceTags)
            && DedicatedHostIds.ValueEquals(other.DedicatedHostIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceIds);
        hash.AddValue(InstanceTags);
        hash.AddValue(DedicatedHostIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
