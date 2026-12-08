using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record CreateVerifiedAccessEndpointCidrOptions
{
    /// <summary>
    /// The protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Protocol")]
    public ProtocolAmazonElasticComputeCloudVerifiedAccessEndpointApi? Protocol { get; init; }

    /// <summary>
    /// The IDs of the subnets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    /// <summary>
    /// The CIDR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Cidr")]
    public string? Cidr { get; init; }

    /// <summary>
    /// The port ranges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PortRanges")]
    public IReadOnlyList<CreateVerifiedAccessEndpointPortRange>? PortRanges { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateVerifiedAccessEndpointCidrOptions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Protocol.ValueEquals(other.Protocol)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && Cidr.ValueEquals(other.Cidr)
            && PortRanges.ValueEquals(other.PortRanges)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Protocol);
        hash.AddValue(SubnetIds);
        hash.AddValue(Cidr);
        hash.AddValue(PortRanges);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
