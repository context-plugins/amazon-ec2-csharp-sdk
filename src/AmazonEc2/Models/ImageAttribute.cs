using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ImageAttribute
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public AttributeValue? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KernelId")]
    public AttributeValue? KernelId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RamdiskId")]
    public AttributeValue? RamdiskId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SriovNetSupport")]
    public AttributeValue? SriovNetSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootMode")]
    public AttributeValue? BootMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TpmSupport")]
    public AttributeValue? TpmSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UefiData")]
    public AttributeValue? UefiData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastLaunchedTime")]
    public AttributeValue? LastLaunchedTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImdsSupport")]
    public AttributeValue? ImdsSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeregistrationProtection")]
    public AttributeValue? DeregistrationProtection { get; init; }

    /// <summary>
    /// The ID of the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The launch permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchPermissions")]
    public IReadOnlyList<LaunchPermission>? LaunchPermissions { get; init; }

    /// <summary>
    /// The product codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductCodes")]
    public IReadOnlyList<ProductCode>? ProductCodes { get; init; }

    /// <summary>
    /// The block device mapping entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDeviceMappings")]
    public IReadOnlyList<BlockDeviceMapping>? BlockDeviceMappings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ImageAttribute? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && KernelId.ValueEquals(other.KernelId)
            && RamdiskId.ValueEquals(other.RamdiskId)
            && SriovNetSupport.ValueEquals(other.SriovNetSupport)
            && BootMode.ValueEquals(other.BootMode)
            && TpmSupport.ValueEquals(other.TpmSupport)
            && UefiData.ValueEquals(other.UefiData)
            && LastLaunchedTime.ValueEquals(other.LastLaunchedTime)
            && ImdsSupport.ValueEquals(other.ImdsSupport)
            && DeregistrationProtection.ValueEquals(other.DeregistrationProtection)
            && ImageId.ValueEquals(other.ImageId)
            && LaunchPermissions.ValueEquals(other.LaunchPermissions)
            && ProductCodes.ValueEquals(other.ProductCodes)
            && BlockDeviceMappings.ValueEquals(other.BlockDeviceMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(KernelId);
        hash.AddValue(RamdiskId);
        hash.AddValue(SriovNetSupport);
        hash.AddValue(BootMode);
        hash.AddValue(TpmSupport);
        hash.AddValue(UefiData);
        hash.AddValue(LastLaunchedTime);
        hash.AddValue(ImdsSupport);
        hash.AddValue(DeregistrationProtection);
        hash.AddValue(ImageId);
        hash.AddValue(LaunchPermissions);
        hash.AddValue(ProductCodes);
        hash.AddValue(BlockDeviceMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
