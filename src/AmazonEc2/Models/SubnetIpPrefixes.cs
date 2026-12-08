using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record SubnetIpPrefixes
{
    /// <summary>
    /// ID of the subnet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// Array of SubnetIpPrefixes objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpPrefixes")]
    public IReadOnlyList<string>? IpPrefixes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SubnetIpPrefixes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubnetId.ValueEquals(other.SubnetId)
            && IpPrefixes.ValueEquals(other.IpPrefixes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubnetId);
        hash.AddValue(IpPrefixes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
