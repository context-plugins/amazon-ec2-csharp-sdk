using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ResponseLaunchTemplateDataAmazonElasticComputeCloudOperationsApi
{
    /// <summary>
    /// The ID of the kernel, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KernelId")]
    public string? KernelId { get; init; }

    /// <summary>
    /// Indicates whether the instance is optimized for Amazon EBS I/O.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsOptimized")]
    public bool? EbsOptimized { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IamInstanceProfile")]
    public LaunchTemplateIamInstanceProfileSpecification? IamInstanceProfile { get; init; }

    /// <summary>
    /// The block device mappings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDeviceMappings")]
    public IReadOnlyList<LaunchTemplateBlockDeviceMapping>? BlockDeviceMappings { get; init; }

    /// <summary>
    /// The network interfaces.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaces")]
    public IReadOnlyList<LaunchTemplateInstanceNetworkInterfaceSpecification>? NetworkInterfaces { get; init; }

    /// <summary>
    /// The ID of the AMI or a Systems Manager parameter. The Systems Manager parameter will resolve to the ID of the AMI at instance launch. The value depends on what you specified in the request. The possible values are: If an AMI ID was specified in the request, then this is the AMI ID. If a Systems Manager parameter was specified in the request, and ResolveAlias was configured as true, then this is the AMI ID that the parameter is mapped to in the Parameter Store. If a Systems Manager parameter was specified in the request, and ResolveAlias was configured as false, then this is the parameter value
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
    /// The name of the key pair.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KeyName")]
    public string? KeyName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Monitoring")]
    public LaunchTemplatesMonitoring? Monitoring { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Placement")]
    public LaunchTemplatePlacementAmazonElasticComputeCloudOperationsApi? Placement { get; init; }

    /// <summary>
    /// The ID of the RAM disk, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RamDiskId")]
    public string? RamDiskId { get; init; }

    /// <summary>
    /// If set to true, indicates that the instance cannot be terminated using the Amazon EC2 console, command line tool, or API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableApiTermination")]
    public bool? DisableApiTermination { get; init; }

    /// <summary>
    /// Indicates whether an instance stops or terminates when you initiate shutdown from the instance (using the operating system command for system shutdown).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceInitiatedShutdownBehavior")]
    public InstanceInitiatedShutdownBehavior? InstanceInitiatedShutdownBehavior { get; init; }

    /// <summary>
    /// The user data for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserData")]
    public string? UserData { get; init; }

    /// <summary>
    /// The tags that are applied to the resources that are created during instance launch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TagSpecifications")]
    public IReadOnlyList<LaunchTemplateTagSpecification>? TagSpecifications { get; init; }

    /// <summary>
    /// Deprecated. Amazon Elastic Graphics reached end of life on January 8, 2024.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticGpuSpecifications")]
    public IReadOnlyList<ElasticGpuSpecificationResponse>? ElasticGpuSpecifications { get; init; }

    /// <summary>
    /// Amazon Elastic Inference is no longer available. An elastic inference accelerator to associate with the instance. Elastic inference accelerators are a resource you can attach to your Amazon EC2 instances to accelerate your Deep Learning (DL) inference workloads. You cannot specify accelerators from different generations in the same request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticInferenceAccelerators")]
    public IReadOnlyList<LaunchTemplateElasticInferenceAcceleratorResponse>? ElasticInferenceAccelerators { get; init; }

    /// <summary>
    /// The security group IDs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupIds")]
    public IReadOnlyList<string>? SecurityGroupIds { get; init; }

    /// <summary>
    /// The security group names.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroups")]
    public IReadOnlyList<string>? SecurityGroups { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceMarketOptions")]
    public LaunchTemplateInstanceMarketOptionsAmazonElasticComputeCloudOperationsApi? InstanceMarketOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreditSpecification")]
    public CreditSpecification? CreditSpecification { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CpuOptions")]
    public LaunchTemplateCpuOptionsAmazonElasticComputeCloudOperationsApi? CpuOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityReservationSpecification")]
    public LaunchTemplateCapacityReservationSpecificationResponse? CapacityReservationSpecification { get; init; }

    /// <summary>
    /// The license configurations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LicenseSpecifications")]
    public IReadOnlyList<LaunchTemplateLicenseConfiguration>? LicenseSpecifications { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HibernationOptions")]
    public LaunchTemplateHibernationOptions? HibernationOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MetadataOptions")]
    public LaunchTemplateInstanceMetadataOptionsAmazonElasticComputeCloudOperationsApi? MetadataOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnclaveOptions")]
    public LaunchTemplateEnclaveOptions? EnclaveOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceRequirements")]
    public InstanceRequirements? InstanceRequirements { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateDnsNameOptions")]
    public LaunchTemplatePrivateDnsNameOptions? PrivateDnsNameOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaintenanceOptions")]
    public LaunchTemplateInstanceMaintenanceOptions? MaintenanceOptions { get; init; }

    /// <summary>
    /// Indicates whether the instance is enabled for stop protection. For more information, see Enable stop protection for your EC2 instances in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisableApiStop")]
    public bool? DisableApiStop { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Operator")]
    public OperatorResponse? Operator { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkPerformanceOptions")]
    public LaunchTemplateNetworkPerformanceOptions? NetworkPerformanceOptions { get; init; }

    /// <summary>
    /// The secondary interfaces associated with the launch template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecondaryInterfaces")]
    public IReadOnlyList<LaunchTemplateInstanceSecondaryInterfaceSpecificationAmazonElasticComputeCloudOperationsApi>? SecondaryInterfaces { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResponseLaunchTemplateDataAmazonElasticComputeCloudOperationsApi? other)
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
