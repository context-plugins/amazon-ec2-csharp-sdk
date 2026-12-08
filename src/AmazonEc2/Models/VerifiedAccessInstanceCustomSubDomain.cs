using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VerifiedAccessInstanceCustomSubDomain
{
    /// <summary>
    /// The subdomain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubDomain")]
    public string? SubDomain { get; init; }

    /// <summary>
    /// The name servers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Nameservers")]
    public IReadOnlyList<string>? Nameservers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VerifiedAccessInstanceCustomSubDomain? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubDomain.ValueEquals(other.SubDomain)
            && Nameservers.ValueEquals(other.Nameservers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubDomain);
        hash.AddValue(Nameservers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
