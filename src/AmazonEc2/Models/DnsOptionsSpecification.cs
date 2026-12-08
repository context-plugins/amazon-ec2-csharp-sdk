using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record DnsOptionsSpecification
{
    /// <summary>
    /// The DNS records created for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DnsRecordIpType")]
    public DnsRecordIpType? DnsRecordIpType { get; init; }

    /// <summary>
    /// Indicates whether to enable private DNS only for inbound endpoints. This option is available only for services that support both gateway and interface endpoints. It routes traffic that originates from the VPC to the gateway endpoint and traffic that originates from on-premises to the interface endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsOnlyForInboundResolverEndpoint")]
    public bool? PrivateDnsOnlyForInboundResolverEndpoint { get; init; }

    /// <summary>
    /// The preference for which private domains have a private hosted zone created for and associated with the specified VPC. Only supported when private DNS is enabled and when the VPC endpoint type is ServiceNetwork or Resource. ALL_DOMAINS - VPC Lattice provisions private hosted zones for all custom domain names. VERIFIED_DOMAINS_ONLY - VPC Lattice provisions a private hosted zone only if custom domain name has been verified by the provider. VERIFIED_DOMAINS_AND_SPECIFIED_DOMAINS - VPC Lattice provisions private hosted zones for all verified custom domain names and other domain names that the reso
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsPreference")]
    public string? PrivateDnsPreference { get; init; }

    /// <summary>
    /// Indicates which of the private domains to create private hosted zones for and associate with the specified VPC. Only supported when private DNS is enabled and the private DNS preference is verified-domains-and-specified-domains or specified-domains-only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsSpecifiedDomains")]
    public IReadOnlyList<string>? PrivateDnsSpecifiedDomains { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DnsOptionsSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DnsRecordIpType.ValueEquals(other.DnsRecordIpType)
            && PrivateDnsOnlyForInboundResolverEndpoint.ValueEquals(other.PrivateDnsOnlyForInboundResolverEndpoint)
            && PrivateDnsPreference.ValueEquals(other.PrivateDnsPreference)
            && PrivateDnsSpecifiedDomains.ValueEquals(other.PrivateDnsSpecifiedDomains)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DnsRecordIpType);
        hash.AddValue(PrivateDnsOnlyForInboundResolverEndpoint);
        hash.AddValue(PrivateDnsPreference);
        hash.AddValue(PrivateDnsSpecifiedDomains);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
