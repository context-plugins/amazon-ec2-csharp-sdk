using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ImageUsageResourceTypeOptionRequest
{
    /// <summary>
    /// The name of the option. Valid value: version-depth - The number of launch template versions to check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OptionName")]
    public string? OptionName { get; init; }

    /// <summary>
    /// A value for the specified option. Valid values: Integers between 1 and 10000 Default: 20
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OptionValues")]
    public IReadOnlyList<string>? OptionValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImageUsageResourceTypeOptionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OptionName.ValueEquals(other.OptionName)
            && OptionValues.ValueEquals(other.OptionValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OptionName);
        hash.AddValue(OptionValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
