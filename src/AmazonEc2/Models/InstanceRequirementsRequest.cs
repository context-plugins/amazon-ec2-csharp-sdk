using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record InstanceRequirementsRequest
{
    [JsonPropertyName("VCpuCount")]
    public required VCpuCountRangeRequest VCpuCount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("MemoryMiB")]
    public required MemoryMiBRequest MemoryMiB
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The CPU manufacturers to include. For instance types with Intel CPUs, specify intel. For instance types with AMD CPUs, specify amd. For instance types with Amazon Web Services CPUs, specify amazon-web-services. For instance types with Apple CPUs, specify apple. Don't confuse the CPU manufacturer with the CPU architecture. Instances will be launched with a compatible CPU architecture based on the Amazon Machine Image (AMI) that you specify in your launch template. Default: Any manufacturer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CpuManufacturers")]
    public IReadOnlyList<CpuManufacturer>? CpuManufacturers { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemoryGiBPerVCpu")]
    public MemoryGiBPerVCpuRequest? MemoryGiBPerVCpu { get; init; }

    /// <summary>
    /// The instance types to exclude. You can use strings with one or more wild cards, represented by an asterisk (*), to exclude an instance family, type, size, or generation. The following are examples: m5.8xlarge, c5*.*, m5a.*, r*, *3*. For example, if you specify c5*,Amazon EC2 will exclude the entire C5 instance family, which includes all C5a and C5n instance types. If you specify m5a.*, Amazon EC2 will exclude all the M5a instance types, but not the M5n instance types. If you specify ExcludedInstanceTypes, you can't specify AllowedInstanceTypes. Default: No excluded instance types
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExcludedInstanceTypes")]
    public IReadOnlyList<string>? ExcludedInstanceTypes { get; init; }

    /// <summary>
    /// Indicates whether current or previous generation instance types are included. The current generation instance types are recommended for use. Current generation instance types are typically the latest two to three generations in each instance family. For more information, see Instance types in the Amazon EC2 User Guide. For current generation instance types, specify current. For previous generation instance types, specify previous. Default: Current and previous generation instance types
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceGenerations")]
    public IReadOnlyList<InstanceGeneration>? InstanceGenerations { get; init; }

    /// <summary>
    /// [Price protection] The price protection threshold for Spot Instances, as a percentage higher than an identified Spot price. The identified Spot price is the Spot price of the lowest priced current generation C, M, or R instance type with your specified attributes. If no current generation C, M, or R instance type matches your attributes, then the identified Spot price is from the lowest priced current generation instance types, and failing that, from the lowest priced previous generation instance types that match your attributes. When Amazon EC2 selects instance types with your attributes, it
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SpotMaxPricePercentageOverLowestPrice")]
    public int? SpotMaxPricePercentageOverLowestPrice { get; init; }

    /// <summary>
    /// [Price protection] The price protection threshold for On-Demand Instances, as a percentage higher than an identified On-Demand price. The identified On-Demand price is the price of the lowest priced current generation C, M, or R instance type with your specified attributes. When Amazon EC2 selects instance types with your attributes, it will exclude instance types whose price exceeds your specified threshold. The parameter accepts an integer, which Amazon EC2 interprets as a percentage. To indicate no price protection threshold, specify a high value, such as 999999. This parameter is not suppo
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OnDemandMaxPricePercentageOverLowestPrice")]
    public int? OnDemandMaxPricePercentageOverLowestPrice { get; init; }

    /// <summary>
    /// Indicates whether bare metal instance types must be included, excluded, or required. To include bare metal instance types, specify included. To require only bare metal instance types, specify required. To exclude bare metal instance types, specify excluded. Default: excluded
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BareMetal")]
    public BareMetal? BareMetal { get; init; }

    /// <summary>
    /// Indicates whether burstable performance T instance types are included, excluded, or required. For more information, see Burstable performance instances. To include burstable performance instance types, specify included. To require only burstable performance instance types, specify required. To exclude burstable performance instance types, specify excluded. Default: excluded
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BurstablePerformance")]
    public BurstablePerformance? BurstablePerformance { get; init; }

    /// <summary>
    /// Indicates whether instance types must support hibernation for On-Demand Instances. This parameter is not supported for GetSpotPlacementScores. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequireHibernateSupport")]
    public bool? RequireHibernateSupport { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaceCount")]
    public NetworkInterfaceCountRequest? NetworkInterfaceCount { get; init; }

    /// <summary>
    /// Indicates whether instance types with instance store volumes are included, excluded, or required. For more information, Amazon EC2 instance store in the Amazon EC2 User Guide. To include instance types with instance store volumes, specify included. To require only instance types with instance store volumes, specify required. To exclude instance types with instance store volumes, specify excluded. Default: included
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalStorage")]
    public LocalStorage? LocalStorage { get; init; }

    /// <summary>
    /// The type of local storage that is required. For instance types with hard disk drive (HDD) storage, specify hdd. For instance types with solid state drive (SSD) storage, specify ssd. Default: hdd and ssd
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LocalStorageTypes")]
    public IReadOnlyList<LocalStorageType>? LocalStorageTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TotalLocalStorageGB")]
    public TotalLocalStorageGbRequest? TotalLocalStorageGb { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaselineEbsBandwidthMbps")]
    public BaselineEbsBandwidthMbpsRequest? BaselineEbsBandwidthMbps { get; init; }

    /// <summary>
    /// The accelerator types that must be on the instance type. For instance types with FPGA accelerators, specify fpga. For instance types with GPU accelerators, specify gpu. For instance types with Inference accelerators, specify inference. For instance types with Media accelerators, specify media. Default: Any accelerator type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorTypes")]
    public IReadOnlyList<AcceleratorType>? AcceleratorTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorCount")]
    public AcceleratorCountRequest? AcceleratorCount { get; init; }

    /// <summary>
    /// Indicates whether instance types must have accelerators by specific manufacturers. For instance types with Amazon Web Services devices, specify amazon-web-services. For instance types with AMD devices, specify amd. For instance types with Habana devices, specify habana. For instance types with NVIDIA devices, specify nvidia. For instance types with Xilinx devices, specify xilinx. Default: Any manufacturer
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorManufacturers")]
    public IReadOnlyList<AcceleratorManufacturer>? AcceleratorManufacturers { get; init; }

    /// <summary>
    /// The accelerators that must be on the instance type. For instance types with NVIDIA A10G GPUs, specify a10g. For instance types with NVIDIA A100 GPUs, specify a100. For instance types with NVIDIA H100 GPUs, specify h100. For instance types with Amazon Web Services Inferentia chips, specify inferentia. For instance types with Amazon Web Services Inferentia2 chips, specify inferentia2. For instance types with Habana Gaudi HL-205 GPUs, specify gaudi-hl-205. For instance types with NVIDIA GRID K520 GPUs, specify k520. For instance types with NVIDIA K80 GPUs, specify k80. For instance types with NVI
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorNames")]
    public IReadOnlyList<AcceleratorName>? AcceleratorNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AcceleratorTotalMemoryMiB")]
    public AcceleratorTotalMemoryMiBRequest? AcceleratorTotalMemoryMiB { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkBandwidthGbps")]
    public NetworkBandwidthGbpsRequest? NetworkBandwidthGbps { get; init; }

    /// <summary>
    /// The instance types to apply your specified attributes against. All other instance types are ignored, even if they match your specified attributes. You can use strings with one or more wild cards, represented by an asterisk (*), to allow an instance type, size, or generation. The following are examples: m5.8xlarge, c5*.*, m5a.*, r*, *3*. For example, if you specify c5*,Amazon EC2 will allow the entire C5 instance family, which includes all C5a and C5n instance types. If you specify m5a.*, Amazon EC2 will allow all the M5a instance types, but not the M5n instance types. If you specify AllowedIns
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedInstanceTypes")]
    public IReadOnlyList<string>? AllowedInstanceTypes { get; init; }

    /// <summary>
    /// [Price protection] The price protection threshold for Spot Instances, as a percentage of an identified On-Demand price. The identified On-Demand price is the price of the lowest priced current generation C, M, or R instance type with your specified attributes. If no current generation C, M, or R instance type matches your attributes, then the identified price is from the lowest priced current generation instance types, and failing that, from the lowest priced previous generation instance types that match your attributes. When Amazon EC2 selects instance types with your attributes, it will excl
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxSpotPriceAsPercentageOfOptimalOnDemandPrice")]
    public int? MaxSpotPriceAsPercentageOfOptimalOnDemandPrice { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BaselinePerformanceFactors")]
    public BaselinePerformanceFactorsRequest? BaselinePerformanceFactors { get; init; }

    /// <summary>
    /// Specifies whether instance types must support encrypting in-transit traffic between instances. For more information, including the supported instance types, see Encryption in transit in the Amazon EC2 User Guide. Default: false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequireEncryptionInTransit")]
    public bool? RequireEncryptionInTransit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceRequirementsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VCpuCount.ValueEquals(other.VCpuCount)
            && MemoryMiB.ValueEquals(other.MemoryMiB)
            && CpuManufacturers.ValueEquals(other.CpuManufacturers)
            && MemoryGiBPerVCpu.ValueEquals(other.MemoryGiBPerVCpu)
            && ExcludedInstanceTypes.ValueEquals(other.ExcludedInstanceTypes)
            && InstanceGenerations.ValueEquals(other.InstanceGenerations)
            && SpotMaxPricePercentageOverLowestPrice.ValueEquals(other.SpotMaxPricePercentageOverLowestPrice)
            && OnDemandMaxPricePercentageOverLowestPrice.ValueEquals(other.OnDemandMaxPricePercentageOverLowestPrice)
            && BareMetal.ValueEquals(other.BareMetal)
            && BurstablePerformance.ValueEquals(other.BurstablePerformance)
            && RequireHibernateSupport.ValueEquals(other.RequireHibernateSupport)
            && NetworkInterfaceCount.ValueEquals(other.NetworkInterfaceCount)
            && LocalStorage.ValueEquals(other.LocalStorage)
            && LocalStorageTypes.ValueEquals(other.LocalStorageTypes)
            && TotalLocalStorageGb.ValueEquals(other.TotalLocalStorageGb)
            && BaselineEbsBandwidthMbps.ValueEquals(other.BaselineEbsBandwidthMbps)
            && AcceleratorTypes.ValueEquals(other.AcceleratorTypes)
            && AcceleratorCount.ValueEquals(other.AcceleratorCount)
            && AcceleratorManufacturers.ValueEquals(other.AcceleratorManufacturers)
            && AcceleratorNames.ValueEquals(other.AcceleratorNames)
            && AcceleratorTotalMemoryMiB.ValueEquals(other.AcceleratorTotalMemoryMiB)
            && NetworkBandwidthGbps.ValueEquals(other.NetworkBandwidthGbps)
            && AllowedInstanceTypes.ValueEquals(other.AllowedInstanceTypes)
            && MaxSpotPriceAsPercentageOfOptimalOnDemandPrice.ValueEquals(
                other.MaxSpotPriceAsPercentageOfOptimalOnDemandPrice)
            && BaselinePerformanceFactors.ValueEquals(other.BaselinePerformanceFactors)
            && RequireEncryptionInTransit.ValueEquals(other.RequireEncryptionInTransit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VCpuCount);
        hash.AddValue(MemoryMiB);
        hash.AddValue(CpuManufacturers);
        hash.AddValue(MemoryGiBPerVCpu);
        hash.AddValue(ExcludedInstanceTypes);
        hash.AddValue(InstanceGenerations);
        hash.AddValue(SpotMaxPricePercentageOverLowestPrice);
        hash.AddValue(OnDemandMaxPricePercentageOverLowestPrice);
        hash.AddValue(BareMetal);
        hash.AddValue(BurstablePerformance);
        hash.AddValue(RequireHibernateSupport);
        hash.AddValue(NetworkInterfaceCount);
        hash.AddValue(LocalStorage);
        hash.AddValue(LocalStorageTypes);
        hash.AddValue(TotalLocalStorageGb);
        hash.AddValue(BaselineEbsBandwidthMbps);
        hash.AddValue(AcceleratorTypes);
        hash.AddValue(AcceleratorCount);
        hash.AddValue(AcceleratorManufacturers);
        hash.AddValue(AcceleratorNames);
        hash.AddValue(AcceleratorTotalMemoryMiB);
        hash.AddValue(NetworkBandwidthGbps);
        hash.AddValue(AllowedInstanceTypes);
        hash.AddValue(MaxSpotPriceAsPercentageOfOptimalOnDemandPrice);
        hash.AddValue(BaselinePerformanceFactors);
        hash.AddValue(RequireEncryptionInTransit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
