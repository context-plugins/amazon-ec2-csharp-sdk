using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record SecurityGroup
{
    /// <summary>
    /// The ID of the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupId")]
    public string? GroupId { get; init; }

    /// <summary>
    /// The outbound rules associated with the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpPermissionsEgress")]
    public IReadOnlyList<IpPermission>? IpPermissionsEgress { get; init; }

    /// <summary>
    /// Any tags assigned to the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The ID of the VPC for the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The ARN of the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupArn")]
    public string? SecurityGroupArn { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the owner of the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The name of the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupName")]
    public string? GroupName { get; init; }

    /// <summary>
    /// A description of the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The inbound rules associated with the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpPermissions")]
    public IReadOnlyList<IpPermission>? IpPermissions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SecurityGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return GroupId.ValueEquals(other.GroupId)
            && IpPermissionsEgress.ValueEquals(other.IpPermissionsEgress)
            && Tags.ValueEquals(other.Tags)
            && VpcId.ValueEquals(other.VpcId)
            && SecurityGroupArn.ValueEquals(other.SecurityGroupArn)
            && OwnerId.ValueEquals(other.OwnerId)
            && GroupName.ValueEquals(other.GroupName)
            && Description.ValueEquals(other.Description)
            && IpPermissions.ValueEquals(other.IpPermissions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(GroupId);
        hash.AddValue(IpPermissionsEgress);
        hash.AddValue(Tags);
        hash.AddValue(VpcId);
        hash.AddValue(SecurityGroupArn);
        hash.AddValue(OwnerId);
        hash.AddValue(GroupName);
        hash.AddValue(Description);
        hash.AddValue(IpPermissions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
