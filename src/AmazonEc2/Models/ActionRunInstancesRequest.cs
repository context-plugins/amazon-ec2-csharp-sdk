using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ActionRunInstancesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "RunInstances";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2016-11-15";

    /// <summary>
    /// The block device mapping, which defines the EBS volumes and instance store volumes to attach to the instance at launch. For more information, see Block device mappings in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDeviceMappings")]
    public IReadOnlyList<BlockDeviceMapping>? BlockDeviceMappings { get; init; }

    /// <summary>
    /// The ID of the AMI. An AMI ID is required to launch an instance and must be specified here or in a launch template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The instance type. For more information, see Amazon EC2 Instance Types Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeVariantXzsykr? InstanceType { get; init; }

    /// <summary>
    /// The number of IPv6 addresses to associate with the primary network interface. Amazon EC2 chooses the IPv6 addresses from the range of your subnet. You cannot specify this option and the option to assign specific IPv6 addresses in the same request. You can specify this option if you've specified a minimum number of instances to launch. You cannot specify this option and the network interfaces option in the same request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6AddressCount")]
    public int? Ipv6AddressCount { get; init; }

    /// <summary>
    /// The IPv6 addresses from the range of the subnet to associate with the primary network interface. You cannot specify this option and the option to assign a number of IPv6 addresses in the same request. You cannot specify this option if you've specified a minimum number of instances to launch. You cannot specify this option and the network interfaces option in the same request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Ipv6Addresses")]
    public IReadOnlyList<InstanceIpv6Address>? Ipv6Addresses { get; init; }

    /// <summary>
    /// The ID of the kernel. We recommend that you use PV-GRUB instead of kernels and RAM disks. For more information, see PV-GRUB in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KernelId")]
    public string? KernelId { get; init; }

    /// <summary>
    /// The name of the key pair. For more information, see Create a key pair for your EC2 instance. If you do not specify a key pair, you can't connect to the instance unless you choose an AMI that is configured to allow users another way to log in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyName")]
    public string? KeyName { get; init; }

    /// <summary>
    /// The maximum number of instances to launch. If you specify a value that is more capacity than Amazon EC2 can launch in the target Availability Zone, Amazon EC2 launches the largest possible number of instances above the specified minimum count. Constraints: Between 1 and the quota for the specified instance type for your account for this Region. For more information, see Amazon EC2 instance type quotas.
    /// </summary>
    [JsonPropertyName("MaxCount")]
    public required int MaxCount { get; init; }

    /// <summary>
    /// The minimum number of instances to launch. If you specify a value that is more capacity than Amazon EC2 can provide in the target Availability Zone, Amazon EC2 does not launch any instances. Constraints: Between 1 and the quota for the specified instance type for your account for this Region. For more information, see Amazon EC2 instance type quotas.
    /// </summary>
    [JsonPropertyName("MinCount")]
    public required int MinCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Monitoring")]
    public RunInstancesMonitoringEnabled? Monitoring { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Placement")]
    public Placement? Placement { get; init; }

    /// <summary>
    /// The ID of the RAM disk to select. Some kernels require additional drivers at launch. Check the kernel requirements for information about whether you need to specify a RAM disk. To find kernel requirements, go to the Amazon Web Services Resource Center and search for the kernel ID. We recommend that you use PV-GRUB instead of kernels and RAM disks. For more information, see PV-GRUB in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RamdiskId")]
    public string? RamdiskId { get; init; }

    /// <summary>
    /// The IDs of the security groups. If you specify a network interface, you must specify any security groups as part of the network interface instead of using this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// [Default VPC] The names of the security groups. If you specify a network interface, you must specify any security groups as part of the network interface instead of using this parameter. Default: Amazon EC2 uses the default security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<string>? SecurityGroups { get; init; }

    /// <summary>
    /// The ID of the subnet to launch the instance into. If you specify a network interface, you must specify any subnets as part of the network interface instead of using this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The user data to make available to the instance. User data must be base64-encoded. Depending on the tool or SDK that you're using, the base64-encoding might be performed for you. For more information, see Run commands at launch using instance user data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserData")]
    public string? UserData { get; init; }

    /// <summary>
    /// An elastic GPU to associate with the instance. Amazon Elastic Graphics reached end of life on January 8, 2024.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticGpuSpecification")]
    public IReadOnlyList<ElasticGpuSpecification>? ElasticGpuSpecification { get; init; }

    /// <summary>
    /// An elastic inference accelerator to associate with the instance. Amazon Elastic Inference is no longer available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticInferenceAccelerators")]
    public IReadOnlyList<ElasticInferenceAccelerator>? ElasticInferenceAccelerators { get; init; }

    /// <summary>
    /// The tags to apply to the resources that are created during instance launch. You can specify tags for the following resources only: Instances Volumes Spot Instance requests Network interfaces To tag a resource after it has been created, see CreateTags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<TagSpecification>? TagSpecifications { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LaunchTemplate")]
    public LaunchTemplateSpecification? LaunchTemplate { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMarketOptions")]
    public InstanceMarketOptionsRequest? InstanceMarketOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreditSpecification")]
    public CreditSpecificationRequest? CreditSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CpuOptions")]
    public CpuOptionsRequest? CpuOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationSpecification")]
    public CapacityReservationSpecification? CapacityReservationSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HibernationOptions")]
    public HibernationOptionsRequest? HibernationOptions { get; init; }

    /// <summary>
    /// The license configurations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LicenseSpecifications")]
    public IReadOnlyList<LicenseConfigurationRequest>? LicenseSpecifications { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetadataOptions")]
    public InstanceMetadataOptionsRequest? MetadataOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnclaveOptions")]
    public EnclaveOptionsRequest? EnclaveOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsNameOptions")]
    public PrivateDnsNameOptionsRequest? PrivateDnsNameOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceOptions")]
    public InstanceMaintenanceOptionsRequest? MaintenanceOptions { get; init; }

    /// <summary>
    /// Indicates whether an instance is enabled for stop protection. For more information, see Enable stop protection for your EC2 instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableApiStop")]
    public bool? DisableApiStop { get; init; }

    /// <summary>
    /// If you’re launching an instance into a dual-stack or IPv6-only subnet, you can enable assigning a primary IPv6 address. A primary IPv6 address is an IPv6 GUA address associated with an ENI that you have enabled to use a primary IPv6 address. Use this option if an instance relies on its IPv6 address not changing. When you launch the instance, Amazon Web Services will automatically assign an IPv6 address associated with the ENI attached to your instance to be the primary IPv6 address. Once you enable an IPv6 GUA address to be a primary IPv6, you cannot disable it. When you enable an IPv6 GUA add
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnablePrimaryIpv6")]
    public bool? EnablePrimaryIpv6 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkPerformanceOptions")]
    public InstanceNetworkPerformanceOptionsRequest? NetworkPerformanceOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorRequest? Operator { get; init; }

    /// <summary>
    /// The secondary interfaces to associate with the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryInterfaces")]
    public IReadOnlyList<InstanceSecondaryInterfaceSpecificationRequest>? SecondaryInterfaces { get; init; }

    /// <summary>
    /// Checks whether you have the required permissions for the operation, without actually making the request, and provides an error response. If you have the required permissions, the error response is DryRunOperation. Otherwise, it is UnauthorizedOperation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Indicates whether termination protection is enabled for the instance. The default is false, which means that you can terminate the instance using the Amazon EC2 console, command line tools, or API. You can enable termination protection when you launch an instance, while the instance is running, or while the instance is stopped.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableApiTermination")]
    public bool? DisableApiTermination { get; init; }

    /// <summary>
    /// Indicates whether an instance stops or terminates when you initiate shutdown from the instance (using the operating system command for system shutdown). Default: stop
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceInitiatedShutdownBehavior")]
    public InstanceInitiatedShutdownBehaviorVariantTfjxcl? InstanceInitiatedShutdownBehavior { get; init; }

    /// <summary>
    /// The primary IPv4 address. You must specify a value from the IPv4 address range of the subnet. Only one private IP address can be designated as primary. You can't specify this option if you've specified the option to designate a private IP address as the primary IP address in a network interface specification. You cannot specify this option if you're launching more than one instance in the request. You cannot specify this option and the network interfaces option in the same request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateIpAddress")]
    public string? PrivateIpAddress { get; init; }

    /// <summary>
    /// Unique, case-sensitive identifier you provide to ensure the idempotency of the request. If you do not specify a client token, a randomly generated token is used for the request to ensure idempotency. For more information, see Ensuring idempotency in Amazon EC2 API requests. Constraints: Maximum 64 ASCII characters
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// Reserved.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalInfo")]
    public string? AdditionalInfo { get; init; }

    /// <summary>
    /// The network interfaces to associate with the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaces")]
    public IReadOnlyList<InstanceNetworkInterfaceSpecification>? NetworkInterfaces { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IamInstanceProfile")]
    public IamInstanceProfileSpecification? IamInstanceProfile { get; init; }

    /// <summary>
    /// Indicates whether the instance is optimized for Amazon EBS I/O. This optimization provides dedicated throughput to Amazon EBS and an optimized configuration stack to provide optimal Amazon EBS I/O performance. This optimization isn't available with all instance types. Additional usage charges apply when using an EBS-optimized instance. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public bool? EbsOptimized { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionRunInstancesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && BlockDeviceMappings.ValueEquals(other.BlockDeviceMappings)
            && ImageId.ValueEquals(other.ImageId)
            && InstanceType.ValueEquals(other.InstanceType)
            && Ipv6AddressCount.ValueEquals(other.Ipv6AddressCount)
            && Ipv6Addresses.ValueEquals(other.Ipv6Addresses)
            && KernelId.ValueEquals(other.KernelId)
            && KeyName.ValueEquals(other.KeyName)
            && MaxCount.ValueEquals(other.MaxCount)
            && MinCount.ValueEquals(other.MinCount)
            && Monitoring.ValueEquals(other.Monitoring)
            && Placement.ValueEquals(other.Placement)
            && RamdiskId.ValueEquals(other.RamdiskId)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && SubnetId.ValueEquals(other.SubnetId)
            && UserData.ValueEquals(other.UserData)
            && ElasticGpuSpecification.ValueEquals(other.ElasticGpuSpecification)
            && ElasticInferenceAccelerators.ValueEquals(other.ElasticInferenceAccelerators)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && LaunchTemplate.ValueEquals(other.LaunchTemplate)
            && InstanceMarketOptions.ValueEquals(other.InstanceMarketOptions)
            && CreditSpecification.ValueEquals(other.CreditSpecification)
            && CpuOptions.ValueEquals(other.CpuOptions)
            && CapacityReservationSpecification.ValueEquals(other.CapacityReservationSpecification)
            && HibernationOptions.ValueEquals(other.HibernationOptions)
            && LicenseSpecifications.ValueEquals(other.LicenseSpecifications)
            && MetadataOptions.ValueEquals(other.MetadataOptions)
            && EnclaveOptions.ValueEquals(other.EnclaveOptions)
            && PrivateDnsNameOptions.ValueEquals(other.PrivateDnsNameOptions)
            && MaintenanceOptions.ValueEquals(other.MaintenanceOptions)
            && DisableApiStop.ValueEquals(other.DisableApiStop)
            && EnablePrimaryIpv6.ValueEquals(other.EnablePrimaryIpv6)
            && NetworkPerformanceOptions.ValueEquals(other.NetworkPerformanceOptions)
            && Operator.ValueEquals(other.Operator)
            && SecondaryInterfaces.ValueEquals(other.SecondaryInterfaces)
            && DryRun.ValueEquals(other.DryRun)
            && DisableApiTermination.ValueEquals(other.DisableApiTermination)
            && InstanceInitiatedShutdownBehavior.ValueEquals(other.InstanceInitiatedShutdownBehavior)
            && PrivateIpAddress.ValueEquals(other.PrivateIpAddress)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalInfo.ValueEquals(other.AdditionalInfo)
            && NetworkInterfaces.ValueEquals(other.NetworkInterfaces)
            && IamInstanceProfile.ValueEquals(other.IamInstanceProfile)
            && EbsOptimized.ValueEquals(other.EbsOptimized)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(BlockDeviceMappings);
        hash.AddValue(ImageId);
        hash.AddValue(InstanceType);
        hash.AddValue(Ipv6AddressCount);
        hash.AddValue(Ipv6Addresses);
        hash.AddValue(KernelId);
        hash.AddValue(KeyName);
        hash.AddValue(MaxCount);
        hash.AddValue(MinCount);
        hash.AddValue(Monitoring);
        hash.AddValue(Placement);
        hash.AddValue(RamdiskId);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(SecurityGroups);
        hash.AddValue(SubnetId);
        hash.AddValue(UserData);
        hash.AddValue(ElasticGpuSpecification);
        hash.AddValue(ElasticInferenceAccelerators);
        hash.AddValue(TagSpecifications);
        hash.AddValue(LaunchTemplate);
        hash.AddValue(InstanceMarketOptions);
        hash.AddValue(CreditSpecification);
        hash.AddValue(CpuOptions);
        hash.AddValue(CapacityReservationSpecification);
        hash.AddValue(HibernationOptions);
        hash.AddValue(LicenseSpecifications);
        hash.AddValue(MetadataOptions);
        hash.AddValue(EnclaveOptions);
        hash.AddValue(PrivateDnsNameOptions);
        hash.AddValue(MaintenanceOptions);
        hash.AddValue(DisableApiStop);
        hash.AddValue(EnablePrimaryIpv6);
        hash.AddValue(NetworkPerformanceOptions);
        hash.AddValue(Operator);
        hash.AddValue(SecondaryInterfaces);
        hash.AddValue(DryRun);
        hash.AddValue(DisableApiTermination);
        hash.AddValue(InstanceInitiatedShutdownBehavior);
        hash.AddValue(PrivateIpAddress);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalInfo);
        hash.AddValue(NetworkInterfaces);
        hash.AddValue(IamInstanceProfile);
        hash.AddValue(EbsOptimized);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
