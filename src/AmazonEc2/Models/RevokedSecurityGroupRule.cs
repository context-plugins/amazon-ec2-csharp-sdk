using System.Text.Json.Serialization;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record RevokedSecurityGroupRule
{
    /// <summary>
    /// A security group rule ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupRuleId")]
    public string? SecurityGroupRuleId { get; init; }

    /// <summary>
    /// A security group ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupId")]
    public string? GroupId { get; init; }

    /// <summary>
    /// Defines if a security group rule is an outbound rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsEgress")]
    public bool? IsEgress { get; init; }

    /// <summary>
    /// The security group rule's protocol.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpProtocol")]
    public string? IpProtocol { get; init; }

    /// <summary>
    /// The 'from' port number of the security group rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FromPort")]
    public int? FromPort { get; init; }

    /// <summary>
    /// The 'to' port number of the security group rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ToPort")]
    public int? ToPort { get; init; }

    /// <summary>
    /// The IPv4 CIDR of the traffic source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrIpv4")]
    public string? CidrIpv4 { get; init; }

    /// <summary>
    /// The IPv6 CIDR of the traffic source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrIpv6")]
    public string? CidrIpv6 { get; init; }

    /// <summary>
    /// The ID of a prefix list that's the traffic source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrefixListId")]
    public string? PrefixListId { get; init; }

    /// <summary>
    /// The ID of a referenced security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReferencedGroupId")]
    public string? ReferencedGroupId { get; init; }

    /// <summary>
    /// A description of the revoked security group rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
