using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record SpotFleetLaunchSpecification
{
    /// <summary>
    /// Deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressingType")]
    public string? AddressingType { get; init; }

    /// <summary>
    /// One or more block devices that are mapped to the Spot Instances. You can't specify both a snapshot ID and an encryption value. This is because only blank volumes can be encrypted on creation. If a snapshot is the basis for a volume, it is not blank and its encryption status is used for the volume encryption status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDeviceMappings")]
    public IReadOnlyList<BlockDeviceMapping>? BlockDeviceMappings { get; init; }

    /// <summary>
    /// Indicates whether the instances are optimized for EBS I/O. This optimization provides dedicated throughput to Amazon EBS and an optimized configuration stack to provide optimal EBS I/O performance. This optimization isn't available with all instance types. Additional usage charges apply when using an EBS Optimized instance. Default: false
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
    /// The instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeVariantZyktke? InstanceType { get; init; }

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
    public SpotFleetMonitoring? Monitoring { get; init; }

    /// <summary>
    /// The network interfaces. SpotFleetLaunchSpecification does not support Elastic Fabric Adapter (EFA). You must use LaunchTemplateConfig instead.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaces")]
    public IReadOnlyList<InstanceNetworkInterfaceSpecification>? NetworkInterfaces { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Placement")]
    public SpotPlacement? Placement { get; init; }

    /// <summary>
    /// The ID of the RAM disk. Some kernels require additional drivers at launch. Check the kernel requirements for information about whether you need to specify a RAM disk. To find kernel requirements, refer to the Amazon Web Services Resource Center and search for the kernel ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RamdiskId")]
    public string? RamdiskId { get; init; }

    /// <summary>
    /// The maximum price per unit hour that you are willing to pay for a Spot Instance. We do not recommend using this parameter because it can lead to increased interruptions. If you do not specify this parameter, you will pay the current Spot price. If you specify a maximum price, your instances will be interrupted more frequently than if you do not specify this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotPrice")]
    public string? SpotPrice { get; init; }

    /// <summary>
    /// The IDs of the subnets in which to launch the instances. To specify multiple subnets, separate them using commas; for example, "subnet-1234abcdeexample1, subnet-0987cdef6example2". If you specify a network interface, you must specify any subnets as part of the network interface instead of using this parameter.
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

    /// <summary>
    /// The number of units provided by the specified instance type. These are the same units that you chose to set the target capacity in terms of instances, or a performance characteristic such as vCPUs, memory, or I/O. If the target capacity divided by this value is not a whole number, Amazon EC2 rounds the number of instances to the next whole number. If this value is not specified, the default is 1. When specifying weights, the price used in the lowestPrice and priceCapacityOptimized allocation strategies is per unit hour (where the instance price is divided by the specified weight). However, if
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WeightedCapacity")]
    public double? WeightedCapacity { get; init; }

    /// <summary>
    /// The tags to apply during creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<SpotFleetTagSpecification>? TagSpecifications { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRequirements")]
    public InstanceRequirements? InstanceRequirements { get; init; }

    /// <summary>
    /// The security groups. If you specify a network interface, you must specify any security groups as part of the network interface instead of using this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<GroupIdentifier>? SecurityGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SpotFleetLaunchSpecification? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AddressingType.ValueEquals(other.AddressingType)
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
            && SpotPrice.ValueEquals(other.SpotPrice)
            && SubnetId.ValueEquals(other.SubnetId)
            && UserData.ValueEquals(other.UserData)
            && WeightedCapacity.ValueEquals(other.WeightedCapacity)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && InstanceRequirements.ValueEquals(other.InstanceRequirements)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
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
        hash.AddValue(SpotPrice);
        hash.AddValue(SubnetId);
        hash.AddValue(UserData);
        hash.AddValue(WeightedCapacity);
        hash.AddValue(TagSpecifications);
        hash.AddValue(InstanceRequirements);
        hash.AddValue(SecurityGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
