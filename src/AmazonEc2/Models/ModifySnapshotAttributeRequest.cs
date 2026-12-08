using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ModifySnapshotAttributeRequest
{
    /// <summary>
    /// The snapshot attribute to modify. Only volume creation permissions can be modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attribute")]
    public AttributeVariantVfyixn? Attribute { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateVolumePermission")]
    public CreateVolumePermissionModifications? CreateVolumePermission { get; init; }

    /// <summary>
    /// The group to modify for the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GroupNames")]
    public IReadOnlyList<string>? GroupNames { get; init; }

    /// <summary>
    /// The type of operation to perform to the attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperationType")]
    public OperationTypeAmazonElasticComputeCloudSnapshotAttributeApi? OperationType { get; init; }

    /// <summary>
    /// The ID of the snapshot.
    /// </summary>
    [JsonPropertyName("SnapshotId")]
    public required string SnapshotId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The account ID to modify for the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserIds")]
    public IReadOnlyList<string>? UserIds { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the action, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifySnapshotAttributeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Attribute.ValueEquals(other.Attribute)
            && CreateVolumePermission.ValueEquals(other.CreateVolumePermission)
            && GroupNames.ValueEquals(other.GroupNames)
            && OperationType.ValueEquals(other.OperationType)
            && SnapshotId.ValueEquals(other.SnapshotId)
            && UserIds.ValueEquals(other.UserIds)
            && DryRun.ValueEquals(other.DryRun)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Attribute);
        hash.AddValue(CreateVolumePermission);
        hash.AddValue(GroupNames);
        hash.AddValue(OperationType);
        hash.AddValue(SnapshotId);
        hash.AddValue(UserIds);
        hash.AddValue(DryRun);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
