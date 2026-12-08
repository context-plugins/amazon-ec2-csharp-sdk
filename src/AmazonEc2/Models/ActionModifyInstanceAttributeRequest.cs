using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionModifyInstanceAttributeRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ModifyInstanceAttribute";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDestCheck")]
    public AttributeBooleanValue? SourceDestCheck { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnclaveOptions")]
    public EnclaveOptionsRequest? EnclaveOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableApiStop")]
    public AttributeBooleanValue? DisableApiStop { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the operation, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// The ID of the instance.
    /// </summary>
    [JsonPropertyName("InstanceId")]
    public required string InstanceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the attribute to modify. When changing the instance type: If the original instance type is configured for configurable bandwidth, and the desired instance type doesn't support configurable bandwidth, first set the existing bandwidth configuration to default using the ModifyInstanceNetworkPerformanceOptions operation. You can modify the following attributes only: disableApiTermination | instanceType | kernel | ramdisk | instanceInitiatedShutdownBehavior | blockDeviceMapping | userData | sourceDestCheck | groupSet | ebsOptimized | sriovNetSupport | enaSupport | nvmeSupport | disableA
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attribute")]
    public AttributeVariantJpnznk? Attribute { get; init; }

    /// <summary>
    /// A new value for the attribute. Use only with the kernel, ramdisk, userData, disableApiTermination, or instanceInitiatedShutdownBehavior attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Value")]
    public string? Value { get; init; }

    /// <summary>
    /// Modifies the DeleteOnTermination attribute for volumes that are currently attached. The volume must be owned by the caller. If no value is specified for DeleteOnTermination, the default is true and the volume is deleted when the instance is terminated. You can't modify the DeleteOnTermination attribute for volumes that are attached to Amazon Web Services-managed resources. To add instance store volumes to an Amazon EBS-backed instance, you must add them when you launch the instance. For more information, see Update the block device mapping when launching an instance in the Amazon EC2 User Guid
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDeviceMappings")]
    public IReadOnlyList<InstanceBlockDeviceMappingSpecification>? BlockDeviceMappings { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableApiTermination")]
    public AttributeBooleanValue? DisableApiTermination { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public AttributeValue? InstanceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Kernel")]
    public AttributeValue? Kernel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ramdisk")]
    public AttributeValue? Ramdisk { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserData")]
    public SecureBlobAttributeValue? UserData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceInitiatedShutdownBehavior")]
    public AttributeValue? InstanceInitiatedShutdownBehavior { get; init; }

    /// <summary>
    /// Replaces the security groups of the instance with the specified security groups. You must specify the ID of at least one security group, even if it's just the default security group for the VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Groups")]
    public IReadOnlyList<string>? Groups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public AttributeBooleanValue? EbsOptimized { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SriovNetSupport")]
    public AttributeValue? SriovNetSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSupport")]
    public AttributeBooleanValue? EnaSupport { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyInstanceAttributeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && SourceDestCheck.ValueEquals(other.SourceDestCheck)
            && EnclaveOptions.ValueEquals(other.EnclaveOptions)
            && DisableApiStop.ValueEquals(other.DisableApiStop)
            && DryRun.ValueEquals(other.DryRun)
            && InstanceId.ValueEquals(other.InstanceId)
            && Attribute.ValueEquals(other.Attribute)
            && Value.ValueEquals(other.Value)
            && BlockDeviceMappings.ValueEquals(other.BlockDeviceMappings)
            && DisableApiTermination.ValueEquals(other.DisableApiTermination)
            && InstanceType.ValueEquals(other.InstanceType)
            && Kernel.ValueEquals(other.Kernel)
            && Ramdisk.ValueEquals(other.Ramdisk)
            && UserData.ValueEquals(other.UserData)
            && InstanceInitiatedShutdownBehavior.ValueEquals(other.InstanceInitiatedShutdownBehavior)
            && Groups.ValueEquals(other.Groups)
            && EbsOptimized.ValueEquals(other.EbsOptimized)
            && SriovNetSupport.ValueEquals(other.SriovNetSupport)
            && EnaSupport.ValueEquals(other.EnaSupport)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(SourceDestCheck);
        hash.AddValue(EnclaveOptions);
        hash.AddValue(DisableApiStop);
        hash.AddValue(DryRun);
        hash.AddValue(InstanceId);
        hash.AddValue(Attribute);
        hash.AddValue(Value);
        hash.AddValue(BlockDeviceMappings);
        hash.AddValue(DisableApiTermination);
        hash.AddValue(InstanceType);
        hash.AddValue(Kernel);
        hash.AddValue(Ramdisk);
        hash.AddValue(UserData);
        hash.AddValue(InstanceInitiatedShutdownBehavior);
        hash.AddValue(Groups);
        hash.AddValue(EbsOptimized);
        hash.AddValue(SriovNetSupport);
        hash.AddValue(EnaSupport);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
