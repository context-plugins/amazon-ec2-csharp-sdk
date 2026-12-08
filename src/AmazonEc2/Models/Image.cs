using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record Image
{
    /// <summary>
    /// The platform details associated with the billing code of the AMI. For more information, see Understand AMI billing information in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlatformDetails")]
    public string? PlatformDetails { get; init; }

    /// <summary>
    /// The operation of the Amazon EC2 instance and the billing code that is associated with the AMI. usageOperation corresponds to the lineitem/Operation column on your Amazon Web Services Cost and Usage Report and in the Amazon Web Services Price List API. You can view these fields on the Instances or AMIs pages in the Amazon EC2 console, or in the responses that are returned by the DescribeImages command in the Amazon EC2 API, or the describe-images command in the CLI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UsageOperation")]
    public string? UsageOperation { get; init; }

    /// <summary>
    /// Any block device mapping entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BlockDeviceMappings")]
    public IReadOnlyList<BlockDeviceMapping>? BlockDeviceMappings { get; init; }

    /// <summary>
    /// The description of the AMI that was provided during image creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Specifies whether enhanced networking with ENA is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnaSupport")]
    public bool? EnaSupport { get; init; }

    /// <summary>
    /// The hypervisor type of the image. Only xen is supported. ovm is not supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hypervisor")]
    public Hypervisor? Hypervisor { get; init; }

    /// <summary>
    /// The owner alias (amazon | aws-backup-vault | aws-marketplace).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageOwnerAlias")]
    public string? ImageOwnerAlias { get; init; }

    /// <summary>
    /// The name of the AMI that was provided during image creation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The device name of the root device volume (for example, /dev/sda1).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RootDeviceName")]
    public string? RootDeviceName { get; init; }

    /// <summary>
    /// The type of root device used by the AMI. The AMI can use an Amazon EBS volume or an instance store volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RootDeviceType")]
    public RootDeviceType? RootDeviceType { get; init; }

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
    /// Any tags assigned to the image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    /// <summary>
    /// The type of virtualization of the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VirtualizationType")]
    public VirtualizationType? VirtualizationType { get; init; }

    /// <summary>
    /// The boot mode of the image. For more information, see Instance launch behavior with Amazon EC2 boot modes in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BootMode")]
    public BootMode? BootMode { get; init; }

    /// <summary>
    /// If the image is configured for NitroTPM support, the value is v2.0. For more information, see NitroTPM in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TpmSupport")]
    public TpmSupport? TpmSupport { get; init; }

    /// <summary>
    /// The date and time to deprecate the AMI, in UTC, in the following format: YYYY-MM-DDTHH:MM:SSZ. If you specified a value for seconds, Amazon EC2 rounds the seconds to the nearest minute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeprecationTime")]
    public string? DeprecationTime { get; init; }

    /// <summary>
    /// If v2.0, it indicates that IMDSv2 is specified in the AMI. Instances launched from this AMI will have HttpTokens automatically set to required so that, by default, the instance requires that IMDSv2 is used when requesting instance metadata. In addition, HttpPutResponseHopLimit is set to 2. For more information, see Configure the AMI in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImdsSupport")]
    public ImdsSupport? ImdsSupport { get; init; }

    /// <summary>
    /// The ID of the instance that the AMI was created from if the AMI was created using CreateImage. This field only appears if the AMI was created using CreateImage.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceInstanceId")]
    public string? SourceInstanceId { get; init; }

    /// <summary>
    /// Indicates whether deregistration protection is enabled for the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeregistrationProtection")]
    public string? DeregistrationProtection { get; init; }

    /// <summary>
    /// The date and time, in ISO 8601 date-time format, when the AMI was last used to launch an EC2 instance. When the AMI is used to launch an instance, there is a 24-hour delay before that usage is reported. lastLaunchedTime data is available starting April 2017.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastLaunchedTime")]
    public string? LastLaunchedTime { get; init; }

    /// <summary>
    /// If true, the AMI satisfies the criteria for Allowed AMIs and can be discovered and used in the account. If false and Allowed AMIs is set to enabled, the AMI can't be discovered or used in the account. If false and Allowed AMIs is set to audit-mode, the AMI can be discovered and used in the account. For more information, see Control the discovery and use of AMIs in Amazon EC2 with Allowed AMIs in Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageAllowed")]
    public bool? ImageAllowed { get; init; }

    /// <summary>
    /// The ID of the source AMI from which the AMI was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceImageId")]
    public string? SourceImageId { get; init; }

    /// <summary>
    /// The Region of the source AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceImageRegion")]
    public string? SourceImageRegion { get; init; }

    /// <summary>
    /// Indicates whether the image is eligible for Amazon Web Services Free Tier. If true, the AMI is eligible for Free Tier and can be used to launch instances under the Free Tier limits. If false, the AMI is not eligible for Free Tier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FreeTierEligible")]
    public bool? FreeTierEligible { get; init; }

    /// <summary>
    /// The name of the public Systems Manager parameter that resolves to this AMI, under the aws/service/ namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PublicSsmParameterName")]
    public string? PublicSsmParameterName { get; init; }

    /// <summary>
    /// The watermarks attached to the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageWatermarks")]
    public IReadOnlyList<ImageWatermark>? ImageWatermarks { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScanResults")]
    public ScanResults? ScanResults { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTypeSpecification")]
    public InstanceTypeSpecification? InstanceTypeSpecification { get; init; }

    /// <summary>
    /// The ID of the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageId")]
    public string? ImageId { get; init; }

    /// <summary>
    /// The location of the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageLocation")]
    public string? ImageLocation { get; init; }

    /// <summary>
    /// The current state of the AMI. If the state is available, the image is successfully registered and can be used to launch an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public State? State { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services account that owns the image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OwnerId")]
    public string? OwnerId { get; init; }

    /// <summary>
    /// The date and time the image was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public string? CreationDate { get; init; }

    /// <summary>
    /// Indicates whether the image has public launch permissions. The value is true if this image has public launch permissions or false if it has only implicit and explicit launch permissions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Public")]
    public bool? Public { get; init; }

    /// <summary>
    /// Any product codes associated with the AMI.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProductCodes")]
    public IReadOnlyList<ProductCode>? ProductCodes { get; init; }

    /// <summary>
    /// The architecture of the image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Architecture")]
    public Architecture? Architecture { get; init; }

    /// <summary>
    /// The type of image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageType")]
    public ImageType? ImageType { get; init; }

    /// <summary>
    /// The kernel associated with the image, if any. Only applicable for machine images.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KernelId")]
    public string? KernelId { get; init; }

    /// <summary>
    /// The RAM disk associated with the image, if any. Only applicable for machine images.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RamdiskId")]
    public string? RamdiskId { get; init; }

    /// <summary>
    /// This value is set to windows for Windows AMIs; otherwise, it is blank.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Platform")]
    public Platform? Platform { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Image? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PlatformDetails.ValueEquals(other.PlatformDetails)
            && UsageOperation.ValueEquals(other.UsageOperation)
            && BlockDeviceMappings.ValueEquals(other.BlockDeviceMappings)
            && Description.ValueEquals(other.Description)
            && EnaSupport.ValueEquals(other.EnaSupport)
            && Hypervisor.ValueEquals(other.Hypervisor)
            && ImageOwnerAlias.ValueEquals(other.ImageOwnerAlias)
            && Name.ValueEquals(other.Name)
            && RootDeviceName.ValueEquals(other.RootDeviceName)
            && RootDeviceType.ValueEquals(other.RootDeviceType)
            && SriovNetSupport.ValueEquals(other.SriovNetSupport)
            && StateReason.ValueEquals(other.StateReason)
            && Tags.ValueEquals(other.Tags)
            && VirtualizationType.ValueEquals(other.VirtualizationType)
            && BootMode.ValueEquals(other.BootMode)
            && TpmSupport.ValueEquals(other.TpmSupport)
            && DeprecationTime.ValueEquals(other.DeprecationTime)
            && ImdsSupport.ValueEquals(other.ImdsSupport)
            && SourceInstanceId.ValueEquals(other.SourceInstanceId)
            && DeregistrationProtection.ValueEquals(other.DeregistrationProtection)
            && LastLaunchedTime.ValueEquals(other.LastLaunchedTime)
            && ImageAllowed.ValueEquals(other.ImageAllowed)
            && SourceImageId.ValueEquals(other.SourceImageId)
            && SourceImageRegion.ValueEquals(other.SourceImageRegion)
            && FreeTierEligible.ValueEquals(other.FreeTierEligible)
            && PublicSsmParameterName.ValueEquals(other.PublicSsmParameterName)
            && ImageWatermarks.ValueEquals(other.ImageWatermarks)
            && ScanResults.ValueEquals(other.ScanResults)
            && InstanceTypeSpecification.ValueEquals(other.InstanceTypeSpecification)
            && ImageId.ValueEquals(other.ImageId)
            && ImageLocation.ValueEquals(other.ImageLocation)
            && State.ValueEquals(other.State)
            && OwnerId.ValueEquals(other.OwnerId)
            && CreationDate.ValueEquals(other.CreationDate)
            && Public.ValueEquals(other.Public)
            && ProductCodes.ValueEquals(other.ProductCodes)
            && Architecture.ValueEquals(other.Architecture)
            && ImageType.ValueEquals(other.ImageType)
            && KernelId.ValueEquals(other.KernelId)
            && RamdiskId.ValueEquals(other.RamdiskId)
            && Platform.ValueEquals(other.Platform)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PlatformDetails);
        hash.AddValue(UsageOperation);
        hash.AddValue(BlockDeviceMappings);
        hash.AddValue(Description);
        hash.AddValue(EnaSupport);
        hash.AddValue(Hypervisor);
        hash.AddValue(ImageOwnerAlias);
        hash.AddValue(Name);
        hash.AddValue(RootDeviceName);
        hash.AddValue(RootDeviceType);
        hash.AddValue(SriovNetSupport);
        hash.AddValue(StateReason);
        hash.AddValue(Tags);
        hash.AddValue(VirtualizationType);
        hash.AddValue(BootMode);
        hash.AddValue(TpmSupport);
        hash.AddValue(DeprecationTime);
        hash.AddValue(ImdsSupport);
        hash.AddValue(SourceInstanceId);
        hash.AddValue(DeregistrationProtection);
        hash.AddValue(LastLaunchedTime);
        hash.AddValue(ImageAllowed);
        hash.AddValue(SourceImageId);
        hash.AddValue(SourceImageRegion);
        hash.AddValue(FreeTierEligible);
        hash.AddValue(PublicSsmParameterName);
        hash.AddValue(ImageWatermarks);
        hash.AddValue(ScanResults);
        hash.AddValue(InstanceTypeSpecification);
        hash.AddValue(ImageId);
        hash.AddValue(ImageLocation);
        hash.AddValue(State);
        hash.AddValue(OwnerId);
        hash.AddValue(CreationDate);
        hash.AddValue(Public);
        hash.AddValue(ProductCodes);
        hash.AddValue(Architecture);
        hash.AddValue(ImageType);
        hash.AddValue(KernelId);
        hash.AddValue(RamdiskId);
        hash.AddValue(Platform);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
