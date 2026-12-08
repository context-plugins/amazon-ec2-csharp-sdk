using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The instance attribute. Note that the enaSupport attribute is not supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeAmazonElasticComputeCloudInstanceAttributeApi>))]
public sealed class AttributeAmazonElasticComputeCloudInstanceAttributeApi : OpenStringEnum<AttributeAmazonElasticComputeCloudInstanceAttributeApi>
{
    private AttributeAmazonElasticComputeCloudInstanceAttributeApi(string value) : base(value)
    {
    }

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi InstanceType = new("instanceType");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi Kernel = new("kernel");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi Ramdisk = new("ramdisk");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi UserData = new("userData");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi DisableApiTermination = new(
        "disableApiTermination");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi InstanceInitiatedShutdownBehavior = new(
        "instanceInitiatedShutdownBehavior");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi RootDeviceName = new(
        "rootDeviceName");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi BlockDeviceMapping = new(
        "blockDeviceMapping");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi ProductCodes = new("productCodes");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi SourceDestCheck = new(
        "sourceDestCheck");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi GroupSet = new("groupSet");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi EbsOptimized = new("ebsOptimized");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi SriovNetSupport = new(
        "sriovNetSupport");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi EnaSupport = new("enaSupport");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi EnclaveOptions = new(
        "enclaveOptions");

    public static readonly AttributeAmazonElasticComputeCloudInstanceAttributeApi DisableApiStop = new(
        "disableApiStop");

    public TResult Match<TResult>(Func<TResult> onInstanceType,
        Func<TResult> onKernel,
        Func<TResult> onRamdisk,
        Func<TResult> onUserData,
        Func<TResult> onDisableApiTermination,
        Func<TResult> onInstanceInitiatedShutdownBehavior,
        Func<TResult> onRootDeviceName,
        Func<TResult> onBlockDeviceMapping,
        Func<TResult> onProductCodes,
        Func<TResult> onSourceDestCheck,
        Func<TResult> onGroupSet,
        Func<TResult> onEbsOptimized,
        Func<TResult> onSriovNetSupport,
        Func<TResult> onEnaSupport,
        Func<TResult> onEnclaveOptions,
        Func<TResult> onDisableApiStop,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstanceType => onInstanceType(),
            _ when this == Kernel => onKernel(),
            _ when this == Ramdisk => onRamdisk(),
            _ when this == UserData => onUserData(),
            _ when this == DisableApiTermination => onDisableApiTermination(),
            _ when this == InstanceInitiatedShutdownBehavior => onInstanceInitiatedShutdownBehavior(),
            _ when this == RootDeviceName => onRootDeviceName(),
            _ when this == BlockDeviceMapping => onBlockDeviceMapping(),
            _ when this == ProductCodes => onProductCodes(),
            _ when this == SourceDestCheck => onSourceDestCheck(),
            _ when this == GroupSet => onGroupSet(),
            _ when this == EbsOptimized => onEbsOptimized(),
            _ when this == SriovNetSupport => onSriovNetSupport(),
            _ when this == EnaSupport => onEnaSupport(),
            _ when this == EnclaveOptions => onEnclaveOptions(),
            _ when this == DisableApiStop => onDisableApiStop(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstanceType,
        Action onKernel,
        Action onRamdisk,
        Action onUserData,
        Action onDisableApiTermination,
        Action onInstanceInitiatedShutdownBehavior,
        Action onRootDeviceName,
        Action onBlockDeviceMapping,
        Action onProductCodes,
        Action onSourceDestCheck,
        Action onGroupSet,
        Action onEbsOptimized,
        Action onSriovNetSupport,
        Action onEnaSupport,
        Action onEnclaveOptions,
        Action onDisableApiStop,
        Action<string> otherwise)
    {
        if (this == InstanceType) onInstanceType();
        else if (this == Kernel) onKernel();
        else if (this == Ramdisk) onRamdisk();
        else if (this == UserData) onUserData();
        else if (this == DisableApiTermination) onDisableApiTermination();
        else if (this == InstanceInitiatedShutdownBehavior) onInstanceInitiatedShutdownBehavior();
        else if (this == RootDeviceName) onRootDeviceName();
        else if (this == BlockDeviceMapping) onBlockDeviceMapping();
        else if (this == ProductCodes) onProductCodes();
        else if (this == SourceDestCheck) onSourceDestCheck();
        else if (this == GroupSet) onGroupSet();
        else if (this == EbsOptimized) onEbsOptimized();
        else if (this == SriovNetSupport) onSriovNetSupport();
        else if (this == EnaSupport) onEnaSupport();
        else if (this == EnclaveOptions) onEnclaveOptions();
        else if (this == DisableApiStop) onDisableApiStop();
        else otherwise(Value);
    }
}
