using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ActionAuthorizeSecurityGroupEgressRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "AuthorizeSecurityGroupEgress";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The tags applied to the security group rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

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
    /// Not supported. Use IP permissions instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceSecurityGroupName")]
    public string? SourceSecurityGroupName { get; init; }

    /// <summary>
    /// Not supported. Use IP permissions instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceSecurityGroupOwnerId")]
    public string? SourceSecurityGroupOwnerId { get; init; }

    /// <summary>
    /// Not supported. Use IP permissions instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpProtocol")]
    public string? IpProtocol { get; init; }

    /// <summary>
    /// Not supported. Use IP permissions instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FromPort")]
    public int? FromPort { get; init; }

    /// <summary>
    /// Not supported. Use IP permissions instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ToPort")]
    public int? ToPort { get; init; }

    /// <summary>
    /// Not supported. Use IP permissions instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrIp")]
    public string? CidrIp { get; init; }

    /// <summary>
    /// The permissions for the security group rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IpPermissions")]
    public IReadOnlyList<IpPermission>? IpPermissions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionAuthorizeSecurityGroupEgressRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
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
        hash.AddValue(TagSpecifications);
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
