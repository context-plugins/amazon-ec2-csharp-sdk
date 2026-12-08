using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record GpuDeviceInfo
{
    /// <summary>
    /// The name of the GPU accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The manufacturer of the GPU accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Manufacturer")]
    public string? Manufacturer { get; init; }

    /// <summary>
    /// The number of GPUs for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Count")]
    public int? Count { get; init; }

    /// <summary>
    /// Total number of GPU devices of this type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogicalGpuCount")]
    public int? LogicalGpuCount { get; init; }

    /// <summary>
    /// The size of each GPU as a fraction of a full GPU, between 0 (excluded) and 1 (included).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GpuPartitionSize")]
    public double? GpuPartitionSize { get; init; }

    /// <summary>
    /// A list of workload types this GPU supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Workloads")]
    public IReadOnlyList<string>? Workloads { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemoryInfo")]
    public GpuDeviceMemoryInfo? MemoryInfo { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GpuDeviceInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Manufacturer.ValueEquals(other.Manufacturer)
            && Count.ValueEquals(other.Count)
            && LogicalGpuCount.ValueEquals(other.LogicalGpuCount)
            && GpuPartitionSize.ValueEquals(other.GpuPartitionSize)
            && Workloads.ValueEquals(other.Workloads)
            && MemoryInfo.ValueEquals(other.MemoryInfo)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Manufacturer);
        hash.AddValue(Count);
        hash.AddValue(LogicalGpuCount);
        hash.AddValue(GpuPartitionSize);
        hash.AddValue(Workloads);
        hash.AddValue(MemoryInfo);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
