using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InstanceStorageInfo
{
    /// <summary>
    /// The total size of the disks, in GB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalSizeInGB")]
    public int? TotalSizeInGb { get; init; }

    /// <summary>
    /// Describes the disks that are available for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Disks")]
    public IReadOnlyList<DiskInfo>? Disks { get; init; }

    /// <summary>
    /// Indicates whether non-volatile memory express (NVMe) is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NvmeSupport")]
    public NvmeSupport? NvmeSupport { get; init; }

    /// <summary>
    /// Indicates whether data is encrypted at rest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionSupport")]
    public EncryptionSupport? EncryptionSupport { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceStorageInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TotalSizeInGb.ValueEquals(other.TotalSizeInGb)
            && Disks.ValueEquals(other.Disks)
            && NvmeSupport.ValueEquals(other.NvmeSupport)
            && EncryptionSupport.ValueEquals(other.EncryptionSupport)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TotalSizeInGb);
        hash.AddValue(Disks);
        hash.AddValue(NvmeSupport);
        hash.AddValue(EncryptionSupport);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
