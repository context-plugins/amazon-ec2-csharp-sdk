using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record EbsInfo
{
    /// <summary>
    /// Indicates whether the instance type is Amazon EBS-optimized. For more information, see Amazon EBS-optimized instances in Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimizedSupport")]
    public EbsOptimizedSupport? EbsOptimizedSupport { get; init; }

    /// <summary>
    /// Indicates whether Amazon EBS encryption is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionSupport")]
    public EncryptionSupportEbsInfo? EncryptionSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimizedInfo")]
    public EbsOptimizedInfo? EbsOptimizedInfo { get; init; }

    /// <summary>
    /// Indicates whether non-volatile memory express (NVMe) is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NvmeSupport")]
    public NvmeSupport? NvmeSupport { get; init; }

    /// <summary>
    /// Indicates the maximum number of Amazon EBS volumes that can be attached to the instance type. For more information, see Amazon EBS volume limits for Amazon EC2 instances in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumEbsAttachments")]
    public int? MaximumEbsAttachments { get; init; }

    /// <summary>
    /// Indicates whether the instance type features a shared or dedicated Amazon EBS volume attachment limit. For more information, see Amazon EBS volume limits for Amazon EC2 instances in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttachmentLimitType")]
    public AttachmentLimitType? AttachmentLimitType { get; init; }

    /// <summary>
    /// Indicates the number of EBS cards supported by the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumEbsCards")]
    public int? MaximumEbsCards { get; init; }

    /// <summary>
    /// Describes the EBS cards available for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsCards")]
    public IReadOnlyList<EbsCardInfo>? EbsCards { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EbsInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EbsOptimizedSupport.ValueEquals(other.EbsOptimizedSupport)
            && EncryptionSupport.ValueEquals(other.EncryptionSupport)
            && EbsOptimizedInfo.ValueEquals(other.EbsOptimizedInfo)
            && NvmeSupport.ValueEquals(other.NvmeSupport)
            && MaximumEbsAttachments.ValueEquals(other.MaximumEbsAttachments)
            && AttachmentLimitType.ValueEquals(other.AttachmentLimitType)
            && MaximumEbsCards.ValueEquals(other.MaximumEbsCards)
            && EbsCards.ValueEquals(other.EbsCards)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EbsOptimizedSupport);
        hash.AddValue(EncryptionSupport);
        hash.AddValue(EbsOptimizedInfo);
        hash.AddValue(NvmeSupport);
        hash.AddValue(MaximumEbsAttachments);
        hash.AddValue(AttachmentLimitType);
        hash.AddValue(MaximumEbsCards);
        hash.AddValue(EbsCards);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
