using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The AMI attribute. Note: The blockDeviceMapping attribute is deprecated. Using this attribute returns the Client.AuthFailure error. To get information about the block device mappings for an AMI, describe the image instead.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeAmazonElasticComputeCloudImageAttributeApi>))]
public sealed class AttributeAmazonElasticComputeCloudImageAttributeApi : OpenStringEnum<AttributeAmazonElasticComputeCloudImageAttributeApi>
{
    private AttributeAmazonElasticComputeCloudImageAttributeApi(string value) : base(value)
    {
    }

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi Description = new("description");

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi Kernel = new("kernel");

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi Ramdisk = new("ramdisk");

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi LaunchPermission = new(
        "launchPermission");

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi ProductCodes = new("productCodes");

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi BlockDeviceMapping = new(
        "blockDeviceMapping");

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi SriovNetSupport = new("sriovNetSupport");

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi BootMode = new("bootMode");

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi TpmSupport = new("tpmSupport");

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi UefiData = new("uefiData");

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi LastLaunchedTime = new(
        "lastLaunchedTime");

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi ImdsSupport = new("imdsSupport");

    public static readonly AttributeAmazonElasticComputeCloudImageAttributeApi DeregistrationProtection = new(
        "deregistrationProtection");

    public TResult Match<TResult>(Func<TResult> onDescription,
        Func<TResult> onKernel,
        Func<TResult> onRamdisk,
        Func<TResult> onLaunchPermission,
        Func<TResult> onProductCodes,
        Func<TResult> onBlockDeviceMapping,
        Func<TResult> onSriovNetSupport,
        Func<TResult> onBootMode,
        Func<TResult> onTpmSupport,
        Func<TResult> onUefiData,
        Func<TResult> onLastLaunchedTime,
        Func<TResult> onImdsSupport,
        Func<TResult> onDeregistrationProtection,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Description => onDescription(),
            _ when this == Kernel => onKernel(),
            _ when this == Ramdisk => onRamdisk(),
            _ when this == LaunchPermission => onLaunchPermission(),
            _ when this == ProductCodes => onProductCodes(),
            _ when this == BlockDeviceMapping => onBlockDeviceMapping(),
            _ when this == SriovNetSupport => onSriovNetSupport(),
            _ when this == BootMode => onBootMode(),
            _ when this == TpmSupport => onTpmSupport(),
            _ when this == UefiData => onUefiData(),
            _ when this == LastLaunchedTime => onLastLaunchedTime(),
            _ when this == ImdsSupport => onImdsSupport(),
            _ when this == DeregistrationProtection => onDeregistrationProtection(),
            _ => otherwise(Value)
        };

    public void Match(Action onDescription,
        Action onKernel,
        Action onRamdisk,
        Action onLaunchPermission,
        Action onProductCodes,
        Action onBlockDeviceMapping,
        Action onSriovNetSupport,
        Action onBootMode,
        Action onTpmSupport,
        Action onUefiData,
        Action onLastLaunchedTime,
        Action onImdsSupport,
        Action onDeregistrationProtection,
        Action<string> otherwise)
    {
        if (this == Description) onDescription();
        else if (this == Kernel) onKernel();
        else if (this == Ramdisk) onRamdisk();
        else if (this == LaunchPermission) onLaunchPermission();
        else if (this == ProductCodes) onProductCodes();
        else if (this == BlockDeviceMapping) onBlockDeviceMapping();
        else if (this == SriovNetSupport) onSriovNetSupport();
        else if (this == BootMode) onBootMode();
        else if (this == TpmSupport) onTpmSupport();
        else if (this == UefiData) onUefiData();
        else if (this == LastLaunchedTime) onLastLaunchedTime();
        else if (this == ImdsSupport) onImdsSupport();
        else if (this == DeregistrationProtection) onDeregistrationProtection();
        else otherwise(Value);
    }
}
