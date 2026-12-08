using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DhcpOptions
{
    /// <summary>
    /// The ID of the Amazon Web Services account that owns the DHCP options set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// Any tags assigned to the DHCP options set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the set of DHCP options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DhcpOptionsId")]
    public string? DhcpOptionsId { get; init; }

    /// <summary>
    /// The DHCP options in the set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DhcpConfigurations")]
    public IReadOnlyList<DhcpConfiguration>? DhcpConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DhcpOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OwnerId.ValueEquals(other.OwnerId)
            && Tags.ValueEquals(other.Tags)
            && DhcpOptionsId.ValueEquals(other.DhcpOptionsId)
            && DhcpConfigurations.ValueEquals(other.DhcpConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OwnerId);
        hash.AddValue(Tags);
        hash.AddValue(DhcpOptionsId);
        hash.AddValue(DhcpConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
