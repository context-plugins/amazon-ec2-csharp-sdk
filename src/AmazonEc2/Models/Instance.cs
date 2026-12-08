using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record Instance
{
    /// <summary>
    /// The architecture of the image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Architecture")]
    public Architecture? Architecture { get; init; }

    /// <summary>
    /// Any block device mapping entries for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDeviceMappings")]
    public IReadOnlyList<InstanceBlockDeviceMapping>? BlockDeviceMappings { get; init; }

    /// <summary>
    /// The idempotency token you provided when you launched the instance, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Indicates whether the instance is optimized for Amazon EBS I/O. This optimization provides dedicated throughput to Amazon EBS and an optimized configuration stack to provide optimal I/O performance. This optimization isn't available with all instance types. Additional usage charges apply when using an EBS Optimized instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public bool? EbsOptimized { get; init; }

    /// <summary>
    /// Specifies whether enhanced networking with ENA is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSupport")]
    public bool? EnaSupport { get; init; }

    /// <summary>
    /// The hypervisor type of the instance. The value xen is used for both Xen and Nitro hypervisors.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hypervisor")]
    public HypervisorAmazonElasticComputeCloudInstancesApi? Hypervisor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IamInstanceProfile")]
    public IamInstanceProfile? IamInstanceProfile { get; init; }

    /// <summary>
    /// Indicates whether this is a Spot Instance or a Scheduled Instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceLifecycle")]
    public InstanceLifecycle? InstanceLifecycle { get; init; }

    /// <summary>
    /// Deprecated. Amazon Elastic Graphics reached end of life on January 8, 2024.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticGpuAssociations")]
    public IReadOnlyList<ElasticGpuAssociation>? ElasticGpuAssociations { get; init; }

    /// <summary>
    /// Deprecated Amazon Elastic Inference is no longer available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticInferenceAcceleratorAssociations")]
    public IReadOnlyList<ElasticInferenceAcceleratorAssociation>? ElasticInferenceAcceleratorAssociations { get; init; }

    /// <summary>
    /// The network interfaces for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaces")]
    public IReadOnlyList<InstanceNetworkInterface>? NetworkInterfaces { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Outpost.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// The device name of the root device volume (for example, /dev/sda1).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RootDeviceName")]
    public string? RootDeviceName { get; init; }

    /// <summary>
    /// The root device type used by the AMI. The AMI can use an EBS volume or an instance store volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RootDeviceType")]
    public RootDeviceTypeAmazonElasticComputeCloudInstancesApi? RootDeviceType { get; init; }

    /// <summary>
    /// The security groups for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<GroupIdentifier>? SecurityGroups { get; init; }

    /// <summary>
    /// Indicates whether source/destination checking is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceDestCheck")]
    public bool? SourceDestCheck { get; init; }

    /// <summary>
    /// If the request is a Spot Instance request, the ID of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotInstanceRequestId")]
    public string? SpotInstanceRequestId { get; init; }

    /// <summary>
    /// Specifies whether enhanced networking with the Intel 82599 Virtual Function interface is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SriovNetSupport")]
    public string? SriovNetSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateReason")]
    public StateReason? StateReason { get; init; }

    /// <summary>
    /// Any tags assigned to the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The virtualization type of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualizationType")]
    public VirtualizationTypeAmazonElasticComputeCloudInstancesApi? VirtualizationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CpuOptions")]
    public CpuOptions? CpuOptions { get; init; }

    /// <summary>
    /// The ID of the Capacity Block. For P5 instances, a Capacity Block ID refers to a group of instances. For Trn2u instances, a capacity block ID refers to an EC2 UltraServer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityBlockId")]
    public string? CapacityBlockId { get; init; }

    /// <summary>
    /// The ID of the Capacity Reservation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationId")]
    public string? CapacityReservationId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationSpecification")]
    public CapacityReservationSpecificationResponse? CapacityReservationSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HibernationOptions")]
    public HibernationOptions? HibernationOptions { get; init; }

    /// <summary>
    /// The license configurations for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Licenses")]
    public IReadOnlyList<LicenseConfiguration>? Licenses { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetadataOptions")]
    public InstanceMetadataOptionsResponse? MetadataOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnclaveOptions")]
    public EnclaveOptions? EnclaveOptions { get; init; }

    /// <summary>
    /// The boot mode that was specified by the AMI. If the value is uefi-preferred, the AMI supports both UEFI and Legacy BIOS. The currentInstanceBootMode parameter is the boot mode that is used to boot the instance at launch or start. The operating system contained in the AMI must be configured to support the specified boot mode. For more information, see Boot modes in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootMode")]
    public BootModeAmazonElasticComputeCloudInstancesApi? BootMode { get; init; }

    /// <summary>
    /// The platform details value for the instance. For more information, see AMI billing information fields in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlatformDetails")]
    public string? PlatformDetails { get; init; }

    /// <summary>
    /// The usage operation value for the instance. For more information, see AMI billing information fields in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsageOperation")]
    public string? UsageOperation { get; init; }

    /// <summary>
    /// The time that the usage operation was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsageOperationUpdateTime")]
    public DateTimeOffset? UsageOperationUpdateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsNameOptions")]
    public PrivateDnsNameOptionsResponse? PrivateDnsNameOptions { get; init; }

    /// <summary>
    /// The IPv6 address assigned to the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Address")]
    public string? Ipv6Address { get; init; }

    /// <summary>
    /// If the instance is configured for NitroTPM support, the value is v2.0. For more information, see NitroTPM in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TpmSupport")]
    public string? TpmSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceOptions")]
    public InstanceMaintenanceOptions? MaintenanceOptions { get; init; }

    /// <summary>
    /// The boot mode that is used to boot the instance at launch or start. For more information, see Boot modes in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentInstanceBootMode")]
    public CurrentInstanceBootMode? CurrentInstanceBootMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkPerformanceOptions")]
    public InstanceNetworkPerformanceOptions? NetworkPerformanceOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorResponse? Operator { get; init; }

    /// <summary>
    /// The secondary interfaces for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryInterfaces")]
    public IReadOnlyList<InstanceSecondaryInterface>? SecondaryInterfaces { get; init; }

    /// <summary>
    /// The ID of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The ID of the AMI used to launch the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public InstanceState? State { get; init; }

    /// <summary>
    /// [IPv4 only] The private DNS hostname name assigned to the instance. This DNS hostname can only be used inside the Amazon EC2 network. This name is not available until the instance enters the running state. The Amazon-provided DNS server resolves Amazon-provided private DNS hostnames if you've enabled DNS resolution and DNS hostnames in your VPC. If you are not using the Amazon-provided DNS server in your VPC, your custom domain name servers must resolve the hostname as appropriate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsName")]
    public string? PrivateDnsName { get; init; }

    /// <summary>
    /// The public DNS name assigned to the instance. This name is not available until the instance enters the running state. This name is only available if you've enabled DNS hostnames for your VPC. The format of this name depends on the public hostname type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicDnsName")]
    public string? PublicDnsName { get; init; }

    /// <summary>
    /// The reason for the most recent state transition. This might be an empty string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StateTransitionReason")]
    public string? StateTransitionReason { get; init; }

    /// <summary>
    /// The name of the key pair, if this instance was launched with an associated key pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyName")]
    public string? KeyName { get; init; }

    /// <summary>
    /// The AMI launch index, which can be used to find this instance in the launch group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AmiLaunchIndex")]
    public int? AmiLaunchIndex { get; init; }

    /// <summary>
    /// The product codes attached to this instance, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductCodes")]
    public IReadOnlyList<ProductCode>? ProductCodes { get; init; }

    /// <summary>
    /// The instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeVariantZyktke? InstanceType { get; init; }

    /// <summary>
    /// The time that the instance was last launched. To determine the time that instance was first launched, see the attachment time for the primary network interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTime")]
    public DateTimeOffset? LaunchTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Placement")]
    public Placement? Placement { get; init; }

    /// <summary>
    /// The kernel associated with this instance, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KernelId")]
    public string? KernelId { get; init; }

    /// <summary>
    /// The RAM disk associated with this instance, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RamdiskId")]
    public string? RamdiskId { get; init; }

    /// <summary>
    /// The platform. This value is windows for Windows instances; otherwise, it is empty.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Platform")]
    public PlatformInstance? Platform { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Monitoring")]
    public Monitoring? Monitoring { get; init; }

    /// <summary>
    /// The ID of the subnet in which the instance is running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The ID of the VPC in which the instance is running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The private IPv4 address assigned to the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddress")]
    public string? PrivateIpAddress { get; init; }

    /// <summary>
    /// The public IPv4 address, or the Carrier IP address assigned to the instance, if applicable. A Carrier IP address only applies to an instance launched in a subnet associated with a Wavelength Zone.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicIpAddress")]
    public string? PublicIpAddress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Instance? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Architecture.ValueEquals(other.Architecture)
            && BlockDeviceMappings.ValueEquals(other.BlockDeviceMappings)
            && ClientToken.ValueEquals(other.ClientToken)
            && EbsOptimized.ValueEquals(other.EbsOptimized)
            && EnaSupport.ValueEquals(other.EnaSupport)
            && Hypervisor.ValueEquals(other.Hypervisor)
            && IamInstanceProfile.ValueEquals(other.IamInstanceProfile)
            && InstanceLifecycle.ValueEquals(other.InstanceLifecycle)
            && ElasticGpuAssociations.ValueEquals(other.ElasticGpuAssociations)
            && ElasticInferenceAcceleratorAssociations.ValueEquals(other.ElasticInferenceAcceleratorAssociations)
            && NetworkInterfaces.ValueEquals(other.NetworkInterfaces)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && RootDeviceName.ValueEquals(other.RootDeviceName)
            && RootDeviceType.ValueEquals(other.RootDeviceType)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && SourceDestCheck.ValueEquals(other.SourceDestCheck)
            && SpotInstanceRequestId.ValueEquals(other.SpotInstanceRequestId)
            && SriovNetSupport.ValueEquals(other.SriovNetSupport)
            && StateReason.ValueEquals(other.StateReason)
            && Tags.ValueEquals(other.Tags)
            && VirtualizationType.ValueEquals(other.VirtualizationType)
            && CpuOptions.ValueEquals(other.CpuOptions)
            && CapacityBlockId.ValueEquals(other.CapacityBlockId)
            && CapacityReservationId.ValueEquals(other.CapacityReservationId)
            && CapacityReservationSpecification.ValueEquals(other.CapacityReservationSpecification)
            && HibernationOptions.ValueEquals(other.HibernationOptions)
            && Licenses.ValueEquals(other.Licenses)
            && MetadataOptions.ValueEquals(other.MetadataOptions)
            && EnclaveOptions.ValueEquals(other.EnclaveOptions)
            && BootMode.ValueEquals(other.BootMode)
            && PlatformDetails.ValueEquals(other.PlatformDetails)
            && UsageOperation.ValueEquals(other.UsageOperation)
            && UsageOperationUpdateTime.ValueEquals(other.UsageOperationUpdateTime)
            && PrivateDnsNameOptions.ValueEquals(other.PrivateDnsNameOptions)
            && Ipv6Address.ValueEquals(other.Ipv6Address)
            && TpmSupport.ValueEquals(other.TpmSupport)
            && MaintenanceOptions.ValueEquals(other.MaintenanceOptions)
            && CurrentInstanceBootMode.ValueEquals(other.CurrentInstanceBootMode)
            && NetworkPerformanceOptions.ValueEquals(other.NetworkPerformanceOptions)
            && Operator.ValueEquals(other.Operator)
            && SecondaryInterfaces.ValueEquals(other.SecondaryInterfaces)
            && InstanceId.ValueEquals(other.InstanceId)
            && ImageId.ValueEquals(other.ImageId)
            && State.ValueEquals(other.State)
            && PrivateDnsName.ValueEquals(other.PrivateDnsName)
            && PublicDnsName.ValueEquals(other.PublicDnsName)
            && StateTransitionReason.ValueEquals(other.StateTransitionReason)
            && KeyName.ValueEquals(other.KeyName)
            && AmiLaunchIndex.ValueEquals(other.AmiLaunchIndex)
            && ProductCodes.ValueEquals(other.ProductCodes)
            && InstanceType.ValueEquals(other.InstanceType)
            && LaunchTime.ValueEquals(other.LaunchTime)
            && Placement.ValueEquals(other.Placement)
            && KernelId.ValueEquals(other.KernelId)
            && RamdiskId.ValueEquals(other.RamdiskId)
            && Platform.ValueEquals(other.Platform)
            && Monitoring.ValueEquals(other.Monitoring)
            && SubnetId.ValueEquals(other.SubnetId)
            && VpcId.ValueEquals(other.VpcId)
            && PrivateIpAddress.ValueEquals(other.PrivateIpAddress)
            && PublicIpAddress.ValueEquals(other.PublicIpAddress)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Architecture);
        hash.AddValue(BlockDeviceMappings);
        hash.AddValue(ClientToken);
        hash.AddValue(EbsOptimized);
        hash.AddValue(EnaSupport);
        hash.AddValue(Hypervisor);
        hash.AddValue(IamInstanceProfile);
        hash.AddValue(InstanceLifecycle);
        hash.AddValue(ElasticGpuAssociations);
        hash.AddValue(ElasticInferenceAcceleratorAssociations);
        hash.AddValue(NetworkInterfaces);
        hash.AddValue(OutpostArn);
        hash.AddValue(RootDeviceName);
        hash.AddValue(RootDeviceType);
        hash.AddValue(SecurityGroups);
        hash.AddValue(SourceDestCheck);
        hash.AddValue(SpotInstanceRequestId);
        hash.AddValue(SriovNetSupport);
        hash.AddValue(StateReason);
        hash.AddValue(Tags);
        hash.AddValue(VirtualizationType);
        hash.AddValue(CpuOptions);
        hash.AddValue(CapacityBlockId);
        hash.AddValue(CapacityReservationId);
        hash.AddValue(CapacityReservationSpecification);
        hash.AddValue(HibernationOptions);
        hash.AddValue(Licenses);
        hash.AddValue(MetadataOptions);
        hash.AddValue(EnclaveOptions);
        hash.AddValue(BootMode);
        hash.AddValue(PlatformDetails);
        hash.AddValue(UsageOperation);
        hash.AddValue(UsageOperationUpdateTime);
        hash.AddValue(PrivateDnsNameOptions);
        hash.AddValue(Ipv6Address);
        hash.AddValue(TpmSupport);
        hash.AddValue(MaintenanceOptions);
        hash.AddValue(CurrentInstanceBootMode);
        hash.AddValue(NetworkPerformanceOptions);
        hash.AddValue(Operator);
        hash.AddValue(SecondaryInterfaces);
        hash.AddValue(InstanceId);
        hash.AddValue(ImageId);
        hash.AddValue(State);
        hash.AddValue(PrivateDnsName);
        hash.AddValue(PublicDnsName);
        hash.AddValue(StateTransitionReason);
        hash.AddValue(KeyName);
        hash.AddValue(AmiLaunchIndex);
        hash.AddValue(ProductCodes);
        hash.AddValue(InstanceType);
        hash.AddValue(LaunchTime);
        hash.AddValue(Placement);
        hash.AddValue(KernelId);
        hash.AddValue(RamdiskId);
        hash.AddValue(Platform);
        hash.AddValue(Monitoring);
        hash.AddValue(SubnetId);
        hash.AddValue(VpcId);
        hash.AddValue(PrivateIpAddress);
        hash.AddValue(PublicIpAddress);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
