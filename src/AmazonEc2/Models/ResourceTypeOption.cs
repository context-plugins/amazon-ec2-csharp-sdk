using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ResourceTypeOption
{
    /// <summary>
    /// The name of the option. For ec2:Instance: Specify state-name - The current state of the EC2 instance. For ec2:LaunchTemplate: Specify version-depth - The number of launch template versions to check, starting from the most recent version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OptionName")]
    public OptionName? OptionName { get; init; }

    /// <summary>
    /// A value for the specified option. For state-name: Valid values: pending | running | shutting-down | terminated | stopping | stopped Default: All states For version-depth: Valid values: Integers between 1 and 10000 Default: 10
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OptionValues")]
    public IReadOnlyList<string>? OptionValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResourceTypeOption? other)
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
