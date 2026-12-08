using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record MacHost
{
    /// <summary>
    /// The EC2 Mac Dedicated Host ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostId")]
    public string? HostId { get; init; }

    /// <summary>
    /// The latest macOS versions that the EC2 Mac Dedicated Host can launch without being upgraded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MacOSLatestSupportedVersions")]
    public IReadOnlyList<string>? MacOsLatestSupportedVersions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(MacHost? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HostId.ValueEquals(other.HostId)
            && MacOsLatestSupportedVersions.ValueEquals(other.MacOsLatestSupportedVersions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HostId);
        hash.AddValue(MacOsLatestSupportedVersions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
