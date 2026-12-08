using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ImageUsageResourceTypeRequest
{
    /// <summary>
    /// The resource type. Valid values: ec2:Instance | ec2:LaunchTemplate
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceType")]
    public string? ResourceType { get; init; }

    /// <summary>
    /// The options that affect the scope of the report. Valid only when ResourceType is ec2:LaunchTemplate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceTypeOptions")]
    public IReadOnlyList<ImageUsageResourceTypeOptionRequest>? ResourceTypeOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImageUsageResourceTypeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceType.ValueEquals(other.ResourceType)
            && ResourceTypeOptions.ValueEquals(other.ResourceTypeOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceType);
        hash.AddValue(ResourceTypeOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
