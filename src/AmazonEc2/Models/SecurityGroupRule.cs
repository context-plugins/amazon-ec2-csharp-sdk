using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record SecurityGroupRule
{
    /// <summary>
    /// The ID of the security group rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupRuleId")]
    public string? SecurityGroupRuleId { get; init; }

    /// <summary>
    /// The ID of the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupId")]
    public string? GroupId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupOwnerId")]
    public string? GroupOwnerId { get; init; }

    /// <summary>
    /// Indicates whether the security group rule is an outbound rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsEgress")]
    public bool? IsEgress { get; init; }

    /// <summary>
    /// The IP protocol name (tcp, udp, icmp, icmpv6) or number (see Protocol Numbers). Use -1 to specify all protocols.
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
    /// The IPv4 CIDR range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrIpv4")]
    public string? CidrIpv4 { get; init; }

    /// <summary>
    /// The IPv6 CIDR range.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrIpv6")]
    public string? CidrIpv6 { get; init; }

    /// <summary>
    /// The ID of the prefix list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListId")]
    public string? PrefixListId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferencedGroupInfo")]
    public ReferencedSecurityGroup? ReferencedGroupInfo { get; init; }

    /// <summary>
    /// The security group rule description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The tags applied to the security group rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ARN of the security group rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupRuleArn")]
    public string? SecurityGroupRuleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SecurityGroupRule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityGroupRuleId.ValueEquals(other.SecurityGroupRuleId)
            && GroupId.ValueEquals(other.GroupId)
            && GroupOwnerId.ValueEquals(other.GroupOwnerId)
            && IsEgress.ValueEquals(other.IsEgress)
            && IpProtocol.ValueEquals(other.IpProtocol)
            && FromPort.ValueEquals(other.FromPort)
            && ToPort.ValueEquals(other.ToPort)
            && CidrIpv4.ValueEquals(other.CidrIpv4)
            && CidrIpv6.ValueEquals(other.CidrIpv6)
            && PrefixListId.ValueEquals(other.PrefixListId)
            && ReferencedGroupInfo.ValueEquals(other.ReferencedGroupInfo)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && SecurityGroupRuleArn.ValueEquals(other.SecurityGroupRuleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityGroupRuleId);
        hash.AddValue(GroupId);
        hash.AddValue(GroupOwnerId);
        hash.AddValue(IsEgress);
        hash.AddValue(IpProtocol);
        hash.AddValue(FromPort);
        hash.AddValue(ToPort);
        hash.AddValue(CidrIpv4);
        hash.AddValue(CidrIpv6);
        hash.AddValue(PrefixListId);
        hash.AddValue(ReferencedGroupInfo);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(SecurityGroupRuleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
