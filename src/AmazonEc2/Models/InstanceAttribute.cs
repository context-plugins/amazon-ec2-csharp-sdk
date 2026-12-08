using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record InstanceAttribute
{
    /// <summary>
    /// The block device mapping of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDeviceMappings")]
    public IReadOnlyList<InstanceBlockDeviceMapping>? BlockDeviceMappings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableApiTermination")]
    public AttributeBooleanValue? DisableApiTermination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSupport")]
    public AttributeBooleanValue? EnaSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnclaveOptions")]
    public EnclaveOptions? EnclaveOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public AttributeBooleanValue? EbsOptimized { get; init; }

    /// <summary>
    /// The ID of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceInitiatedShutdownBehavior")]
    public AttributeValue? InstanceInitiatedShutdownBehavior { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public AttributeValue? InstanceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KernelId")]
    public AttributeValue? KernelId { get; init; }

    /// <summary>
    /// The product codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductCodes")]
    public IReadOnlyList<ProductCode>? ProductCodes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RamdiskId")]
    public AttributeValue? RamdiskId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RootDeviceName")]
    public AttributeValue? RootDeviceName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDestCheck")]
    public AttributeBooleanValue? SourceDestCheck { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SriovNetSupport")]
    public AttributeValue? SriovNetSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserData")]
    public AttributeValue? UserData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableApiStop")]
    public AttributeBooleanValue? DisableApiStop { get; init; }

    /// <summary>
    /// The security groups associated with the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Groups")]
    public IReadOnlyList<GroupIdentifier>? Groups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceAttribute? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BlockDeviceMappings.ValueEquals(other.BlockDeviceMappings)
            && DisableApiTermination.ValueEquals(other.DisableApiTermination)
            && EnaSupport.ValueEquals(other.EnaSupport)
            && EnclaveOptions.ValueEquals(other.EnclaveOptions)
            && EbsOptimized.ValueEquals(other.EbsOptimized)
            && InstanceId.ValueEquals(other.InstanceId)
            && InstanceInitiatedShutdownBehavior.ValueEquals(other.InstanceInitiatedShutdownBehavior)
            && InstanceType.ValueEquals(other.InstanceType)
            && KernelId.ValueEquals(other.KernelId)
            && ProductCodes.ValueEquals(other.ProductCodes)
            && RamdiskId.ValueEquals(other.RamdiskId)
            && RootDeviceName.ValueEquals(other.RootDeviceName)
            && SourceDestCheck.ValueEquals(other.SourceDestCheck)
            && SriovNetSupport.ValueEquals(other.SriovNetSupport)
            && UserData.ValueEquals(other.UserData)
            && DisableApiStop.ValueEquals(other.DisableApiStop)
            && Groups.ValueEquals(other.Groups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(BlockDeviceMappings);
        hash.AddValue(DisableApiTermination);
        hash.AddValue(EnaSupport);
        hash.AddValue(EnclaveOptions);
        hash.AddValue(EbsOptimized);
        hash.AddValue(InstanceId);
        hash.AddValue(InstanceInitiatedShutdownBehavior);
        hash.AddValue(InstanceType);
        hash.AddValue(KernelId);
        hash.AddValue(ProductCodes);
        hash.AddValue(RamdiskId);
        hash.AddValue(RootDeviceName);
        hash.AddValue(SourceDestCheck);
        hash.AddValue(SriovNetSupport);
        hash.AddValue(UserData);
        hash.AddValue(DisableApiStop);
        hash.AddValue(Groups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
