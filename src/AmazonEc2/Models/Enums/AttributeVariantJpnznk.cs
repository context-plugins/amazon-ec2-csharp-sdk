using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The name of the attribute to modify. When changing the instance type: If the original instance type is configured for configurable bandwidth, and the desired instance type doesn't support configurable bandwidth, first set the existing bandwidth configuration to default using the ModifyInstanceNetworkPerformanceOptions operation. You can modify the following attributes only: disableApiTermination | instanceType | kernel | ramdisk | instanceInitiatedShutdownBehavior | blockDeviceMapping | userData | sourceDestCheck | groupSet | ebsOptimized | sriovNetSupport | enaSupport | nvmeSupport | disableA
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeVariantJpnznk>))]
public sealed class AttributeVariantJpnznk : OpenStringEnum<AttributeVariantJpnznk>
{
    private AttributeVariantJpnznk(string value) : base(value)
    {
    }

    public static readonly AttributeVariantJpnznk InstanceType = new("instanceType");

    public static readonly AttributeVariantJpnznk Kernel = new("kernel");

    public static readonly AttributeVariantJpnznk Ramdisk = new("ramdisk");

    public static readonly AttributeVariantJpnznk UserData = new("userData");

    public static readonly AttributeVariantJpnznk DisableApiTermination = new("disableApiTermination");

    public static readonly AttributeVariantJpnznk InstanceInitiatedShutdownBehavior = new(
        "instanceInitiatedShutdownBehavior");

    public static readonly AttributeVariantJpnznk RootDeviceName = new("rootDeviceName");

    public static readonly AttributeVariantJpnznk BlockDeviceMapping = new("blockDeviceMapping");

    public static readonly AttributeVariantJpnznk ProductCodes = new("productCodes");

    public static readonly AttributeVariantJpnznk SourceDestCheck = new("sourceDestCheck");

    public static readonly AttributeVariantJpnznk GroupSet = new("groupSet");

    public static readonly AttributeVariantJpnznk EbsOptimized = new("ebsOptimized");

    public static readonly AttributeVariantJpnznk SriovNetSupport = new("sriovNetSupport");

    public static readonly AttributeVariantJpnznk EnaSupport = new("enaSupport");

    public static readonly AttributeVariantJpnznk EnclaveOptions = new("enclaveOptions");

    public static readonly AttributeVariantJpnznk DisableApiStop = new("disableApiStop");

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
