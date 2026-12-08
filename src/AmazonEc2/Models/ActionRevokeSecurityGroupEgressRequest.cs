using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionRevokeSecurityGroupEgressRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "RevokeSecurityGroupEgress";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The IDs of the security group rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupRuleIds")]
    public IReadOnlyList<string>? SecurityGroupRuleIds { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the security group.
    /// </summary>
    [JsonPropertyName("GroupId")]
    public required string GroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Not supported. Use a set of IP permissions to specify a destination security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceSecurityGroupName")]
    public string? SourceSecurityGroupName { get; init; }

    /// <summary>
    /// Not supported. Use a set of IP permissions to specify a destination security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceSecurityGroupOwnerId")]
    public string? SourceSecurityGroupOwnerId { get; init; }

    /// <summary>
    /// Not supported. Use a set of IP permissions to specify the protocol name or number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpProtocol")]
    public string? IpProtocol { get; init; }

    /// <summary>
    /// Not supported. Use a set of IP permissions to specify the port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FromPort")]
    public int? FromPort { get; init; }

    /// <summary>
    /// Not supported. Use a set of IP permissions to specify the port.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ToPort")]
    public int? ToPort { get; init; }

    /// <summary>
    /// Not supported. Use a set of IP permissions to specify the CIDR.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrIp")]
    public string? CidrIp { get; init; }

    /// <summary>
    /// The sets of IP permissions. You can't specify a destination security group and a CIDR IP address range in the same set of permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpPermissions")]
    public IReadOnlyList<IpPermission>? IpPermissions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionRevokeSecurityGroupEgressRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && SecurityGroupRuleIds.ValueEquals(other.SecurityGroupRuleIds)
            && DryRun.ValueEquals(other.DryRun)
            && GroupId.ValueEquals(other.GroupId)
            && SourceSecurityGroupName.ValueEquals(other.SourceSecurityGroupName)
            && SourceSecurityGroupOwnerId.ValueEquals(other.SourceSecurityGroupOwnerId)
            && IpProtocol.ValueEquals(other.IpProtocol)
            && FromPort.ValueEquals(other.FromPort)
            && ToPort.ValueEquals(other.ToPort)
            && CidrIp.ValueEquals(other.CidrIp)
            && IpPermissions.ValueEquals(other.IpPermissions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(SecurityGroupRuleIds);
        hash.AddValue(DryRun);
        hash.AddValue(GroupId);
        hash.AddValue(SourceSecurityGroupName);
        hash.AddValue(SourceSecurityGroupOwnerId);
        hash.AddValue(IpProtocol);
        hash.AddValue(FromPort);
        hash.AddValue(ToPort);
        hash.AddValue(CidrIp);
        hash.AddValue(IpPermissions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
