using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record IpPermission
{
    /// <summary>
    /// The IP protocol name (tcp, udp, icmp, icmpv6) or number (see Protocol Numbers). Use -1 to specify all protocols. When authorizing security group rules, specifying -1 or a protocol number other than tcp, udp, icmp, or icmpv6 allows traffic on all ports, regardless of any port range you specify. For tcp, udp, and icmp, you must specify a port range. For icmpv6, the port range is optional; if you omit the port range, traffic for all types and codes is allowed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpProtocol")]
    public string? IpProtocol { get; init; }

    /// <summary>
    /// If the protocol is TCP or UDP, this is the start of the port range. If the protocol is ICMP or ICMPv6, this is the ICMP type or -1 (all ICMP types).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FromPort")]
    public int? FromPort { get; init; }

    /// <summary>
    /// If the protocol is TCP or UDP, this is the end of the port range. If the protocol is ICMP or ICMPv6, this is the ICMP code or -1 (all ICMP codes). If the start port is -1 (all ICMP types), then the end port must be -1 (all ICMP codes).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ToPort")]
    public int? ToPort { get; init; }

    /// <summary>
    /// The security group and Amazon Web Services account ID pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserIdGroupPairs")]
    public IReadOnlyList<UserIdGroupPair>? UserIdGroupPairs { get; init; }

    /// <summary>
    /// The IPv4 address ranges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpRanges")]
    public IReadOnlyList<IpRange>? IpRanges { get; init; }

    /// <summary>
    /// The IPv6 address ranges.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Ranges")]
    public IReadOnlyList<Ipv6Range>? Ipv6Ranges { get; init; }

    /// <summary>
    /// The prefix list IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListIds")]
    public IReadOnlyList<PrefixListId>? PrefixListIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IpPermission? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IpProtocol.ValueEquals(other.IpProtocol)
            && FromPort.ValueEquals(other.FromPort)
            && ToPort.ValueEquals(other.ToPort)
            && UserIdGroupPairs.ValueEquals(other.UserIdGroupPairs)
            && IpRanges.ValueEquals(other.IpRanges)
            && Ipv6Ranges.ValueEquals(other.Ipv6Ranges)
            && PrefixListIds.ValueEquals(other.PrefixListIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IpProtocol);
        hash.AddValue(FromPort);
        hash.AddValue(ToPort);
        hash.AddValue(UserIdGroupPairs);
        hash.AddValue(IpRanges);
        hash.AddValue(Ipv6Ranges);
        hash.AddValue(PrefixListIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
