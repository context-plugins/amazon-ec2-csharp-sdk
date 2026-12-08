using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Extensions;
using AmazonEc2.Core.Models;
using AmazonEc2.Models.Enums;

namespace AmazonEc2.Models;

public record ElasticGpus
{
    /// <summary>
    /// The ID of the Elastic Graphics accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticGpuId")]
    public string? ElasticGpuId { get; init; }

    /// <summary>
    /// The Availability Zone in the which the Elastic Graphics accelerator resides.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AvailabilityZone")]
    public string? AvailabilityZone { get; init; }

    /// <summary>
    /// The type of Elastic Graphics accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticGpuType")]
    public string? ElasticGpuType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticGpuHealth")]
    public ElasticGpuHealth? ElasticGpuHealth { get; init; }

    /// <summary>
    /// The state of the Elastic Graphics accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ElasticGpuState")]
    public ElasticGpuState? ElasticGpuState { get; init; }

    /// <summary>
    /// The ID of the instance to which the Elastic Graphics accelerator is attached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The tags assigned to the Elastic Graphics accelerator.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ElasticGpus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ElasticGpuId.ValueEquals(other.ElasticGpuId)
            && AvailabilityZone.ValueEquals(other.AvailabilityZone)
            && ElasticGpuType.ValueEquals(other.ElasticGpuType)
            && ElasticGpuHealth.ValueEquals(other.ElasticGpuHealth)
            && ElasticGpuState.ValueEquals(other.ElasticGpuState)
            && InstanceId.ValueEquals(other.InstanceId)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ElasticGpuId);
        hash.AddValue(AvailabilityZone);
        hash.AddValue(ElasticGpuType);
        hash.AddValue(ElasticGpuHealth);
        hash.AddValue(ElasticGpuState);
        hash.AddValue(InstanceId);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
