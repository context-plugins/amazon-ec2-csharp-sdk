using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InstanceTypeInfo
{
    /// <summary>
    /// The instance type. For more information, see Instance types in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public InstanceTypeVariantZahtdq? InstanceType { get; init; }

    /// <summary>
    /// Indicates whether the instance type is current generation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentGeneration")]
    public bool? CurrentGeneration { get; init; }

    /// <summary>
    /// Indicates whether the instance type is eligible for the free tier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FreeTierEligible")]
    public bool? FreeTierEligible { get; init; }

    /// <summary>
    /// Indicates whether the instance type is offered for spot, On-Demand, or Capacity Blocks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedUsageClasses")]
    public IReadOnlyList<SupportedUsageClass>? SupportedUsageClasses { get; init; }

    /// <summary>
    /// The supported root device types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedRootDeviceTypes")]
    public IReadOnlyList<SupportedRootDeviceType>? SupportedRootDeviceTypes { get; init; }

    /// <summary>
    /// The supported virtualization types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedVirtualizationTypes")]
    public IReadOnlyList<SupportedVirtualizationType>? SupportedVirtualizationTypes { get; init; }

    /// <summary>
    /// Indicates whether the instance is a bare metal instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BareMetal")]
    public bool? BareMetal { get; init; }

    /// <summary>
    /// The hypervisor for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Hypervisor")]
    public HypervisorAmazonElasticComputeCloudOperationsApi? Hypervisor { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessorInfo")]
    public ProcessorInfo? ProcessorInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VCpuInfo")]
    public VCpuInfo? VCpuInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemoryInfo")]
    public MemoryInfo? MemoryInfo { get; init; }

    /// <summary>
    /// Indicates whether instance storage is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceStorageSupported")]
    public bool? InstanceStorageSupported { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceStorageInfo")]
    public InstanceStorageInfo? InstanceStorageInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EbsInfo")]
    public EbsInfo? EbsInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInfo")]
    public NetworkInfo? NetworkInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GpuInfo")]
    public GpuInfo? GpuInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FpgaInfo")]
    public FpgaInfo? FpgaInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PlacementGroupInfo")]
    public PlacementGroupInfo? PlacementGroupInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InferenceAcceleratorInfo")]
    public InferenceAcceleratorInfo? InferenceAcceleratorInfo { get; init; }

    /// <summary>
    /// Indicates whether On-Demand hibernation is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HibernationSupported")]
    public bool? HibernationSupported { get; init; }

    /// <summary>
    /// Indicates whether the instance type is a burstable performance T instance type. For more information, see Burstable performance instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BurstablePerformanceSupported")]
    public bool? BurstablePerformanceSupported { get; init; }

    /// <summary>
    /// Indicates whether Dedicated Hosts are supported on the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DedicatedHostsSupported")]
    public bool? DedicatedHostsSupported { get; init; }

    /// <summary>
    /// Indicates whether Amazon CloudWatch action based recovery is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoRecoverySupported")]
    public bool? AutoRecoverySupported { get; init; }

    /// <summary>
    /// The supported boot modes. For more information, see Boot modes in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedBootModes")]
    public IReadOnlyList<SupportedBootMode>? SupportedBootModes { get; init; }

    /// <summary>
    /// Indicates whether Nitro Enclaves is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NitroEnclavesSupport")]
    public NitroEnclavesSupport? NitroEnclavesSupport { get; init; }

    /// <summary>
    /// Indicates whether NitroTPM is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NitroTpmSupport")]
    public NitroTpmSupport? NitroTpmSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NitroTpmInfo")]
    public NitroTpmInfo? NitroTpmInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MediaAcceleratorInfo")]
    public MediaAcceleratorInfo? MediaAcceleratorInfo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NeuronInfo")]
    public NeuronInfo? NeuronInfo { get; init; }

    /// <summary>
    /// Indicates whether a local Precision Time Protocol (PTP) hardware clock (PHC) is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhcSupport")]
    public PhcSupport? PhcSupport { get; init; }

    /// <summary>
    /// Indicates whether reboot migration during a user-initiated reboot is supported for instances that have a scheduled system-reboot event. For more information, see Enable or disable reboot migration in the Amazon EC2 User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RebootMigrationSupport")]
    public RebootMigrationSupport? RebootMigrationSupport { get; init; }

    /// <summary>
    /// Indicates whether the instance type is supported in the current Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedInRegion")]
    public bool? SupportedInRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceTypeInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceType.ValueEquals(other.InstanceType)
            && CurrentGeneration.ValueEquals(other.CurrentGeneration)
            && FreeTierEligible.ValueEquals(other.FreeTierEligible)
            && SupportedUsageClasses.ValueEquals(other.SupportedUsageClasses)
            && SupportedRootDeviceTypes.ValueEquals(other.SupportedRootDeviceTypes)
            && SupportedVirtualizationTypes.ValueEquals(other.SupportedVirtualizationTypes)
            && BareMetal.ValueEquals(other.BareMetal)
            && Hypervisor.ValueEquals(other.Hypervisor)
            && ProcessorInfo.ValueEquals(other.ProcessorInfo)
            && VCpuInfo.ValueEquals(other.VCpuInfo)
            && MemoryInfo.ValueEquals(other.MemoryInfo)
            && InstanceStorageSupported.ValueEquals(other.InstanceStorageSupported)
            && InstanceStorageInfo.ValueEquals(other.InstanceStorageInfo)
            && EbsInfo.ValueEquals(other.EbsInfo)
            && NetworkInfo.ValueEquals(other.NetworkInfo)
            && GpuInfo.ValueEquals(other.GpuInfo)
            && FpgaInfo.ValueEquals(other.FpgaInfo)
            && PlacementGroupInfo.ValueEquals(other.PlacementGroupInfo)
            && InferenceAcceleratorInfo.ValueEquals(other.InferenceAcceleratorInfo)
            && HibernationSupported.ValueEquals(other.HibernationSupported)
            && BurstablePerformanceSupported.ValueEquals(other.BurstablePerformanceSupported)
            && DedicatedHostsSupported.ValueEquals(other.DedicatedHostsSupported)
            && AutoRecoverySupported.ValueEquals(other.AutoRecoverySupported)
            && SupportedBootModes.ValueEquals(other.SupportedBootModes)
            && NitroEnclavesSupport.ValueEquals(other.NitroEnclavesSupport)
            && NitroTpmSupport.ValueEquals(other.NitroTpmSupport)
            && NitroTpmInfo.ValueEquals(other.NitroTpmInfo)
            && MediaAcceleratorInfo.ValueEquals(other.MediaAcceleratorInfo)
            && NeuronInfo.ValueEquals(other.NeuronInfo)
            && PhcSupport.ValueEquals(other.PhcSupport)
            && RebootMigrationSupport.ValueEquals(other.RebootMigrationSupport)
            && SupportedInRegion.ValueEquals(other.SupportedInRegion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceType);
        hash.AddValue(CurrentGeneration);
        hash.AddValue(FreeTierEligible);
        hash.AddValue(SupportedUsageClasses);
        hash.AddValue(SupportedRootDeviceTypes);
        hash.AddValue(SupportedVirtualizationTypes);
        hash.AddValue(BareMetal);
        hash.AddValue(Hypervisor);
        hash.AddValue(ProcessorInfo);
        hash.AddValue(VCpuInfo);
        hash.AddValue(MemoryInfo);
        hash.AddValue(InstanceStorageSupported);
        hash.AddValue(InstanceStorageInfo);
        hash.AddValue(EbsInfo);
        hash.AddValue(NetworkInfo);
        hash.AddValue(GpuInfo);
        hash.AddValue(FpgaInfo);
        hash.AddValue(PlacementGroupInfo);
        hash.AddValue(InferenceAcceleratorInfo);
        hash.AddValue(HibernationSupported);
        hash.AddValue(BurstablePerformanceSupported);
        hash.AddValue(DedicatedHostsSupported);
        hash.AddValue(AutoRecoverySupported);
        hash.AddValue(SupportedBootModes);
        hash.AddValue(NitroEnclavesSupport);
        hash.AddValue(NitroTpmSupport);
        hash.AddValue(NitroTpmInfo);
        hash.AddValue(MediaAcceleratorInfo);
        hash.AddValue(NeuronInfo);
        hash.AddValue(PhcSupport);
        hash.AddValue(RebootMigrationSupport);
        hash.AddValue(SupportedInRegion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
