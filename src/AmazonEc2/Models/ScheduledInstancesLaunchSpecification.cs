using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record ScheduledInstancesLaunchSpecification
{
    /// <summary>
    /// The block device mapping entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDeviceMappings")]
    public IReadOnlyList<ScheduledInstancesBlockDeviceMapping>? BlockDeviceMappings { get; init; }

    /// <summary>
    /// Indicates whether the instances are optimized for EBS I/O. This optimization provides dedicated throughput to Amazon EBS and an optimized configuration stack to provide optimal EBS I/O performance. This optimization isn't available with all instance types. Additional usage charges apply when using an EBS-optimized instance. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public bool? EbsOptimized { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IamInstanceProfile")]
    public ScheduledInstancesIamInstanceProfile? IamInstanceProfile { get; init; }

    /// <summary>
    /// The ID of the Amazon Machine Image (AMI).
    /// </summary>
    [JsonPropertyName("ImageId")]
    public required string ImageId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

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
    public ScheduledInstancesMonitoring? Monitoring { get; init; }

    /// <summary>
    /// The network interfaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaces")]
    public IReadOnlyList<ScheduledInstancesNetworkInterface>? NetworkInterfaces { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Placement")]
    public ScheduledInstancesPlacement? Placement { get; init; }

    /// <summary>
    /// The ID of the RAM disk.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RamdiskId")]
    public string? RamdiskId { get; init; }

    /// <summary>
    /// The IDs of the security groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The ID of the subnet in which to launch the instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The base64-encoded MIME user data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserData")]
    public string? UserData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScheduledInstancesLaunchSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return BlockDeviceMappings.ValueEquals(other.BlockDeviceMappings)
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
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && SubnetId.ValueEquals(other.SubnetId)
            && UserData.ValueEquals(other.UserData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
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
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(SubnetId);
        hash.AddValue(UserData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
