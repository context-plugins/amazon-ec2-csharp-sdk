using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ProcessorInfo
{
    /// <summary>
    /// The architectures supported by the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedArchitectures")]
    public IReadOnlyList<SupportedArchitecture>? SupportedArchitectures { get; init; }

    /// <summary>
    /// The speed of the processor, in GHz.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SustainedClockSpeedInGhz")]
    public double? SustainedClockSpeedInGhz { get; init; }

    /// <summary>
    /// Indicates whether the instance type supports AMD SEV-SNP. If the request returns amd-sev-snp, AMD SEV-SNP is supported. Otherwise, it is not supported. For more information, see AMD SEV-SNP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedFeatures")]
    public IReadOnlyList<SupportedFeature>? SupportedFeatures { get; init; }

    /// <summary>
    /// The manufacturer of the processor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Manufacturer")]
    public string? Manufacturer { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProcessorInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SupportedArchitectures.ValueEquals(other.SupportedArchitectures)
            && SustainedClockSpeedInGhz.ValueEquals(other.SustainedClockSpeedInGhz)
            && SupportedFeatures.ValueEquals(other.SupportedFeatures)
            && Manufacturer.ValueEquals(other.Manufacturer)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SupportedArchitectures);
        hash.AddValue(SustainedClockSpeedInGhz);
        hash.AddValue(SupportedFeatures);
        hash.AddValue(Manufacturer);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
