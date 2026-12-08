using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record DescribeSnapshotAttributeResult
{
    /// <summary>
    /// The product codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductCodes")]
    public IReadOnlyList<ProductCode>? ProductCodes { get; init; }

    /// <summary>
    /// The ID of the EBS snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotId")]
    public string? SnapshotId { get; init; }

    /// <summary>
    /// The users and groups that have the permissions for creating volumes from the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreateVolumePermissions")]
    public IReadOnlyList<CreateVolumePermission>? CreateVolumePermissions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeSnapshotAttributeResult? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProductCodes.ValueEquals(other.ProductCodes)
            && SnapshotId.ValueEquals(other.SnapshotId)
            && CreateVolumePermissions.ValueEquals(other.CreateVolumePermissions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProductCodes);
        hash.AddValue(SnapshotId);
        hash.AddValue(CreateVolumePermissions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
