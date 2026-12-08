using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record RequestLaunchTemplateData
{
    /// <summary>
    /// The ID of the kernel. We recommend that you use PV-GRUB instead of kernels and RAM disks. For more information, see User provided kernels in the Amazon Linux 2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KernelId")]
    public string? KernelId { get; init; }

    /// <summary>
    /// Indicates whether the instance is optimized for Amazon EBS I/O. This optimization provides dedicated throughput to Amazon EBS and an optimized configuration stack to provide optimal Amazon EBS I/O performance. This optimization isn't available with all instance types. Additional usage charges apply when using an EBS-optimized instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public bool? EbsOptimized { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IamInstanceProfile")]
    public LaunchTemplateIamInstanceProfileSpecificationRequest? IamInstanceProfile { get; init; }

    /// <summary>
    /// The block device mapping.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDeviceMappings")]
    public IReadOnlyList<LaunchTemplateBlockDeviceMappingRequest>? BlockDeviceMappings { get; init; }

    /// <summary>
    /// The network interfaces for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaces")]
    public IReadOnlyList<LaunchTemplateInstanceNetworkInterfaceSpecificationRequest>? NetworkInterfaces { get; init; }

    /// <summary>
    /// The ID of the AMI in the format ami-0ac394d6a3example. Alternatively, you can specify a Systems Manager parameter, using one of the following formats. The Systems Manager parameter will resolve to an AMI ID on launch. To reference a public parameter: resolve:ssm:public-parameter To reference a parameter stored in the same account: resolve:ssm:parameter-name resolve:ssm:parameter-name:version-number resolve:ssm:parameter-name:label To reference a parameter shared from another Amazon Web Services account: resolve:ssm:parameter-ARN resolve:ssm:parameter-ARN:version-number resolve:ssm:parameter-AR
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The instance type. For more information, see Amazon EC2 instance types in the Amazon EC2 User Guide. If you specify InstanceType, you can't specify InstanceRequirements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeAmazonElasticComputeCloudLaunchTemplateVersionApi? InstanceType { get; init; }

    /// <summary>
    /// The name of the key pair. You can create a key pair using CreateKeyPair or ImportKeyPair. If you do not specify a key pair, you can't connect to the instance unless you choose an AMI that is configured to allow users another way to log in.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyName")]
    public string? KeyName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Monitoring")]
    public LaunchTemplatesMonitoringRequest? Monitoring { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Placement")]
    public LaunchTemplatePlacementRequest? Placement { get; init; }

    /// <summary>
    /// The ID of the RAM disk. We recommend that you use PV-GRUB instead of kernels and RAM disks. For more information, see User provided kernels in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RamDiskId")]
    public string? RamDiskId { get; init; }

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
    /// The user data to make available to the instance. You must provide base64-encoded text. User data is limited to 16 KB. For more information, see Run commands when you launch an EC2 instance with user data input in the Amazon EC2 User Guide. If you are creating the launch template for use with Batch, the user data must be provided in the MIME multi-part archive format. For more information, see Amazon EC2 user data in launch templates in the Batch User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserData")]
    public string? UserData { get; init; }

    /// <summary>
    /// The tags to apply to the resources that are created during instance launch. These tags are not applied to the launch template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<LaunchTemplateTagSpecificationRequest>? TagSpecifications { get; init; }

    /// <summary>
    /// Deprecated. Amazon Elastic Graphics reached end of life on January 8, 2024.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticGpuSpecifications")]
    public IReadOnlyList<ElasticGpuSpecification>? ElasticGpuSpecifications { get; init; }

    /// <summary>
    /// Amazon Elastic Inference is no longer available. An elastic inference accelerator to associate with the instance. Elastic inference accelerators are a resource you can attach to your Amazon EC2 instances to accelerate your Deep Learning (DL) inference workloads. You cannot specify accelerators from different generations in the same request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticInferenceAccelerators")]
    public IReadOnlyList<LaunchTemplateElasticInferenceAccelerator>? ElasticInferenceAccelerators { get; init; }

    /// <summary>
    /// The IDs of the security groups. If you specify a network interface, you must specify any security groups as part of the network interface instead of using this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The names of the security groups. For a nondefault VPC, you must use security group IDs instead. If you specify a network interface, you must specify any security groups as part of the network interface instead of using this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<string>? SecurityGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMarketOptions")]
    public LaunchTemplateInstanceMarketOptionsRequest? InstanceMarketOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreditSpecification")]
    public CreditSpecificationRequest? CreditSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CpuOptions")]
    public LaunchTemplateCpuOptionsRequest? CpuOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationSpecification")]
    public LaunchTemplateCapacityReservationSpecificationRequest? CapacityReservationSpecification { get; init; }

    /// <summary>
    /// The license configurations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LicenseSpecifications")]
    public IReadOnlyList<LaunchTemplateLicenseConfigurationRequest>? LicenseSpecifications { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HibernationOptions")]
    public LaunchTemplateHibernationOptionsRequest? HibernationOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetadataOptions")]
    public LaunchTemplateInstanceMetadataOptionsRequest? MetadataOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnclaveOptions")]
    public LaunchTemplateEnclaveOptionsRequest? EnclaveOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRequirements")]
    public InstanceRequirementsRequest? InstanceRequirements { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsNameOptions")]
    public LaunchTemplatePrivateDnsNameOptionsRequest? PrivateDnsNameOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceOptions")]
    public LaunchTemplateInstanceMaintenanceOptionsRequest? MaintenanceOptions { get; init; }

    /// <summary>
    /// Indicates whether to enable the instance for stop protection. For more information, see Enable stop protection for your EC2 instances in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableApiStop")]
    public bool? DisableApiStop { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorRequest? Operator { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkPerformanceOptions")]
    public LaunchTemplateNetworkPerformanceOptionsRequest? NetworkPerformanceOptions { get; init; }

    /// <summary>
    /// The secondary interfaces to associate with instances launched from the template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryInterfaces")]
    public IReadOnlyList<LaunchTemplateInstanceSecondaryInterfaceSpecificationRequest>? SecondaryInterfaces { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RequestLaunchTemplateData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return KernelId.ValueEquals(other.KernelId)
            && EbsOptimized.ValueEquals(other.EbsOptimized)
            && IamInstanceProfile.ValueEquals(other.IamInstanceProfile)
            && BlockDeviceMappings.ValueEquals(other.BlockDeviceMappings)
            && NetworkInterfaces.ValueEquals(other.NetworkInterfaces)
            && ImageId.ValueEquals(other.ImageId)
            && InstanceType.ValueEquals(other.InstanceType)
            && KeyName.ValueEquals(other.KeyName)
            && Monitoring.ValueEquals(other.Monitoring)
            && Placement.ValueEquals(other.Placement)
            && RamDiskId.ValueEquals(other.RamDiskId)
            && DisableApiTermination.ValueEquals(other.DisableApiTermination)
            && InstanceInitiatedShutdownBehavior.ValueEquals(other.InstanceInitiatedShutdownBehavior)
            && UserData.ValueEquals(other.UserData)
            && TagSpecifications.ValueEquals(other.TagSpecifications)
            && ElasticGpuSpecifications.ValueEquals(other.ElasticGpuSpecifications)
            && ElasticInferenceAccelerators.ValueEquals(other.ElasticInferenceAccelerators)
            && SecurityGroupIds.ValueEquals(other.SecurityGroupIds)
            && SecurityGroups.ValueEquals(other.SecurityGroups)
            && InstanceMarketOptions.ValueEquals(other.InstanceMarketOptions)
            && CreditSpecification.ValueEquals(other.CreditSpecification)
            && CpuOptions.ValueEquals(other.CpuOptions)
            && CapacityReservationSpecification.ValueEquals(other.CapacityReservationSpecification)
            && LicenseSpecifications.ValueEquals(other.LicenseSpecifications)
            && HibernationOptions.ValueEquals(other.HibernationOptions)
            && MetadataOptions.ValueEquals(other.MetadataOptions)
            && EnclaveOptions.ValueEquals(other.EnclaveOptions)
            && InstanceRequirements.ValueEquals(other.InstanceRequirements)
            && PrivateDnsNameOptions.ValueEquals(other.PrivateDnsNameOptions)
            && MaintenanceOptions.ValueEquals(other.MaintenanceOptions)
            && DisableApiStop.ValueEquals(other.DisableApiStop)
            && Operator.ValueEquals(other.Operator)
            && NetworkPerformanceOptions.ValueEquals(other.NetworkPerformanceOptions)
            && SecondaryInterfaces.ValueEquals(other.SecondaryInterfaces)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(KernelId);
        hash.AddValue(EbsOptimized);
        hash.AddValue(IamInstanceProfile);
        hash.AddValue(BlockDeviceMappings);
        hash.AddValue(NetworkInterfaces);
        hash.AddValue(ImageId);
        hash.AddValue(InstanceType);
        hash.AddValue(KeyName);
        hash.AddValue(Monitoring);
        hash.AddValue(Placement);
        hash.AddValue(RamDiskId);
        hash.AddValue(DisableApiTermination);
        hash.AddValue(InstanceInitiatedShutdownBehavior);
        hash.AddValue(UserData);
        hash.AddValue(TagSpecifications);
        hash.AddValue(ElasticGpuSpecifications);
        hash.AddValue(ElasticInferenceAccelerators);
        hash.AddValue(SecurityGroupIds);
        hash.AddValue(SecurityGroups);
        hash.AddValue(InstanceMarketOptions);
        hash.AddValue(CreditSpecification);
        hash.AddValue(CpuOptions);
        hash.AddValue(CapacityReservationSpecification);
        hash.AddValue(LicenseSpecifications);
        hash.AddValue(HibernationOptions);
        hash.AddValue(MetadataOptions);
        hash.AddValue(EnclaveOptions);
        hash.AddValue(InstanceRequirements);
        hash.AddValue(PrivateDnsNameOptions);
        hash.AddValue(MaintenanceOptions);
        hash.AddValue(DisableApiStop);
        hash.AddValue(Operator);
        hash.AddValue(NetworkPerformanceOptions);
        hash.AddValue(SecondaryInterfaces);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
