using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record Region
{
    /// <summary>
    /// The Region opt-in status. The possible values are opt-in-not-required, opted-in, and not-opted-in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OptInStatus")]
    public string? OptInStatus { get; init; }

    /// <summary>
    /// The geography information for the Region. The geography is returned as a list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Geography")]
    public IReadOnlyList<RegionGeography>? Geography { get; init; }

    /// <summary>
    /// The name of the Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RegionName")]
    public string? RegionName { get; init; }

    /// <summary>
    /// The Region service endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoint")]
    public string? Endpoint { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Region? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OptInStatus.ValueEquals(other.OptInStatus)
            && Geography.ValueEquals(other.Geography)
            && RegionName.ValueEquals(other.RegionName)
            && Endpoint.ValueEquals(other.Endpoint)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OptInStatus);
        hash.AddValue(Geography);
        hash.AddValue(RegionName);
        hash.AddValue(Endpoint);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
