using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ModifyHostsResult
{
    /// <summary>
    /// The IDs of the Dedicated Hosts that were successfully modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Successful")]
    public IReadOnlyList<string>? Successful { get; init; }

    /// <summary>
    /// The IDs of the Dedicated Hosts that could not be modified. Check whether the setting you requested can be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Unsuccessful")]
    public IReadOnlyList<UnsuccessfulItem>? Unsuccessful { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyHostsResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Successful.ValueEquals(other.Successful)
            && Unsuccessful.ValueEquals(other.Unsuccessful)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Successful);
        hash.AddValue(Unsuccessful);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
