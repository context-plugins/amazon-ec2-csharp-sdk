using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record StaleSecurityGroup
{
    /// <summary>
    /// The description of the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ID of the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupId")]
    public string? GroupId { get; init; }

    /// <summary>
    /// The name of the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupName")]
    public string? GroupName { get; init; }

    /// <summary>
    /// Information about the stale inbound rules in the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaleIpPermissions")]
    public IReadOnlyList<StaleIpPermission>? StaleIpPermissions { get; init; }

    /// <summary>
    /// Information about the stale outbound rules in the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StaleIpPermissionsEgress")]
    public IReadOnlyList<StaleIpPermission>? StaleIpPermissionsEgress { get; init; }

    /// <summary>
    /// The ID of the VPC for the security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(StaleSecurityGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && GroupId.ValueEquals(other.GroupId)
            && GroupName.ValueEquals(other.GroupName)
            && StaleIpPermissions.ValueEquals(other.StaleIpPermissions)
            && StaleIpPermissionsEgress.ValueEquals(other.StaleIpPermissionsEgress)
            && VpcId.ValueEquals(other.VpcId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(GroupId);
        hash.AddValue(GroupName);
        hash.AddValue(StaleIpPermissions);
        hash.AddValue(StaleIpPermissionsEgress);
        hash.AddValue(VpcId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
