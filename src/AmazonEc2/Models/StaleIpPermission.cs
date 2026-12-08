using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record StaleIpPermission
{
    /// <summary>
    /// If the protocol is TCP or UDP, this is the start of the port range. If the protocol is ICMP or ICMPv6, this is the ICMP type or -1 (all ICMP types).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FromPort")]
    public int? FromPort { get; init; }

    /// <summary>
    /// The IP protocol name (tcp, udp, icmp, icmpv6) or number (see Protocol Numbers).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpProtocol")]
    public string? IpProtocol { get; init; }

    /// <summary>
    /// The IP ranges. Not applicable for stale security group rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpRanges")]
    public IReadOnlyList<string>? IpRanges { get; init; }

    /// <summary>
    /// The prefix list IDs. Not applicable for stale security group rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListIds")]
    public IReadOnlyList<string>? PrefixListIds { get; init; }

    /// <summary>
    /// If the protocol is TCP or UDP, this is the end of the port range. If the protocol is ICMP or ICMPv6, this is the ICMP code or -1 (all ICMP codes).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ToPort")]
    public int? ToPort { get; init; }

    /// <summary>
    /// The security group pairs. Returns the ID of the referenced security group and VPC, and the ID and status of the VPC peering connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserIdGroupPairs")]
    public IReadOnlyList<UserIdGroupPair>? UserIdGroupPairs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StaleIpPermission? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FromPort.ValueEquals(other.FromPort)
            && IpProtocol.ValueEquals(other.IpProtocol)
            && IpRanges.ValueEquals(other.IpRanges)
            && PrefixListIds.ValueEquals(other.PrefixListIds)
            && ToPort.ValueEquals(other.ToPort)
            && UserIdGroupPairs.ValueEquals(other.UserIdGroupPairs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FromPort);
        hash.AddValue(IpProtocol);
        hash.AddValue(IpRanges);
        hash.AddValue(PrefixListIds);
        hash.AddValue(ToPort);
        hash.AddValue(UserIdGroupPairs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
