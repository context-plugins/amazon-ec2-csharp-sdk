using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record RequestSpotLaunchSpecification
{
    /// <summary>
    /// The IDs of the security groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// Not supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<string>? SecurityGroups { get; init; }

    /// <summary>
    /// Deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressingType")]
    public string? AddressingType { get; init; }

    /// <summary>
    /// The block device mapping entries. You can't specify both a snapshot ID and an encryption value. This is because only blank volumes can be encrypted on creation. If a snapshot is the basis for a volume, it is not blank and its encryption status is used for the volume encryption status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDeviceMappings")]
    public IReadOnlyList<BlockDeviceMapping>? BlockDeviceMappings { get; init; }

    /// <summary>
    /// Indicates whether the instance is optimized for EBS I/O. This optimization provides dedicated throughput to Amazon EBS and an optimized configuration stack to provide optimal EBS I/O performance. This optimization isn't available with all instance types. Additional usage charges apply when using an EBS Optimized instance. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public bool? EbsOptimized { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IamInstanceProfile")]
    public IamInstanceProfileSpecification? IamInstanceProfile { get; init; }

    /// <summary>
    /// The ID of the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The instance type. Only one instance type can be specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeVariantOztyro? InstanceType { get; init; }

    /// <summary>
    /// The ID of the kernel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KernelId")]
    public string? KernelId { get; init; }

    /// <summary>
    /// The name of the key pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyName")]
    public string? KeyName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Monitoring")]
    public RunInstancesMonitoringEnabled? Monitoring { get; init; }

    /// <summary>
    /// The network interfaces. If you specify a network interface, you must specify subnet IDs and security group IDs using the network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaces")]
    public IReadOnlyList<InstanceNetworkInterfaceSpecification>? NetworkInterfaces { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Placement")]
    public SpotPlacement? Placement { get; init; }

    /// <summary>
    /// The ID of the RAM disk.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RamdiskId")]
    public string? RamdiskId { get; init; }

    /// <summary>
    /// The ID of the subnet in which to launch the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The base64-encoded user data that instances use when starting up. User data is limited to 16 KB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserData")]
    public string? UserData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RequestSpotLaunchSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && AddressingType.ValueEquals(other.AddressingType)
            && BlockDeviceMappings.ValueEquals(other.BlockDeviceMappings)
            && EbsOptimized.ValueEquals(other.EbsOptimized)
            && IamInstanceProfile.ValueEquals(other.IamInstanceProfile)
            && ImageId.ValueEquals(other.ImageId)
            && InstanceType.ValueEquals(other.InstanceType)
            && KernelId.ValueEquals(other.KernelId)
            && KeyName.ValueEquals(other.KeyName)
            && Monitoring.ValueEquals(other.Monitoring)
            && NetworkInterfaces.ValueEquals(other.NetworkInterfaces)
            && Placement.ValueEquals(other.Placement)
            && RamdiskId.ValueEquals(other.RamdiskId)
            && SubnetId.ValueEquals(other.SubnetId)
            && UserData.ValueEquals(other.UserData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(SecurityGroups);
        hash.AddValue(AddressingType);
        hash.AddValue(BlockDeviceMappings);
        hash.AddValue(EbsOptimized);
        hash.AddValue(IamInstanceProfile);
        hash.AddValue(ImageId);
        hash.AddValue(InstanceType);
        hash.AddValue(KernelId);
        hash.AddValue(KeyName);
        hash.AddValue(Monitoring);
        hash.AddValue(NetworkInterfaces);
        hash.AddValue(Placement);
        hash.AddValue(RamdiskId);
        hash.AddValue(SubnetId);
        hash.AddValue(UserData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
