using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record GetImageAncestryResult
{
    /// <summary>
    /// A list of entries in the AMI ancestry chain, from the specified AMI to the root AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageAncestryEntries")]
    public IReadOnlyList<ImageAncestryEntry>? ImageAncestryEntries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetImageAncestryResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ImageAncestryEntries.ValueEquals(other.ImageAncestryEntries)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ImageAncestryEntries);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
