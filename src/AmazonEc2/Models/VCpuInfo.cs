using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;

namespace AmazonEc2.Models;

public record VCpuInfo
{
    /// <summary>
    /// The default number of vCPUs for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultVCpus")]
    public int? DefaultVCpus { get; init; }

    /// <summary>
    /// The default number of cores for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultCores")]
    public int? DefaultCores { get; init; }

    /// <summary>
    /// The default number of threads per core for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultThreadsPerCore")]
    public int? DefaultThreadsPerCore { get; init; }

    /// <summary>
    /// The valid number of cores that can be configured for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidCores")]
    public IReadOnlyList<int>? ValidCores { get; init; }

    /// <summary>
    /// The valid number of threads per core that can be configured for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidThreadsPerCore")]
    public IReadOnlyList<int>? ValidThreadsPerCore { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VCpuInfo? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DefaultVCpus.ValueEquals(other.DefaultVCpus)
            && DefaultCores.ValueEquals(other.DefaultCores)
            && DefaultThreadsPerCore.ValueEquals(other.DefaultThreadsPerCore)
            && ValidCores.ValueEquals(other.ValidCores)
            && ValidThreadsPerCore.ValueEquals(other.ValidThreadsPerCore)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DefaultVCpus);
        hash.AddValue(DefaultCores);
        hash.AddValue(DefaultThreadsPerCore);
        hash.AddValue(ValidCores);
        hash.AddValue(ValidThreadsPerCore);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
